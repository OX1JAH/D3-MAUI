// Port of d3-time-format/src/locale.js
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a locale object for the specified definition with <c>Format</c>, <c>Parse</c>, <c>UtcFormat</c> and
    /// <c>UtcParse</c> methods. The definition must include the following properties: <c>DateTime</c> (the date and
    /// time (%c) format specifier, e.g. "%a %b %e %X %Y"), <c>Date</c> (the date (%x) format specifier, e.g.
    /// "%m/%d/%Y"), <c>Time</c> (the time (%X) format specifier, e.g. "%H:%M:%S"), <c>Periods</c> (the A.M. and P.M.
    /// equivalents, e.g. ["AM", "PM"]), <c>Days</c>, <c>ShortDays</c>, <c>Months</c> and <c>ShortMonths</c>.
    /// The built-in definitions are in <see cref="TimeFormatLocaleDefinitions"/>.
    /// </summary>
    public static D3Net.TimeFormatLocale TimeFormatLocale(TimeFormatLocaleDefinition definition) => new(definition);
}

/// <summary>
/// A d3-time-format locale definition (the JSON objects in <c>d3-time-format/locale/*.json</c>). Every property is
/// required, as in JS; a missing list makes <see cref="TimeFormatLocale"/> throw, a missing specifier throws when a
/// directive that uses it (%c, %x, %X) is formatted or parsed.
/// </summary>
public sealed class TimeFormatLocaleDefinition
{
    /// <summary>The date and time (%c) format specifier, e.g. "%a %b %e %X %Y".</summary>
    public string? DateTime { get; set; }

    /// <summary>The date (%x) format specifier, e.g. "%m/%d/%Y".</summary>
    public string? Date { get; set; }

    /// <summary>The time (%X) format specifier, e.g. "%H:%M:%S".</summary>
    public string? Time { get; set; }

    /// <summary>The A.M. and P.M. equivalents, e.g. ["AM", "PM"].</summary>
    public IReadOnlyList<string>? Periods { get; set; }

    /// <summary>The full names of the weekdays, starting with Sunday.</summary>
    public IReadOnlyList<string>? Days { get; set; }

    /// <summary>The abbreviated names of the weekdays, starting with Sunday.</summary>
    public IReadOnlyList<string>? ShortDays { get; set; }

    /// <summary>The full names of the months (starting with January).</summary>
    public IReadOnlyList<string>? Months { get; set; }

    /// <summary>The abbreviated names of the months (starting with January).</summary>
    public IReadOnlyList<string>? ShortMonths { get; set; }

    /// <summary>
    /// Parses a locale definition from JSON in the format of the d3-time-format locale files (keys <c>dateTime</c>,
    /// <c>date</c>, <c>time</c>, <c>periods</c>, <c>days</c>, <c>shortDays</c>, <c>months</c>, <c>shortMonths</c>).
    /// Unknown keys are ignored.
    /// </summary>
    public static TimeFormatLocaleDefinition FromJson(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new ArgumentException("A locale definition must be a JSON object.");
        var d = new TimeFormatLocaleDefinition();
        foreach (var p in root.EnumerateObject())
        {
            switch (p.Name)
            {
                case "dateTime": d.DateTime = Str(p.Value); break;
                case "date": d.Date = Str(p.Value); break;
                case "time": d.Time = Str(p.Value); break;
                case "periods": d.Periods = List(p.Value); break;
                case "days": d.Days = List(p.Value); break;
                case "shortDays": d.ShortDays = List(p.Value); break;
                case "months": d.Months = List(p.Value); break;
                case "shortMonths": d.ShortMonths = List(p.Value); break;
            }
        }
        return d;

        static string Str(JsonElement e) => e.ValueKind == JsonValueKind.String ? e.GetString()! : Js.ToJsString(e.ToString());
        static string[] List(JsonElement e) => e.EnumerateArray().Select(Str).ToArray();
    }
}

/// <summary>
/// A time format function (the JS function returned by <c>d3.timeFormat(specifier)</c> / <c>locale.format</c> /
/// <c>utcFormat</c>): call <see cref="Invoke(JsDate)"/> with a <see cref="DateTime"/>, <see cref="JsDate"/> or a
/// number of milliseconds since the epoch. <see cref="ToString"/> returns the specifier.
/// </summary>
public sealed class TimeFormatter
{
    private readonly Func<JsDate, string> format;
    private readonly string specifier;

    internal TimeFormatter(Func<JsDate, string> format, string specifier)
    {
        this.format = format;
        this.specifier = specifier;
    }

    /// <summary>Formats the specified date. A null date is JS <c>undefined</c> (an Invalid Date).</summary>
    public string Invoke(JsDate? date) => format(date ?? new JsDate(double.NaN));

    /// <summary>Formats the specified instant (see <see cref="JsDate"/> for how <see cref="DateTime.Kind"/> is read).</summary>
    public string Invoke(DateTime date) => format(new JsDate(date));

    /// <summary>Formats the specified instant.</summary>
    public string Invoke(DateTimeOffset date) => format(new JsDate(date));

    /// <summary>Formats the date with the specified time value (milliseconds since the epoch), JS <c>new Date(+date)</c>.</summary>
    public string Invoke(double date) => format(new JsDate(date));

    /// <summary>
    /// Formats a runtime-typed value as JS does: a <see cref="JsDate"/> as is; anything else is coerced with JS
    /// <c>new Date(+date)</c> (<see cref="DateTime"/>/<see cref="DateTimeOffset"/> as instants, <see cref="IValueOf"/>
    /// through its value, null as JS <c>undefined</c>).
    /// </summary>
    public string Invoke(object? date) => format(TimeFormatLocale.ToDate(date));

