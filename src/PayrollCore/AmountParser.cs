using System.Globalization;

namespace PayrollCore;

public static class AmountParser
{
    public static decimal ParseAmount(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            throw new FormatException("Пустое или отсутствующее значение amount.");
        }

        string s = raw.Trim();

        int lastComma = s.LastIndexOf(',');
        int lastDot = s.LastIndexOf('.');

        if (lastComma >= 0 && lastDot >= 0)
        {
            if (lastComma > lastDot)
            {
                s = s.Replace(".", string.Empty).Replace(',', '.');
            }
            else
            {
                s = s.Replace(",", string.Empty);
            }
        }
        else if (lastComma >= 0)
        {
            s = s.Replace(',', '.');
        }

        if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
        {
            throw new FormatException($"Не удалось разобрать сумму: \"{raw}\".");
        }

        return value;
    }

    public static string Format(decimal value) => value.ToString("0.####", CultureInfo.InvariantCulture);
}
