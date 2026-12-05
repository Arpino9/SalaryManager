namespace SalaryManager.Domain.Entities;

/// <summary>
/// Entity - プロジェクト
/// </summary>
[TableName("Project", "プロジェクト")]
public sealed record class ProjectEntity : ColumnBase, IEntity
{
    public ProjectEntity(
        int id,
        string companyName,
        string projectName,
        DateTime startDate,
        DateTime endDate,
        string systemName,
        string language,
        string database,
        string developmenSupportingTool,
        string otherTools,
        string role,
        string member,
        bool assignedPhrase_RequireDefinition,
        bool assignedPhrase_BasicDesign,
        bool assignedPhrase_DetailDesign,
        bool assignedPhrase_Development,
        bool assignedPhrase_UnitTest,
        bool assignedPhrase_IntegrationTest,
        bool assignedPhrase_SystemTest,
        bool assignedPhrase_OperationTest,
        bool assignedPhrase_Other,
        string contents,
        string remarks)
    {
        base.ID = id;
        this.CompanyName = companyName;
        this.ProjectName = projectName;
        this.StartDate = new WorkingDateValue(startDate);
        this.EndDate = new WorkingDateValue(endDate);
        this.SystemName = systemName;
        this.Language = language;
        this.Database = database;
        this.DevelopmentSupportingTool = developmenSupportingTool;
        this.OtherTools = otherTools;
        this.Role = role;
        this.Member = member;
        this.AssignedPhrase_RequireDefinition = new AlternativeValue(assignedPhrase_RequireDefinition);
        this.AssignedPhrase_BasicDesign = new AlternativeValue(assignedPhrase_BasicDesign);
        this.AssignedPhrase_DetailDesign = new AlternativeValue(assignedPhrase_DetailDesign);
        this.AssignedPhrase_Development = new AlternativeValue(assignedPhrase_Development);
        this.AssignedPhrase_UnitTest = new AlternativeValue(assignedPhrase_UnitTest);
        this.AssignedPhrase_IntegrationTest = new AlternativeValue(assignedPhrase_IntegrationTest);
        this.AssignedPhrase_SystemTest = new AlternativeValue(assignedPhrase_SystemTest);
        this.AssignedPhrase_OperationTest = new AlternativeValue(assignedPhrase_OperationTest);
        this.AssignedPhrase_Other = new AlternativeValue(assignedPhrase_Other);
        this.Contents = contents;
        this.Remarks = remarks;
    }

    /// <summary> 会社名 </summary>
    [ColumnName("CompanyName", "会社名")]
    public string CompanyName { get; }
    
    /// <summary> プロジェクト名 </summary>
    [ColumnName("ProjectName", "プロジェクト名")]
    public string ProjectName { get; }

    /// <summary> 開始日 </summary>
    [ColumnName("StartDate", "開始日")]
    public WorkingDateValue StartDate { get; }

    /// <summary> 終了日 </summary>
    [ColumnName("EndDate", "終了日")]
    public WorkingDateValue EndDate { get; }

    /// <summary> システム名 </summary>
    [ColumnName("SystemName", "システム名")]
    public string SystemName { get; }

    /// <summary> 言語 </summary>
    [ColumnName("Language", "言語")]
    public string Language { get; }

    /// <summary> データベース </summary>
    [ColumnName("Database", "データベース")]
    public string Database { get; }

    /// <summary> 開発支援ツール </summary>
    [ColumnName("DevelopmentSupportingTool", "開発支援ツール")]
    public string DevelopmentSupportingTool { get; }

    /// <summary> その他ツール </summary>
    [ColumnName("OtherTools", "その他ツール")]
    public string OtherTools { get; }

    /// <summary> 役割 </summary>
    [ColumnName("Role", "役割")]
    public string Role { get; }

    /// <summary> メンバー </summary>
    [ColumnName("Member", "メンバ")]
    public string Member { get; }

    /// <summary> 担当工程 - 要件定義 </summary>
    [ColumnName("AssignedPhrase_RequireDefinition", "担当工程 - 要件定義")]
    public AlternativeValue AssignedPhrase_RequireDefinition { get; }

    /// <summary> 担当工程 - 基本設計 </summary>
    [ColumnName("AssignedPhrase_BasicDesign", "担当工程 - 基本設計")]
    public AlternativeValue AssignedPhrase_BasicDesign { get; }

    /// <summary> 担当工程 - 詳細設計 </summary>
    [ColumnName("AssignedPhrase_DetailDesign", "担当工程 - 詳細設計")]
    public AlternativeValue AssignedPhrase_DetailDesign { get; }

    /// <summary> 担当工程 - 開発 </summary>
    [ColumnName("AssignedPhrase_Development", "担当工程 - 開発")]
    public AlternativeValue AssignedPhrase_Development { get; }

    /// <summary> 担当工程 - 単体テスト </summary>
    [ColumnName("AssignedPhrase_UnitTest", "担当工程 - 単体テスト")]
    public AlternativeValue AssignedPhrase_UnitTest { get; }

    /// <summary> 担当工程 - 統合テスト </summary>
    [ColumnName("AssignedPhrase_IntegrationTest", "担当工程 - 統合テスト")]
    public AlternativeValue AssignedPhrase_IntegrationTest { get; }

    /// <summary> 担当工程 - システムテスト </summary>
    [ColumnName("AssignedPhrase_SystemTest", "担当工程 - システムテスト")]
    public AlternativeValue AssignedPhrase_SystemTest { get; }

    /// <summary> 担当工程 - 運用テスト </summary>
    [ColumnName("AssignedPhrase_OperationTest", "担当工程 - 運用テスト")]
    public AlternativeValue AssignedPhrase_OperationTest { get; }

    /// <summary> 担当工程 - その他 </summary>
    [ColumnName("AssignedPhrase_Other", "担当工程 - その他")]
    public AlternativeValue AssignedPhrase_Other { get; }

    /// <summary> 業務内容 </summary>
    [ColumnName("Contents", "業務内容")]
    public string Contents { get; }

    /// <summary> 備考 </summary>
    [ColumnName("Remarks", "備考")]
    public string Remarks { get; }
}