    /// <summary>The specifier this formatter was created with.</summary>
    public override string ToString() => specifier;

    /// <summary>The formatter as a function of a <see cref="DateTime"/>.</summary>
    public static implicit operator Func<DateTime, string>(TimeFormatter f) => f.Invoke;

    /// <summary>The formatter as a function of a <see cref="JsDate"/>.</summary>
    public static implicit operator Func<JsDate, string>(TimeFormatter f) => d => f.Invoke(d);

    /// <summary>The formatter as a function of a time value (milliseconds since the epoch).</summary>
    public static implicit operator Func<double, string>(TimeFormatter f) => f.Invoke;
}

/// <summary>
/// A time parse function (the JS function returned by <c>d3.timeParse(specifier)</c> / <c>locale.parse</c> /
/// <c>utcParse</c>). <see cref="InvokeJs(string)"/> returns exactly what JS returns: null when the string does not
/// match the specifier, otherwise a <see cref="JsDate"/> (which can be an Invalid Date or lie outside the
/// <see cref="DateTime"/> range). <see cref="Invoke(string)"/> returns the same instant as a <c>Kind == Utc</c>
/// <see cref="DateTime"/>, or null when JS returns null or the result is not representable as a DateTime.
/// <see cref="ToString"/> returns the specifier.
/// </summary>
public sealed class TimeParser
{
    private readonly Func<string, JsDate?> parse;
    private readonly string specifier;

    internal TimeParser(Func<string, JsDate?> parse, string specifier)
    {
        this.parse = parse;
        this.specifier = specifier;
    }

    /// <summary>
    /// Parses the string; returns the instant as a <c>Kind == Utc</c> <see cref="DateTime"/>, or null when the
    /// string does not match (JS null) or when the parsed date is an Invalid Date or outside years 1–9999 (use
    /// <see cref="InvokeJs(string)"/> for those). A null string is JS <c>undefined</c>, parsed as "undefined".
    /// </summary>
    public DateTime? Invoke(string? value) => InvokeJs(value)?.ToDateTimeOrNull();

    /// <summary>
    /// Parses the string exactly as JS: null when it does not match the specifier, otherwise the parsed date.
    /// A null string is JS <c>undefined</c>, parsed as "undefined".
    /// </summary>
    public JsDate? InvokeJs(string? value) => parse(value ?? "undefined");

    /// <summary>The specifier this parser was created with.</summary>
    public override string ToString() => specifier;

    /// <summary>The parser as a function returning <see cref="DateTime"/>? (see <see cref="Invoke(string)"/>).</summary>
    public static implicit operator Func<string, DateTime?>(TimeParser p) => s => p.Invoke(s);

    /// <summary>The parser as a function returning <see cref="JsDate"/>? (see <see cref="InvokeJs(string)"/>).</summary>
    public static implicit operator Func<string, JsDate?>(TimeParser p) => s => p.InvokeJs(s);
}

/// <summary>
/// A time format locale (the JS object returned by <c>d3.timeFormatLocale(definition)</c>): creates formatters and
/// parsers for local time (<see cref="Format"/>, <see cref="Parse"/>) and UTC (<see cref="UtcFormat"/>,
/// <see cref="UtcParse"/>).
/// </summary>
public sealed class TimeFormatLocale
{
    private delegate int ParseFunction(ParseState d, string str, int i);

    private readonly string? locale_dateTime, locale_date, locale_time;
    private readonly IReadOnlyList<string> locale_periods, locale_weekdays, locale_shortWeekdays, locale_months, locale_shortMonths;

    private readonly NamesRe periodRe, weekdayRe, shortWeekdayRe, monthRe, shortMonthRe;
    private readonly Dictionary<string, int> periodLookup, weekdayLookup, shortWeekdayLookup, monthLookup, shortMonthLookup;

    private readonly Dictionary<string, Func<JsDate, string, string>?> formats;
    private readonly Dictionary<string, Func<JsDate, string, string>?> utcFormats;
    private readonly Dictionary<string, ParseFunction> parses;

