namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - 職歴
/// </summary>
[TableName("Career", "職歴")]
public sealed record class CareerEntity : ColumnBase, IEntity
{
    public CareerEntity(
        int id,
        string workingStatus,
        string companyName,
        string employeeNumber,
        DateTime workingStartDate,
        DateTime workingEndDate,
        AllowanceExistenceEntity allowanceExistence,
        string remarks)
    {
        base.ID = id;
        this.WorkingStatus = workingStatus;
        this.CompanyName = new CompanyNameValue(companyName);
        this.EmployeeNumber = employeeNumber;
        this.WorkingStartDate = new WorkingDateValue(workingStartDate);
        this.WorkingEndDate = new WorkingDateValue(workingEndDate);
        this.AllowanceExistence = allowanceExistence;
        this.Remarks = remarks;
    }

    /// <summary> 雇用形態 </summary>
    [ColumnName("WorkingStatus", "雇用形態")]
    public string WorkingStatus { get; }

    /// <summary> 会社名 </summary>
    [ColumnName("CompanyName", "会社名")]
    public CompanyNameValue CompanyName { get; }

    /// <summary> 社員番号 </summary>
    [ColumnName("EmployeeNumber", "社員番号")]
    public string EmployeeNumber { get; }

    /// <summary> 勤務開始日 </summary>
    [ColumnName("WorkingStartDate", "勤務開始日")]
    public WorkingDateValue WorkingStartDate { get; }

    /// <summary> 勤務終了日 </summary>
    [ColumnName("WorkingEndDate", "勤務終了日")]
    public WorkingDateValue WorkingEndDate { get; }

    /// <summary> 手当 </summary>
    [ColumnName("AllowanceExistence", "手当")]
    public AllowanceExistenceEntity AllowanceExistence { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }
}
