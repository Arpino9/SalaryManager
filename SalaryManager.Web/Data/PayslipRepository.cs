using Microsoft.Data.Sqlite;
using SalaryManager.Domain.Modules.Helpers;
using SalaryManager.Domain.Entities;
namespace SalaryManager.Web.Data;
public record Item(string Column, string Label, double Amount);
public record Payslip(Item[] Allowances, Item[] Deductions, string Remarks)
{
    // WPF Model_Allowance.ReCaluculate compatibility: dependency twice, housing excluded.
    public double TotalSalary => Allowances.Where(x => x.Column != nameof(AllowanceValueEntity.HousingAllowance)).Sum(x => x.Amount) + Allowances.Single(x => x.Column == nameof(AllowanceValueEntity.DependencyAllowance)).Amount;
    public double TotalDeduct => Deductions.Sum(x => x.Amount);
    public double NetSalary => TotalSalary - TotalDeduct;
}
public class PayslipRepository(string path)
{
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
        cmd.CommandText = $"SELECT {string.Join(',', AllowanceValueEntity.ValueColumns.Select(x => "A."+x))},{string.Join(',', DeductionEntity.ValueColumns.Select(x => "D."+x))}, A.Remarks AS AR, D.Remarks AS DR FROM Allowance A INNER JOIN Deduction D ON A.YearMonth=D.YearMonth WHERE A.YearMonth=$month";
        cmd.Parameters.AddWithValue("$month", month.ConvertToSQLiteYearMonth());
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        Item[] Read(IReadOnlyList<(string Label, string Name)> columns) => columns
            .Select(column => new Item(column.Name, column.Label, PayslipAmount.Read(r[column.Name]))).ToArray();
        return new(Read(AllowanceValueEntity.Columns), Read(DeductionEntity.Columns), Convert.ToString(r["AR"])+"\n"+Convert.ToString(r["DR"]));
    }
}
