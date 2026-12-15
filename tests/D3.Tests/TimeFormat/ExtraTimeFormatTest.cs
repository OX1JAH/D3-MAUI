// Extra tests for the C# API surface (overloads, conversions, nulls, errors, built-in locales).
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class ExtraTimeFormatTest
{
    private const string AllDirectives = "%Y-%m-%d %a %A %b %I %p %q %Z %j %U %W %V %G %g %u %w %Q %s %f %e";

    [Fact]
    public void FormatsAnInvalidDateLikeJs()
    {
        // expected value from node d3@7.9.2
        Assert.Equal("0NaN-NaN-NaN    12 AM 1 +00NaN NaN NaN NaN NaN 0NaN NaN NaN NaN NaN NaN NaN000 NaN", D3.TimeFormat(AllDirectives).Invoke(new JsDate(double.NaN)));
        Assert.Equal("0NaN-NaN-NaN    12 AM 1 +0000 NaN NaN NaN NaN 0NaN NaN NaN NaN NaN NaN NaN000 NaN", D3.UtcFormat(AllDirectives).Invoke(new JsDate(double.NaN)));
        // null is JS undefined: new Date(+undefined) is an Invalid Date.
        Assert.Equal(D3.TimeFormat(AllDirectives).Invoke(new JsDate(double.NaN)), D3.TimeFormat(AllDirectives).Invoke((JsDate?)null));
        Assert.Equal(D3.TimeFormat(AllDirectives).Invoke(new JsDate(double.NaN)), D3.TimeFormat(AllDirectives).Invoke((object?)null));
    }

    [Fact]
    public void FormatterOverloadsAgree()
    {
        // expected value from node d3@7.9.2: timeFormat("%c")(1e12), timeFormat("%c")(new Date(Date.UTC(2010, 2, 14, 10)))
        var f = D3.TimeFormat("%c");
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke(1e12));
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke(new JsDate(1e12)));
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke(new DateTime(2001, 9, 9, 1, 46, 40, DateTimeKind.Utc)));
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke(new DateTimeOffset(2001, 9, 9, 1, 46, 40, TimeSpan.Zero)));
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke((object)1e12));
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke((object)"1000000000000"));
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke((object)new JsDate(1e12)));
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke((object)new DateTime(2001, 9, 9, 1, 46, 40, DateTimeKind.Utc)));
        // An Unspecified DateTime is local wall-clock time (like new Date(y, m, d, ...)).
        Assert.Equal("9/8/2001, 6:46:40 PM", f.Invoke(new DateTime(2001, 9, 8, 18, 46, 40, DateTimeKind.Unspecified)));
        Assert.Equal("3/14/2010, 3:00:00 AM", f.Invoke(Utc(2010, 2, 14, 10)));
        Assert.Equal("1/1/1970, 12:00:00 AM +0000", D3.UtcFormat("%c %Z").Invoke(0));
        Func<DateTime, string> fd = f;
        Func<JsDate, string> fj = f;
        Func<double, string> fn = f;
        Assert.Equal("9/8/2001, 6:46:40 PM", fd(new DateTime(2001, 9, 9, 1, 46, 40, DateTimeKind.Utc)));
        Assert.Equal("9/8/2001, 6:46:40 PM", fj(new JsDate(1e12)));
        Assert.Equal("9/8/2001, 6:46:40 PM", fn(1e12));
        Assert.Equal("%c", f.ToString());
        Assert.Equal("%Y", D3.UtcParse("%Y").ToString());
    }

    [Fact]
    public void ParserReturnsDateTimeOrJsDate()
    {
        // expected value from node d3@7.9.2
        var p = D3.UtcParse("%Y");
        Assert.Equal(-62167219200000, p.InvokeJs("0000")!.GetTime());
        Assert.Null(p.Invoke("0000")); // year 0 is not a DateTime
        Assert.Equal(new DateTime(9999, 1, 1, 0, 0, 0, DateTimeKind.Utc), p.Invoke("9999"));
        Assert.Equal(DateTimeKind.Utc, p.Invoke("2000")!.Value.Kind);
        Assert.Equal(253370793600000, D3.TimeParse("%Y").InvokeJs("9999")!.GetTime());
        // timeParse("%Y")("0000") is -62167190822000 in V8; .NET's LMT rounding makes it 2 s later (reports/Time.md §5.1).
        Assert.Equal(-62167190822000 + 2000, D3.TimeParse("%Y").InvokeJs("0000")!.GetTime());
        // An Invalid Date result: JsDate NaN, DateTime null.
        Assert.True(double.IsNaN(D3.TimeParse("%Q").InvokeJs("99999999999999999999")!.GetTime()));
        Assert.Null(D3.TimeParse("%Q").Invoke("99999999999999999999"));
        Assert.Equal(0, D3.UtcParse("%Y %Q").InvokeJs("2000 0")!.GetTime());
        Func<string, DateTime?> fd = p;
        Func<string, JsDate?> fj = p;
        Assert.Equal(new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), fd("2000"));
        Assert.Equal(946684800000, fj("2000")!.GetTime());
        Assert.Null(fd("x"));
        Assert.Null(fj("x"));
    }

    [Fact]
    public void NullSpecifiersAndInputsAreJsUndefined()
    {
        // expected value from node d3@7.9.2: String(timeFormat(undefined)), timeParse(undefined)("undefined"), timeParse("%Y")(undefined)
        Assert.Equal("undefined", D3.TimeFormat(null).ToString());
        Assert.Equal("undefined", D3.TimeFormat(null).Invoke(0));
        Assert.Equal(Utc(1900, 0, 1, 8), D3.TimeParse(null).Invoke("undefined"));
        Assert.Equal(Utc(1900, 0, 1, 8), D3.TimeParse(null).Invoke(null));
        Assert.Null(D3.TimeParse("%Y").Invoke(null));
    }

    [Fact]
    public void IsoFormatAndIsoParseOverloads()
    {
        // expected value from node d3@7.9.2
        Assert.Equal("2001-09-09T01:46:40.000Z", D3.IsoFormat(1e12));
        Assert.Equal("2001-09-09T01:46:40.000Z", D3.IsoFormat(new JsDate(1e12)));
        Assert.Equal("2001-09-09T01:46:40.000Z", D3.IsoFormat(new DateTimeOffset(2001, 9, 9, 3, 46, 40, TimeSpan.FromHours(2))));
        Assert.Equal("+010000-01-01T00:00:00.000Z", D3.IsoFormat(253402300800000));
        var e = Assert.Throws<ArgumentOutOfRangeException>(() => D3.IsoFormat(double.NaN));
        Assert.Equal("Invalid time value", e.Message);
        Assert.Equal(253402300800000, D3.IsoParseJs("+010000-01-01T00:00:00Z")!.GetTime());
        Assert.Null(D3.IsoParse("+010000-01-01T00:00:00Z"));
        Assert.Null(D3.IsoParse("x"));
        Assert.Null(D3.IsoParseJs("x"));
        Assert.Null(D3.IsoParseJs(null));
        Assert.Equal(DateTimeKind.Utc, D3.IsoParse("2000-01-01")!.Value.Kind);
        Assert.Equal(TimeFormatIso.IsoSpecifier, "%Y-%m-%dT%H:%M:%S.%LZ");
        Assert.Equal("2001-09-09T01:46:40.000Z", D3.UtcFormat(TimeFormatIso.IsoSpecifier).Invoke(1e12));
    }

    [Fact]
    public void IncompleteDefinitionsThrowLikeJs()
    {
        // expected value from node d3@7.9.2: TypeError messages
        var e = Assert.Throws<ArgumentException>(() => D3.TimeFormatLocale(new TimeFormatLocaleDefinition()));
        Assert.Equal("Cannot read properties of undefined (reading 'map')", e.Message);
        var l = D3.TimeFormatLocale(new TimeFormatLocaleDefinition { Periods = ["a", "p"], Days = [], ShortDays = [], Months = [], ShortMonths = [] });
        Assert.Equal("Cannot read properties of undefined (reading 'length')", Assert.Throws<InvalidOperationException>(() => l.Format("%c").Invoke(0)).Message);
        Assert.Equal("Cannot read properties of undefined (reading 'length')", Assert.Throws<InvalidOperationException>(() => l.Parse("%x").Invoke("1")).Message);
        Assert.Equal("|p|", l.Format("%a|%p|%B").Invoke(0));
    }

    [Fact]
    public void SelfReferentialLocaleSpecifiersThrowInsteadOfOverflowingTheStack()
    {
        // In JS, {dateTime: "%c"} makes locale.format("%c") and locale.parse("%c") throw RangeError
        // "Maximum call stack size exceeded"; the C# port throws InsufficientExecutionStackException.
        var l = D3.TimeFormatLocale(new TimeFormatLocaleDefinition
        {
            DateTime = "%c", Date = "%x", Time = "%H", Periods = ["AM", "PM"], Days = [], ShortDays = [], Months = [], ShortMonths = [],
        });
        Assert.Throws<InsufficientExecutionStackException>(() => l.Format("%c").Invoke(0));
        Assert.Throws<InsufficientExecutionStackException>(() => l.Parse("%x").Invoke("1"));
        Assert.Equal("07", l.UtcFormat("%X").Invoke(25200000));
    }

    [Fact]
    public void BuiltInLocaleDefinitionsEqualTheJsonFiles()
    {
        var dir = TestPaths.Data("TimeFormat", "data", "locale");
        var names = Directory.GetFiles(dir, "*.json").Select(f => System.IO.Path.GetFileNameWithoutExtension(f)!).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(names, TimeFormatLocaleDefinitions.Names);
        foreach (var name in names)
        {
            var json = TimeFormatLocaleDefinition.FromJson(File.ReadAllText(System.IO.Path.Combine(dir, name + ".json")));
            var built = TimeFormatLocaleDefinitions.Get(name);
            Assert.Equal(json.DateTime, built.DateTime);
            Assert.Equal(json.Date, built.Date);
            Assert.Equal(json.Time, built.Time);
            Assert.Equal(json.Periods, built.Periods);
            Assert.Equal(json.Days, built.Days);
            Assert.Equal(json.ShortDays, built.ShortDays);
            Assert.Equal(json.Months, built.Months);
            Assert.Equal(json.ShortMonths, built.ShortMonths);
        }
        Assert.Null(TimeFormatLocaleDefinitions.TryGet("xx-XX"));
        Assert.Throws<KeyNotFoundException>(() => TimeFormatLocaleDefinitions.Get("xx-XX"));
        // expected value from node d3@7.9.2 (defaultLocale-test.js)
        Assert.Equal("samedi  1 janvier 2000 à 00:00:00", D3.TimeFormatLocale(TimeFormatLocaleDefinitions.Get("fr-FR")).Format("%c").Invoke(new JsDate(2000, 0, 1)));
    }

    [Fact]
    public void FormattersReadTheScopedLocalTimeZone()
    {
        // expected value from node d3@7.9.2 with TZ=Asia/Kolkata: timeFormat("%Y-%m-%d %H:%M %Z")(new Date(0))
        using (JsDate.UseLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata")))
            Assert.Equal("1970-01-01 05:30 +0530", D3.TimeFormat("%Y-%m-%d %H:%M %Z").Invoke(0));
        Assert.Equal("1969-12-31 16:00 -0800", D3.TimeFormat("%Y-%m-%d %H:%M %Z").Invoke(0));
    }
}
