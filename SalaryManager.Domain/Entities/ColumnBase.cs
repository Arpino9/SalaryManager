namespace SalaryManager.Domain.Entities;

/// <summary>
/// 基底 - カラム名
/// </summary>
public record class ColumnBase
{
    /// <summary> ID </summary>
    [ColumnName("ID", "ID", false)]
    public int ID { get; protected set; }

    /// <summary>
    /// カラム取得
    /// </summary>
    /// <returns>カラム</returns>
    private static IEnumerable<ColumnNameAttribute> GetColumns<T>()
        => typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Select(property => property.GetCustomAttribute<ColumnNameAttribute>())
                    .OfType<ColumnNameAttribute>()
                    .Where(attribute => attribute.Showing);

    /// <summary>
    /// カラム取得
    /// </summary>
    /// <returns>カラム</returns>
    public static IReadOnlyList<string> GetENColumns<T>()
        => GetColumns<T>().Select(attribute => attribute.ENName).ToList();

    /// <summary>
    /// カラム(日本名)取得
    /// </summary>
    /// <returns>カラム(日本名)</returns>
    public static IReadOnlyList<string> GetJPColumns<T>()
        => GetColumns<T>().Select(attribute => attribute.JPName).ToList();
}
