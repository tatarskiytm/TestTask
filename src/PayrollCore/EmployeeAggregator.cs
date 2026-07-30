using System.Xml.Linq;
using PayrollCore.Models;

namespace PayrollCore;

public static class EmployeeAggregator
{
    public const string TotalAttributeName = "totalAmount";

    public static List<EmployeeSummary> AddTotals(XDocument employeesDoc)
    {
        if (employeesDoc.Root is null)
        {
            throw new InvalidOperationException("Employees.xml пуст - отсутствует корневой элемент.");
        }

        var summaries = new List<EmployeeSummary>();

        foreach (XElement employee in employeesDoc.Root.Elements("Employee"))
        {
            decimal total = employee.Elements("salary")
                .Select(salary => AmountParser.ParseAmount((string?)salary.Attribute("amount")))
                .Sum();

            employee.SetAttributeValue(TotalAttributeName, AmountParser.Format(total));

            summaries.Add(new EmployeeSummary
            {
                Name = (string?)employee.Attribute("name") ?? string.Empty,
                Surname = (string?)employee.Attribute("surname") ?? string.Empty,
                Total = total
            });
        }

        return summaries;
    }
}
