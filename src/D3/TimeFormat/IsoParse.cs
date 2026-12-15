// Port of d3-time-format/src/isoParse.js
namespace D3Net;

internal static class TimeFormatIsoParse
{
    // function parseIsoNative(string) { var date = new Date(string); return isNaN(date) ? null : date; }
    internal static JsDate? ParseIsoNative(string? str)
    {
        // new Date(undefined) is an Invalid Date.
        var date = new JsDate(str is null ? double.NaN : JsDateParser.Parse(str));
        return double.IsNaN(date) ? null : date;
    }

    // var parseIso = +new Date("2000-01-01T00:00:00.000Z") ? parseIsoNative : utcParse(isoSpecifier);
    // V8 parses that string (and so does JsDateParser), so parseIso is parseIsoNative.
}

public static partial class D3
{
    /// <summary>
    /// The full ISO 8601 UTC time parser: JS <c>new Date(string)</c>, returning null for an Invalid Date. Returns the
    /// instant as a <c>Kind == Utc</c> <see cref="DateTime"/>; null also when the date lies outside years 1–9999 (use
    /// <see cref="IsoParseJs(string)"/> for those). Strings are parsed as V8 does: the ECMAScript Date Time String
    /// Format (date-only forms as UTC, date-time forms without an offset as local time in
    /// <see cref="JsDate.LocalTimeZone"/>), and otherwise V8's legacy date parser (e.g. "Jan 5 2000 10:00 GMT+0100").
    /// </summary>
    public static DateTime? IsoParse(string? str) => TimeFormatIsoParse.ParseIsoNative(str)?.ToDateTimeOrNull();

    /// <summary>As <see cref="IsoParse(string)"/>, returning exactly the JS result: a <see cref="JsDate"/>, or null.</summary>
    public static JsDate? IsoParseJs(string? str) => TimeFormatIsoParse.ParseIsoNative(str);
}
