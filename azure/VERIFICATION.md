# Azure試用の確認記録（2026-12-04）

## 配置先

- リソースグループ: salarymanager-web-test-rg
- リージョン: Japan West
- Web: https://salarymanager-test-644a.azurewebsites.net/?month=2026-11
- プラン: salarymanager-test-644a-plan / Linux F1
- Storage: salarymanagertest644a / payslips / payslip-demo.db
- データ: 今回生成した架空DBのみ（12,288バイト）。実DBはアップロードしていません。

## ビルド・ローカル検証

- .NET 10ビルド・Linux x64発行・Bicepコンパイル成功。
- Azurite: 非公開Blob匿名読取拒否、取得後ハッシュ一致、明細取得、書込拒否、並行起動時の分離、不在Blob・破損DBの拒否、既存スナップショット不変、ProductionでのAzurite拒否を確認。
- Blob経由のWeb HTTP: 明細あり・該当なし・ゼロ・負数・不正年月、Cache-Control=no-storeを確認。
- 発行済みProductionアプリ: 明細とCSS表示、ローカルパスを表示しないことを確認。

## Azure側の確認

- ARM配置Succeeded、ZIP配置Succeeded、サイト起動成功。
- Production / Blob / マネージドIDの設定を確認。
- 組み込み認証enabled=true / requireAuthentication=true / 許可ユーザー1名の設定を確認。
- 未認証のWebアクセスはHTTP 302、ブラウザでMicrosoftサインイン画面を確認。
- Storageの匿名アクセス・共有キーは両方false。匿名BlobアクセスはHTTP 409で拒否。
- 資格情報を含む一時パラメーターファイルが残っていないことを確認。

## 残る確認

ユーザーによるWebへのログイン後、Azure上で11月の差引324,200円と12月の該当なしを確認すること。許可外アカウントの拒否は設定のみ確認済みで、別アカウントでの実操作は未確認。

認証用シークレットの期限は2027-01-03T13:07:28Z（日本時間22:07）です。継続利用する場合は期限前に更新してください。これは試用環境で、実データ移行・定期同期・自動シークレット更新は未実装です。
