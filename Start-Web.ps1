param([string]$DatabasePath, [ValidatePattern('^\d{4}-(0[1-9]|1[0-2])$')][string]$Month = '2026-11')
$ErrorActionPreference = 'Stop'
$repoRoot = $PSScriptRoot
$project = Join-Path $repoRoot 'SalaryManager.Web/SalaryManager.Web.csproj'

# Prevent a rebuild of binaries still used by another local server.
$running = Get-CimInstance Win32_Process | Where-Object {
    ($_.Name -eq 'SalaryManager.Web.exe' -and $_.ExecutablePath -and
        $_.ExecutablePath.StartsWith($repoRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) -or
    ($_.Name -eq 'dotnet.exe' -and $_.CommandLine -like "*$repoRoot*SalaryManager.Web.dll*")
}
if ($running) {
    throw "給与明細Webが起動中です（PID: $($running.ProcessId -join ', ')）。起動元でCtrl+C、またはVisual Studioのデバッグを停止してから再実行してください。"
}

if ([string]::IsNullOrWhiteSpace($DatabasePath)) {
    $DatabasePath = Join-Path $repoRoot 'artifacts/payslip-demo.db'
    if (!(Test-Path -LiteralPath $DatabasePath -PathType Leaf)) {
        & dotnet run --project (Join-Path $repoRoot 'SalaryManager.Web.Verify') -- $DatabasePath
        if ($LASTEXITCODE -ne 0) { throw '架空DBの作成・検証に失敗しました。' }
    }
}
if (!(Test-Path -LiteralPath $DatabasePath -PathType Leaf)) {
    throw "指定されたDBがありません: $DatabasePath"
}
$resolvedDatabasePath = (Resolve-Path -LiteralPath $DatabasePath).Path
& dotnet build $project
if ($LASTEXITCODE -ne 0) { throw 'Webのビルドに失敗しました。起動中のWebやデバッガーを停止してください。' }

$previousDatabasePath = $env:Payslip__DatabasePath
$previousSource = $env:Payslip__Source
$previousEnvironment = $env:ASPNETCORE_ENVIRONMENT
try {
    $env:Payslip__DatabasePath = $resolvedDatabasePath
    $env:Payslip__Source = 'Local'
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    Write-Host "SQLite（読み取り専用）: $resolvedDatabasePath"
    Write-Host "確認URL: http://localhost:5099/?month=$Month  停止: Ctrl+C"
    & dotnet run --project $project --no-build --no-launch-profile --urls http://localhost:5099
    if ($LASTEXITCODE -ne 0) { throw 'Webの起動に失敗しました。ポート5099の使用状況を確認してください。' }
}
finally {
    $env:Payslip__DatabasePath = $previousDatabasePath
    $env:Payslip__Source = $previousSource
    $env:ASPNETCORE_ENVIRONMENT = $previousEnvironment
}
