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
    /// <typeparam name="E">Entityクラス</typeparam>
    /// <returns>カラム</returns>
    private static IEnumerable<ColumnNameAttribute> GetColumns<E>() where E : ColumnBase
        => typeof(E).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Select(property => property.GetCustomAttribute<ColumnNameAttribute>())
                    .OfType<ColumnNameAttribute>()
                    .Where(attribute => attribute.Showing);

    /// <summary>
    /// カラム取得
    /// </summary>
    /// <typeparam name="E">Entityクラス</typeparam>
    /// <returns>カラム</returns>
    protected static IEnumerable<(string Label, string Name)> GetColumnsPair<E>() where E : ColumnBase
        => GetColumns<E>().Select(attribute => (attribute.Label, attribute.Name)).ToList();

    /// <summary>
    /// カラム名取得
    /// </summary>
    /// <typeparam name="E">Entityクラス</typeparam>
    /// <returns>カラム名</returns>
    protected static IReadOnlyList<string> GetColumnsName<E>() where E : ColumnBase
        => GetColumns<E>().Select(attribute => attribute.Name).ToList().AsReadOnly();

    /// <summary>
    /// ラベル名取得
    /// </summary>
    /// <typeparam name="E">Entityクラス</typeparam>
    /// <returns>カラム(日本名)</returns>
    protected static IReadOnlyList<string> GetColumnsLabel<E>() where E : ColumnBase
        => GetColumns<E>().Select(attribute => attribute.Label).ToList().AsReadOnly();
}
