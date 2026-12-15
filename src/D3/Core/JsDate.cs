// Lives in Core (moved from src/D3/Time by the orchestrator) so every module shares one JS-Date model and one local-time-zone setting.
// Not a port of a d3 file: the JavaScript Date object (ECMAScript §21.4, as implemented by V8) that d3-time relies on.
// d3-time mutates Date objects in place (date.setHours(0, 0, 0, 0) …); this class reproduces those semantics exactly so
// that the interval code can be ported line by line, and so that later modules (time-format, scale, …) share them.
namespace D3Net;

/// <summary>
/// A JavaScript <c>Date</c>: a mutable instant stored as a <c>double</c> number of milliseconds since
/// 1970-01-01T00:00:00Z (the JS "time value", in the range ±8.64e15, or NaN for an Invalid Date), whose calendar
/// fields can be read and written either in UTC (<c>GetUTCHours</c>, <c>SetUTCDate</c>, …) or in the local time zone
/// (<c>GetHours</c>, <c>SetDate</c>, …), with exactly the JS/V8 rules: out-of-range field values overflow into the
/// next unit (<c>SetDate(32)</c> → next month), local times inside a daylight-saving gap roll forward, and local
/// times that occur twice (end of DST) resolve to the earlier instant.
/// <para>
/// The local time zone is <see cref="LocalTimeZone"/> (default <see cref="TimeZoneInfo.Local"/>), which can be
/// replaced, e.g. by tests, without touching the process TZ environment variable.
/// </para>
/// <para>
/// Conversions: a <see cref="DateTime"/> with <c>Kind == Utc</c> is an instant; <c>Kind == Unspecified</c> is read as
/// local wall-clock fields like <c>new Date(y, m, d, …)</c>; <c>Kind == Local</c> is read with .NET's own
/// <see cref="DateTime.ToUniversalTime"/> when <see cref="LocalTimeZone"/> is the system zone (this honours .NET's
/// hidden "which of the two repeated hours" flag of <see cref="DateTime.Now"/>), otherwise like Unspecified.
/// Results are returned as <c>DateTime</c> with <c>Kind == Utc</c> (see <see cref="ToDateTime()"/>). Sub-millisecond
/// ticks are truncated toward zero, like JS TimeClip.
/// </para>
/// <para>
/// An implicit conversion to <c>double</c> gives the time value (JS <c>+date</c> / <c>valueOf()</c>), so
/// <c>date - 1</c>, <c>a &lt; b</c> and <c>date &gt;= date</c> work as in JS. <c>==</c> between two JsDate
/// objects is reference identity, as JS <c>===</c>.
/// </para>
/// </summary>
public sealed class JsDate : IValueOf
{
    internal const double MsPerSecond = 1000;
    internal const double MsPerMinute = 60000;
    internal const double MsPerHour = 3600000;
    internal const double MsPerDay = 86400000;

    /// <summary>The largest absolute time value (8.64e15 ms = 100,000,000 days).</summary>
    internal const double MaxTime = 8.64e15;

    // V8 DateCache::kMaxTimeBeforeUTCInMs: local time values outside ±(kMaxTimeInMs + 10 days) are NaN.
    private const double MaxTimeBeforeUtc = MaxTime + 864000000;

    private static volatile TimeZoneInfo localTimeZone = TimeZoneInfo.Local;
    private static readonly AsyncLocal<TimeZoneInfo?> scopedTimeZone = new();

    private double time;

