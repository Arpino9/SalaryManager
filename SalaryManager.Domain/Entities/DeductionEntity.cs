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
    [ColumnName(nameof(YearMonth), ColumnLabel.YearMonth, false)]
    public DateOnly YearMonth { get; }

    /// <summary> 健康保険 </summary>
    [ColumnName(nameof(HealthInsurance), ColumnLabel.Deduction.HealthInsurance)]
    public MoneyValue HealthInsurance { get; }

    /// <summary> 介護保険 </summary>
    [ColumnName(nameof(NursingInsurance), ColumnLabel.Deduction.NursingInsurance)]
    public MoneyValue NursingInsurance { get; }

    /// <summary> 厚生年金 </summary>
    [ColumnName(nameof(WelfareAnnuity), ColumnLabel.Deduction.WelfareAnnuity)]
    public MoneyValue WelfareAnnuity { get; }

    /// <summary> 雇用保険 </summary>
    [ColumnName(nameof(EmploymentInsurance), ColumnLabel.Deduction.EmploymentInsurance)]
    public MoneyValue EmploymentInsurance { get; }

    /// <summary> 所得税 </summary>
    [ColumnName(nameof(IncomeTax), ColumnLabel.Deduction.IncomeTax)]
    public MoneyValue IncomeTax { get; }

    /// <summary> 市町村税 </summary>
    [ColumnName(nameof(MunicipalTax), ColumnLabel.Deduction.MunicipalTax)]
    public MoneyValue MunicipalTax { get; }

    /// <summary> 互助会 </summary>
    [ColumnName(nameof(FriendshipAssociation), ColumnLabel.Deduction.FriendshipAssociation)]
    public MoneyValue FriendshipAssociation { get; }

    /// <summary> 年末調整他 </summary>
    [ColumnName(nameof(YearEndTaxAdjustment), ColumnLabel.Deduction.YearEndTaxAdjustment)]
    public double YearEndTaxAdjustment { get; }

    /// <summary> 備考 </summary>
    [ColumnName(nameof(Remarks), ColumnLabel.Remarks)]
    public string Remarks { get; }

    /// <summary> 控除額計 </summary>
    [ColumnName(nameof(TotalDeduct), ColumnLabel.Deduction.TotalDeduct)]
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