    /// <summary>Creates a locale from a definition; same as <see cref="D3.TimeFormatLocale(TimeFormatLocaleDefinition)"/>.</summary>
    public TimeFormatLocale(TimeFormatLocaleDefinition locale)
    {
        ArgumentNullException.ThrowIfNull(locale);
        locale_dateTime = locale.DateTime;
        locale_date = locale.Date;
        locale_time = locale.Time;

        // JS reads the arrays with names.map(...), which throws a TypeError for a missing (undefined) list.
        locale_periods = locale.Periods ?? throw MissingList();
        periodRe = FormatRe(locale_periods);
        periodLookup = FormatLookup(locale_periods);
        locale_weekdays = locale.Days ?? throw MissingList();
        weekdayRe = FormatRe(locale_weekdays);
        weekdayLookup = FormatLookup(locale_weekdays);
        locale_shortWeekdays = locale.ShortDays ?? throw MissingList();
        shortWeekdayRe = FormatRe(locale_shortWeekdays);
        shortWeekdayLookup = FormatLookup(locale_shortWeekdays);
        locale_months = locale.Months ?? throw MissingList();
        monthRe = FormatRe(locale_months);
        monthLookup = FormatLookup(locale_months);
        locale_shortMonths = locale.ShortMonths ?? throw MissingList();
        shortMonthRe = FormatRe(locale_shortMonths);
        shortMonthLookup = FormatLookup(locale_shortMonths);

        formats = new(StringComparer.Ordinal)
        {
            ["a"] = FormatShortWeekday,
            ["A"] = FormatWeekday,
            ["b"] = FormatShortMonth,
            ["B"] = FormatMonth,
            ["c"] = null,
            ["d"] = FormatDayOfMonth,
            ["e"] = FormatDayOfMonth,
            ["f"] = FormatMicroseconds,
            ["g"] = FormatYearISO,
            ["G"] = FormatFullYearISO,
            ["H"] = FormatHour24,
            ["I"] = FormatHour12,
            ["j"] = FormatDayOfYear,
            ["L"] = FormatMilliseconds,
            ["m"] = FormatMonthNumber,
            ["M"] = FormatMinutes,
            ["p"] = FormatPeriod,
            ["q"] = FormatQuarter,
            ["Q"] = FormatUnixTimestamp,
            ["s"] = FormatUnixTimestampSeconds,
            ["S"] = FormatSeconds,
            ["u"] = FormatWeekdayNumberMonday,
            ["U"] = FormatWeekNumberSunday,
            ["V"] = FormatWeekNumberISO,
            ["w"] = FormatWeekdayNumberSunday,
            ["W"] = FormatWeekNumberMonday,
            ["x"] = null,
            ["X"] = null,
            ["y"] = FormatYear,
            ["Y"] = FormatFullYear,
            ["Z"] = FormatZone,
            ["%"] = FormatLiteralPercent,
        };

        utcFormats = new(StringComparer.Ordinal)
        {
            ["a"] = FormatUTCShortWeekday,
            ["A"] = FormatUTCWeekday,
            ["b"] = FormatUTCShortMonth,
            ["B"] = FormatUTCMonth,
            ["c"] = null,
            ["d"] = FormatUTCDayOfMonth,
            ["e"] = FormatUTCDayOfMonth,
            ["f"] = FormatUTCMicroseconds,
            ["g"] = FormatUTCYearISO,
            ["G"] = FormatUTCFullYearISO,
            ["H"] = FormatUTCHour24,
            ["I"] = FormatUTCHour12,
            ["j"] = FormatUTCDayOfYear,
            ["L"] = FormatUTCMilliseconds,
            ["m"] = FormatUTCMonthNumber,
            ["M"] = FormatUTCMinutes,
            ["p"] = FormatUTCPeriod,
            ["q"] = FormatUTCQuarter,
            ["Q"] = FormatUnixTimestamp,
            ["s"] = FormatUnixTimestampSeconds,
            ["S"] = FormatUTCSeconds,
            ["u"] = FormatUTCWeekdayNumberMonday,
            ["U"] = FormatUTCWeekNumberSunday,
            ["V"] = FormatUTCWeekNumberISO,
            ["w"] = FormatUTCWeekdayNumberSunday,
            ["W"] = FormatUTCWeekNumberMonday,
            ["x"] = null,
            ["X"] = null,
            ["y"] = FormatUTCYear,
            ["Y"] = FormatUTCFullYear,
            ["Z"] = FormatUTCZone,
            ["%"] = FormatLiteralPercent,
        };

        parses = new(StringComparer.Ordinal)
        {
            ["a"] = ParseShortWeekday,
            ["A"] = ParseWeekday,
            ["b"] = ParseShortMonth,
            ["B"] = ParseMonth,
            ["c"] = ParseLocaleDateTime,
            ["d"] = ParseDayOfMonth,
            ["e"] = ParseDayOfMonth,
            ["f"] = ParseMicroseconds,
            ["g"] = ParseYear,
            ["G"] = ParseFullYear,
            ["H"] = ParseHour24,
            ["I"] = ParseHour24,
            ["j"] = ParseDayOfYear,
            ["L"] = ParseMilliseconds,
            ["m"] = ParseMonthNumber,
            ["M"] = ParseMinutes,
            ["p"] = ParsePeriod,
            ["q"] = ParseQuarter,
            ["Q"] = ParseUnixTimestamp,
            ["s"] = ParseUnixTimestampSeconds,
            ["S"] = ParseSeconds,
            ["u"] = ParseWeekdayNumberMonday,
            ["U"] = ParseWeekNumberSunday,
            ["V"] = ParseWeekNumberISO,
            ["w"] = ParseWeekdayNumberSunday,
            ["W"] = ParseWeekNumberMonday,
            ["x"] = ParseLocaleDate,
            ["X"] = ParseLocaleTime,
            ["y"] = ParseYear,
            ["Y"] = ParseFullYear,
            ["Z"] = ParseZone,
            ["%"] = ParseLiteralPercent,
        };

        // These recursive directive definitions must be deferred.
        formats["x"] = Ignore(NewFormat(locale_date, formats));
        formats["X"] = Ignore(NewFormat(locale_time, formats));
        formats["c"] = Ignore(NewFormat(locale_dateTime, formats));
        utcFormats["x"] = Ignore(NewFormat(locale_date, utcFormats));
        utcFormats["X"] = Ignore(NewFormat(locale_time, utcFormats));
        utcFormats["c"] = Ignore(NewFormat(locale_dateTime, utcFormats));

        static Func<JsDate, string, string> Ignore(Func<JsDate, string> f) => (date, _) => f(date);
        static ArgumentException MissingList() => new("Cannot read properties of undefined (reading 'map')");
    }

    // JS `specifier.length` on an undefined locale specifier.
    private static InvalidOperationException UndefinedSpecifier() => new("Cannot read properties of undefined (reading 'length')");

