namespace SalaryManager.Domain.Attributes;

/// <summary>
/// Attribute - テーブル名
/// </summary>
/// <param name="enName">テーブル名</param>
/// <param name="jpName">日本語のテーブル名</param>
public sealed class TableNameAttribute(string enName, string jpName) : Attribute
{
    /// <summary> テーブル名 </summary>
    public string ENName => enName;

    /// <summary> 日本語のテーブル名 </summary>
    public string JPName => jpName;
}
