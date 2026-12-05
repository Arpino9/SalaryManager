namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 手当有無
/// </summary>
[TableName("Allowance", "手当有無")]
public sealed record class AllowanceExistenceEntity : ColumnBase, IEntity
{
    public AllowanceExistenceEntity(
        int id,
        bool perfectAttendance,
        bool education,
        bool electricity,
        bool certification,
        bool overtime,
        bool travel,
        bool housing,
        bool food,
        bool lateNight,
        bool area,
        bool commution,
        bool prepaidRetirement,
        bool dependency,
        bool executive,
        bool special)
    {
        base.ID = id;
        this.PerfectAttendance = new AlternativeValue(perfectAttendance);
        this.Education = new AlternativeValue(education);
        this.Electricity = new AlternativeValue(electricity);
        this.Certification = new AlternativeValue(certification);
        this.Overtime = new AlternativeValue(overtime);
        this.Travel = new AlternativeValue(travel);
        this.Housing = new AlternativeValue(housing);
        this.Food = new AlternativeValue(food);
        this.LateNight = new AlternativeValue(lateNight);
        this.Area = new AlternativeValue(area);
        this.Commution = new AlternativeValue(commution);
        this.PrepaidRetirement = new AlternativeValue(prepaidRetirement);
        this.Dependency = new AlternativeValue(dependency);
        this.Executive = new AlternativeValue(executive);
        this.Special = new AlternativeValue(special);
    }

    /// <summary> 皆勤手当 </summary>
    [ColumnName("PerfectAttendance", "皆勤手当")]
    public AlternativeValue PerfectAttendance { get; }

    /// <summary> 教育手当 </summary>
    [ColumnName("Education", "教育手当")]
    public AlternativeValue Education { get; }

    /// <summary> 在宅手当 </summary>
    [ColumnName("Electricity", "在宅手当")]
    public AlternativeValue Electricity { get; }

    /// <summary> 資格手当 </summary>
    [ColumnName("Certification", "資格手当")]
    public AlternativeValue Certification { get; }

    /// <summary> 時間外手当 </summary>
    [ColumnName("Overtime", "時間外手当")]
    public AlternativeValue Overtime { get; }

    /// <summary> 出張手当 </summary>
    [ColumnName("Travel", "出張手当")]
    public AlternativeValue Travel { get; }

    /// <summary> 住宅手当 </summary>
    [ColumnName("Housing", "住宅手当")]
    public AlternativeValue Housing { get; }

    /// <summary> 食事手当 </summary>
    [ColumnName("Food", "食事手当")]
    public AlternativeValue Food { get; }

    /// <summary> 深夜手当 </summary>
    [ColumnName("LateNight", "深夜手当")]
    public AlternativeValue LateNight { get; }

    /// <summary> 地域手当 </summary>
    [ColumnName("Area", "地域手当")]
    public AlternativeValue Area { get; }

    /// <summary> 通勤手当 </summary>
    [ColumnName("Commution", "通勤手当")]
    public AlternativeValue Commution { get; }

    /// <summary> 前払退職金 </summary>
    [ColumnName("PrepaidRetirement", "前払退職金")]
    public AlternativeValue PrepaidRetirement { get; }

    /// <summary> 扶養手当 </summary>
    [ColumnName("Dependency", "扶養手当")]
    public AlternativeValue Dependency { get; }

    /// <summary> 役職手当 </summary>
    [ColumnName("Executive", "役職手当")]
    public AlternativeValue Executive { get; }

    /// <summary> 特別手当 </summary>
    [ColumnName("Special", "特別手当")]
    public AlternativeValue Special { get; }
}
