namespace SalaryManager.Domain.Attributes;

/// <summary>
/// Attribute - カラム名
/// </summary>
/// <param name="enName">カラム名</param>
/// <param name="jpName">ラベル名</param>
/// <param name="showing">表示するかどうか</param>
public sealed class ColumnNameAttribute(string enName, string jpName, bool showing = true) : Attribute
{
    /// <summary> カラム名 </summary>
    public string Name => enName;

    /// <summary> ラベル名 </summary>
    public string Label => jpName;

    /// <summary> 表示するかどうか </summary>
    public bool Showing => showing;
}
