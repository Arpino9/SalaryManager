# Azure試用環境

架空DBだけを配置します。App Service Linux F1（無料枠）1台、Standard LRSの非公開Blob、システム割当マネージドID、Microsoft Entraのアプリ登録を作成します。Storageの容量・アクセスには従量料金が発生します。既存アプリのプラン・設定は変更しません。

## 作成する構成

- App Serviceは.NET 10、Production、HTTPSのみ。F1はAlways Onを使わず、休止・CPU制限があります。
- App Serviceの組み込み認証でログインを必須にし、許可したユーザーのオブジェクトIDに限定します。
- Blobは匿名アクセスと共有キーを無効化します。非公開とは認証必須を意味し、Private Endpointは今回追加しません。
- WebのマネージドIDには対象コンテナーのStorage Blob Data Readerのみを割り当てます。
- デプロイする本人には対象コンテナーのStorage Blob Data Contributorを割り当て、Azure CLIのログインでアップロードします。
- Entraクライアントシークレットは30日で期限切れになります。継続利用前に更新が必要です。Storage接続用の秘密鍵は使いません。
- Blobは起動時に一度取得します。更新後はApp Serviceを再起動してください。起動中のDBを上書きしません。
- ダウンロード先は各プロセス固有の一時フォルダー。SQLiteを読み取り専用で開き、wwwrootや発行ZIPには含めません。
- 不在・権限不足・破損・必須列不足は起動失敗とし、古いDBやローカルDBへ切り替えません。
- Productionでは画面にローカルのDBパスを表示せず、給与明細の応答をno-storeにします。

## 前提

.NET 10 SDK、Azure CLI、Azureサブスクリプションが必要です。リソース作成・RBAC割当・Entraアプリ登録の権限も必要です。

```powershell
az login --tenant '<tenant-id>'
az account set --subscription '<subscription-id>'
az webapp list-runtimes --os linux
```

セキュリティの既定値でデバイスコード方式が拒否される場合は、通常のブラウザ認証を使用します。セキュリティの既定値を無効化する必要はありません。

## 配置

main.bicepとDeploy-Demo.ps1を確認し、世界で一意のWebアプリ名・Storage名を指定します。Storage名は英小文字と数字だけです。

```powershell
./azure/Deploy-Demo.ps1 `
  -SubscriptionId '<subscription-id>' `
  -AppName '<unique-web-app-name>' `
  -StorageName '<uniquestoragename>' `
  -Execute
```

既定リソースグループはsalarymanager-web-test-rg、リージョンはjapanwestです。スクリプトは架空DBを新しく生成して検証し、Linux向けWebだけを発行します。実DBのパスを受け取る引数はありません。

Entraアプリ作成→30日シークレット生成→Bicep配置→実際のホスト名でコールバックURL設定→架空DBアップロード→WebのZIP配置、の順です。資格情報を含む一時パラメーターファイルはfinallyで削除します。非秘密の配置結果はGit除外のdeployment.local.jsonに保存します。

再実行時は同名Entraアプリを再利用し、新たなシークレットを追加します。過去の試用シークレットはEntra画面で不要分を削除してください。途中失敗しても既存資源を自動削除しません。Azure CLI出力とリソースグループのデプロイ履歴で原因を確認します。

## 確認

1. サインアウト状態でURLを開き、Microsoftのログインへ誘導されること。
2. 許可ユーザーでログインし、架空データの表示が出ること。
3. 2026-11: 支給380,500円、控除56,300円、差引324,200円。2026-12: 該当なし。
4. 許可外のユーザーが拒否されること。
5. BlobのURLへ匿名でアクセスして取得できないこと。
6. 再起動してもBlobから再取得して表示できること。

Web配置直後は数分かかる場合があります。ログイン後に起動エラーになる場合はApp ServiceのログでBlobのRBAC権限反映を確認してください。認証を無効化して回避しないでください。

## ローカルのBlob検証

MicrosoftのAzuriteを使用します。全て架空データで実行します。

```powershell
npm install --prefix artifacts/azure-tools azurite@3.35.0 --no-audit --no-fund
node artifacts/azure-tools/node_modules/azurite/dist/src/blob/main.js --silent --skipApiVersionCheck --location artifacts/azurite-data --blobHost 127.0.0.1
```

別ターミナル:

```powershell
dotnet run --project SalaryManager.Web.Verify -- artifacts/azure-fixture.db
dotnet run --project SalaryManager.Web.Verify -- --blob artifacts/azure-fixture.db
```

不在Blob、破損SQLite、匿名読取拒否、取得後のハッシュ一致、読取専用、プロセスごとのDB分離、ProductionでのAzurite利用拒否を検証します。AzuriteではマネージドID・Entra認証・実際のAzure RBACは検証できません。

## 試用後

App Serviceを停止しても有料プランへ変更した場合はプラン課金が残ります。試用終了時は専用リソースグループを削除し、Entraのsalarymanager用アプリ登録も別途削除します（リソースグループ削除だけではアプリ登録は消えません）。削除前に対象名を確認してください。

参考: [Blob取得](https://learn.microsoft.com/azure/storage/blobs/storage-blob-download)、[App Service認証](https://learn.microsoft.com/azure/app-service/configure-authentication-provider-aad)、[Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite)。
