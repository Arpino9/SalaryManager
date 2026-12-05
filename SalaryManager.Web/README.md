# SalaryManager.Web（第1段階）

Azure試用用のBlob取得処理も追加しています。配置構成・認証・ローカルBlob検証は [azure/README.md](../azure/README.md) を参照してください。ローカル起動は従来のSQLiteパス指定を利用できます。

.NET 10 SDK が必要です。リポジトリルートの PowerShell で実行します。

## 簡単な起動（推奨）

起動済みのWebがある場合は、先にそのターミナルで **Ctrl+C**、Visual Studioならデバッグ停止を行ってください。実行中のexeはWindowsによってロックされるため、そのままビルドするとMSB3027/MSB3021になります。

リポジトリルートから次の1コマンドで起動できます。

```powershell
./Start-Web.ps1
```

架空DBがなければ生成・検証し、既存DBは上書きせず、DBの絶対パスを起動プロセスへ渡します。起動後は http://localhost:5099/?month=2026-11 を開いてください。停止はCtrl+Cです。再起動も同じコマンドを使用します。起動中の同じ作業フォルダのWebを検出した場合は、ビルドする前に停止方法を表示します。

任意の閲覧用DBを指定する場合:

```powershell
./Start-Web.ps1 -DatabasePath 'C:\path\to\readonly-copy.db'
```

スクリプトを使わず `dotnet run --project SalaryManager.Web` やVisual Studioのhttp/httpsプロファイルで起動した場合は、Development設定の `../artifacts/payslip-demo.db` を使用します（Webのコンテンツルートから解決）。最初のDB準備にはStart-Web.ps1を実行してください。`Payslip__DatabasePath` が設定されていればそれが優先されます。新しいターミナルでは以前の環境変数は引き継がれません。

DBパス未設定・ファイルなしの場合は、起動時に対処方法を表示して停止します。サーバーが起動してから取得失敗を繰り返す状態を防ぎます。

## 架空DBの作成とRepository検証

```powershell
dotnet run --project SalaryManager.Web.Verify -- artifacts/payslip-demo.db
```

既存の Allowance / Deduction と同じ列名・型で閲覧に必要な2テーブルを作り、架空の2026年9～11月を登録します。他のWPF用テーブルは不要です。実DBからデータをコピーしません。出力先が既に存在すると上書きせず停止します。再実行時は別名を指定してください。DBはGitの除外対象です。

検証内容: 支給13項目、控除8項目、負数の欠勤・年末調整、全額ゼロ、負数の差引、該当なし、SQLiteの書込み拒否、存在しないファイルを作らないこと、DBのSHA-256不変。

## ローカル起動

```powershell
dotnet build SalaryManager.Web
$env:Payslip__DatabasePath = (Resolve-Path artifacts/payslip-demo.db).Path
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project SalaryManager.Web --no-launch-profile --urls http://localhost:5099
```

ブラウザで http://localhost:5099/?month=2026-11 を開きます。年月を変更して「表示する」を押します。11月は支給380,500円、控除56,300円、差引324,200円。12月は該当なし、10月は全額ゼロ、9月は差引-1,000円です。

DBのパスは `Payslip:DatabasePath`（appsettings.json）または環境変数 `Payslip__DatabasePath` で指定します。絶対パスを推奨します。接続文字列はビルダーで組み立て、必ず `Mode=ReadOnly`、接続プール無効で開きます。パス未設定・ファイルなしは起動時に停止します。スキーマ不一致などの取得エラーは、該当なしと区別して画面に表示します。

ローカル実行は Development を指定してください。ビルド出力からProduction環境で直接実行すると生成静的アセットの解決が異なります。公開・デプロイは今回の対象外です。認証は実装していないため、起動先はlocalhostに限定してください。

起動後、別のPowerShellからHTTP検証を実行できます。

```powershell
./SalaryManager.Web.Verify/Verify-Http.ps1
```

## 既存実装との対応

基点はGitHubの既定ブランチ `SalaryManager3.1`。WPFは `Model_Allowance.Load` → `Allowances.Create/Fetch` → `IAllowanceRepository` / `AllowanceSQLite.GetEntities` で取得します。控除も `Deductions` / `DeductionSQLite` を使用します。年月キーは `yyyy-MM-01`。既存SQLiteの sqlite_master で列名と型だけを確認しました。