    private static Func<JsDate, string> NewFormat(string? specifier, Dictionary<string, Func<JsDate, string, string>?> formats)
    {
        return date =>
        {
            if (specifier is null) throw UndefinedSpecifier();
            // A locale whose %c/%x/%X refers to itself recurses forever; JS throws a catchable RangeError ("Maximum
            // call stack size exceeded"), .NET would crash the process with a stack overflow, so stop before that.
            RuntimeHelpers.EnsureSufficientExecutionStack();
            var str = new StringBuilder();
            int i = -1,
                j = 0,
                n = specifier.Length;
            string c;
            string? pad;

            // (`if (!(date instanceof Date)) date = new Date(+date);` is done by the TimeFormatter entry points.)

            while (++i < n)
            {
                if (specifier[i] == 37)
                {
                    str.Append(Js.Slice(specifier, j, i));
                    if ((pad = Pads.GetValueOrDefault(c = Js.CharAt(specifier, ++i))) != null) c = Js.CharAt(specifier, ++i);
                    else pad = c == "e" ? " " : "0";
                    if (formats.GetValueOrDefault(c) is { } format) c = format(date, pad);
                    str.Append(c);
                    j = i + 1;
                }
            }

            str.Append(Js.Slice(specifier, j, i));
            return str.ToString();
        };
    }

    private Func<string, JsDate?> NewParse(string specifier, bool Z)
    {
        return str =>
        {
            var d = NewDate(1900, null, 1);
            var i = ParseSpecifier(d, specifier, str, 0);
            JsDate week;
            double day;
            if (i != str.Length) return null;

            // If a UNIX timestamp is specified, return it.
            if (d.HasQ) return new JsDate(d.Q);
            if (d.Hass) return new JsDate(d.s * 1000 + d.L); // ("L" in d ? d.L : 0): "L" is always in d

            // If this is utcParse, never use the local timezone.
            if (Z && !d.HasZ) d.SetZ(0);

            // The am-pm flag is 0 for AM, and 1 for PM.
            if (d.Hasp) d.H = d.H % 12 + d.p * 12;

            // If the month was not specified, inherit from the quarter.
            if (d.m is null) d.m = d.Hasq ? d.q : 0;

            // Convert day-of-week and week-of-year to day-of-year.
            if (d.HasV)
            {
                if (d.V < 1 || d.V > 53) return null;
                if (!d.Hasw) d.Setw(1);
                if (d.HasZ)
                {
                    week = UtcDate(NewDate(d.y, 0, 1)); day = week.GetUTCDay();
                    week = day > 4 || day == 0 ? D3.UtcMonday.Ceil(week) : D3.UtcMonday.Invoke(week);
                    week = D3.UtcDay.Offset(week, (d.V - 1) * 7);
                    d.y = week.GetUTCFullYear();
                    d.m = week.GetUTCMonth();
                    d.d = week.GetUTCDate() + (d.w + 6) % 7;
                }
                else
                {
                    week = LocalDate(NewDate(d.y, 0, 1)); day = week.GetDay();
                    week = day > 4 || day == 0 ? D3.TimeMonday.Ceil(week) : D3.TimeMonday.Invoke(week);
                    week = D3.TimeDay.Offset(week, (d.V - 1) * 7);
                    d.y = week.GetFullYear();
                    d.m = week.GetMonth();
                    d.d = week.GetDate() + (d.w + 6) % 7;
                }
            }
            else if (d.HasW || d.HasU)
            {
                if (!d.Hasw) d.Setw(d.Hasu ? d.u % 7 : d.HasW ? 1 : 0);
                day = d.HasZ ? UtcDate(NewDate(d.y, 0, 1)).GetUTCDay() : LocalDate(NewDate(d.y, 0, 1)).GetDay();
                d.m = 0;
                d.d = d.HasW ? (d.w + 6) % 7 + d.W * 7 - (day + 5) % 7 : d.w + d.U * 7 - (day + 6) % 7;
            }

            // If a time zone is specified, all fields are interpreted as UTC and then
            // offset according to the specified time zone.
            if (d.HasZ)
            {
                d.H += Js.ToInt32(d.Z / 100);
                d.M += d.Z % 100;
                return UtcDate(d);
            }

            // Otherwise, all fields are in local time.
            return LocalDate(d);
        };
    }

    private int ParseSpecifier(ParseState d, string? specifier, string str, int j)
    {
        if (specifier is null) throw UndefinedSpecifier();
        RuntimeHelpers.EnsureSufficientExecutionStack(); // see NewFormat
        int i = 0,
            n = specifier.Length,
            m = str.Length;
        int c;
        string cs;

        while (i < n)
        {
            if (j >= m) return -1;
            c = specifier[i++];
            if (c == 37)
            {
                cs = Js.CharAt(specifier, i++);
                var parse = parses.GetValueOrDefault(Pads.ContainsKey(cs) ? Js.CharAt(specifier, i++) : cs);
                if (parse is null || ((j = parse(d, str, j)) < 0)) return -1;
            }
            else if (c != str[j++])
            {
                return -1;
            }
        }

        return j;
    }

    private int ParsePeriod(ParseState d, string str, int i)
    {
        var n = periodRe.Exec(Js.Slice(str, i));
        if (n is null) return -1;
        d.SetP(Get(periodLookup, Js.ToLowerCase(n)));
        return i + n.Length;
    }

    private int ParseShortWeekday(ParseState d, string str, int i)
    {
        var n = shortWeekdayRe.Exec(Js.Slice(str, i));
        if (n is null) return -1;
        d.Setw(Get(shortWeekdayLookup, Js.ToLowerCase(n)));
        return i + n.Length;
    }

    private int ParseWeekday(ParseState d, string str, int i)
    {
        var n = weekdayRe.Exec(Js.Slice(str, i));
        if (n is null) return -1;
        d.Setw(Get(weekdayLookup, Js.ToLowerCase(n)));
        return i + n.Length;
    }

    private int ParseShortMonth(ParseState d, string str, int i)
    {
        var n = shortMonthRe.Exec(Js.Slice(str, i));
        if (n is null) return -1;
        d.m = GetOrUndefined(shortMonthLookup, Js.ToLowerCase(n));
        return i + n.Length;
    }

