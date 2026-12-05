namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 自宅
/// </summary>
[TableName("Home", "自宅")]
public sealed record class HomeEntity : ColumnBase, IEntity
{
    public HomeEntity(
        int id,
        string displayName,
        DateTime? livingStart,
        DateTime? livingEnd,
        bool isLiving,
        string postCode,
        string address,
        string address_google,
        string remarks)
    {
        base.ID = id;
        this.DisplayName = displayName;
        this.LivingStart = livingStart;
        this.IsLiving = isLiving;
        this.PostCode = postCode;
        this.Address = address;
        this.Address_Google = address_google;
        this.Remarks = remarks;
    }

    /// <summary> 名称 </summary>
    [ColumnName("DisplayName", "名称")]
    public string DisplayName { get; }

    /// <summary> 郵便番号 </summary>
    [ColumnName("PostCode", "郵便番号")]
    public string PostCode { get; }

    /// <summary> 在住開始日 </summary>
    [ColumnName("LivingStart", "在住開始日")]
    public DateTime? LivingStart { get; }

    /// <summary> 在住終了日 </summary>
    [ColumnName("LivingEnd", "在住終了日")]
    public DateTime? LivingEnd => this.IsLiving ? DateTime.Today : this.LivingEnd;

    /// <summary> 在住中か </summary>
    [ColumnName("IsLiving", "在住中か")]
    public bool IsLiving { get; }

    /// <summary> 住所 </summary>
    [ColumnName("Address", "住所")]
    public string Address { get; }

    /// <summary> 住所 </summary>
    [ColumnName("Address_Google", "住所")]
    public string Address_Google { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }
}
