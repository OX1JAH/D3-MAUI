// Port of d3-format/test/defaultLocale-test.js
namespace D3Net.Tests;

[Collection(FormatDefaultLocaleCollection.Name)]
public class FormatDefaultLocaleTest
{
    private static readonly FormatLocaleDefinition EnUs = new()
    {
        Decimal = ".",
        Thousands = ",",
        Grouping = [3],
        Currency = ["$", ""],
    };

    private static readonly FormatLocaleDefinition FrFr = new()
    {
        Decimal = ",",
        Thousands = ".",
        Grouping = [3],
        Currency = ["", " €"],
        Percent = " %",
    };

    // it("formatDefaultLocale(definition) returns the new default locale")
    [Fact]
    public void FormatDefaultLocaleDefinitionReturnsTheNewDefaultLocale()
    {
        var locale = D3.FormatDefaultLocale(FrFr);
        try
        {
            Assert.Equal("12.345.678,90 €", locale.Format("$,.2f").Invoke(12345678.90));
            Assert.Equal("1.234.567.890 %", locale.Format(",.0%").Invoke(12345678.90));
        }
        finally
        {
            D3.FormatDefaultLocale(EnUs);
        }
    }

    // it("formatDefaultLocale(definition) affects format")
    [Fact]
    public void FormatDefaultLocaleDefinitionAffectsFormat()
    {
        var locale = D3.FormatDefaultLocale(FrFr);
        try
        {
            // JS: assert.strictEqual(format, locale.format) — D3.Format delegates to the default locale's Format.
            Assert.Same(locale, FormatDefaultLocaleState.Locale);
            Assert.Equal("12.345.678,90 €", D3.Format("$,.2f").Invoke(12345678.90));
        }
        finally
        {
            D3.FormatDefaultLocale(EnUs);
        }
    }

    // it("formatDefaultLocale(definition) affects formatPrefix")
    [Fact]
    public void FormatDefaultLocaleDefinitionAffectsFormatPrefix()
    {
        var locale = D3.FormatDefaultLocale(FrFr);
        try
        {
            // JS: assert.strictEqual(formatPrefix, locale.formatPrefix) — D3.FormatPrefix delegates to the default locale.
            Assert.Same(locale, FormatDefaultLocaleState.Locale);
            Assert.Equal("12.345,68k", D3.FormatPrefix(",.2", 1e3).Invoke(12345678.90));
        }
        finally
        {
            D3.FormatDefaultLocale(EnUs);
        }
    }
}
