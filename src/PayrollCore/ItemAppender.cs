using System.Xml.Linq;

namespace PayrollCore;

public static class ItemAppender
{
    public static void AddItem(string data1XmlPath, string name, string surname, string amount, string mount)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Не указано имя.", nameof(name));
        if (string.IsNullOrWhiteSpace(surname)) throw new ArgumentException("Не указана фамилия.", nameof(surname));
        if (string.IsNullOrWhiteSpace(mount)) throw new ArgumentException("Не указан месяц.", nameof(mount));

        AmountParser.ParseAmount(amount);

        XDocument doc = XDocument.Load(data1XmlPath);
        XElement? root = doc.Root;
        if (root is null)
        {
            throw new InvalidOperationException("Data1.xml пуст - отсутствует корневой элемент Pay.");
        }

        root.Attribute(PaySummaryUpdater.TotalAttributeName)?.Remove();

        root.Add(new XElement(
            "item",
            new XAttribute("name", name),
            new XAttribute("surname", surname),
            new XAttribute("amount", amount),
            new XAttribute("mount", mount)));

        doc.Save(data1XmlPath);
    }
}
