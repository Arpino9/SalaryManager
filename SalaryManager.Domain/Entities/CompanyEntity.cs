namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 会社
/// </summary>
[TableName("Company", "会社")]
public sealed record class CompanyEntity : ColumnBase, IEntity
{
    public CompanyEntity(
        int id,
        int middleCategoryNo,
        string companyName,
        string postCode,
        string address,
        string address_Google,
        string remarks)
    {
        base.ID = id;
        this.BusinessCategory = new BusinessCategoryValue(middleCategoryNo);
        this.CompanyName = companyName;
        this.PostCode = postCode;
        this.Address = address;
        this.Address_Google = address_Google;
        this.Remarks = remarks;
    }

    /// <summary> 業種 </summary>
    [ColumnName("BusinessCategory", "業種")]
    public BusinessCategoryValue BusinessCategory { get; }

    /// <summary> 会社名 </summary>
    [ColumnName("CompanyName", "会社名")]
    public string CompanyName { get; }

    /// <summary> 郵便番号 </summary>
    [ColumnName("PostCode", "郵便番号")]
    public string PostCode { get; }

    /// <summary> 住所 </summary>
    [ColumnName("Address", "住所")]
    public string Address { get; }

    /// <summary> 住所(Google Map) </summary>
    [ColumnName("Address_Google", "住所(Google Map)")]
    public string Address_Google { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }
}
