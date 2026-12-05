namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 控除額
/// </summary>
[TableName("Deduction", "控除額")]
public sealed record class DeductionEntity : ColumnBase, IEntity
{
    public DeductionEntity(
        int id,
        DateOnly yearMonth,
        double healthInsurance,
        double nursingInsurance,
        double welfareAnnuity,
        double employmentInsurance,
        double incomeTax,
        double municipalTax,
        double friendshipAssociation,
        double yearEndTaxAdjustment,
        string remarks,
        double totalDeduct)
    {
        base.ID = id;
        this.YearMonth = yearMonth;
        this.HealthInsurance = new MoneyValue(healthInsurance);
        this.NursingInsurance = new MoneyValue(nursingInsurance);
        this.WelfareAnnuity = new MoneyValue(welfareAnnuity);
        this.EmploymentInsurance = new MoneyValue(employmentInsurance);
        this.IncomeTax = new MoneyValue(incomeTax);
        this.MunicipalTax = new MoneyValue(municipalTax);
        this.FriendshipAssociation = new MoneyValue(friendshipAssociation);
        this.YearEndTaxAdjustment = yearEndTaxAdjustment;
        this.Remarks = remarks;
        this.TotalDeduct = new MoneyValue(totalDeduct);
    }

    /// <summary> 年月 </summary>
    [ColumnName("YearMonth", "年月", false)]
    public DateOnly YearMonth { get; }

    /// <summary> 健康保険 </summary>
    [ColumnName("HealthInsurance", "健康保険")]
    public MoneyValue HealthInsurance { get; }

    /// <summary> 介護保険 </summary>
    [ColumnName("NursingInsurance", "介護保険")]
    public MoneyValue NursingInsurance { get; }

    /// <summary> 厚生年金 </summary>
    [ColumnName("WelfareAnnuity", "厚生年金")]
    public MoneyValue WelfareAnnuity { get; }

    /// <summary> 雇用保険 </summary>
    [ColumnName("EmploymentInsurance", "雇用保険")]
    public MoneyValue EmploymentInsurance { get; }

    /// <summary> 所得税 </summary>
    [ColumnName("IncomeTax", "所得税")]
    public MoneyValue IncomeTax { get; }

    /// <summary> 市町村税 </summary>
    [ColumnName("MunicipalTax", "市町村税")]
    public MoneyValue MunicipalTax { get; }

    /// <summary> 互助会 </summary>
    [ColumnName("FriendshipAssociation", "互助会")]
    public MoneyValue FriendshipAssociation { get; }

    /// <summary> 年末調整他 </summary>
    [ColumnName("YearEndTaxAdjustment", "年末調整他")]
    public double YearEndTaxAdjustment { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }

    /// <summary> 控除額計 </summary>
    [ColumnName("TotalDeduct", "控除額計")]
    public MoneyValue TotalDeduct { get; }

    /// <summary>
    /// 支給額の金額カラム
    /// </summary>
    public static IReadOnlyList<string> ValueColumns
    {
        get => ColumnBase.GetColumnsName<DeductionEntity>()
                         .Except(new[] { nameof(Remarks), nameof(TotalDeduct) })
                         .ToList();
    }

    /// <summary>
    /// カラム
    /// </summary>
    public static IReadOnlyList<(string Label, string Name)> Columns
    {
        get => ColumnBase.GetColumnsPair<DeductionEntity>()
                         .Except(new[] { ("備考", nameof(Remarks)),
                                         ("控除額計", nameof(TotalDeduct)) })
                         .ToList();
    }
}
