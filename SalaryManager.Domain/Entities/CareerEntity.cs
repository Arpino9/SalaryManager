namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 職歴
/// </summary>
/// <param name="id">ID</param>
/// <param name="workingStatus">雇用形態</param>
/// <param name="companyName">会社名</param>
/// <param name="employeeNumber">社員番号</param>
/// <param name="workingStartDate">勤務開始日</param>
/// <param name="workingEndDate">勤務終了日</param>
/// <param name="allowanceExistence">手当</param>
/// <param name="remarks">備考</param>
[Table("Career")]
[JPTable("職歴")]
public sealed record class CareerEntity(
    int id,
    string workingStatus,
    string companyName,
    string employeeNumber,
    DateTime workingStartDate,
    DateTime workingEndDate,
    AllowanceExistenceEntity allowanceExistence,
    string remarks) : ITableEntity
{
    /// <summary> ID </summary>
    [Column("ID")]
    [JPColumn("ID", false)]
    public int ID => id;

    /// <summary> 雇用形態 </summary>
    [Column("WorkingStatus")]
    [JPColumn("雇用形態", true)]
    public string WorkingStatus => workingStatus;

    /// <summary> 会社名 </summary>
    [Column("CompanyName")]
    [JPColumn("会社名", true)]
    public CompanyNameValue CompanyName => new CompanyNameValue(companyName);

    /// <summary> 社員番号 </summary>
    [Column("EmployeeNumber")]
    [JPColumn("社員番号", true)]
    public string EmployeeNumber => employeeNumber;

    /// <summary> 勤務開始日 </summary>
    [Column("WorkingStartDate")]
    [JPColumn("勤務開始日", true)]
    public WorkingDateValue WorkingStartDate => new WorkingDateValue(workingStartDate);

    /// <summary> 勤務終了日 </summary>
    [Column("WorkingEndDate")]
    [JPColumn("勤務終了日", true)]
    public WorkingDateValue WorkingEndDate => new WorkingDateValue(workingEndDate);

    /// <summary> 手当 </summary>
    [Column("AllowanceExistence")]
    [JPColumn("手当", true)]
    public AllowanceExistenceEntity AllowanceExistence => allowanceExistence;

    /// <summary> 備考 </summary>
    [Column("Remarks")]
    [JPColumn("備考", true)]
    public string Remarks => remarks;
}
