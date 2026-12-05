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
    [ColumnName("YearMonth", "年月", false)]
    public DateOnly YearMonth { get; }

    /// <summary> 基本給 </summary>
    [ColumnName("BasicSalary", "基本給")]
    public MoneyValue BasicSalary { get; }

    /// <summary> 役職手当 </summary>
    [ColumnName("ExecutiveAllowance", "役職手当")]
    public MoneyValue ExecutiveAllowance { get; }

    /// <summary> 扶養手当 </summary>
    [ColumnName("DependencyAllowance", "扶養手当")]
    public MoneyValue DependencyAllowance { get; }

    /// <summary> 時間外手当 </summary>
    [ColumnName("OvertimeAllowance", "時間外手当")]
    public MoneyValue OvertimeAllowance { get; }

    /// <summary> 休日割増 </summary>
    [ColumnName("DaysoffIncreased", "休日割増")]
    public MoneyValue DaysoffIncreased { get; }

    /// <summary> 深夜割増 </summary>
    [ColumnName("NightworkIncreased", "深夜割増")]
    public MoneyValue NightworkIncreased { get; }

    /// <summary> 住宅手当 </summary>
    [ColumnName("HousingAllowance", "住宅手当")]
    public MoneyValue HousingAllowance { get; }

    /// <summary> 遅刻早退欠勤 </summary>
    [ColumnName("LateAbsent", "遅刻早退欠勤")]
    public double LateAbsent { get; }

    /// <summary> 交通費 </summary>
    [ColumnName("TransportationExpenses", "交通費")]
    public MoneyValue TransportationExpenses { get; }

    /// <summary> 在宅手当 </summary>
    [ColumnName("ElectricityAllowance", "在宅手当")]
    public MoneyValue ElectricityAllowance { get; }

    /// <summary> 前払退職金 </summary>
    [ColumnName("PrepaidRetirementPayment", "前払退職金")]
    public MoneyValue PrepaidRetirementPayment { get; }

    /// <summary> 特別手当 </summary>
    [ColumnName("SpecialAllowance", "特別手当")]
    public double SpecialAllowance { get; }

    /// <summary> 予備 </summary>
    [ColumnName("SpareAllowance", "予備")]
    public double SpareAllowance { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }

    /// <summary> 支給総計 </summary>
    [ColumnName("TotalSalary", "支給総計")]
    public MoneyValue TotalSalary { get; }

    /// <summary> 差引支給額 </summary>
    [ColumnName("TotalDeductedSalary", "差引支給額")]
    public MoneyValue TotalDeductedSalary { get; }

    /// <summary>
    /// 支給額のラベルカラム
    /// </summary>
    public static IReadOnlyList<string> LabelColumns
    { 
        get => ColumnBase.GetColumnsLabel<AllowanceValueEntity>()
                         .Except(new[] { "備考", "支給総計", "差引支給額" })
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
                         .Except(new[] { ("備考", nameof(Remarks)), 
                                         ("支給総計", nameof(TotalSalary)), 
                                         ("差引支給額", nameof(TotalDeductedSalary)) })
                         .ToList();
    }
}
