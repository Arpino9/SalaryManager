namespace SalaryManager.Domain.Attributes;

/// <summary>
/// Attribute - カラム名
/// </summary>
/// <param name="enName">カラム名</param>
/// <param name="jpName">日本語カラム名</param>
/// <param name="showing">表示するかどうか</param>
public sealed class ColumnNameAttribute(string enName, string jpName, bool showing = true) : Attribute
{
    /// <summary> カラム名 </summary>
    public string ENName => enName;

    /// <summary> 日本語カラム名 </summary>
    public string JPName => jpName;

    /// <summary> 表示するかどうか </summary>
    public bool Showing => showing;
}
