using Xunit;

namespace PayrollCore.Tests;

public class AmountParserTests
{
    [Theory]
    [InlineData("2001", 2001)]
    [InlineData("1001.1", 1001.1)]
    [InlineData("3001,10", 3001.10)]
    [InlineData("2000.0", 2000.0)]
    [InlineData("3000", 3000)]
    public void ParseAmount_HandlesAllFormatsFoundInSourceData(string raw, double expected)
    {
        decimal result = AmountParser.ParseAmount(raw);
        Assert.Equal((decimal)expected, result);
    }

    [Fact]
    public void ParseAmount_ThrowsOnEmpty()
    {
        Assert.Throws<FormatException>(() => AmountParser.ParseAmount(""));
    }

    [Fact]
    public void ParseAmount_ThrowsOnGarbage()
    {
        Assert.Throws<FormatException>(() => AmountParser.ParseAmount("не число"));
    }
}
