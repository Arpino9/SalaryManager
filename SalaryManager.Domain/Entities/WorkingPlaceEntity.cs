namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 就業場所
/// </summary>
[TableName("WorkingPlace", "就業場所")]
public sealed record class WorkingPlaceEntity : ColumnBase, IEntity
{
    public WorkingPlaceEntity(
        int id,
        string dispatchingCompany,
        string dispatchedCompany,
        string workingPlace,
        string workingAddress,
        DateOnly workingStart,
        DateOnly workingEnd,
        bool isWaiting,
        bool isWorking,
        TimeOnly workingStartTime,
        TimeOnly workingEndTime,
        TimeOnly lunchStartTime,
        TimeOnly lunchEndTime,
        TimeOnly breakStartTime,
        TimeOnly breakEndTime,
        string remarks)
    {
        base.ID = id;
        this.DispatchingCompany = new CompanyNameValue(dispatchingCompany);
        this.DispatchedCompany = new CompanyNameValue(dispatchedCompany);
        this.WorkingPlace_Name = new CompanyNameValue(workingPlace);
        this.WorkingPlace_Address = workingAddress;
        this.WorkingStart = workingStart;
        this.IsWaiting = isWaiting;
        this.IsWorking = isWorking;
        this.workingStartTime = workingStartTime;
        this.workingEndTime = workingEndTime;
        this.lunchStartTime = lunchStartTime;
        this.lunchEndTime = lunchEndTime;
        this.breakStartTime = breakStartTime;
        this.breakEndTime = breakEndTime;
        this.Remarks = remarks;
    }

    public WorkingPlaceEntity(
        int id,
        string dispatchingCompany,
        string dispatchedCompany,
        string WorkingPlace,
        string workingCompanyAddress,
        DateOnly WorkingStart,
        DateOnly WorkingEnd,
        bool isWaiting,
        bool isWorking,
        int working_Start_Hour,
        int working_Start_Minute,
        int working_End_Hour,
        int working_End_Minute,
        int lunch_Start_Hour,
        int lunch_Start_Minute,
        int lunch_End_Hour,
        int lunch_End_Minute,
        int break_Start_Hour,
        int break_Start_Minute,
        int break_End_Hour,
        int break_End_Minute,
        string remarks) : this(id, dispatchingCompany, dispatchedCompany, WorkingPlace, workingCompanyAddress,
                               WorkingStart, WorkingEnd, isWaiting, isWorking,
                              new TimeOnly(working_Start_Hour, working_Start_Minute),
                              new TimeOnly(working_End_Hour, working_End_Minute),
                              new TimeOnly(lunch_Start_Hour, lunch_Start_Minute),
                              new TimeOnly(lunch_End_Hour, lunch_End_Minute),
                              new TimeOnly(break_Start_Hour, break_Start_Minute),
                              new TimeOnly(break_End_Hour, break_End_Minute),
                              remarks)
    {
        
    }

    /// <summary> 派遣元会社 </summary>
    [Column("DispatchingCompany")]
    public CompanyNameValue DispatchingCompany { get; }

    /// <summary> 派遣先会社 </summary>
    [Column("DispatchedCompany")]
    public CompanyNameValue DispatchedCompany { get; }

    /// <summary> 就業先(名称) </summary>
    [Column("WorkingPlace")]
    public CompanyNameValue WorkingPlace_Name { get; }

    /// <summary> 就業先(住所) </summary>
    [Column("WorkingAddress")]
    public string WorkingPlace_Address { get; }

    /// <summary> 勤務開始 </summary>
    [Column("WorkingStart")]
    public DateOnly WorkingStart { get; }

    /// <summary> 勤務終了 </summary>
    [Column("WorkingEnd")]
    public DateOnly WorkingEnd => this.IsWorking ? DateUtils.Today : WorkingEnd;

    /// <summary> 待機中か </summary>
    [Column("IsWaiting")]
    public bool IsWaiting { get; }

    /// <summary> 就業中か </summary>
    [Column("IsWorking")]
    public bool IsWorking { get; }

    /// <summary> 備考 </summary>
    [Column("Remarks")]
    public string Remarks { get; }

    private readonly TimeOnly workingStartTime;
    private readonly TimeOnly workingEndTime;

    /// <summary> 労働時間 </summary>
    /// <remarks> (始業時刻, 終業時刻) </remarks>
    public (TimeSpan Start, TimeSpan End) WorkingTime => 
        (new TimeSpan(workingStartTime.Hour, workingStartTime.Minute, 0),
         new TimeSpan(workingEndTime.Hour,   workingEndTime.Minute, 0));

    private readonly TimeOnly lunchStartTime;
    private readonly TimeOnly lunchEndTime;

    /// <summary> 昼休憩 </summary>
    /// <remarks> (開始時刻, 終了時刻) </remarks>
    public (TimeSpan Start, TimeSpan End) LunchTime => 
        (new TimeSpan(lunchStartTime.Hour, lunchStartTime.Minute, 0),
         new TimeSpan(lunchEndTime.Hour,   lunchEndTime.Minute, 0));

    private readonly TimeOnly breakStartTime;
    private readonly TimeOnly breakEndTime;

    /// <summary> 休憩 </summary>
    /// <remarks> (開始時刻, 終了時刻) </remarks>
    public (TimeSpan Start, TimeSpan End) BreakTime => 
        (new TimeSpan(breakStartTime.Hour, breakStartTime.Minute, 0),
         new TimeSpan(breakEndTime.Hour,   breakEndTime.Minute, 0));

    /// <summary> 名目労働時間 </summary>
    public TimeSpan NominalWorkTimeSpan
        => this.WorkingTime.End - this.WorkingTime.Start;

    /// <summary> 実働労働時間 </summary>
    public TimeSpan ActualWorkTimeSpan
        => this.NominalWorkTimeSpan - this.LunchTimeSpan;

    /// <summary> 昼休憩時間 </summary>
    public TimeSpan LunchTimeSpan
        => (this.LunchTime.End - this.LunchTime.Start);
}