    /// <summary>
    /// The time zone used for every "local" operation (JS reads it from the host; .NET's equivalent is
    /// <see cref="TimeZoneInfo.Local"/>, the default). Assign another zone to make local intervals and formats
    /// behave as if the process ran in that zone, e.g.
    /// <c>JsDate.LocalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Los_Angeles")</c>. Setting it is
    /// process-wide; reading it returns the zone of the innermost <see cref="UseLocalTimeZone"/> scope, if any.
    /// </summary>
    public static TimeZoneInfo LocalTimeZone
    {
        get => scopedTimeZone.Value ?? localTimeZone;
        set => localTimeZone = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Makes <paramref name="zone"/> the local time zone for the current thread / async flow only (an
    /// <see cref="AsyncLocal{T}"/> scope) until the returned object is disposed; e.g.
    /// <c>using (JsDate.UseLocalTimeZone(london)) { … D3.TimeDay.Floor(d) … }</c>. Lets tests and servers use several
    /// zones concurrently without touching the process-wide <see cref="LocalTimeZone"/>.
    /// </summary>
    public static IDisposable UseLocalTimeZone(TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        var previous = scopedTimeZone.Value;
        scopedTimeZone.Value = zone;
        return new ZoneScope(previous);
    }

    private sealed class ZoneScope(TimeZoneInfo? previous) : IDisposable
    {
        private bool disposed;

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            scopedTimeZone.Value = previous;
        }
    }

    /// <summary>JS <c>new Date()</c>: the current instant (whole milliseconds).</summary>
    public JsDate() => time = Now();

    /// <summary>JS <c>new Date(value)</c> with a number: TimeClip(value) (NaN when not finite or |value| &gt; 8.64e15).</summary>
    public JsDate(double value) => time = TimeClip(value);

    /// <summary>JS <c>new Date(date)</c> with a Date: a copy holding the same time value.</summary>
    public JsDate(JsDate date)
    {
        ArgumentNullException.ThrowIfNull(date);
        time = date.time;
    }

    /// <summary>The instant of <paramref name="value"/> (see the class remarks for how <see cref="DateTime.Kind"/> is read).</summary>
    public JsDate(DateTime value) => time = TimeFromDateTime(value);

    /// <summary>The instant of <paramref name="value"/>, truncated to whole milliseconds.</summary>
    public JsDate(DateTimeOffset value) => time = TimeFromDateTimeOffset(value);

    /// <summary>
    /// JS <c>new Date(year, monthIndex, day, hours, minutes, seconds, ms)</c>: local wall-clock fields (months are
    /// 0-based; years 0–99 mean 1900–1999, as in JS; fields overflow like JS).
    /// </summary>
    public JsDate(double year, double monthIndex, double day = 1, double hours = 0, double minutes = 0, double seconds = 0, double ms = 0)
    {
        var finalDate = MakeDate(MakeDay(FullYear(year), monthIndex, day), MakeTime(hours, minutes, seconds, ms));
        time = TimeClip(Utc(finalDate));
    }

    /// <summary>JS <c>Date.now()</c>: milliseconds since the epoch, now.</summary>
    public static double Now() => TimeFromUtcTicks(DateTime.UtcNow.Ticks);

    /// <summary>JS <c>Date.UTC(year, monthIndex, day, hours, minutes, seconds, ms)</c>: the time value of UTC fields.</summary>
    public static double UTC(double year, double monthIndex = 0, double day = 1, double hours = 0, double minutes = 0, double seconds = 0, double ms = 0)
        => TimeClip(MakeDate(MakeDay(FullYear(year), monthIndex, day), MakeTime(hours, minutes, seconds, ms)));

    private static double FullYear(double year)
    {
        if (double.IsNaN(year)) return year;
        var y = Js.ToIntegerOrInfinity(year);
        return 0 <= y && y <= 99 ? 1900 + y : year;
    }

    /// <summary>JS <c>+date</c>.</summary>
    public static implicit operator double(JsDate date) => date.time;

    /// <summary>True unless this is an Invalid Date (time value NaN). Not a JS method; JS writes <c>date &gt;= date</c>.</summary>
    public bool IsValid => !double.IsNaN(time);

    // ---- time value ----------------------------------------------------------------------------------------------

    /// <summary>JS <c>getTime()</c>.</summary>
    public double GetTime() => time;

    /// <summary>JS <c>valueOf()</c>.</summary>
    public double ValueOf() => time;

    object? IValueOf.ValueOf() => time;

    /// <summary>JS <c>setTime(time)</c>: sets TimeClip(time) and returns it.</summary>
    public double SetTime(double value) => time = TimeClip(value);

    /// <summary>JS <c>getTimezoneOffset()</c>: UTC minus local time, in whole minutes (V8 truncates toward zero).</summary>
    public double GetTimezoneOffset()
    {
        if (double.IsNaN(time)) return double.NaN;
        return (double)(((long)time - (long)LocalTime(time)) / 60000L);
    }

    // ---- local getters -------------------------------------------------------------------------------------------

    /// <summary>JS <c>getFullYear()</c>.</summary>
    public double GetFullYear() => double.IsNaN(time) ? double.NaN : YearFromTime(LocalTime(time));
    /// <summary>JS <c>getMonth()</c> (0–11).</summary>
    public double GetMonth() => double.IsNaN(time) ? double.NaN : MonthFromTime(LocalTime(time));
    /// <summary>JS <c>getDate()</c> (1–31).</summary>
    public double GetDate() => double.IsNaN(time) ? double.NaN : DateFromTime(LocalTime(time));
    /// <summary>JS <c>getDay()</c> (0 = Sunday).</summary>
    public double GetDay() => double.IsNaN(time) ? double.NaN : WeekDay(LocalTime(time));
    /// <summary>JS <c>getHours()</c>.</summary>
    public double GetHours() => double.IsNaN(time) ? double.NaN : HourFromTime(LocalTime(time));
    /// <summary>JS <c>getMinutes()</c>.</summary>
    public double GetMinutes() => double.IsNaN(time) ? double.NaN : MinFromTime(LocalTime(time));
    /// <summary>JS <c>getSeconds()</c>.</summary>
    public double GetSeconds() => double.IsNaN(time) ? double.NaN : SecFromTime(LocalTime(time));
    /// <summary>JS <c>getMilliseconds()</c>.</summary>
    public double GetMilliseconds() => double.IsNaN(time) ? double.NaN : MsFromTime(LocalTime(time));

    // ---- UTC getters ---------------------------------------------------------------------------------------------

    /// <summary>JS <c>getUTCFullYear()</c>.</summary>
    public double GetUTCFullYear() => double.IsNaN(time) ? double.NaN : YearFromTime(time);
    /// <summary>JS <c>getUTCMonth()</c> (0–11).</summary>
    public double GetUTCMonth() => double.IsNaN(time) ? double.NaN : MonthFromTime(time);
    /// <summary>JS <c>getUTCDate()</c> (1–31).</summary>
    public double GetUTCDate() => double.IsNaN(time) ? double.NaN : DateFromTime(time);
    /// <summary>JS <c>getUTCDay()</c> (0 = Sunday).</summary>
    public double GetUTCDay() => double.IsNaN(time) ? double.NaN : WeekDay(time);
    /// <summary>JS <c>getUTCHours()</c>.</summary>
    public double GetUTCHours() => double.IsNaN(time) ? double.NaN : HourFromTime(time);
    /// <summary>JS <c>getUTCMinutes()</c>.</summary>
    public double GetUTCMinutes() => double.IsNaN(time) ? double.NaN : MinFromTime(time);
    /// <summary>JS <c>getUTCSeconds()</c>.</summary>
    public double GetUTCSeconds() => double.IsNaN(time) ? double.NaN : SecFromTime(time);
    /// <summary>JS <c>getUTCMilliseconds()</c>.</summary>
    public double GetUTCMilliseconds() => double.IsNaN(time) ? double.NaN : MsFromTime(time);

    // ---- local setters (an omitted optional argument is passed as null = JS "argument not present") ---------------

    /// <summary>JS <c>setMilliseconds(ms)</c>.</summary>
    public double SetMilliseconds(double ms)
    {
        if (double.IsNaN(time)) return time;
        var t = LocalTime(time);
        var timeValue = MakeTime(HourFromTime(t), MinFromTime(t), SecFromTime(t), ms);
        return time = TimeClip(Utc(MakeDate(Day(t), timeValue)));
    }

    /// <summary>JS <c>setSeconds(sec[, ms])</c>.</summary>
    public double SetSeconds(double sec, double? ms = null)
    {
        if (double.IsNaN(time)) return time;
        var t = LocalTime(time);
        var milli = ms ?? MsFromTime(t);
        var date = MakeDate(Day(t), MakeTime(HourFromTime(t), MinFromTime(t), sec, milli));
        return time = TimeClip(Utc(date));
    }

    /// <summary>JS <c>setMinutes(min[, sec[, ms]])</c>.</summary>
    public double SetMinutes(double min, double? sec = null, double? ms = null)
    {
        if (double.IsNaN(time)) return time;
        var t = LocalTime(time);
        var s = sec ?? SecFromTime(t);
        var milli = ms ?? MsFromTime(t);
        var date = MakeDate(Day(t), MakeTime(HourFromTime(t), min, s, milli));
        return time = TimeClip(Utc(date));
    }

    /// <summary>JS <c>setHours(hour[, min[, sec[, ms]]])</c>.</summary>
    public double SetHours(double hour, double? min = null, double? sec = null, double? ms = null)
    {
        if (double.IsNaN(time)) return time;
        var t = LocalTime(time);
        var m = min ?? MinFromTime(t);
        var s = sec ?? SecFromTime(t);
        var milli = ms ?? MsFromTime(t);
        var date = MakeDate(Day(t), MakeTime(hour, m, s, milli));
        return time = TimeClip(Utc(date));
    }

    /// <summary>JS <c>setDate(date)</c>.</summary>
    public double SetDate(double date)
    {
        if (double.IsNaN(time)) return time;
        var t = LocalTime(time);
        var newDate = MakeDate(MakeDay(YearFromTime(t), MonthFromTime(t), date), TimeWithinDay(t));
        return time = TimeClip(Utc(newDate));
    }

    /// <summary>JS <c>setMonth(month[, date])</c>.</summary>
    public double SetMonth(double month, double? date = null)
    {
        if (double.IsNaN(time)) return time;
        var t = LocalTime(time);
        var dt = date ?? DateFromTime(t);
        var newDate = MakeDate(MakeDay(YearFromTime(t), month, dt), TimeWithinDay(t));
        return time = TimeClip(Utc(newDate));
    }

    /// <summary>JS <c>setFullYear(year[, month[, date]])</c>. On an Invalid Date this starts from +0 (as JS does).</summary>
    public double SetFullYear(double year, double? month = null, double? date = null)
    {
        var t = double.IsNaN(time) ? 0 : LocalTime(time);
        var m = month ?? MonthFromTime(t);
        var dt = date ?? DateFromTime(t);
        var newDate = MakeDate(MakeDay(year, m, dt), TimeWithinDay(t));
        return time = TimeClip(Utc(newDate));
    }

    // ---- UTC setters ---------------------------------------------------------------------------------------------

    /// <summary>JS <c>setUTCMilliseconds(ms)</c>.</summary>
    public double SetUTCMilliseconds(double ms)
    {
        var t = time;
        if (double.IsNaN(t)) return t;
        var timeValue = MakeTime(HourFromTime(t), MinFromTime(t), SecFromTime(t), ms);
        return time = TimeClip(MakeDate(Day(t), timeValue));
    }

    /// <summary>JS <c>setUTCSeconds(sec[, ms])</c>.</summary>
    public double SetUTCSeconds(double sec, double? ms = null)
    {
        var t = time;
        if (double.IsNaN(t)) return t;
        var milli = ms ?? MsFromTime(t);
        return time = TimeClip(MakeDate(Day(t), MakeTime(HourFromTime(t), MinFromTime(t), sec, milli)));
    }

    /// <summary>JS <c>setUTCMinutes(min[, sec[, ms]])</c>.</summary>
    public double SetUTCMinutes(double min, double? sec = null, double? ms = null)
    {
        var t = time;
        if (double.IsNaN(t)) return t;
        var s = sec ?? SecFromTime(t);
        var milli = ms ?? MsFromTime(t);
        return time = TimeClip(MakeDate(Day(t), MakeTime(HourFromTime(t), min, s, milli)));
    }

    /// <summary>JS <c>setUTCHours(hour[, min[, sec[, ms]]])</c>.</summary>
    public double SetUTCHours(double hour, double? min = null, double? sec = null, double? ms = null)
    {
        var t = time;
        if (double.IsNaN(t)) return t;
        var m = min ?? MinFromTime(t);
        var s = sec ?? SecFromTime(t);
        var milli = ms ?? MsFromTime(t);
        return time = TimeClip(MakeDate(Day(t), MakeTime(hour, m, s, milli)));
    }

    /// <summary>JS <c>setUTCDate(date)</c>.</summary>
    public double SetUTCDate(double date)
    {
        var t = time;
        if (double.IsNaN(t)) return t;
        return time = TimeClip(MakeDate(MakeDay(YearFromTime(t), MonthFromTime(t), date), TimeWithinDay(t)));
    }

    /// <summary>JS <c>setUTCMonth(month[, date])</c>.</summary>
    public double SetUTCMonth(double month, double? date = null)
    {
        var t = time;
        if (double.IsNaN(t)) return t;
        var dt = date ?? DateFromTime(t);
        return time = TimeClip(MakeDate(MakeDay(YearFromTime(t), month, dt), TimeWithinDay(t)));
    }

    /// <summary>JS <c>setUTCFullYear(year[, month[, date]])</c>. On an Invalid Date this starts from +0 (as JS does).</summary>
    public double SetUTCFullYear(double year, double? month = null, double? date = null)
    {
        var t = double.IsNaN(time) ? 0 : time;
        var m = month ?? MonthFromTime(t);
        var dt = date ?? DateFromTime(t);
        return time = TimeClip(MakeDate(MakeDay(year, m, dt), TimeWithinDay(t)));
    }

    // ---- strings and conversions ---------------------------------------------------------------------------------

    /// <summary>
    /// JS <c>toISOString()</c>: <c>YYYY-MM-DDTHH:mm:ss.sssZ</c> (years outside 0–9999 as ±YYYYYY). Throws
    /// <see cref="ArgumentOutOfRangeException"/> "Invalid time value" (JS RangeError) for an Invalid Date.
    /// </summary>
    public string ToISOString()
    {
        if (double.IsNaN(time)) throw new ArgumentOutOfRangeException(null, "Invalid time value");
        var y = (long)YearFromTime(time);
        var year = y >= 0 && y <= 9999 ? y.ToString("D4", System.Globalization.CultureInfo.InvariantCulture)
            : (y < 0 ? "-" : "+") + Math.Abs(y).ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
        return string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"{year}-{(int)MonthFromTime(time) + 1:D2}-{(int)DateFromTime(time):D2}T{(int)HourFromTime(time):D2}:{(int)MinFromTime(time):D2}:{(int)SecFromTime(time):D2}.{(int)MsFromTime(time):D3}Z");
    }

