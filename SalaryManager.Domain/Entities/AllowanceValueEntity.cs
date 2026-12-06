namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 支給額
/// </summary>
[TableName("Allowance", "支給額")]
public sealed record class AllowanceValueEntity : ColumnBase, IEntity
{
    public AllowanceValueEntity(
        int id,
        DateOnly yearMonth,
        double basicSalary,
        double executiveAllowance,
        double dependencyAllowance,
        double overtimeAllowance,
        double daysoffIncreased,
        double nightworkIncreased,
        double housingAllowance,
        double lateAbsent,
        double transportationExpenses,
        double prepaidRetirementPayment,
        double electricityAllowance,
        double specialAllowance,
        double spareAllowance,
        string remarks,
        double totalSalary,
        double totalDeductedSalary)
    {
        base.ID = id;
        this.YearMonth = yearMonth;
        this.BasicSalary = new MoneyValue(basicSalary);
        this.ExecutiveAllowance = new MoneyValue(executiveAllowance);
        this.DependencyAllowance = new MoneyValue(dependencyAllowance);
        this.OvertimeAllowance = new MoneyValue(overtimeAllowance);
        this.DaysoffIncreased = new MoneyValue(daysoffIncreased);
        this.NightworkIncreased = new MoneyValue(nightworkIncreased);
        this.HousingAllowance = new MoneyValue(housingAllowance);
        this.LateAbsent = lateAbsent;
        this.TransportationExpenses = new MoneyValue(transportationExpenses);
        this.PrepaidRetirementPayment = new MoneyValue(prepaidRetirementPayment);
        this.ElectricityAllowance = new MoneyValue(electricityAllowance);
        this.SpecialAllowance = specialAllowance;
        this.SpareAllowance = spareAllowance;
        this.Remarks = remarks;
        this.TotalSalary = new MoneyValue(totalSalary);
        this.TotalDeductedSalary = new MoneyValue(totalDeductedSalary);
    }

    /// <summary> 年月 </summary>
    [ColumnName(nameof(YearMonth), ColumnLabel.YearMonth, false)]
    public DateOnly YearMonth { get; }

    /// <summary> 基本給 </summary>
    [ColumnName(nameof(BasicSalary), ColumnLabel.Allowance.BasicSalary)]
    public MoneyValue BasicSalary { get; }

    /// <summary> 役職手当 </summary>
    [ColumnName(nameof(ExecutiveAllowance), ColumnLabel.Allowance.ExecutiveAllowance)]
    public MoneyValue ExecutiveAllowance { get; }

    /// <summary> 扶養手当 </summary>
    [ColumnName(nameof(DependencyAllowance), ColumnLabel.Allowance.DependencyAllowance)]
    public MoneyValue DependencyAllowance { get; }

    /// <summary> 時間外手当 </summary>
    [ColumnName(nameof(OvertimeAllowance), ColumnLabel.Allowance.OvertimeAllowance)]
    public MoneyValue OvertimeAllowance { get; }

    /// <summary> 休日割増 </summary>
    [ColumnName(nameof(DaysoffIncreased), ColumnLabel.Allowance.DaysoffIncreased)]
    public MoneyValue DaysoffIncreased { get; }

    /// <summary> 深夜割増 </summary>
    [ColumnName(nameof(NightworkIncreased), ColumnLabel.Allowance.NightworkIncreased)]
    public MoneyValue NightworkIncreased { get; }

    /// <summary> 住宅手当 </summary>
    [ColumnName(nameof(HousingAllowance), ColumnLabel.Allowance.HousingAllowance)]
    public MoneyValue HousingAllowance { get; }

    /// <summary> 遅刻早退欠勤 </summary>
    [ColumnName(nameof(LateAbsent), ColumnLabel.Allowance.LateAbsent)]
    public double LateAbsent { get; }

    /// <summary> 交通費 </summary>
    [ColumnName(nameof(TransportationExpenses), ColumnLabel.Allowance.TransportationExpenses)]
    public MoneyValue TransportationExpenses { get; }

    /// <summary> 在宅手当 </summary>
    [ColumnName(nameof(ElectricityAllowance), ColumnLabel.Allowance.ElectricityAllowance)]
    public MoneyValue ElectricityAllowance { get; }

    /// <summary> 前払退職金 </summary>
    [ColumnName(nameof(PrepaidRetirementPayment), ColumnLabel.Allowance.PrepaidRetirementPayment)]
    public MoneyValue PrepaidRetirementPayment { get; }

    /// <summary> 特別手当 </summary>
    [ColumnName(nameof(SpecialAllowance), ColumnLabel.Allowance.SpecialAllowance)]
    public double SpecialAllowance { get; }

    /// <summary> 予備 </summary>
    [ColumnName(nameof(SpareAllowance), ColumnLabel.Allowance.SpareAllowance)]
    public double SpareAllowance { get; }

    /// <summary> 備考 </summary>
    [ColumnName(nameof(Remarks), ColumnLabel.Remarks)]
    public string Remarks { get; }

    /// <summary> 支給総計 </summary>
    [ColumnName(nameof(TotalSalary), ColumnLabel.Allowance.TotalSalary)]
    public MoneyValue TotalSalary { get; }

    /// <summary> 差引支給額 </summary>
    [ColumnName(nameof(TotalDeductedSalary), ColumnLabel.Allowance.TotalDeductedSalary)]
    public MoneyValue TotalDeductedSalary { get; }

    /// <summary>
    /// 支給額のラベルカラム
    /// </summary>
    public static IReadOnlyList<string> LabelColumns
    { 
        get => ColumnBase.GetColumnsLabel<AllowanceValueEntity>()
                         .Except(new[] { ColumnLabel.Remarks, ColumnLabel.Allowance.TotalSalary, 
                                         ColumnLabel.Allowance.TotalDeductedSalary })
                         .ToList();
    }

    /// <summary>
    /// 支給額の金額カラム
    /// </summary>
    public static IReadOnlyList<string> ValueColumns
    {
        get => ColumnBase.GetColumnsName<AllowanceValueEntity>()
                         .Except(new[] { nameof(Remarks), nameof(TotalSalary), nameof(TotalDeductedSalary) })
                         .ToList();
    }

    /// <summary>
    /// カラム
    /// </summary>
    public static IReadOnlyList<(string Label, string Name)> Columns
    {
        get => ColumnBase.GetColumnsPair<AllowanceValueEntity>()
                         .Except(new[] { (ColumnLabel.Remarks, nameof(Remarks)), 
                                         (ColumnLabel.Allowance.TotalSalary, nameof(TotalSalary)), 
                                         (ColumnLabel.Allowance.TotalDeductedSalary, nameof(TotalDeductedSalary)) })
                         .ToList();
    }
}
