// Port of d3-format/test/locale-test.js
namespace D3Net.Tests;

public class FormatLocaleTest
{
    // it("formatLocale({decimal: decimal}) observes the specified decimal point")
    [Fact]
    public void FormatLocaleDecimalDecimalObservesTheSpecifiedDecimalPoint()
    {
        Assert.Equal("002|00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = "|" }).Format("06.2f").Invoke(2));
        Assert.Equal("002/00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = "/" }).Format("06.2f").Invoke(2));
    }

    // it("formatLocale({currency: [prefix, suffix]}) observes the specified currency prefix and suffix")
    [Fact]
    public void FormatLocaleCurrencyPrefixSuffixObservesTheSpecifiedCurrencyPrefixAndSuffix()
    {
        Assert.Equal("\u0e3f02.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Currency = ["\u0e3f", ""] }).Format("$06.2f").Invoke(2));
        Assert.Equal("02.00\u0e3f", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Currency = ["", "\u0e3f"] }).Format("$06.2f").Invoke(2));
    }

    // it("formatLocale({currency: [prefix, suffix]}) places the currency suffix after the SI suffix")
    [Fact]
    public void FormatLocaleCurrencyPrefixSuffixPlacesTheCurrencySuffixAfterTheSISuffix()
    {
        Assert.Equal("1,20G \u20ac", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ",", Currency = ["", " \u20ac"] }).Format("$.3s").Invoke(1.2e9));
    }

    // it("formatLocale({grouping: undefined}) does not perform any grouping")
    [Fact]
    public void FormatLocaleGroupingUndefinedDoesNotPerformAnyGrouping()
    {
        Assert.Equal("000000002.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = "." }).Format("012,.2f").Invoke(2));
    }

    // it("formatLocale({grouping: [sizes\u2026]}) observes the specified group sizes")
    [Fact]
    public void FormatLocaleGroupingSizesObservesTheSpecifiedGroupSizes()
    {
        Assert.Equal("0,000,002.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Grouping = [3], Thousands = "," }).Format("012,.2f").Invoke(2));
        Assert.Equal("0,00,00,02.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Grouping = [2], Thousands = "," }).Format("012,.2f").Invoke(2));
        Assert.Equal("00,000,02.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Grouping = [2, 3], Thousands = "," }).Format("012,.2f").Invoke(2));
        Assert.Equal("10,00,00,00,00,000", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Grouping = [3, 2, 2, 2, 2, 2, 2], Thousands = "," }).Format(",d").Invoke(1e12));
    }

    // it("formatLocale(\u2026) can format numbers using the Indian numbering system.")
    [Fact]
    public void FormatLocaleCanFormatNumbersUsingTheIndianNumberingSystem()
    {
        var format = FormatTestHelpers.Locale("en-IN").Format(",");
        Assert.Equal("10", format.Invoke(10));
        Assert.Equal("100", format.Invoke(100));
        Assert.Equal("1,000", format.Invoke(1000));
        Assert.Equal("10,000", format.Invoke(10000));
        Assert.Equal("1,00,000", format.Invoke(100000));
        Assert.Equal("10,00,000", format.Invoke(1000000));
        Assert.Equal("1,00,00,000", format.Invoke(10000000));
        Assert.Equal("1,00,00,000.4543", format.Invoke(10000000.4543));
        Assert.Equal("1,000.321", format.Invoke(1000.321));
        Assert.Equal("10.5", format.Invoke(10.5));
        Assert.Equal("\u221210", format.Invoke(-10));
        Assert.Equal("\u2212100", format.Invoke(-100));
        Assert.Equal("\u22121,000", format.Invoke(-1000));
        Assert.Equal("\u221210,000", format.Invoke(-10000));
        Assert.Equal("\u22121,00,000", format.Invoke(-100000));
        Assert.Equal("\u221210,00,000", format.Invoke(-1000000));
        Assert.Equal("\u22121,00,00,000", format.Invoke(-10000000));
        Assert.Equal("\u22121,00,00,000.4543", format.Invoke(-10000000.4543));
        Assert.Equal("\u22121,000.321", format.Invoke(-1000.321));
        Assert.Equal("\u221210.5", format.Invoke(-10.5));
    }

    // it("formatLocale({thousands: separator}) observes the specified group separator")
    [Fact]
    public void FormatLocaleThousandsSeparatorObservesTheSpecifiedGroupSeparator()
    {
        Assert.Equal("0 000 002.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Grouping = [3], Thousands = " " }).Format("012,.2f").Invoke(2));
        Assert.Equal("0/000/002.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Grouping = [3], Thousands = "/" }).Format("012,.2f").Invoke(2));
    }

    // it("formatLocale({percent: percent}) observes the specified percent sign")
    [Fact]
    public void FormatLocalePercentPercentObservesTheSpecifiedPercentSign()
    {
        Assert.Equal("200.00!", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Percent = "!" }).Format("06.2%").Invoke(2));
        Assert.Equal("200.00\ufe6a", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Percent = "\ufe6a" }).Format("06.2%").Invoke(2));
    }

    // it("formatLocale({minus: minus}) observes the specified minus sign")
    [Fact]
    public void FormatLocaleMinusMinusObservesTheSpecifiedMinusSign()
    {
        Assert.Equal("-02.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Minus = "-" }).Format("06.2f").Invoke(-2));
        Assert.Equal("\u221202.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Minus = "\u2212" }).Format("06.2f").Invoke(-2));
        Assert.Equal("\u279602.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = ".", Minus = "\u2796" }).Format("06.2f").Invoke(-2));
        Assert.Equal("\u221202.00", D3.FormatLocale(new FormatLocaleDefinition { Decimal = "." }).Format("06.2f").Invoke(-2));
    }

    // it("formatLocale({nan: nan}) observes the specified not-a-number representation")
    [Fact]
    public void FormatLocaleNanNanObservesTheSpecifiedNotANumberRepresentation()
    {
        Assert.Equal("   N/A", D3.FormatLocale(new FormatLocaleDefinition { Nan = "N/A" }).Format("6.2f").Invoke((double?)null));
        Assert.Equal("-     ", D3.FormatLocale(new FormatLocaleDefinition { Nan = "-" }).Format("<6.2g").Invoke((double?)null));
        Assert.Equal("   NaN", D3.FormatLocale(new FormatLocaleDefinition {  }).Format(" 6.2f").Invoke((double?)null));
    }

    // it("locale data is valid")
    [Fact]
    public void LocaleDataIsValid()
    {
        foreach (var file in Directory.GetFiles(TestPaths.Data("Format", "data", "locale")).Order(StringComparer.Ordinal))
        {
            if (!file.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) continue;
            var json = File.ReadAllText(file);
            using (var doc = System.Text.Json.JsonDocument.Parse(json))
            {
                var locale = doc.RootElement;
                Assert.True(locale.TryGetProperty("currency", out _));
                Assert.True(locale.TryGetProperty("decimal", out _));
                Assert.True(locale.TryGetProperty("grouping", out _));
                Assert.True(locale.TryGetProperty("thousands", out _));
            }
            D3.FormatLocale(FormatLocaleDefinition.FromJson(json));
        }
    }
}
