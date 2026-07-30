using System.Xml.Linq;
using PayrollCore.Models;

namespace PayrollCore;

public static class PaySummaryUpdater
{
    public const string TotalAttributeName = "totalAmount";

    private static readonly string[] MonthOrder =
    {
        "january", "february", "march", "april", "may", "june",
        "july", "august", "september", "october", "november", "december"
    };

    public static List<MonthSummary> UpdatePayTotal(XDocument payDoc)
    {
        XElement? root = payDoc.Root;
        if (root is null)
        {
            throw new InvalidOperationException("Data1.xml пуст - отсутствует корневой элемент Pay.");
        }

        List<XElement> items = root.Descendants("item").ToList();

        decimal total = items
            .Select(item => AmountParser.ParseAmount((string?)item.Attribute("amount")))
            .Sum();

        root.SetAttributeValue(TotalAttributeName, AmountParser.Format(total));

        return items
            .GroupBy(item => (string?)item.Attribute("mount") ?? string.Empty)
            .Select(group => new MonthSummary
            {
                Month = group.Key,
                Total = group.Sum(item => AmountParser.ParseAmount((string?)item.Attribute("amount")))
            })
            .OrderBy(m => IndexOfMonth(m.Month))
            .ThenBy(m => m.Month, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static int IndexOfMonth(string month)
    {
        int index = Array.IndexOf(MonthOrder, month.ToLowerInvariant());
        return index < 0 ? int.MaxValue : index;
    }
}
