// Port of d3-time/test/date.js (plus the TZ=America/Los_Angeles setting of d3-time's package.json test script)
using System.Runtime.CompilerServices;

namespace D3Net.Tests;

/// <summary>
/// The upstream test helpers <c>local(…)</c> and <c>utc(…)</c>. They return <see cref="DateTime"/> instants
/// (<c>Kind == Utc</c>, the convention of the C# port) built exactly as the JS helpers build their Date; the
/// <c>…Js</c> variants return <see cref="JsDate"/> for dates a DateTime cannot hold (e.g. year 0).
/// </summary>
internal static class TimeTestDate
{
    /// <summary>
    /// The upstream tests run with <c>TZ=America/Los_Angeles</c>. The C# port does not depend on the process TZ:
    /// this module initializer points <see cref="JsDate.LocalTimeZone"/> at Los Angeles for the whole test assembly,
    /// so the tests (of d3-time and of every module built on it) are deterministic on any machine.
    /// </summary>
#pragma warning disable CA2255 // ModuleInitializer in a test assembly is intended
    [ModuleInitializer]
#pragma warning restore CA2255
    internal static void UseLosAngelesTimeZone()
        => JsDate.LocalTimeZone = LosAngeles;

    internal static readonly TimeZoneInfo LosAngeles = TimeZoneInfo.FindSystemTimeZoneById("America/Los_Angeles");

    public static JsDate LocalJs(double year = 0, double month = 0, double day = 1, double hours = 0, double minutes = 0, double seconds = 0, double milliseconds = 0)
    {
        if (0 <= year && year < 100)
        {
            var date = new JsDate(-1, month, day, hours, minutes, seconds, milliseconds);
            date.SetFullYear(year);
            return date;
        }
        return new JsDate(year, month, day, hours, minutes, seconds, milliseconds);
    }

    public static JsDate UtcJs(double year = 0, double month = 0, double day = 1, double hours = 0, double minutes = 0, double seconds = 0, double milliseconds = 0)
    {
        if (0 <= year && year < 100)
        {
            var date = new JsDate(JsDate.UTC(-1, month, day, hours, minutes, seconds, milliseconds));
            date.SetUTCFullYear(year);
            return date;
        }
        return new JsDate(JsDate.UTC(year, month, day, hours, minutes, seconds, milliseconds));
    }

    /// <summary>JS <c>local(…)</c> as a DateTime instant.</summary>
    public static DateTime Local(double year = 0, double month = 0, double day = 1, double hours = 0, double minutes = 0, double seconds = 0, double milliseconds = 0)
        => LocalJs(year, month, day, hours, minutes, seconds, milliseconds).ToDateTime();

    /// <summary>JS <c>utc(…)</c> as a DateTime instant.</summary>
    public static DateTime Utc(double year = 0, double month = 0, double day = 1, double hours = 0, double minutes = 0, double seconds = 0, double milliseconds = 0)
        => UtcJs(year, month, day, hours, minutes, seconds, milliseconds).ToDateTime();

    /// <summary>JS <c>new Date(ms)</c> as a DateTime instant.</summary>
    public static DateTime Ms(double ms) => new JsDate(ms).ToDateTime();
}

/// <summary>Assertions shared by the d3-time tests.</summary>
internal static class TimeAssert
{
    private static readonly (DateTime Start, DateTime Stop, double? Step)[] Spans =
    [
        (new DateTime(2010, 11, 20, 13, 47, 12, 345, DateTimeKind.Utc), new DateTime(2011, 2, 1, 0, 0, 0, DateTimeKind.Utc), null),
        (new DateTime(2011, 3, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2011, 3, 14, 0, 0, 0, DateTimeKind.Utc), 2),
        (new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2016, 7, 1, 0, 0, 0, DateTimeKind.Utc), 3),
    ];

    /// <summary>
    /// JS <c>assert.strictEqual(timeDays, timeDay.range)</c> checks function identity. The C# range aliases are
    /// methods, so the closest typed check is that the alias returns exactly what <c>interval.Range</c> returns.
    /// </summary>
    public static void SameRange(Func<DateTime, DateTime, double?, List<DateTime>> alias, TimeInterval interval)
    {
        foreach (var (start, stop, step) in Spans)
        {
            var spanStop = interval is CountableTimeInterval c && c.Count(start, stop) > 5000 ? start.AddDays(40) : stop;
            Assert.Equal(interval.Range(start, spanStop, step), alias(start, spanStop, step));
        }
    }
}
