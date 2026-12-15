// JS-semantics helpers (no D3 source file): String(value), ToBoolean and String.prototype methods whose .NET
// counterparts behave differently (culture-sensitive comparison, index clamping, negative indexes, white space set).
// Mirrors ECMAScript 2024 §7.1.17 ToString, §7.1.2 ToBoolean, §22.1.3 (String.prototype).
using System.Collections;
using System.Globalization;
using System.Text;

namespace D3Net;

internal static partial class Js
{
    // ---------------------------------------------------------------------------------------------------------------
    // Conversions
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// JS <c>String(value)</c> for a runtime-typed value: <c>null</c> → "null" (JS null; JS undefined would be
    /// "undefined" — pass that string yourself if you need it); <c>string</c> as is; <c>bool</c> → "true"/"false";
    /// numeric primitives → <see cref="NumberToString"/> of their double value; <c>char</c> → one-character string;
    /// non-string <c>IEnumerable</c> (JS arrays) → elements converted the same way and joined with "," (null elements
    /// become "", as in <c>Array.prototype.join</c>); any other object → its <c>IFormattable</c>/<c>ToString()</c>
    /// with the invariant culture. NOTE: dates are not formatted like JS <c>Date.prototype.toString</c>; use the Time
    /// module's conventions for dates.
    /// </summary>
    public static string ToJsString(object? value) => value switch
    {
        null => "null",
        string s => s,
        double d => NumberToString(d),
        bool b => b ? "true" : "false",
        char c => c.ToString(),
        float or int or long or short or byte or sbyte or ushort or uint or ulong or decimal or Half
            or System.Numerics.BigInteger => NumberToString(ToNumber(value)),
        IEnumerable e => Join(e.Cast<object?>(), ","),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "",
    };

    /// <summary>JS <c>array.join(separator)</c>: each element through <see cref="ToJsString(object?)"/>, null elements as "".</summary>
    public static string Join(IEnumerable<object?> values, string separator = ",")
    {
        var sb = new StringBuilder();
        bool first = true;
        foreach (object? v in values)
        {
            if (!first) sb.Append(separator);
            first = false;
            if (v is not null) sb.Append(ToJsString(v));
        }
        return sb.ToString();
    }

    /// <summary>JS <c>array.join(separator)</c> for numbers: each through <see cref="NumberToString"/>.</summary>
    public static string Join(IEnumerable<double> values, string separator = ",") =>
        string.Join(separator, values.Select(NumberToString));

    /// <summary>
    /// JS ToBoolean (<c>!!value</c>, <c>if (value)</c>): false for <c>null</c>, <c>false</c>, numeric 0, -0 and NaN,
    /// and the empty string; true for everything else (including "0", "false", empty collections and objects).
    /// </summary>
    public static bool Truthy(object? value) => value switch
    {
        null => false,
        bool b => b,
        string s => s.Length != 0,
        double d => Truthy(d),
        float f => Truthy(f),
        int i => i != 0,
        long l => l != 0,
        char => true,
        short or byte or sbyte or ushort or uint or ulong or decimal or Half => Truthy(ToNumber(value)),
        _ => true,
    };

    /// <summary>JS ToBoolean for a number: false for 0, -0 and NaN.</summary>
    public static bool Truthy(double value) => value != 0 && !double.IsNaN(value);

    /// <summary>JS ToBoolean for a string: false only for "".</summary>
    public static bool Truthy(string? value) => !string.IsNullOrEmpty(value);

    // ---------------------------------------------------------------------------------------------------------------
    // Comparison
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Ordering of JS string relational operators (<c>a &lt; b</c>): lexicographic by UTF-16 code unit. Returns -1, 0
    /// or 1. NEVER use <c>string.Compare</c>/<c>CompareTo</c> (culture-sensitive) where JS compares strings.
    /// </summary>
    public static int StringCompare(string a, string b)
    {
        int c = string.CompareOrdinal(a, b);
        return c < 0 ? -1 : c > 0 ? 1 : 0;
    }

    /// <summary>JS <c>a &lt; b</c> for strings (UTF-16 code unit order).</summary>
    public static bool StringLess(string a, string b) => string.CompareOrdinal(a, b) < 0;

    // ---------------------------------------------------------------------------------------------------------------
    // String.prototype methods
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>JS <c>s.charAt(index)</c>: the code unit at <paramref name="index"/> as a string, "" when out of range.</summary>
    public static string CharAt(string s, int index) =>
        index >= 0 && index < s.Length ? s[index].ToString() : "";

