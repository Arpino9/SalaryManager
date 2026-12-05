namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - ヘッダ
/// </summary>
[TableName("Header", "ヘッダ")]
public sealed record class HeaderEntity : ColumnBase, IEntity
{
    public HeaderEntity(
        int id,
        DateOnly yearMonth,
        bool isDefault,
        DateTime createDate,
        DateTime upDateDate)
    {
        base.ID = id;
        this.YearMonth = yearMonth;
        this.IsDefault = isDefault;
        this.CreateDate = createDate;
        this.UpdateDate = upDateDate;
    }

    /// <summary> 年月 </summary>
    [ColumnName("YearMonth", "年月", true)]
    public DateOnly YearMonth { get; }

    /// <summary> デフォルト設定か </summary>
    [ColumnName("IsDefault", "デフォルト設定か", true)]
    public bool IsDefault { get; }

    /// <summary> 作成日 </summary>
    [ColumnName("CreateDate", "作成日", false)]
    public DateTime CreateDate { get; }

    /// <summary> 更新日 </summary>
    [ColumnName("UpdateDate", "更新日", false)]
    public DateTime UpdateDate { get; }
}
