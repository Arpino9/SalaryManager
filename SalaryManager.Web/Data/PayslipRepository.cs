using Microsoft.Data.Sqlite;
using SalaryManager.Domain.Modules.Helpers;
using SalaryManager.Domain.Entities;
namespace SalaryManager.Web.Data;
public record Item(string Column, string Label, double Amount);
public record Payslip(Item[] Allowances, Item[] Deductions, string Remarks)
{
    // WPF Model_Allowance.ReCaluculate compatibility: dependency twice, housing excluded.
    public double TotalSalary => Allowances.Where(x => x.Column != "HousingAllowance").Sum(x => x.Amount) + Allowances.Single(x => x.Column == "DependencyAllowance").Amount;
    public double TotalDeduct => Deductions.Sum(x => x.Amount);
    public double NetSalary => TotalSalary - TotalDeduct;
}
public class PayslipRepository(string path)
{
    private sealed record DetailColumn(string Name, string Label);
    private static readonly IReadOnlyList<DetailColumn> AllowanceDetails = GetDetailColumns<AllowanceValueEntity>(
        nameof(AllowanceValueEntity.Remarks), nameof(AllowanceValueEntity.TotalSalary), nameof(AllowanceValueEntity.TotalDeductedSalary));
    private static readonly IReadOnlyList<DetailColumn> DeductionDetails = GetDetailColumns<DeductionEntity>(
        nameof(DeductionEntity.Remarks), nameof(DeductionEntity.TotalDeduct));

    public static IReadOnlyList<string> AllowanceColumns { get; } = Array.AsReadOnly(AllowanceDetails.Select(x => x.Name).ToArray());
    public static IReadOnlyList<string> DeductionColumns { get; } = Array.AsReadOnly(DeductionDetails.Select(x => x.Name).ToArray());

    private static IReadOnlyList<DetailColumn> GetDetailColumns<T>(params string[] excluded)
    {
        var names = ColumnBase.GetENColumns<T>();
        var labels = ColumnBase.GetJPColumns<T>();
        if (names.Count != labels.Count)
            throw new InvalidOperationException("カラム名と日本語名の数が一致しません。");
        return names.Zip(labels, (name, label) => new DetailColumn(name, label))
            .Where(column => !excluded.Contains(column.Name, StringComparer.Ordinal))
            .ToArray();
    }
    public SqliteConnection OpenReadOnly()
    {
        if (string.IsNullOrWhiteSpace(path)) throw new InvalidOperationException("SQLite path is not configured.");
        var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString());
        try { c.Open(); return c; } catch { c.Dispose(); throw; }
    }
    public Payslip? Get(DateOnly month)
    {
        using var c = OpenReadOnly();
        using var cmd = c.CreateCommand();
        cmd.CommandText = $"SELECT {string.Join(',', AllowanceColumns.Select(x => "A."+x))},{string.Join(',', DeductionColumns.Select(x => "D."+x))}, A.Remarks AS AR, D.Remarks AS DR FROM Allowance A INNER JOIN Deduction D ON A.YearMonth=D.YearMonth WHERE A.YearMonth=$month";
        cmd.Parameters.AddWithValue("$month", month.ConvertToSQLiteYearMonth());
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        Item[] Read(IReadOnlyList<DetailColumn> columns) => columns
            .Select(column => new Item(column.Name, column.Label, PayslipAmount.Read(r[column.Name]))).ToArray();
        return new(Read(AllowanceDetails), Read(DeductionDetails), Convert.ToString(r["AR"])+"\n"+Convert.ToString(r["DR"]));
    }
}