WPFのDomain全体はWindows向けです。Webは.NET 10用の `SalaryManager.Domain.Portable` を参照し、元のColumnBase・属性・給与明細Entity・MoneyValue・DateUtilsをリンクコンパイルして再利用します。元ファイルが唯一の定義元で、属性やカラム一覧は複製しません。例外処理のMessageBox表示だけはWindowsビルドに限定し、WPFでは従来の表示・ログ処理を維持します。Repositoryは設定パス・読み取り専用の要件に合わせて独立させ、選択月だけをパラメータ付きSQLで取得します。支給と控除が両方ある月を明細と扱います（既存のINNER JOINに準拠）。

カラム英名・日本語名は `ColumnBase.GetENColumns<AllowanceValueEntity>()` / `GetJPColumns<AllowanceValueEntity>()`（控除も同様）から対応付けて一度だけ生成します。Showing=falseの属性はColumnBase側で除外され、備考・保存済み合計はRepository側でnameofを使って内訳から除外します。内訳の順序はEntityの属性取得順です（在宅手当→前払退職金）。合計は従来どおり再計算します。

合計はWPF画面の `Model_Allowance.ReCaluculate` と `Model_Deduction.ReCaluculate` に合わせて計算します。**現行WPFには扶養手当の二重加算と住宅手当の加算漏れがあります。今回はそれを修正せず互換性を維持しています。** 支給内訳13項目は全て表示しますが、支給合計は単純な内訳合算とは異なります。控除は8項目の合算、差引は支給合計−控除合計です。WPF同様にdoubleとN0表示を使用します。

既存の `AllowanceSQLite.GetEntities` のSQLによる集計は画面の再計算とも異なり、`GetEntity` にはSQLの問題があります。Webはこれらの集計SQLや保存済み合計列を使わず、画面の計算を再現します。架空DBの保存済み合計は意図的に0にし、再計算されることを検証しています。

WPFの登録処理・プロジェクト・DBスキーマは変更していません。Azure、Blob、認証、登録・編集は未実装です。

## 確認結果

- Webのビルド: 警告0、エラー0。
- Repository検証: 上記の全項目を確認。
- ローカル起動とHTTP: 11月の内訳・合計、12月の該当なし、ゼロ、負数、不正年月を200応答で確認。
- ブラウザ: 年月入力と表示ボタンで11月→12月→11月に切替可能。
- レスポンシブ: 390px幅で項目名と金額が左右に並ぶ1カラムを目視確認。320px幅で横スクロールなし。1280px幅では2カラムの内訳を確認。
- 未確認: 実機スマホ、他ブラウザ、実データ、WPF全体のビルド・回帰テスト、Azure上の動作。



## WPFと数値が違う場合

既定の起動は `artifacts/payslip-demo.db` の架空データです。実際のWPFの金額には一致しません。画面上部に架空データであることと参照DBのパスを表示します。既定以外のDBは「指定されたSQLite」と表示し、実データかどうかを自動で断定しません。

WPFと比較するには、WPFのオプションのSQLiteパスを指定し、両方の対象年月を揃えてください。起動中のWebをCtrl+Cで停止してから、例えば次のように実行します。

```powershell
./Start-Web.ps1 -DatabasePath 'C:\path\to\WPFと同じDB.db' -Month '2026-10'
```

コンソールに表示される確認URLを開いてください。`-Month` は確認URLの対象年月で、DBの内容を書き換えるものではありません。画面には支給・控除と備考を表示します。WPFの所属会社、勤務先、年間一覧、副業額、入力項目の無効化・文字色などは今回のWeb閲覧画面には実装していません。

## 既存DBの円記号付き金額

旧WPFの住宅手当保存処理はMoneyValueそのものをパラメーターに渡すため、INTEGER列にも `¥25,000` のような文字列が保存される場合があります。Webでは数値、桁区切り数値、半角・全角の円記号付き金額を読み取ります。実DB・保存処理は変更しません。不正な金額形式の場合はパスの問題と区別して画面に案内します。架空DBに同形式を保存して取得・計算・読み取り専用を検証しています。
