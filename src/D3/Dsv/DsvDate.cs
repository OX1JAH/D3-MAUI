// No JS source file: the JS Date semantics that d3-dsv relies on (new Date(isoString) as parsed by V8, and the
// getUTC* accessors used by dsv.js formatDate), on JS time values (ms since 1970-01-01T00:00:00Z).
// Since Cleanup 2 every calendar and time-zone computation goes through Core's JsDate (one date model for the whole
// port): local time is JsDate.LocalTimeZone, local→UTC is JsDate.Utc, fields are JsDate's ECMAScript operations.
using System.Text.RegularExpressions;

namespace D3Net;

/// <summary>JS <c>Date</c> helpers for d3-dsv (internal).</summary>
internal static class DsvDate
{
    /// <summary>The getUTCFullYear/Month/Date/Hours/Minutes/Seconds/Milliseconds of a finite JS time value.</summary>
    internal static void UtcFields(double time, out double year, out double month, out double day,
        out double hours, out double minutes, out double seconds, out double milliseconds)
    {
        year = JsDate.YearFromTime(time);
        month = JsDate.MonthFromTime(time);
        day = JsDate.DateFromTime(time);
        hours = JsDate.HourFromTime(time);
        minutes = JsDate.MinFromTime(time);
        seconds = JsDate.SecFromTime(time);
        milliseconds = JsDate.MsFromTime(time);
    }

    /// <summary>
    /// The JS time value of a date-like value accepted by d3-dsv's formatter (<see cref="JsDate"/>,
    /// <see cref="DateTime"/>, <see cref="DateTimeOffset"/>), as <see cref="JsDate"/> defines it; false for anything else.
    /// </summary>
    internal static bool TryGetTime(object? value, out double time)
    {
        switch (value)
        {
            case JsDate date: time = date.GetTime(); return true;
            case DateTime dt: time = JsDate.TimeFromDateTime(dt); return true;
            case DateTimeOffset dto: time = JsDate.TimeFromDateTimeOffset(dto); return true;
            default: time = double.NaN; return false;
        }
    }

    // DateTime.MinValue / MaxValue as JS time values.
    internal static readonly double MinTime = (DateTime.MinValue.Ticks - DateTime.UnixEpoch.Ticks) / TimeSpan.TicksPerMillisecond;
    internal static readonly double MaxTime = (DateTime.MaxValue.Ticks - DateTime.UnixEpoch.Ticks) / TimeSpan.TicksPerMillisecond;

    /// <summary>
    /// Converts a local wall-clock time value (in <see cref="JsDate.LocalTimeZone"/>) to UTC as V8 does
    /// (<see cref="JsDate.Utc"/>): a repeated wall time (DST end) maps to its earlier occurrence, and a skipped wall time
    /// (DST start) is interpreted with the offset in effect before the transition.
    /// </summary>
    internal static double LocalToUtc(double local) => JsDate.Utc(local);

    /// <summary>
    /// <c>new Date(s).getTime()</c> for a string <paramref name="s"/> that matches the d3 autoType date pattern
    /// (<c>[±YY]YYYY[-MM[-DD]][THH:MM[:SS[.MMM]][Z|±HH:MM]]</c>), following V8's ES5 ISO date parser: date-only forms
    /// are UTC, date-time forms without an offset are local time, 24:00 means the end of the day, out-of-range days
    /// roll over into the next month (e.g. 02-30), and out-of-range fields give NaN (Invalid Date).
    /// Returns NaN also for the forms that V8 hands to its legacy (non-ISO) parser: the year -000000 (see the d3-dsv
    /// port report).
    /// </summary>
    internal static double ParseIso(string s)
    {
        int p = 0;
        long year;
        int Num(int length)
        {
            int v = 0;
            for (int k = 0; k < length; k++) v = v * 10 + (s[p++] - '0');
            return v;
        }

        if (s[0] == '+' || s[0] == '-')
        {
            int sign = s[p++] == '-' ? -1 : 1;
            year = Num(6);
            if (sign < 0 && year == 0) return double.NaN; // V8: falls back to the legacy parser
            year *= sign;
        }
        else
        {
            year = Num(4);
        }

        int month = 1, day = 1;
        if (p < s.Length && s[p] == '-')
        {
            p++;
            month = Num(2);
            if (month < 1 || month > 12) return double.NaN;
            if (p < s.Length && s[p] == '-')
            {
                p++;
                day = Num(2);
                if (day < 1 || day > 31) return double.NaN;
            }
        }

        bool hasTime = false, hasTz = false;
        int hour = 0, minute = 0, second = 0, millisecond = 0, tzMinutes = 0;
        if (p < s.Length && s[p] == 'T')
        {
            hasTime = true;
            p++;
            hour = Num(2);
            if (hour > 24) return double.NaN;
            bool hourIs24 = hour == 24;
            p++; // ':'
            minute = Num(2);
            if (minute > 59 || (hourIs24 && minute > 0)) return double.NaN;
            if (p < s.Length && s[p] == ':')
            {
                p++;
                second = Num(2);
                if (second > 59 || (hourIs24 && second > 0)) return double.NaN;
                if (p < s.Length && s[p] == '.')
                {
                    p++;
                    millisecond = Num(3);
                    if (hourIs24 && millisecond > 0) return double.NaN;
                }
            }
            if (p < s.Length && s[p] == 'Z')
            {
                p++;
                hasTz = true;
            }
            else if (p < s.Length && (s[p] == '+' || s[p] == '-'))
            {
                int sign = s[p++] == '+' ? 1 : -1;
                int tzHour = Num(2);
                if (tzHour > 23) return double.NaN;
                p++; // ':'
                int tzMinute = Num(2);
                if (tzMinute > 59) return double.NaN;
                hasTz = true;
                tzMinutes = sign * (tzHour * 60 + tzMinute);
            }
        }

        double date = JsDate.MakeDate(JsDate.MakeDay(year, month - 1, day), JsDate.MakeTime(hour, minute, second, millisecond));
        double time;
        if (hasTz) time = date - tzMinutes * 60000.0;
        else if (!hasTime) time = date; // date-only forms are UTC
        else time = LocalToUtc(date); // date-time forms are local
        return JsDate.TimeClip(time);
    }

    /// <summary>A JS time value as a UTC <see cref="DateTime"/>, or null if NaN or outside the DateTime range.</summary>
    internal static DateTime? ToDateTime(double time) => JsDate.DateTimeFromTimeOrNull(time);

    /// <summary>The autoType date pattern (ECMAScript semantics: <c>\d</c> is ASCII only).</summary>
    internal static readonly Regex AutoTypeDate = new(
        @"^([-+]\d{2})?\d{4}(-\d{2}(-\d{2})?)?(T\d{2}:\d{2}(:\d{2}(\.\d{3})?)?(Z|[-+]\d{2}:\d{2})?)?$",
        RegexOptions.ECMAScript | RegexOptions.CultureInvariant);
}