    /// <summary>The ISO string (<see cref="ToISOString"/>), or "Invalid Date". (JS <c>toString()</c> uses a
    /// locale/zone-name format that .NET cannot reproduce; this is for diagnostics.)</summary>
    public override string ToString() => double.IsNaN(time) ? "Invalid Date" : ToISOString();

    /// <summary>
    /// This instant as a <see cref="DateTime"/> with <c>Kind == Utc</c>. Throws <see cref="ArgumentOutOfRangeException"/>
    /// for an Invalid Date or an instant outside the DateTime range (years 1–9999 UTC).
    /// </summary>
    public DateTime ToDateTime() => DateTimeFromTime(time);

    /// <summary>This instant as a <c>Kind == Utc</c> <see cref="DateTime"/>, or null when it is not representable.</summary>
    public DateTime? ToDateTimeOrNull() => DateTimeFromTimeOrNull(time);

    // ---- static conversions shared by the time modules -----------------------------------------------------------

    private static readonly long EpochTicks = DateTime.UnixEpoch.Ticks;
    private static readonly double MinDateTimeMs = TimeFromUtcTicks(DateTime.MinValue.Ticks);
    private static readonly double MaxDateTimeMs = TimeFromUtcTicks(DateTime.MaxValue.Ticks);

    private static double TimeFromUtcTicks(long utcTicks) => (double)((utcTicks - EpochTicks) / TimeSpan.TicksPerMillisecond);

