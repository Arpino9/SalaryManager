namespace SalaryManager.Domain.Attributes;

/// <summary>
/// Attribute - 日本語のカラム名
/// </summary>
/// <param name="name">カラム名</param>
/// <param name="show">表示するかどうか</param>
public sealed class JPColumnAttribute(string name, bool showing) : Attribute
{
}
