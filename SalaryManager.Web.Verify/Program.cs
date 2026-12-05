using Microsoft.Data.Sqlite;
using SalaryManager.Web.Data;
using System.Security.Cryptography;

if (args.FirstOrDefault() == "--seed-blob")
{
    await BlobVerification.SeedAsync(Path.GetFullPath(args[1]));
    return;
}
if (args.FirstOrDefault() == "--blob")
{
    await BlobVerification.RunAsync(Path.GetFullPath(args[1]));
    return;
}

var path = Path.GetFullPath(args.Length > 0 ? args[0] : "artifacts/payslip-demo.db");
foreach (var text in new[] { "25000", "25,000", "¥25,000", "￥25,000", "¥25,000.00" })
    if (PayslipAmount.Read(text) != 25000) throw new Exception("金額形式の互換性: " + text);
try { PayslipAmount.Read("不正な金額"); throw new Exception("不正な金額を受理しました。"); }
catch (FormatException) { Console.WriteLine("PASS: 円通貨表記の互換読込・不正値拒否"); }
Directory.CreateDirectory(Path.GetDirectoryName(path)!);
// Never overwrite an existing file: the generator only creates synthetic databases.
if (File.Exists(path)) throw new IOException("出力先は既に存在します。新しいパスを指定してください。");
using (var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadWriteCreate, Pooling=false }.ToString()))
{
    c.Open();
    using var cmd = c.CreateCommand();
    // Types and column names match the existing SQLite schema; no production data is read.
    cmd.CommandText = """
    CREATE TABLE Allowance (
    Id INTEGER, YearMonth TEXT, BasicSalary INTEGER, ExecutiveAllowance INTEGER,
    DependencyAllowance INTEGER, OvertimeAllowance INTEGER, DaysoffIncreased INTEGER,
    NightworkIncreased INTEGER, HousingAllowance INTEGER, LateAbsent INTEGER,
    TransportationExpenses INTEGER, PrepaidRetirementPayment INTEGER, ElectricityAllowance INTEGER,
    SpecialAllowance INTEGER, SpareAllowance INTEGER, TotalSalary INTEGER, TotalDeductedSalary INTEGER, Remarks TEXT);
    CREATE TABLE Deduction (
    Id INTEGER, YearMonth DATETIME, HealthInsurance INTEGER, NursingInsurance INTEGER,
    WelfareAnnuity INTEGER, EmploymentInsurance INTEGER, IncomeTax INTEGER, MunicipalTax INTEGER,
    FriendshipAssociation INTEGER, YearEndTaxAdjustment INTEGER, TotalDeduct INTEGER, Remarks TEXT);
    INSERT INTO Allowance VALUES (1,'2026-11-01',300000,20000,5000,15000,3000,2000,25000,-1000,12000,8000,2000,10000,-500,0,0,'架空データ・検証用');
    INSERT INTO Deduction VALUES (1,'2026-11-01',15000,2000,27000,1800,8000,12000,500,-10000,0,'架空データ・年末調整還付');
    INSERT INTO Allowance VALUES (2,'2026-10-01',0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,'ゼロ支給・架空データ');
    INSERT INTO Deduction VALUES (2,'2026-10-01',0,0,0,0,0,0,0,0,0,'');
    INSERT INTO Allowance VALUES (3,'2026-09-01',0,0,0,0,0,0,0,-1000,0,0,0,0,0,0,0,'負数差引・架空データ');
    INSERT INTO Deduction VALUES (3,'2026-09-01',0,0,0,0,0,0,0,0,0,'');
    UPDATE Allowance SET HousingAllowance='¥25,000' WHERE YearMonth='2026-11-01';
    """;
    cmd.ExecuteNonQuery();
}
var before = SHA256.HashData(File.ReadAllBytes(path));
var repo = new PayslipRepository(path);
var slip = repo.Get(new DateOnly(2026,11,1)) ?? throw new Exception("明細取得失敗");
void Check(bool condition, string message) { if (!condition) throw new Exception(message); Console.WriteLine("PASS: " + message); }
Check(slip.Allowances.Length == 13 && slip.Deductions.Length == 8, "支給13項目・控除8項目");
Check(slip.Allowances.Single(x => x.Column == "ElectricityAllowance") is { Label: "在宅手当", Amount: 2000 }
    && slip.Allowances.Single(x => x.Column == "PrepaidRetirementPayment") is { Label: "前払退職金", Amount: 8000 },
    "Entityの属性順でも英名・日本語名・金額が対応する");
Check(!slip.Allowances.Concat(slip.Deductions).Any(x => x.Column is "ID" or "YearMonth" or "Remarks" or "TotalSalary" or "TotalDeductedSalary" or "TotalDeduct"),
    "非表示項目・備考・合計を金額内訳に混ぜない");
Check(slip.Deductions.Single(x => x.Column == "YearEndTaxAdjustment") is { Label: "年末調整他", Amount: -10000 },
    "控除の英名・日本語名・負数が対応する");
Check(slip.Allowances.Single(x => x.Column == "HousingAllowance").Amount == 25000, "INTEGER列に保存された円通貨文字列を取得");
Check(slip.TotalSalary == 380500, "WPF互換支給合計 380,500 円（扶養二重・住宅除外）");
Check(slip.TotalDeduct == 56300 && slip.NetSalary == 324200, "控除 56,300 円・差引 324,200 円");
Check(slip.Allowances[7].Amount == -1000 && slip.Deductions[7].Amount == -10000, "負数の欠勤・年末調整を維持");
Check(repo.Get(new DateOnly(2026,12,1)) is null, "該当なし");
Check(repo.Get(new DateOnly(2026,10,1))?.NetSalary == 0, "全額ゼロの明細は存在する");
Check(repo.Get(new DateOnly(2026,9,1))?.NetSalary == -1000, "負数の差引支給額");
using (var c=repo.OpenReadOnly())
{
    using var cmd=c.CreateCommand(); cmd.CommandText="DELETE FROM Allowance";
    try { cmd.ExecuteNonQuery(); throw new Exception("書込みが成功しました。"); }
    catch (SqliteException ex) when (ex.SqliteErrorCode == 8) { Console.WriteLine("PASS: SQLiteが書込みを拒否"); }
}
try { new PayslipRepository(path+".missing").Get(new DateOnly(2026,11,1)); throw new Exception("存在しないDBを開けました。"); }
catch (SqliteException) { Check(!File.Exists(path+".missing"), "存在しないDBを作成しない"); }
Check(before.SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))), "DBファイルのハッシュ不変");
Console.WriteLine("架空DB: " + path);