    private int ParseMonth(ParseState d, string str, int i)
    {
        var n = monthRe.Exec(Js.Slice(str, i));
        if (n is null) return -1;
        d.m = GetOrUndefined(monthLookup, Js.ToLowerCase(n));
        return i + n.Length;
    }

    private int ParseLocaleDateTime(ParseState d, string str, int i) => ParseSpecifier(d, locale_dateTime, str, i);

    private int ParseLocaleDate(ParseState d, string str, int i) => ParseSpecifier(d, locale_date, str, i);

    private int ParseLocaleTime(ParseState d, string str, int i) => ParseSpecifier(d, locale_time, str, i);

    private string FormatShortWeekday(JsDate d, string p) => At(locale_shortWeekdays, d.GetDay());

    private string FormatWeekday(JsDate d, string p) => At(locale_weekdays, d.GetDay());

    private string FormatShortMonth(JsDate d, string p) => At(locale_shortMonths, d.GetMonth());

    private string FormatMonth(JsDate d, string p) => At(locale_months, d.GetMonth());

    private string FormatPeriod(JsDate d, string p) => At(locale_periods, d.GetHours() >= 12 ? 1 : 0);

    private static string FormatQuarter(JsDate d, string p) => Js.NumberToString(1 + Js.ToInt32(d.GetMonth() / 3));

    private string FormatUTCShortWeekday(JsDate d, string p) => At(locale_shortWeekdays, d.GetUTCDay());

    private string FormatUTCWeekday(JsDate d, string p) => At(locale_weekdays, d.GetUTCDay());

    private string FormatUTCShortMonth(JsDate d, string p) => At(locale_shortMonths, d.GetUTCMonth());

    private string FormatUTCMonth(JsDate d, string p) => At(locale_months, d.GetUTCMonth());

    private string FormatUTCPeriod(JsDate d, string p) => At(locale_periods, d.GetUTCHours() >= 12 ? 1 : 0);

    private static string FormatUTCQuarter(JsDate d, string p) => Js.NumberToString(1 + Js.ToInt32(d.GetUTCMonth() / 3));

    /// <summary>Returns a new formatter for the given specifier, for local time.</summary>
    public TimeFormatter Format(string? specifier)
    {
        specifier ??= "undefined"; // specifier += ""
        return new TimeFormatter(NewFormat(specifier, formats), specifier);
    }

    /// <summary>Returns a new parser for the given specifier, for local time (unless the string has a %Z offset).</summary>
    public TimeParser Parse(string? specifier)
    {
        specifier ??= "undefined";
        return new TimeParser(NewParse(specifier, false), specifier);
    }

    /// <summary>Returns a new formatter for the given specifier, for UTC.</summary>
    public TimeFormatter UtcFormat(string? specifier)
    {
        specifier ??= "undefined";
        return new TimeFormatter(NewFormat(specifier, utcFormats), specifier);
    }

    /// <summary>Returns a new parser for the given specifier, for UTC (unless the string has a %Z offset).</summary>
    public TimeParser UtcParse(string? specifier)
    {
        specifier ??= "undefined";
        return new TimeParser(NewParse(specifier, true), specifier);
    }

    // ---- module-level functions -------------------------------------------------------------------------------------

    private static JsDate LocalDate(ParseState d)
    {
        if (0 <= d.y && d.y < 100)
        {
            var date = new JsDate(-1, d.m ?? double.NaN, d.d, d.H, d.M, d.S, d.L);
            date.SetFullYear(d.y);
            return date;
        }
        return new JsDate(d.y, d.m ?? double.NaN, d.d, d.H, d.M, d.S, d.L);
    }

    private static JsDate UtcDate(ParseState d)
    {
        if (0 <= d.y && d.y < 100)
        {
            var date = new JsDate(JsDate.UTC(-1, d.m ?? double.NaN, d.d, d.H, d.M, d.S, d.L));
            date.SetUTCFullYear(d.y);
            return date;
        }
        return new JsDate(JsDate.UTC(d.y, d.m ?? double.NaN, d.d, d.H, d.M, d.S, d.L));
    }

    private static ParseState NewDate(double y, double? m, double d) => new() { y = y, m = m, d = d, H = 0, M = 0, S = 0, L = 0 };

    /// <summary>
    /// The JS parse state object <c>d</c>: y, m, d, H, M, S, L are always present (m may be undefined = null);
    /// the others are present only once a directive sets them (<c>"Q" in d</c> etc. are the <c>Has…</c> flags).
    /// Values read from a failed name lookup are JS undefined, i.e. NaN in arithmetic.
    /// </summary>
    private sealed class ParseState
    {
#pragma warning disable IDE1006 // the field names mirror the JS object's keys
        public double y, d, H, M, S, L;
        public double? m;
        public double Q, s, Z, p, q, V, w, u, W, U;
#pragma warning restore IDE1006
        public bool HasQ, Hass, HasZ, Hasp, Hasq, HasV, Hasw, Hasu, HasW, HasU;

        public void SetQ(double v) { Q = v; HasQ = true; }
        public void Sets(double v) { s = v; Hass = true; }
        public void SetZ(double v) { Z = v; HasZ = true; }
        public void SetP(double v) { p = v; Hasp = true; }
        public void Setq(double v) { q = v; Hasq = true; }
        public void SetV(double v) { V = v; HasV = true; }
        public void Setw(double v) { w = v; Hasw = true; }
        public void Setu(double v) { u = v; Hasu = true; }
        public void SetW(double v) { W = v; HasW = true; }
        public void SetU(double v) { U = v; HasU = true; }
    }

