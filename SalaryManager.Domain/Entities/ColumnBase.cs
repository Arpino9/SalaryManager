namespace SalaryManager.Domain.Entities;

/// <summary>
/// 基底 - カラム名
/// </summary>
public record class ColumnBase
{
    /// <summary> ID </summary>
    [ColumnName(nameof(ColumnLabel.ID), ColumnLabel.ID, false)]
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

public struct ColumnLabel
{
    /// <summary> ID </summary>
    public const string ID = "ID";

    /// <summary> 年月 </summary>
    public const string YearMonth = "年月";

    /// <summary> 備考 </summary>
    public const string Remarks = "備考";

    public struct Allowance
    {
        /// <summary> 基本給 </summary>
        public const string BasicSalary = "基本給";

        /// <summary> 役職手当 </summary>
        public const string ExecutiveAllowance = "役職手当";

        /// <summary> 扶養手当 </summary>
        public const string DependencyAllowance = "扶養手当";

        /// <summary> 時間外手当 </summary>
        public const string OvertimeAllowance = "時間外手当";

        /// <summary> 休日割増 </summary>
        public const string DaysoffIncreased = "休日割増";

        /// <summary> 深夜割増 </summary>
        public const string NightworkIncreased = "深夜割増";

        /// <summary> 住宅手当 </summary>
        public const string HousingAllowance = "住宅手当";

        /// <summary> 遅刻早退欠勤 </summary>
        public const string LateAbsent = "遅刻早退欠勤";

        /// <summary> 交通費 </summary>
        public const string TransportationExpenses = "交通費";

        /// <summary> 在宅手当 </summary>
        public const string ElectricityAllowance = "在宅手当";

        /// <summary> 前払退職金 </summary>
        public const string PrepaidRetirementPayment = "前払退職金";

        /// <summary> 特別手当 </summary>
        public const string SpecialAllowance = "特別手当";

        /// <summary> 予備 </summary>
        public const string SpareAllowance = "予備";

        /// <summary> 支給総計 </summary>
        public const string TotalSalary = "支給総計";

        /// <summary> 差引支給額 </summary>
        public const string TotalDeductedSalary = "差引支給額";
    }

    public struct Deduction
    {
        /// <summary> 健康保険 </summary>
        public const string HealthInsurance = "健康保険";

        /// <summary> 介護保険 </summary>
        public const string NursingInsurance = "介護保険";
        
        /// <summary> 厚生年金 </summary>
        public const string WelfareAnnuity = "厚生年金";
        
        /// <summary> 雇用保険 </summary>
        public const string EmploymentInsurance = "雇用保険";
        
        /// <summary> 所得税 </summary>
        public const string IncomeTax = "所得税";
        
        /// <summary> 市町村税 </summary>
        public const string MunicipalTax = "市町村税";
        
        /// <summary> 互助会 </summary>
        public const string FriendshipAssociation = "互助会";
        
        /// <summary> 年末調整他 </summary>
        public const string YearEndTaxAdjustment = "年末調整他";
        
        /// <summary> 控除総計 </summary>
        public const string TotalDeduct = "控除総計";
    }
}