    /// <summary>JS <c>s.charCodeAt(index)</c>: the UTF-16 code unit at <paramref name="index"/>, or NaN when out of range.</summary>
    public static double CharCodeAt(string s, int index) =>
        index >= 0 && index < s.Length ? s[index] : double.NaN;

    /// <summary>JS <c>String.fromCharCode(...codes)</c>: each code goes through ToUint16.</summary>
    public static string FromCharCode(params ReadOnlySpan<double> codes)
    {
        var chars = new char[codes.Length];
        for (int i = 0; i < codes.Length; i++) chars[i] = (char)ToUint16(codes[i]);
        return new string(chars);
    }

    /// <summary>
    /// JS <c>s.slice(start, end)</c>: negative indexes count from the end (len + i, floored at 0); indexes are clamped to
    /// [0, len]; <paramref name="end"/> null means len; returns "" when start ≥ end.
    /// </summary>
    public static string Slice(string s, int start, int? end = null)
    {
        int len = s.Length;
        int from = RelativeIndex(start, len);
        int to = end is int e ? RelativeIndex(e, len) : len;
        return from < to ? s.Substring(from, to - from) : "";
    }

    /// <summary>
    /// JS <c>s.substring(start, end)</c>: negative indexes become 0, indexes are clamped to [0, len], and the two are
    /// swapped if start &gt; end. <paramref name="end"/> null means len.
    /// </summary>
    public static string Substring(string s, int start, int? end = null)
    {
        int len = s.Length;
        int a = System.Math.Clamp(start, 0, len);
        int b = end is int e ? System.Math.Clamp(e, 0, len) : len;
        int from = System.Math.Min(a, b), to = System.Math.Max(a, b);
        return s.Substring(from, to - from);
    }

    /// <summary>
    /// JS <c>s.substr(start, length)</c> (Annex B): negative start counts from the end; length null means "to the end";
    /// result is clamped to the string.
    /// </summary>
    public static string Substr(string s, int start, int? length = null)
    {
        int size = s.Length;
        int intStart = RelativeIndex(start, size);
        int intLength = length is int l ? System.Math.Clamp(l, 0, size) : size;
        int intEnd = System.Math.Min(intStart + intLength, size);
        return intStart < intEnd ? s.Substring(intStart, intEnd - intStart) : "";
    }

    private static int RelativeIndex(int i, int len) => i < 0 ? System.Math.Max(len + i, 0) : System.Math.Min(i, len);

    /// <summary>JS <c>s.indexOf(search, position)</c>: ordinal (code unit) search from position clamped to [0, len]; -1 if absent.</summary>
    public static int IndexOf(string s, string search, int position = 0)
    {
        int start = System.Math.Clamp(position, 0, s.Length);
        return s.IndexOf(search, start, StringComparison.Ordinal);
    }

    /// <summary>JS <c>s.indexOf(c)</c> for a single code unit.</summary>
    public static int IndexOf(string s, char search, int position = 0)
    {
        int start = System.Math.Clamp(position, 0, s.Length);
        return s.IndexOf(search, start);
    }

    /// <summary>
    /// JS <c>s.lastIndexOf(search, position)</c>: ordinal; the largest index k ≤ position (null = len, clamped to
    /// [0, len]) at which <paramref name="search"/> occurs; -1 if none.
    /// </summary>
    public static int LastIndexOf(string s, string search, int? position = null)
    {
        int len = s.Length, searchLen = search.Length;
        int start = System.Math.Clamp(position ?? len, 0, len);
        for (int k = System.Math.Min(start, len - searchLen); k >= 0; k--)
        {
            if (s.AsSpan(k, searchLen).SequenceEqual(search)) return k;
        }
        return -1;
    }

    /// <summary>JS <c>s.includes(search, position)</c> (ordinal).</summary>
    public static bool Includes(string s, string search, int position = 0) => IndexOf(s, search, position) >= 0;

    /// <summary>JS <c>s.startsWith(search, position)</c> (ordinal; position clamped to [0, len]).</summary>
    public static bool StartsWith(string s, string search, int position = 0)
    {
        int start = System.Math.Clamp(position, 0, s.Length);
        return s.AsSpan(start).StartsWith(search, StringComparison.Ordinal);
    }