    // var pads = {"-": "", "_": " ", "0": "0"}
    private static readonly Dictionary<string, string> Pads = new(StringComparer.Ordinal) { ["-"] = "", ["_"] = " ", ["0"] = "0" };

    // numberRe = /^\s*\d+/ (note: ignores next directive); percentRe = /^%/; requoteRe = /[\\^$*+?|[\]().{}]/g
    private static readonly Regex RequoteRe = new(@"[\\^$*+?|[\]().{}]", RegexOptions.ECMAScript | RegexOptions.CultureInvariant);

    // /^(Z)|([+-]\d\d)(?::?(\d\d))?/ — note that the second alternative is not anchored, as in JS.
    private static readonly Regex ZoneRe = new(@"^(Z)|([+-]\d\d)(?::?(\d\d))?", RegexOptions.ECMAScript | RegexOptions.CultureInvariant);

    // numberRe.exec(s): the match of /^\s*\d+/ (\s = JS white space and line terminators, \d = ASCII digits), or null.
    private static string? NumberRe(string s)
    {
        int k = 0;
        while (k < s.Length && Js.IsWhiteSpace(s[k])) k++;
        int start = k;
        while (k < s.Length && s[k] >= '0' && s[k] <= '9') k++;
        return k > start ? s.Substring(0, k) : null;
    }

    private static string Pad(double value, string fill, int width)
    {
        string sign = value < 0 ? "-" : "",
            str = Js.NumberToString(sign.Length != 0 ? -value : value);
        int length = str.Length;
        return sign + (length < width ? Js.Repeat(fill, width - length) + str : str);
    }

    internal static string Requote(string s) => RequoteRe.Replace(s, "\\$&");

    private static NamesRe FormatRe(IReadOnlyList<string> names) => new(names);