    /// <summary>
    /// The JS time value (ms since the epoch) of a <see cref="DateTime"/>: Utc as is; Unspecified as local fields
    /// (like <c>new Date(y, m, d, …)</c>, in <see cref="LocalTimeZone"/>); Local through
    /// <see cref="DateTime.ToUniversalTime"/> when <see cref="LocalTimeZone"/> is the system zone, else as fields.
    /// Truncated toward zero to whole milliseconds.
    /// </summary>
    public static double TimeFromDateTime(DateTime value)
    {
        switch (value.Kind)
        {
            case DateTimeKind.Utc:
                return TimeFromUtcTicks(value.Ticks);
            case DateTimeKind.Local when IsSystemZone(LocalTimeZone):
                return TimeFromUtcTicks(value.ToUniversalTime().Ticks);
            default:
                return TimeClip(Utc(TimeFromUtcTicks(value.Ticks)));
        }
    }

    /// <summary>The JS time value of a <see cref="DateTimeOffset"/> (its UTC instant), truncated to whole ms.</summary>
    public static double TimeFromDateTimeOffset(DateTimeOffset value) => TimeFromUtcTicks(value.UtcTicks);

    /// <summary>
    /// A JS time value as a <c>Kind == Utc</c> <see cref="DateTime"/>; throws <see cref="ArgumentOutOfRangeException"/>
    /// when it is NaN (Invalid Date) or outside the DateTime range.
    /// </summary>
    public static DateTime DateTimeFromTime(double time)
        => DateTimeFromTimeOrNull(time) ?? throw new ArgumentOutOfRangeException(nameof(time),
            double.IsNaN(time)
                ? "The result is an Invalid Date (NaN), which a DateTime cannot represent; use the JsDate/double overload."
                : "The result is outside the DateTime range (years 1-9999); use the JsDate/double overload.");

