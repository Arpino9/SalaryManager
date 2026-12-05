using System.Globalization;

namespace SalaryManager.Web.Data;

public static class PayslipAmount
{
    // Older WPF saves HousingAllowance's MoneyValue object rather than its Value.
    // SQLite can therefore contain a currency string even in an INTEGER column.
    public static double Read(object value)
    {
        if (value is not string text)
        {
            if (value is DBNull) throw new FormatException("金額がNULLです。");
            return Convert.ToDouble(value, CultureInfo.InvariantCulture);
        }
        if (double.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            return amount;
        foreach (var symbol in new[] { "¥", "￥" })
        {
            var format = (NumberFormatInfo)CultureInfo.GetCultureInfo("ja-JP").NumberFormat.Clone();
            format.CurrencySymbol = symbol;
            if (double.TryParse(text, NumberStyles.Currency, format, out amount)) return amount;
        }
        throw new FormatException("金額を数値または円の通貨表記として読み取れません。");
    }
}
