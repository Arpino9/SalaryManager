namespace SalaryManager.Domain.Entities;

/// <summary>
/// 月収一覧
/// </summary>
/// <param name="id">ID</param>
/// <param name="yearMonth">年月</param>
/// <param name="totalSalary">支給額計</param>
/// <param name="totalDeductedSalary">差引支給額</param>
/// <param name="totalSideBusiness">副業額</param>
[Table("Allowance, Deduction")]
[JPTable("月収一覧")]
public sealed record class AnnualChartEntity(
    int id,
    DateTime yearMonth,
    int totalSalary,
    int totalDeductedSalary,
    int totalSideBusiness) : ITableEntity
{
    /// <summary> ID </summary>
    [Column("ID")]
    [JPColumn("ID", false)]
    public int ID => id;

    /// <summary> 月 </summary>
    [Column("YearMonth")]
    [JPColumn("年月", false)]
    public DateTime YearMonth => yearMonth;

    /// <summary> 支給額計 </summary>
    [Column("TotalSalary")]
    [JPColumn("支給額計", true)]
    public int TotalSalary => totalSalary;

    /// <summary> 差引支給額 </summary>
    [Column("TotalDeductedSalary")]
    [JPColumn("差引支給額", true)]
    public int TotalDeducetedSalary => totalDeductedSalary;

    /// <summary> 副業額 </summary>
    [Column("TotalSideBusiness")]
    [JPColumn("副業額", true)]
    public int TotalSideBusiness => totalSideBusiness;
}