    /// <summary>A JS time value as a <c>Kind == Utc</c> <see cref="DateTime"/>, or null when not representable.</summary>
    public static DateTime? DateTimeFromTimeOrNull(double time)
    {
        if (!(time >= MinDateTimeMs && time <= MaxDateTimeMs)) return null;
        return new DateTime(EpochTicks + (long)time * TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);
    }

    private static bool IsSystemZone(TimeZoneInfo zone)
    {
        var local = TimeZoneInfo.Local;
        return ReferenceEquals(zone, local) || zone.HasSameRules(local) && zone.Id == local.Id;
    }

    // ---- ECMAScript abstract operations (§21.4.1), with V8's range checks ------------------------------------------

    internal static double Day(double t) => Math.Floor(t / MsPerDay);

    internal static double TimeWithinDay(double t) => Modulo(t, MsPerDay);

    private static double Modulo(double a, double b)
    {
        var r = a % b;
        return r < 0 ? r + b : r + 0.0; // + 0.0 turns -0 into +0 (ℝ modulo)
    }

    internal static double HourFromTime(double t) => Modulo(Math.Floor(t / MsPerHour), 24);
    internal static double MinFromTime(double t) => Modulo(Math.Floor(t / MsPerMinute), 60);
    internal static double SecFromTime(double t) => Modulo(Math.Floor(t / MsPerSecond), 60);
    internal static double MsFromTime(double t) => Modulo(t, MsPerSecond);
    internal static double WeekDay(double t) => Modulo(Day(t) + 4, 7);