    private static Dictionary<string, int> FormatLookup(IReadOnlyList<string> names)
    {
        var map = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < names.Count; i++) map[Js.ToLowerCase(Js.ToJsString(names[i]))] = i; // later duplicates win, as with new Map(...)
        return map;
    }

    // map.get(key): undefined (NaN in arithmetic) when absent.
    private static double Get(Dictionary<string, int> map, string key) => map.TryGetValue(key, out var v) ? v : double.NaN;

    private static double? GetOrUndefined(Dictionary<string, int> map, string key) => map.TryGetValue(key, out var v) ? v : null;

    // names[i] as pushed into the output array: undefined (out of range, NaN index) joins as "".
    private static string At(IReadOnlyList<string> names, double i) =>
        i >= 0 && i < names.Count && i == Math.Floor(i) ? names[(int)i] ?? "" : "";

    /// <summary>
    /// <c>formatRe(names)</c>: <c>new RegExp("^(?:" + names.map(requote).join("|") + ")", "i")</c>. Because every
    /// name is requoted, the pattern is an ordered alternation of literals; it is matched here exactly as a JS
    /// non-unicode case-insensitive regex does (first alternative that matches wins; characters compared after the
    /// ECMAScript Canonicalize operation), rather than through .NET's case-insensitive regex, whose case folding differs.
    /// </summary>
    private sealed class NamesRe(IReadOnlyList<string> names)
    {
        private readonly string[] names = names.Select(Js.ToJsString).ToArray();

        /// <summary>The JS regular expression source.</summary>
        public string Source => "^(?:" + string.Join("|", names.Select(Requote)) + ")";

        /// <summary><c>re.exec(s)</c>: the matched text (n[0]), or null.</summary>
        public string? Exec(string s)
        {
            foreach (var name in names)
            {
                if (name.Length > s.Length) continue;
                int k = 0;
                while (k < name.Length && TimeFormatCase.Canonicalize(name[k]) == TimeFormatCase.Canonicalize(s[k])) k++;
                if (k == name.Length) return s.Substring(0, name.Length);
            }
            return null;
        }
    }

    private static int ParseWeekdayNumberSunday(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 1));
        if (n is null) return -1;
        d.Setw(Js.ToNumber(n));
        return i + n.Length;
    }

    private static int ParseWeekdayNumberMonday(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 1));
        if (n is null) return -1;
        d.Setu(Js.ToNumber(n));
        return i + n.Length;
    }

    private static int ParseWeekNumberSunday(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.SetU(Js.ToNumber(n));
        return i + n.Length;
    }

    private static int ParseWeekNumberISO(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.SetV(Js.ToNumber(n));
        return i + n.Length;
    }

    private static int ParseWeekNumberMonday(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.SetW(Js.ToNumber(n));
        return i + n.Length;
    }

    private static int ParseFullYear(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 4));
        if (n is null) return -1;
        d.y = Js.ToNumber(n);
        return i + n.Length;
    }

    private static int ParseYear(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.y = Js.ToNumber(n) + (Js.ToNumber(n) > 68 ? 1900 : 2000);
        return i + n.Length;
    }

    private static int ParseZone(ParseState d, string str, int i)
    {
        var n = ZoneRe.Match(Js.Slice(str, i, i + 6));
        if (!n.Success) return -1;
        d.SetZ(n.Groups[1].Success && n.Groups[1].Value.Length != 0
            ? 0
            : -Js.ToNumber(n.Groups[2].Value + (n.Groups[3].Success && n.Groups[3].Value.Length != 0 ? n.Groups[3].Value : "00")));
        return i + n.Value.Length;
    }

    private static int ParseQuarter(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 1));
        if (n is null) return -1;
        d.Setq(Js.ToNumber(n) * 3 - 3);
        return i + n.Length;
    }

    private static int ParseMonthNumber(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.m = Js.ToNumber(n) - 1;
        return i + n.Length;
    }

    private static int ParseDayOfMonth(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.d = Js.ToNumber(n);
        return i + n.Length;
    }

    private static int ParseDayOfYear(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 3));
        if (n is null) return -1;
        d.m = 0;
        d.d = Js.ToNumber(n);
        return i + n.Length;
    }

    private static int ParseHour24(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.H = Js.ToNumber(n);
        return i + n.Length;
    }

    private static int ParseMinutes(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.M = Js.ToNumber(n);
        return i + n.Length;
    }

    private static int ParseSeconds(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 2));
        if (n is null) return -1;
        d.S = Js.ToNumber(n);
        return i + n.Length;
    }

    private static int ParseMilliseconds(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 3));
        if (n is null) return -1;
        d.L = Js.ToNumber(n);
        return i + n.Length;
    }

    private static int ParseMicroseconds(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i, i + 6));
        if (n is null) return -1;
        d.L = Math.Floor(Js.ToNumber(n) / 1000);
        return i + n.Length;
    }

    private static int ParseLiteralPercent(ParseState d, string str, int i)
    {
        var s = Js.Slice(str, i, i + 1);
        return s.StartsWith('%') ? i + 1 : -1;
    }

    private static int ParseUnixTimestamp(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i));
        if (n is null) return -1;
        d.SetQ(Js.ToNumber(n));
        return i + n.Length;
    }

    private static int ParseUnixTimestampSeconds(ParseState d, string str, int i)
    {
        var n = NumberRe(Js.Slice(str, i));
        if (n is null) return -1;
        d.Sets(Js.ToNumber(n));
        return i + n.Length;
    }

    private static string FormatDayOfMonth(JsDate d, string p) => Pad(d.GetDate(), p, 2);

    private static string FormatHour24(JsDate d, string p) => Pad(d.GetHours(), p, 2);

    private static string FormatHour12(JsDate d, string p) => Pad(Or(d.GetHours() % 12, 12), p, 2);

    private static string FormatDayOfYear(JsDate d, string p) => Pad(1 + D3.TimeDay.Count(D3.TimeYear.Invoke(d), d), p, 3);

    private static string FormatMilliseconds(JsDate d, string p) => Pad(d.GetMilliseconds(), p, 3);

    private static string FormatMicroseconds(JsDate d, string p) => FormatMilliseconds(d, p) + "000";

    private static string FormatMonthNumber(JsDate d, string p) => Pad(d.GetMonth() + 1, p, 2);

    private static string FormatMinutes(JsDate d, string p) => Pad(d.GetMinutes(), p, 2);

    private static string FormatSeconds(JsDate d, string p) => Pad(d.GetSeconds(), p, 2);

    private static string FormatWeekdayNumberMonday(JsDate d, string p)
    {
        var day = d.GetDay();
        return Js.NumberToString(day == 0 ? 7 : day);
    }

    private static string FormatWeekNumberSunday(JsDate d, string p) => Pad(D3.TimeSunday.Count(D3.TimeYear.Invoke(d) - 1, d), p, 2);

    private static JsDate DISO(JsDate d)
    {
        var day = d.GetDay();
        return (day >= 4 || day == 0) ? D3.TimeThursday.Invoke(d) : D3.TimeThursday.Ceil(d);
    }

    private static string FormatWeekNumberISO(JsDate d, string p)
    {
        d = DISO(d);
        return Pad(D3.TimeThursday.Count(D3.TimeYear.Invoke(d), d) + (D3.TimeYear.Invoke(d).GetDay() == 4 ? 1 : 0), p, 2);
    }

    private static string FormatWeekdayNumberSunday(JsDate d, string p) => Js.NumberToString(d.GetDay());

    private static string FormatWeekNumberMonday(JsDate d, string p) => Pad(D3.TimeMonday.Count(D3.TimeYear.Invoke(d) - 1, d), p, 2);

    private static string FormatYear(JsDate d, string p) => Pad(d.GetFullYear() % 100, p, 2);

    private static string FormatYearISO(JsDate d, string p)
    {
        d = DISO(d);
        return Pad(d.GetFullYear() % 100, p, 2);
    }

    private static string FormatFullYear(JsDate d, string p) => Pad(d.GetFullYear() % 10000, p, 4);

    private static string FormatFullYearISO(JsDate d, string p)
    {
        var day = d.GetDay();
        d = (day >= 4 || day == 0) ? D3.TimeThursday.Invoke(d) : D3.TimeThursday.Ceil(d);
        return Pad(d.GetFullYear() % 10000, p, 4);
    }

    private static string FormatZone(JsDate d, string p)
    {
        var z = d.GetTimezoneOffset();
        string sign;
        if (z > 0) sign = "-";
        else { z *= -1; sign = "+"; }
        return sign
            + Pad(Js.ToInt32(z / 60), "0", 2)
            + Pad(z % 60, "0", 2);
    }

    private static string FormatUTCDayOfMonth(JsDate d, string p) => Pad(d.GetUTCDate(), p, 2);

    private static string FormatUTCHour24(JsDate d, string p) => Pad(d.GetUTCHours(), p, 2);

    private static string FormatUTCHour12(JsDate d, string p) => Pad(Or(d.GetUTCHours() % 12, 12), p, 2);

    private static string FormatUTCDayOfYear(JsDate d, string p) => Pad(1 + D3.UtcDay.Count(D3.UtcYear.Invoke(d), d), p, 3);

    private static string FormatUTCMilliseconds(JsDate d, string p) => Pad(d.GetUTCMilliseconds(), p, 3);

    private static string FormatUTCMicroseconds(JsDate d, string p) => FormatUTCMilliseconds(d, p) + "000";

    private static string FormatUTCMonthNumber(JsDate d, string p) => Pad(d.GetUTCMonth() + 1, p, 2);

    private static string FormatUTCMinutes(JsDate d, string p) => Pad(d.GetUTCMinutes(), p, 2);

    private static string FormatUTCSeconds(JsDate d, string p) => Pad(d.GetUTCSeconds(), p, 2);

    private static string FormatUTCWeekdayNumberMonday(JsDate d, string p)
    {
        var dow = d.GetUTCDay();
        return Js.NumberToString(dow == 0 ? 7 : dow);
    }

    private static string FormatUTCWeekNumberSunday(JsDate d, string p) => Pad(D3.UtcSunday.Count(D3.UtcYear.Invoke(d) - 1, d), p, 2);

    private static JsDate UTCdISO(JsDate d)
    {
        var day = d.GetUTCDay();
        return (day >= 4 || day == 0) ? D3.UtcThursday.Invoke(d) : D3.UtcThursday.Ceil(d);
    }

    private static string FormatUTCWeekNumberISO(JsDate d, string p)
    {
        d = UTCdISO(d);
        return Pad(D3.UtcThursday.Count(D3.UtcYear.Invoke(d), d) + (D3.UtcYear.Invoke(d).GetUTCDay() == 4 ? 1 : 0), p, 2);
    }

    private static string FormatUTCWeekdayNumberSunday(JsDate d, string p) => Js.NumberToString(d.GetUTCDay());

    private static string FormatUTCWeekNumberMonday(JsDate d, string p) => Pad(D3.UtcMonday.Count(D3.UtcYear.Invoke(d) - 1, d), p, 2);

    private static string FormatUTCYear(JsDate d, string p) => Pad(d.GetUTCFullYear() % 100, p, 2);

    private static string FormatUTCYearISO(JsDate d, string p)
    {
        d = UTCdISO(d);
        return Pad(d.GetUTCFullYear() % 100, p, 2);
    }

    private static string FormatUTCFullYear(JsDate d, string p) => Pad(d.GetUTCFullYear() % 10000, p, 4);

    private static string FormatUTCFullYearISO(JsDate d, string p)
    {
        var day = d.GetUTCDay();
        d = (day >= 4 || day == 0) ? D3.UtcThursday.Invoke(d) : D3.UtcThursday.Ceil(d);
        return Pad(d.GetUTCFullYear() % 10000, p, 4);
    }

    private static string FormatUTCZone(JsDate d, string p) => "+0000";

    private static string FormatLiteralPercent(JsDate d, string p) => "%";

    private static string FormatUnixTimestamp(JsDate d, string p) => Js.NumberToString(d.GetTime());

    private static string FormatUnixTimestampSeconds(JsDate d, string p) => Js.NumberToString(Math.Floor(d.GetTime() / 1000));

    // JS `a || b` for numbers: b when a is 0, -0 or NaN.
    private static double Or(double a, double b) => a == 0 || double.IsNaN(a) ? b : a;

    // JS `if (!(date instanceof Date)) date = new Date(+date)` for a runtime-typed value.
    internal static JsDate ToDate(object? date) => date switch
    {
        JsDate j => j,
        null => new JsDate(double.NaN), // undefined
        DateTime dt => new JsDate(dt),
        DateTimeOffset dto => new JsDate(dto),
        IValueOf v => new JsDate(ToNumber(v.ValueOf())),
        _ => new JsDate(Js.ToNumber(date)),
    };

    private static double ToNumber(object? value) => value switch
    {
        DateTime dt => JsDate.TimeFromDateTime(dt),
        DateTimeOffset dto => JsDate.TimeFromDateTimeOffset(dto),
        _ => Js.ToNumber(value),
    };
}

