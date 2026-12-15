// Port of d3-time-format/src/defaultLocale.js
namespace D3Net;

/// <summary>Holds the default time format locale (the JS module-level <c>locale</c>, <c>timeFormat</c>, <c>timeParse</c>, <c>utcFormat</c> and <c>utcParse</c>).</summary>
internal static class TimeFormatDefaultLocaleState
{
    private static TimeFormatLocale? locale;

    /// <summary>The definition the default locale starts with (U.S. English), as in JS.</summary>
    internal static TimeFormatLocaleDefinition EnUs() => new()
    {
        DateTime = "%x, %X",
        Date = "%-m/%-d/%Y",
        Time = "%-I:%M:%S %p",
        Periods = ["AM", "PM"],
        Days = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
        ShortDays = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"],
        Months = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"],
        ShortMonths = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"],
    };

    /// <summary>The current default locale; initialized to U.S. English on first use.</summary>
    public static TimeFormatLocale Locale
    {
        get
        {
            var l = Volatile.Read(ref locale);
            if (l is null)
            {
                l = new TimeFormatLocale(EnUs());
                l = Interlocked.CompareExchange(ref locale, l, null) ?? l;
            }
            return l;
        }
        set => Volatile.Write(ref locale, value);
    }
}

public static partial class D3
{
    /// <summary>
    /// Equivalent to <see cref="TimeFormatLocale(TimeFormatLocaleDefinition)"/>, except it also redefines
    /// <see cref="TimeFormat(string)"/>, <see cref="TimeParse(string)"/>, <see cref="UtcFormat(string)"/> and
    /// <see cref="UtcParse(string)"/> to the new locale's format, parse, utcFormat and utcParse. If you do not set a
    /// default locale, it defaults to U.S. English.
    /// </summary>
    public static D3Net.TimeFormatLocale TimeFormatDefaultLocale(TimeFormatLocaleDefinition definition)
    {
        var locale = new D3Net.TimeFormatLocale(definition);
        TimeFormatDefaultLocaleState.Locale = locale;
        return locale;
    }

    /// <summary>
    /// An alias for <c>locale.Format</c> on the default locale: returns a new formatter for the given string
    /// specifier, which formats dates in local time (<see cref="JsDate.LocalTimeZone"/>).
    /// </summary>
    public static TimeFormatter TimeFormat(string? specifier) => TimeFormatDefaultLocaleState.Locale.Format(specifier);

    /// <summary>
    /// An alias for <c>locale.Parse</c> on the default locale: returns a new parser for the given string specifier,
    /// which parses strings as local time (unless they contain a %Z offset).
    /// </summary>
    public static TimeParser TimeParse(string? specifier) => TimeFormatDefaultLocaleState.Locale.Parse(specifier);

    /// <summary>An alias for <c>locale.UtcFormat</c> on the default locale: formats dates in UTC.</summary>
    public static TimeFormatter UtcFormat(string? specifier) => TimeFormatDefaultLocaleState.Locale.UtcFormat(specifier);

    /// <summary>An alias for <c>locale.UtcParse</c> on the default locale: parses strings as UTC.</summary>
    public static TimeParser UtcParse(string? specifier) => TimeFormatDefaultLocaleState.Locale.UtcParse(specifier);
}
