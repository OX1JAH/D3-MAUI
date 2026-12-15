// Port of d3-time-format/test/defaultLocale-test.js
namespace D3Net.Tests;

[Collection(TimeFormatDefaultLocaleCollection.Name)]
public class TimeFormatDefaultLocaleTest
{
    private static readonly TimeFormatLocaleDefinition enUs = TimeFormatTestHelpers.LocaleDefinition("en-US");
    private static readonly TimeFormatLocaleDefinition frFr = TimeFormatTestHelpers.LocaleDefinition("fr-FR");

    // it("timeFormat(specifier) defaults to en-US")
    [Fact]
    public void TimeFormat_Specifier_Defaults_To_En_US()
    {
        Assert.Equal("1/1/2000, 12:00:00 AM", D3.TimeFormat("%c").Invoke(new JsDate(2000, 0, 1)));
    }

    // it("timeParse(specifier) defaults to en-US")
    [Fact]
    public void TimeParse_Specifier_Defaults_To_En_US()
    {
        Assert.Equal(+new JsDate(2000, 0, 1), +D3.TimeParse("%c").InvokeJs("1/1/2000, 12:00:00 AM")!);
    }

    // it("utcFormat(specifier) defaults to en-US")
    [Fact]
    public void UtcFormat_Specifier_Defaults_To_En_US()
    {
        Assert.Equal("1/1/2000, 12:00:00 AM", D3.UtcFormat("%c").Invoke(new JsDate(JsDate.UTC(2000, 0, 1))));
    }

    // it("utcParse(specifier) defaults to en-US")
    [Fact]
    public void UtcParse_Specifier_Defaults_To_En_US()
    {
        Assert.Equal(+new JsDate(JsDate.UTC(2000, 0, 1)), +D3.UtcParse("%c").InvokeJs("1/1/2000, 12:00:00 AM")!);
    }

    // it("timeFormatDefaultLocale(definition) returns the new default locale")
    [Fact]
    public void TimeFormatDefaultLocale_Definition_Returns_The_New_Default_Locale()
    {
        var locale = D3.TimeFormatDefaultLocale(frFr);
        try
        {
            Assert.Equal("samedi  1 janvier 2000 à 00:00:00", locale.Format("%c").Invoke(new JsDate(2000, 0, 1)));
        }
        finally
        {
            D3.TimeFormatDefaultLocale(enUs);
        }
    }

    // it("timeFormatDefaultLocale(definition) affects timeFormat")
    [Fact]
    public void TimeFormatDefaultLocale_Definition_Affects_TimeFormat()
    {
        var locale = D3.TimeFormatDefaultLocale(frFr);
        try
        {
            // assert.strictEqual(timeFormat, locale.format): D3.TimeFormat always delegates to the default locale.
            Assert.Same(locale, TimeFormatDefaultLocaleState.Locale);
            Assert.Equal("samedi  1 janvier 2000 à 00:00:00", D3.TimeFormat("%c").Invoke(new JsDate(2000, 0, 1)));
        }
        finally
        {
            D3.TimeFormatDefaultLocale(enUs);
        }
    }

    // it("timeFormatDefaultLocale(definition) affects timeParse")
    [Fact]
    public void TimeFormatDefaultLocale_Definition_Affects_TimeParse()
    {
        var locale = D3.TimeFormatDefaultLocale(frFr);
        try
        {
            Assert.Same(locale, TimeFormatDefaultLocaleState.Locale);
            Assert.Equal(+new JsDate(2000, 0, 1), +D3.TimeParse("%c").InvokeJs("samedi  1 janvier 2000 à 00:00:00")!);
        }
        finally
        {
            D3.TimeFormatDefaultLocale(enUs);
        }
    }

    // it("timeFormatDefaultLocale(definition) affects utcFormat")
    [Fact]
    public void TimeFormatDefaultLocale_Definition_Affects_UtcFormat()
    {
        var locale = D3.TimeFormatDefaultLocale(frFr);
        try
        {
            Assert.Same(locale, TimeFormatDefaultLocaleState.Locale);
            Assert.Equal("samedi  1 janvier 2000 à 00:00:00", D3.UtcFormat("%c").Invoke(new JsDate(JsDate.UTC(2000, 0, 1))));
        }
        finally
        {
            D3.TimeFormatDefaultLocale(enUs);
        }
    }

    // it("timeFormatDefaultLocale(definition) affects utcParse")
    [Fact]
    public void TimeFormatDefaultLocale_Definition_Affects_UtcParse()
    {
        var locale = D3.TimeFormatDefaultLocale(frFr);
        try
        {
            Assert.Same(locale, TimeFormatDefaultLocaleState.Locale);
            Assert.Equal(+new JsDate(JsDate.UTC(2000, 0, 1)), +D3.UtcParse("%c").InvokeJs("samedi  1 janvier 2000 à 00:00:00")!);
        }
        finally
        {
            D3.TimeFormatDefaultLocale(enUs);
        }
    }
}
