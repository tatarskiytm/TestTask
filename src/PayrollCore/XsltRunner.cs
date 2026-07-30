using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace PayrollCore;

public static class XsltRunner
{
    public static XDocument TransformToDocument(string xsltPath, string sourceXmlPath)
    {
        if (!File.Exists(xsltPath))
        {
            throw new FileNotFoundException($"Не найден файл преобразования XSLT: {xsltPath}", xsltPath);
        }

        if (!File.Exists(sourceXmlPath))
        {
            throw new FileNotFoundException($"Не найден исходный файл: {sourceXmlPath}", sourceXmlPath);
        }

        var xslt = new XslCompiledTransform();
        xslt.Load(xsltPath);

        using var memoryStream = new MemoryStream();
        using (XmlWriter writer = XmlWriter.Create(memoryStream, xslt.OutputSettings))
        {
            xslt.Transform(sourceXmlPath, writer);
        }

        memoryStream.Position = 0;
        return XDocument.Load(memoryStream);
    }
}
