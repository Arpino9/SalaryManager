namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 会社
/// </summary>
/// <param name="id">ID</param>
/// <param name="middleCategoryNo">業種</param>
/// <param name="companyName">会社名</param>
/// <param name="postCode">郵便番号</param>
/// <param name="address">住所</param>
/// <param name="address_Google">住所(Google Map)</param>
/// <param name="remarks">備考</param>
[Table("Company")]
[JPTable("会社")]
public sealed record class CompanyEntity(
    int id,
    int middleCategoryNo,
    string companyName,
    string postCode,
    string address,
    string address_Google,
    string remarks) : ITableEntity
{
    /// <summary> ID </summary>
    [Column("ID")]
    [JPColumn("ID", false)]
    public int ID => id;

    /// <summary> 業種 </summary>
    [Column("BusinessCategory")]
    [JPColumn("業種", true)]
    public BusinessCategoryValue BusinessCategory => new BusinessCategoryValue(middleCategoryNo);

    /// <summary> 会社名 </summary>
    [Column("CompanyName")]
    [JPColumn("会社名", true)]
    public string CompanyName => companyName;

    /// <summary> 郵便番号 </summary>
    [Column("PostCode")]
    [JPColumn("郵便番号", true)]
    public string PostCode => postCode;

    /// <summary> 住所 </summary>
    [Column("Address")]
    [JPColumn("住所", true)]
    public string Address => address;

    /// <summary> 住所(Google Map) </summary>
    [Column("Address_Google")]
    [JPColumn("住所(Google Map)", true)]
    public string Address_Google => address_Google;

    /// <summary> 備考 </summary>
    [Column("Remarks")]
    [JPColumn("備考", true)]
    public string Remarks => remarks;
}