    internal static double YearFromTime(double t)
    {
        CivilFromDays((long)Day(t), out var y, out _, out _);
        return y;
    }

    internal static double MonthFromTime(double t)
    {
        CivilFromDays((long)Day(t), out _, out var m, out _);
        return m - 1;
    }

    internal static double DateFromTime(double t)
    {
        CivilFromDays((long)Day(t), out _, out _, out var d);
        return d;
    }

    // Days since 1970-01-01 → proleptic Gregorian (year, month 1–12, day 1–31). Exact integer arithmetic.
    private static void CivilFromDays(long z, out long y, out int m, out int d)
    {
        z += 719468;
        var era = (z >= 0 ? z : z - 146096) / 146097;
        var doe = z - era * 146097;
        var yoe = (doe - doe / 1460 + doe / 36524 - doe / 146096) / 365;
        y = yoe + era * 400;
        var doy = doe - (365 * yoe + yoe / 4 - yoe / 100);
        var mp = (5 * doy + 2) / 153;
        d = (int)(doy - (153 * mp + 2) / 5 + 1);
        m = (int)(mp < 10 ? mp + 3 : mp - 9);
        if (m <= 2) y++;
    }

    // Proleptic Gregorian (year, month 1–12, day) → days since 1970-01-01.
    private static long DaysFromCivil(long y, long m, long d)
    {
        y -= m <= 2 ? 1 : 0;
        var era = (y >= 0 ? y : y - 399) / 400;
        var yoe = y - era * 400;
        var doy = (153 * (m > 2 ? m - 3 : m + 9) + 2) / 5 + d - 1;
        var doe = yoe * 365 + yoe / 4 - yoe / 100 + doy;
        return era * 146097 + doe - 719468;
    }

