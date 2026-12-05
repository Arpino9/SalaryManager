namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 副業
/// </summary>
[TableName("SideBusiness", "副業")]
public sealed record class SideBusinessEntity : ColumnBase, IEntity
{
    public SideBusinessEntity(
        int id,
        DateOnly yearMonth,
        double sideBusiness,
        double perquisite,
        double other,
        string remarks)
    {
        base.ID = id;
        this.YearMonth = yearMonth;
        this.SideBusiness = sideBusiness;
        this.Perquisite = perquisite;
        this.Others = other;
        this.Remarks = remarks;
    }

    /// <summary> 年月 </summary>
    [ColumnName("YearMonth", "年月", false)]
    public DateOnly YearMonth { get; }

    /// <summary> 副業収入 </summary>
    [ColumnName("SideBusiness", "副業収入")]
    public double SideBusiness { get; }

    /// <summary> 臨時収入 </summary>
    [ColumnName("Perquisite", "臨時収入")]
    public double Perquisite { get; }

    /// <summary> その他 </summary>
    [ColumnName("Other", "その他")]
    public double Others { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }
}
