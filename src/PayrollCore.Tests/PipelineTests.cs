using System.Xml.Linq;
using Xunit;

namespace PayrollCore.Tests;

public class PipelineTests
{
    private static string XsltPath => Path.Combine(AppContext.BaseDirectory, "Xslt", "PayToEmployees.xslt");
    private static string Data1Path => Path.Combine(AppContext.BaseDirectory, "Data", "Data1.xml");
    private static string Data2Path => Path.Combine(AppContext.BaseDirectory, "Data", "Data2.xml");

    [Fact]
    public void Transform_FromData1_ProducesTwoEmployeesWithThreeSalariesEach()
    {
        XDocument doc = XsltRunner.TransformToDocument(XsltPath, Data1Path);

        var employees = doc.Root!.Elements("Employee").ToList();
        Assert.Equal(2, employees.Count);
        Assert.All(employees, e => Assert.Equal(3, e.Elements("salary").Count()));
    }

    [Fact]
    public void Transform_FromData1AndData2_ProduceSameEmployeeSet()
    {
        XDocument fromData1 = XsltRunner.TransformToDocument(XsltPath, Data1Path);
        XDocument fromData2 = XsltRunner.TransformToDocument(XsltPath, Data2Path);

        var namesFrom1 = fromData1.Root!.Elements("Employee")
            .Select(e => ((string?)e.Attribute("name"), (string?)e.Attribute("surname")))
            .OrderBy(t => t.Item2).ThenBy(t => t.Item1).ToList();

        var namesFrom2 = fromData2.Root!.Elements("Employee")
            .Select(e => ((string?)e.Attribute("name"), (string?)e.Attribute("surname")))
            .OrderBy(t => t.Item2).ThenBy(t => t.Item1).ToList();

        Assert.Equal(namesFrom1, namesFrom2);
    }

    [Fact]
    public void EmployeeAggregator_AddsCorrectTotalAmount()
    {
        XDocument doc = XsltRunner.TransformToDocument(XsltPath, Data1Path);
        var summaries = EmployeeAggregator.AddTotals(doc);

        var lena = summaries.Single(s => s.Name == "Lena");
        // 1001.1 + 2001 + 3001.10 = 6003.20
        Assert.Equal(6003.20m, lena.Total);

        var lenaElement = doc.Root!.Elements("Employee").Single(e => (string?)e.Attribute("name") == "Lena");
        Assert.NotNull(lenaElement.Attribute(EmployeeAggregator.TotalAttributeName));
    }

    [Fact]
    public void PaySummaryUpdater_AddsPayTotalAndMonthBreakdown()
    {
        // Работаем с копией, чтобы не изменять тестовые данные, используемые другими тестами.
        string tempPath = Path.GetTempFileName();
        File.Copy(Data1Path, tempPath, overwrite: true);
        try
        {
            XDocument doc = XDocument.Load(tempPath);
            var months = PaySummaryUpdater.UpdatePayTotal(doc);

            // 1001.1+2001+3001.10 + 1000+2000.0+3000 = 12003.20
            Assert.Equal("12003.2", doc.Root!.Attribute(PaySummaryUpdater.TotalAttributeName)!.Value);

            Assert.Equal(3, months.Count);
            var march = months.Single(m => m.Month == "march");
            Assert.Equal(2001.1m, march.Total); // 1001.1 (Lena) + 1000 (Masha)
        }
        finally
        {
            File.Delete(tempPath);
        }
    }
}