    /// <summary>MakeTime(hour, min, sec, ms) — V8: NaN unless all finite; each truncated; IEEE arithmetic.</summary>
    internal static double MakeTime(double hour, double min, double sec, double ms)
    {
        if (!double.IsFinite(hour) || !double.IsFinite(min) || !double.IsFinite(sec) || !double.IsFinite(ms)) return double.NaN;
        return Math.Truncate(hour) * MsPerHour + Math.Truncate(min) * MsPerMinute + Math.Truncate(sec) * MsPerSecond + Math.Truncate(ms);
    }

    /// <summary>MakeDay(year, month, date) — V8 (src/date/date.cc): NaN outside year ±1e6 / month ±1e7.</summary>
    internal static double MakeDay(double year, double month, double date)
    {
        if (!(-1000000 <= year && year <= 1000000) || !(-10000000 <= month && month <= 10000000) || !double.IsFinite(date))
            return double.NaN;
        var y = (long)year;
        var m = (long)month;
        y += m / 12;
        m %= 12;
        if (m < 0)
        {
            m += 12;
            y -= 1;
        }
        var dayFromYear = DaysFromCivil(y, m + 1, 1); // V8: day number of the 1st of month m of year y
        return (double)(dayFromYear - 1) + Math.Truncate(date);
    }

    /// <summary>MakeDate(day, time).</summary>
    internal static double MakeDate(double day, double time)
    {
        if (!double.IsFinite(day) || !double.IsFinite(time)) return double.NaN;
        var tv = day * MsPerDay + time;
        return double.IsFinite(tv) ? tv : double.NaN;
    }

    /// <summary>TimeClip(time): NaN when not finite or |time| &gt; 8.64e15; otherwise truncated (−0 → +0).</summary>
    internal static double TimeClip(double time)
    {
        if (!double.IsFinite(time) || Math.Abs(time) > MaxTime) return double.NaN;
        return Math.Truncate(time) + 0.0;
    }

    // ---- time zone ------------------------------------------------------------------------------------------------

    // 400 Gregorian years are exactly 146097 days (a whole number of weeks), so time-zone rules repeat with it.
    private const double FourHundredYears = 146097 * MsPerDay;

    /// <summary>
    /// The offset (local − UTC, in ms) of <see cref="LocalTimeZone"/> at the UTC instant <paramref name="t"/>.
    /// Instants outside the DateTime range are shifted by whole 400-year cycles into it (V8/ICU apply the zone's
    /// final recurring rule to the far future and its earliest offset to the far past; this does the same).
    /// </summary>
    internal static double OffsetAt(double t)
    {
        var zone = LocalTimeZone;
        if (t < MinDateTimeMs) t += Math.Ceiling((MinDateTimeMs - t) / FourHundredYears) * FourHundredYears;
        else if (t > MaxDateTimeMs) t -= Math.Ceiling((t - MaxDateTimeMs) / FourHundredYears) * FourHundredYears;
        var utc = new DateTime(EpochTicks + (long)t * TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);
        return zone.GetUtcOffset(utc).Ticks / TimeSpan.TicksPerMillisecond;
    }

    /// <summary>LocalTime(t) = t + offset(t), for a finite UTC time value.</summary>
    internal static double LocalTime(double t) => t + OffsetAt(t);

    /// <summary>
    /// UTC(t) for a local time value: the instant whose local time is <paramref name="t"/>. When the local time
    /// occurs twice the earlier instant is chosen; when it does not exist (DST gap) the offset in effect before the
    /// transition is used (so 02:30 in a spring-forward gap becomes 03:30). This is the ECMAScript rule, as V8 does.
    /// NaN when not finite or outside V8's ±(8.64e15 + 10 days) range.
    /// </summary>
    internal static double Utc(double t)
    {
        if (!(-MaxTimeBeforeUtc <= t && t <= MaxTimeBeforeUtc)) return double.NaN;
        var before = OffsetAt(t - MsPerDay);
        var after = OffsetAt(t + MsPerDay);
        var result = double.NaN;
        Candidate(t, before, ref result);
        if (after != before) Candidate(t, after, ref result);
        var here = OffsetAt(t);
        if (here != before && here != after) Candidate(t, here, ref result);
        return double.IsNaN(result) ? t - before : result;

        static void Candidate(double t, double offset, ref double result)
        {
            var u = t - offset;
            if (OffsetAt(u) == offset && !(u >= result)) result = u;
        }
    }
}
