namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 副業
/// </summary>
/// <param name="id">ID</param>
/// <param name="yearMonth">年月</param>
/// <param name="sideBusiness">副業収入</param>
/// <param name="perquisite">臨時収入</param>
/// <param name="other">その他</param>
/// <param name="remarks">備考</param>
[Table("SideBusiness")]
[JPTable("副業")]
public sealed record class SideBusinessEntity(
    int id,
    DateOnly yearMonth,
    double sideBusiness,
    double perquisite,
    double other,
    string remarks) : ITableEntity
{
    /// <summary> ID </summary>
    [Column("ID")]
    [JPColumn("ID", true)]
    public int ID => id;

    /// <summary> 年月 </summary>
    [Column("YearMonth")]
    [JPColumn("年月", true)]
    public DateOnly YearMonth => yearMonth;

    /// <summary> 副業収入 </summary>
    [Column("SideBusiness")]
    [JPColumn("副業収入", true)]
    public double SideBusiness => sideBusiness;

    /// <summary> 臨時収入 </summary>
    [Column("Perquisite")]
    [JPColumn("臨時収入", true)]
    public double Perquisite => perquisite;

    /// <summary> その他 </summary>
    [Column("Other")]
    [JPColumn("その他", true)]
    public double Others => other;

    /// <summary> 備考 </summary>
    [Column("Remarks")]
    [JPColumn("備考", true)]
    public string Remarks => remarks;
}
