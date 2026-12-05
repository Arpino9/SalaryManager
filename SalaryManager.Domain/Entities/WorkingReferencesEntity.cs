namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 勤務備考
/// </summary>
[TableName("WorkingReferences", "勤務備考")]
public sealed record class WorkingReferencesEntity : ColumnBase, IEntity
{
    public WorkingReferencesEntity(
        int id,
        DateOnly yearMonth,
        double overtimeTime,
        double weekendWorktime,
        double midnightWorktime,
        double lateAbsentH,
        double insurance,
        double norm,
        double numberOfDependent,
        double paidVacation,
        double workingHours,
        string workingPlace,
        string remarks)
    {
        base.ID = id;
        this.YearMonth = yearMonth;
        this.OvertimeTime = overtimeTime;
        this.WeekendWorktime = weekendWorktime;
        this.MidnightWorktime = midnightWorktime;
        this.LateAbsentH = lateAbsentH;
        this.Insurance = new MoneyValue(insurance);
        this.Norm = norm;
        this.NumberOfDependent = numberOfDependent;
        this.PaidVacation = new PaidVacationDaysValue(paidVacation);
        this.WorkingHours = workingHours;
        this.WorkPlace = workingPlace;
        this.Remarks = remarks;
    }

    /// <summary> 年月 </summary>
    [ColumnName("YearMonth", "年月")]
    public DateOnly YearMonth { get; }

    /// <summary> 時間外時間 </summary>
    [ColumnName("OvertimeTime", "時間外時間")]
    public double OvertimeTime { get; }

    /// <summary> 休出時間 </summary>
    [ColumnName("WeekendWorktime", "休出時間")]
    public double WeekendWorktime { get; }

    /// <summary> 深夜時間 </summary>
    [ColumnName("MidnightWorktime", "深夜時間")]
    public double MidnightWorktime { get; }

    /// <summary> 遅刻早退欠勤H </summary>
    [ColumnName("LateAbsentH", "遅刻早退欠勤H")]
    public double LateAbsentH { get; }

    /// <summary> 支給額-保険 </summary>
    [ColumnName("Insurance", "支給額-保険")]
    public MoneyValue Insurance { get; }

    /// <summary> 標準月額千円 </summary>
    [ColumnName("Norm", "標準月額千円")]
    public double Norm { get; }

    /// <summary> 扶養人数 </summary>
    [ColumnName("NumberOfDependent", "扶養人数")]
    public double NumberOfDependent { get; }

    /// <summary> 有給残日数 </summary>
    [ColumnName("PaidVacation", "有給残日数")]
    public PaidVacationDaysValue PaidVacation { get; }

    /// <summary> 勤務時間 </summary>
    [ColumnName("WorkingHours", "勤務時間")]
    public double WorkingHours { get; }

    /// <summary> 勤務先 </summary>
    [ColumnName("WorkingPlace", "勤務先")]
    public string WorkPlace { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }
}
