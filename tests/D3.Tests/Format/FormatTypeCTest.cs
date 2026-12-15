// Port of d3-format/test/format-type-c-test.js
namespace D3Net.Tests;

public class FormatTypeCTest
{
    // it("format(\"c\") unicode character")
    [Fact]
    public void FormatCUnicodeCharacter()
    {
        Assert.Equal("\u2603", D3.Format("c").Invoke("\u2603"));
        Assert.Equal("0000000000000000000\u2603", D3.Format("020c").Invoke("\u2603"));
        Assert.Equal("         \u2603          ", D3.Format(" ^20c").Invoke("\u2603"));
        Assert.Equal("$\u2603", D3.Format("$c").Invoke("\u2603"));
    }

    // it("format(\"c\") does not localize a decimal point")
    [Fact]
    public void FormatCDoesNotLocalizeADecimalPoint()
    {
        Assert.Equal(".", D3.FormatLocale(new FormatLocaleDefinition { Decimal = "/" }).Format("c").Invoke("."));
    }
}
