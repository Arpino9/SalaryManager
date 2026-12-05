targetScope = 'resourceGroup'

param location string = resourceGroup().location
@minLength(2)
@maxLength(40)
param appName string
@minLength(3)
@maxLength(24)
param storageName string
param tenantId string
param authClientId string
param allowedUserObjectId string
@secure()
param authClientSecret string
param isDemoData bool = true

resource storage 'Microsoft.Storage/storageAccounts@2023-05-01' = {
  name: storageName
  location: location
  sku: { name: 'Standard_LRS' }
  kind: 'StorageV2'
  properties: {
    allowBlobPublicAccess: false
    allowSharedKeyAccess: false
    minimumTlsVersion: 'TLS1_2'
    supportsHttpsTrafficOnly: true
  }
}
resource blobService 'Microsoft.Storage/storageAccounts/blobServices@2023-05-01' = {
  parent: storage
  name: 'default'
}
resource container 'Microsoft.Storage/storageAccounts/blobServices/containers@2023-05-01' = {
  parent: blobService
  name: 'payslips'
  properties: { publicAccess: 'None' }
}
resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: '${appName}-plan'
  location: location
  kind: 'linux'
  sku: { name: 'F1', tier: 'Free', capacity: 1 }
  properties: { reserved: true }
}
resource app 'Microsoft.Web/sites@2023-12-01' = {
  name: appName
  location: location
  kind: 'app,linux'
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    clientAffinityEnabled: false
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      appCommandLine: 'dotnet SalaryManager.Web.dll'
      alwaysOn: false
      ftpsState: 'Disabled'
      minTlsVersion: '1.2'
      appSettings: [
        { name: 'ASPNETCORE_ENVIRONMENT', value: 'Production' }
        { name: 'AllowedHosts', value: '*' }
        { name: 'Payslip__Source', value: 'Blob' }
        { name: 'Payslip__IsDemoData', value: string(isDemoData) }
        { name: 'Payslip__Blob__ServiceUri', value: storage.properties.primaryEndpoints.blob }
        { name: 'Payslip__Blob__Container', value: container.name }
        { name: 'Payslip__Blob__Name', value: 'payslip-demo.db' }
        { name: 'Payslip__Blob__UseAzurite', value: 'false' }
        { name: 'MICROSOFT_PROVIDER_AUTHENTICATION_SECRET', value: authClientSecret }
        { name: 'WEBSITE_RUN_FROM_PACKAGE', value: '1' }
      ]
    }
  }
}
resource authentication 'Microsoft.Web/sites/config@2022-09-01' = {
  parent: app
  name: 'authsettingsV2'
  properties: {
    platform: { enabled: true, runtimeVersion: '~1' }
    globalValidation: {
      requireAuthentication: true
      unauthenticatedClientAction: 'RedirectToLoginPage'
      redirectToProvider: 'azureactivedirectory'
    }
    identityProviders: {
      azureActiveDirectory: {
        enabled: true
        registration: {
          clientId: authClientId
          clientSecretSettingName: 'MICROSOFT_PROVIDER_AUTHENTICATION_SECRET'
          openIdIssuer: '${environment().authentication.loginEndpoint}${tenantId}/v2.0'
        }
        validation: {
          allowedAudiences: [authClientId, 'api://${authClientId}']
          defaultAuthorizationPolicy: {
            allowedPrincipals: { identities: [allowedUserObjectId] }
          }
        }
      }
    }
    login: { tokenStore: { enabled: true } }
    httpSettings: { requireHttps: true }
  }
}
var readerRoleId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '2a2b9908-6ea1-4ae2-8e65-a410df84e7d1')
resource readOnlyBlobAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(container.id, app.id, readerRoleId)
  scope: container
  properties: {
    roleDefinitionId: readerRoleId
    principalId: app.identity.principalId
    principalType: 'ServicePrincipal'
  }
}
var uploaderRoleId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'ba92f5b4-2d11-453d-a403-e96b0029c9fe')
resource uploadAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(container.id, allowedUserObjectId, uploaderRoleId)
  scope: container
  properties: {
    roleDefinitionId: uploaderRoleId
    principalId: allowedUserObjectId
    principalType: 'User'
  }
}
output appName string = app.name
output websiteUrl string = 'https://${app.properties.defaultHostName}'
output redirectUri string = 'https://${app.properties.defaultHostName}/.auth/login/aad/callback'
output storageAccountName string = storage.name
output containerName string = container.name
