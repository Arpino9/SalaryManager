param(
    [Parameter(Mandatory)][string]$SubscriptionId,
    [string]$ResourceGroup = 'salarymanager-web-test-rg',
    [string]$Location = 'japanwest',
    [Parameter(Mandatory)][string]$AppName,
    [Parameter(Mandatory)][string]$StorageName,
    [switch]$Execute
)
$ErrorActionPreference = 'Stop'
if (!$Execute) { throw 'This creates an F1 web app, private storage (metered), and an Entra app registration. Review azure/README.md, then pass -Execute.' }
$repoRoot = Split-Path $PSScriptRoot -Parent
$cli = Get-Command az -ErrorAction SilentlyContinue
if ($cli) { $azureCli = $cli.Source }
else { $azureCli = Join-Path $env:ProgramFiles 'Microsoft SDKs/Azure/CLI2/wbin/az.cmd' }
if (!(Test-Path -LiteralPath $azureCli)) { throw 'Azure CLI is required. Open a new terminal after installation.' }
function Invoke-Azure {
    param([string[]]$Arguments)
    $result = & $azureCli @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Azure command failed: $($Arguments[0]) $($Arguments[1])" }
    return $result
}
$account = (Invoke-Azure -Arguments @('account','show','-o','json')) | ConvertFrom-Json
if ($account.id -ne $SubscriptionId) { throw 'Sign in and select the requested subscription with az account set first.' }
$userId = Invoke-Azure -Arguments @('ad','signed-in-user','show','--query','id','-o','tsv')
$artifactRoot = Join-Path $repoRoot 'artifacts'
$runRoot = Join-Path $artifactRoot ('azure-demo-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $runRoot -Force | Out-Null
$fixture = Join-Path $runRoot 'payslip-demo.db'
& dotnet run --project (Join-Path $repoRoot 'SalaryManager.Web.Verify') -- $fixture
if ($LASTEXITCODE -ne 0) { throw 'Synthetic fixture verification failed.' }
$publish = Join-Path $runRoot 'publish'
& dotnet publish (Join-Path $repoRoot 'SalaryManager.Web') -c Release -r linux-x64 --self-contained false -o $publish
if ($LASTEXITCODE -ne 0) { throw 'Publish failed.' }
$zip = Join-Path $runRoot 'web.zip'
Compress-Archive -Path (Join-Path $publish '*') -DestinationPath $zip

Invoke-Azure -Arguments @('group','create','--subscription',$SubscriptionId,'--name',$ResourceGroup,'--location',$Location,'-o','none')
$apps = (Invoke-Azure -Arguments @('ad','app','list','--display-name',$AppName,'-o','json')) | ConvertFrom-Json
if (@($apps).Count -gt 1) { throw 'Multiple Entra apps have this display name. Resolve ambiguity before deploying.' }
if (@($apps).Count -eq 0) {
    $registration = (Invoke-Azure -Arguments @('ad','app','create','--display-name',$AppName,'--sign-in-audience','AzureADMyOrg','--enable-id-token-issuance','true','-o','json')) | ConvertFrom-Json
    Invoke-Azure -Arguments @('ad','sp','create','--id',$registration.appId,'-o','none')
} else { $registration = @($apps)[0] }
# Capture the secret in memory; never print it or put it in command-line arguments.
$expiry = [DateTime]::UtcNow.AddDays(30).ToString('yyyy-MM-ddTHH:mm:ssZ')
$secret = Invoke-Azure -Arguments @('ad','app','credential','reset','--id',$registration.appId,'--append','--display-name',('salary-demo-' + [guid]::NewGuid().ToString('N')),'--end-date',$expiry,'--query','password','-o','tsv')
$parametersPath = Join-Path $runRoot 'parameters.local.json'
$parameters = @{
    appName = @{ value = $AppName }; storageName = @{ value = $StorageName }
    tenantId = @{ value = $account.tenantId }; authClientId = @{ value = $registration.appId }
    allowedUserObjectId = @{ value = $userId }; authClientSecret = @{ value = $secret }
    isDemoData = @{ value = $true }
}
try {
    @{ '$schema' = 'https://schema.management.azure.com/schemas/2019-04-01/deploymentParameters.json#'; contentVersion = '1.0.0.0'; parameters = $parameters } |
        ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $parametersPath -Encoding UTF8
    $deployment = (Invoke-Azure -Arguments @('deployment','group','create','--subscription',$SubscriptionId,'--resource-group',$ResourceGroup,'--name','salarymanager-demo','--template-file',(Join-Path $PSScriptRoot 'main.bicep'),'--parameters',('@' + $parametersPath),'-o','json')) | ConvertFrom-Json
}
finally {
    if (Test-Path -LiteralPath $parametersPath) { Remove-Item -LiteralPath $parametersPath }
    $secret = $null
    $parameters.authClientSecret.value = $null
}
$outputs = $deployment.properties.outputs
Invoke-Azure -Arguments @('ad','app','update','--id',$registration.appId,'--web-redirect-uris',$outputs.redirectUri.value,'-o','none')
$uploaded = $false
for ($attempt = 1; $attempt -le 12; $attempt++) {
    & $azureCli storage blob upload --subscription $SubscriptionId --account-name $StorageName --container-name payslips --name payslip-demo.db --file $fixture --auth-mode login --overwrite true --only-show-errors -o none
    if ($LASTEXITCODE -eq 0) { $uploaded = $true; break }
    Write-Host "Waiting for Blob RBAC propagation ($attempt/12)..."
    Start-Sleep -Seconds 10
}
if (!$uploaded) { throw 'Blob upload failed. Resources exist; retry after permissions propagate.' }
Invoke-Azure -Arguments @('webapp','deploy','--subscription',$SubscriptionId,'--resource-group',$ResourceGroup,'--name',$AppName,'--src-path',$zip,'--type','zip','--async','true','-o','none')
@{ subscriptionId=$SubscriptionId; resourceGroup=$ResourceGroup; appName=$AppName; storageName=$StorageName; authClientId=$registration.appId; secretExpiresUtc=$expiry; websiteUrl=$outputs.websiteUrl.value } |
    ConvertTo-Json | Set-Content (Join-Path $PSScriptRoot 'deployment.local.json') -Encoding UTF8
Write-Output ('Demo URL: ' + $outputs.websiteUrl.value + '/?month=2026-11')
Write-Output ('Entra client secret expires (UTC): ' + $expiry)