/// <summary>
/// The ECMAScript Canonicalize operation of a non-unicode case-insensitive regular expression (ES2024 §22.2.2.7.3):
/// the character's <c>toUpperCase()</c> if that is a single code unit, except that a non-ASCII character never maps
/// to an ASCII one.
/// </summary>
internal static class TimeFormatCase
{
    internal static char Canonicalize(char ch)
    {
        if (ch < 128) return ch is >= 'a' and <= 'z' ? (char)(ch - 32) : ch;
        if (MultiCharUpper(ch)) return ch;
        var u = char.ToUpperInvariant(ch);
        return u < 128 ? ch : u;
    }

    // Characters whose full (SpecialCasing) uppercase mapping has more than one code unit; JS toUpperCase gives that
    // longer string, so Canonicalize keeps the character. (.NET's ToUpperInvariant applies the simple mapping.)
    private static bool MultiCharUpper(char ch) => ch switch
    {
        'ß' or 'ŉ' or 'ǰ' or 'ΐ' or 'ΰ' or 'և' or 'ẖ' or 'ẗ' or 'ẘ'
            or 'ẙ' or 'ẚ' or 'ὐ' or 'ὒ' or 'ὔ' or 'ὖ' => true,
        >= 'ᾀ' and <= 'ᾯ' => true,
        >= 'ᾲ' and <= 'ᾴ' => true,
        'ᾶ' or 'ᾷ' or 'ᾼ' => true,
        >= 'ῂ' and <= 'ῄ' => true,
        'ῆ' or 'ῇ' or 'ῌ' or 'ῒ' or 'ΐ' or 'ῖ' or 'ῗ' => true,
        >= 'ῢ' and <= 'ῤ' => true,
        'ῦ' or 'ῧ' => true,
        >= 'ῲ' and <= 'ῴ' => true,
        'ῶ' or 'ῷ' or 'ῼ' => true,
        >= 'ﬀ' and <= 'ﬆ' => true,
        >= 'ﬓ' and <= 'ﬗ' => true,
        _ => false,
    };
}
