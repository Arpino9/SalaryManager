namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 自宅
/// </summary>
/// <param name="id">ID</param>
/// <param name="displayName">名称</param>
/// <param name="livingStart">在住開始日</param>
/// <param name="livingEnd">在住終了日</param>
/// <param name="isLiving">在住中か</param>
/// <param name="postCode">郵便番号</param>
/// <param name="address">住所</param>
/// <param name="address_google">住所</param>
/// <param name="remarks">備考</param>
[Table("Home")]
[JPTable("自宅")]
public sealed record class HomeEntity(
    int id,
    string displayName,
    DateTime? livingStart,
    DateTime? livingEnd,
    bool isLiving,
    string postCode,
    string address,
    string address_google,
    string remarks) : IEntity
{
    /// <summary> ID </summary>
    [Column("ID")]
    [JPColumn("ID", false)]
    public int ID => id;

    /// <summary> 名称 </summary>
    [Column("DisplayName")]
    [JPColumn("名称", true)]
    public string DisplayName => displayName;

    /// <summary> 郵便番号 </summary>
    [Column("PostCode")]
    [JPColumn("郵便番号", true)]
    public string PostCode => postCode;

    /// <summary> 在住開始日 </summary>
    [Column("LivingStart")]
    [JPColumn("在住開始日", true)]
    public DateTime? LivingStart => livingStart;

    /// <summary> 在住終了日 </summary>
    [Column("LivingEnd")]
    [JPColumn("在住終了日", true)]
    public DateTime? LivingEnd => this.IsLiving ? DateTime.Today : livingEnd;

    /// <summary> 在住中か </summary>
    [Column("IsLiving")]
    [JPColumn("在住中か", true)]
    public bool IsLiving => isLiving;

    /// <summary> 住所 </summary>
    [Column("Address")]
    [JPColumn("住所", true)]
    public string Address => address;

    /// <summary> 住所 </summary>
    [Column("Address_Google")]
    [JPColumn("住所", true)]
    public string Address_Google => address_google;

    /// <summary> 備考 </summary>
    [Column("Remarks")]
    [JPColumn("備考", true)]
    public string Remarks => remarks;
}