    /// <summary>JS <c>s.endsWith(search, endPosition)</c> (ordinal; endPosition null = len, clamped to [0, len]).</summary>
    public static bool EndsWith(string s, string search, int? endPosition = null)
    {
        int end = System.Math.Clamp(endPosition ?? s.Length, 0, s.Length);
        return s.AsSpan(0, end).EndsWith(search, StringComparison.Ordinal);
    }

    /// <summary>
    /// JS <c>s.padStart(targetLength, padString)</c>: if s is shorter than <paramref name="targetLength"/>, prepends
    /// <paramref name="padString"/> repeated and truncated to fill; an empty pad string leaves s unchanged.
    /// </summary>
    public static string PadStart(string s, int targetLength, string padString = " ")
    {
        int fill = targetLength - s.Length;
        if (fill <= 0 || padString.Length == 0) return s;
        return MakeFiller(padString, fill) + s;
    }

    /// <summary>JS <c>s.padEnd(targetLength, padString)</c>: like <see cref="PadStart"/> but appends.</summary>
    public static string PadEnd(string s, int targetLength, string padString = " ")
    {
        int fill = targetLength - s.Length;
        if (fill <= 0 || padString.Length == 0) return s;
        return s + MakeFiller(padString, fill);
    }

    private static string MakeFiller(string pad, int fill)
    {
        var sb = new StringBuilder(fill);
        while (sb.Length < fill) sb.Append(pad);
        sb.Length = fill;
        return sb.ToString();
    }

    /// <summary>JS <c>s.repeat(count)</c>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">"Invalid count value: {count}" for negative counts (JS RangeError).</exception>
    public static string Repeat(string s, int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(null, "Invalid count value: " + count.ToString(CultureInfo.InvariantCulture));
        if (count == 0 || s.Length == 0) return "";
        var sb = new StringBuilder(s.Length * count);
        for (int i = 0; i < count; i++) sb.Append(s);
        return sb.ToString();
    }

    /// <summary>JS <c>s.trim()</c>: removes JS white space (see <see cref="IsWhiteSpace"/>) from both ends.</summary>
    public static string Trim(string s) => TrimEnd(TrimStart(s));

    /// <summary>JS <c>s.trimStart()</c>.</summary>
    public static string TrimStart(string s)
    {
        int i = 0;
        while (i < s.Length && IsWhiteSpace(s[i])) i++;
        return i == 0 ? s : s[i..];
    }

    /// <summary>JS <c>s.trimEnd()</c>.</summary>
    public static string TrimEnd(string s)
    {
        int i = s.Length;
        while (i > 0 && IsWhiteSpace(s[i - 1])) i--;
        return i == s.Length ? s : s[..i];
    }

    /// <summary>
    /// JS <c>s.toLowerCase()</c>: locale-independent; uses <c>ToLowerInvariant</c>, which agrees with JS for all
    /// characters except the few with context-sensitive or multi-character mappings (e.g. final sigma, U+0130).
    /// </summary>
    public static string ToLowerCase(string s) => s.ToLowerInvariant();

    /// <summary>
    /// JS <c>s.toUpperCase()</c>: locale-independent; uses <c>ToUpperInvariant</c>, which agrees with JS except for
    /// multi-character mappings (JS maps "ß" to "SS"; .NET leaves it unchanged).
    /// </summary>
    public static string ToUpperCase(string s) => s.ToUpperInvariant();

    /// <summary>
    /// JS <c>s.split(separator, limit)</c> with a string separator: ordinal; an empty separator splits into code units
    /// (<c>"".split("")</c> is []); otherwise <c>"".split(sep)</c> is [""]; at most <paramref name="limit"/> pieces
    /// (null = no limit, JS ToUint32(undefined) = 2^32 - 1).
    /// </summary>
    public static List<string> Split(string s, string separator, uint? limit = null)
    {
        uint lim = limit ?? uint.MaxValue;
        var result = new List<string>();
        if (lim == 0) return result;
        if (separator.Length == 0)
        {
            for (int i = 0; i < s.Length && result.Count < lim; i++) result.Add(s[i].ToString());
            return result;
        }
        if (s.Length == 0)
        {
            result.Add(s);
            return result;
        }
        int p = 0;
        while (true)
        {
            int q = s.IndexOf(separator, p, StringComparison.Ordinal);
            if (q < 0) break;
            result.Add(s.Substring(p, q - p));
            if (result.Count == lim) return result;
            p = q + separator.Length;
        }
        result.Add(s[p..]);
        return result;
    }
}
