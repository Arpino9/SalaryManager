namespace SalaryManager.Domain.Entities;

/// <summary>
/// 月収一覧
/// </summary>
[TableName("AnnualChart", "月収一覧")]
public sealed record class AnnualChartEntity : ColumnBase, IEntity
{
    public AnnualChartEntity(
        int id,
        DateTime yearMonth,
        int totalSalary,
        int totalDeductedSalary,
        int totalSideBusiness)
    {
        base.ID = id;
        this.YearMonth = yearMonth;
        this.TotalSalary = totalSalary;
        this.TotalDeducetedSalary = totalDeductedSalary;
        this.TotalSideBusiness = totalSideBusiness;
    }

    /// <summary> 月 </summary>
    [ColumnName("YearMonth", "年月", false)]
    public DateTime YearMonth { get; }

    /// <summary> 支給額計 </summary>
    [ColumnName("TotalSalary", "支給額計")]
    public int TotalSalary { get; }

    /// <summary> 差引支給額 </summary>
    [ColumnName("TotalDeductedSalary", "差引支給額")]
    public int TotalDeducetedSalary { get; }

    /// <summary> 副業額 </summary>
    [ColumnName("TotalSideBusiness", "副業額")]
    public int TotalSideBusiness { get; }
}