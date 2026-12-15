// Port of d3-time-format/src/isoFormat.js
namespace D3Net;

internal static class TimeFormatIso
{
    /// <summary>The ISO 8601 specifier, <c>isoSpecifier</c> (exported by isoFormat.js, not by index.js).</summary>
    internal const string IsoSpecifier = "%Y-%m-%dT%H:%M:%S.%LZ";

    // var formatIso = Date.prototype.toISOString ? formatIsoNative : utcFormat(isoSpecifier);
    // Date.prototype.toISOString always exists (JsDate.ToISOString), so this is formatIsoNative.
    internal static string FormatIsoNative(JsDate date) => date.ToISOString();
}

public static partial class D3
{
    /// <summary>
    /// The full ISO 8601 UTC time formatter: <c>date.toISOString()</c>, e.g. "2011-12-31T23:59:59.000Z" (years outside
    /// 0–9999 as ±YYYYYY). Where available, this method uses Date.toISOString, as in JS; the equivalent specifier is
    /// "%Y-%m-%dT%H:%M:%S.%LZ". Throws <see cref="ArgumentOutOfRangeException"/> "Invalid time value" (JS
    /// RangeError) for an Invalid Date.
    /// </summary>
    public static string IsoFormat(JsDate date)
    {
        ArgumentNullException.ThrowIfNull(date);
        return TimeFormatIso.FormatIsoNative(date);
    }

    /// <summary>As <see cref="IsoFormat(JsDate)"/>, for a <see cref="DateTime"/> (see <see cref="JsDate"/> for how its Kind is read).</summary>
    public static string IsoFormat(DateTime date) => TimeFormatIso.FormatIsoNative(new JsDate(date));

    /// <summary>As <see cref="IsoFormat(JsDate)"/>, for a <see cref="DateTimeOffset"/>.</summary>
    public static string IsoFormat(DateTimeOffset date) => TimeFormatIso.FormatIsoNative(new JsDate(date));

    /// <summary>
    /// As <see cref="IsoFormat(JsDate)"/>, for a time value (milliseconds since the epoch), i.e.
    /// <c>isoFormat(new Date(value))</c>. (JS isoFormat requires a Date object.)
    /// </summary>
    public static string IsoFormat(double date) => TimeFormatIso.FormatIsoNative(new JsDate(date));
}
