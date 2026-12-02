namespace SalaryManager.Domain.Attributes;

/// <summary>
/// Attribute - 日本語のテーブル名
/// </summary>
/// <param name="name">テーブル名</param>
public sealed class JPTableAttribute(string name) : Attribute
{
}
