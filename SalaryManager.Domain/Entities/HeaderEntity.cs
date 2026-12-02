namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - ヘッダ
/// </summary>
/// <param name="id">ID</param>
/// <param name="yearMonth">年月</param>
/// <param name="isDefault">デフォルト設定か</param>
/// <param name="createDate">作成日</param>
/// <param name="upDateDate">更新日</param>
[Table("YearMonth")]
[JPTable("ヘッダ")]
public sealed record class HeaderEntity(
    int id,
    DateOnly yearMonth,
    bool isDefault,
    DateTime createDate,
    DateTime upDateDate) : ITableEntity
{
    /// <summary> ID </summary>
    [Column("ID")]
    [JPColumn("ID", false)]
    public int ID { get; set; } = id;

    /// <summary> 年月 </summary>
    [Column("YearMonth")]
    [JPColumn("年月", true)]
    public DateOnly YearMonth { get; set; } = yearMonth;

    /// <summary> デフォルト設定か </summary>
    [Column("IsDefault")]
    [JPColumn("デフォルト設定か", true)]
    public bool IsDefault { get; set; } = isDefault;

    /// <summary> 作成日 </summary>
    [Column("CreateDate")]
    [JPColumn("作成日", false)]
    public DateTime CreateDate => createDate;

    /// <summary> 更新日 </summary>
    [Column("UpdateDate")]
    [JPColumn("更新日", false)]
    public DateTime UpdateDate => upDateDate;
}
