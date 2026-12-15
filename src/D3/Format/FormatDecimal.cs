// Port of d3-format/src/formatDecimal.js
using System.Text;

namespace D3Net;

/// <summary>The "d" format type and <c>formatDecimalParts</c>.</summary>
internal static class FormatDecimal
{
    /// <summary>
    /// <c>formatDecimal(x)</c>: rounds x (JS <c>Math.round</c>) and returns its integer digits. For |x| ≥ 1e21 the JS
    /// code uses <c>x.toLocaleString("en").replace(/,/g, "")</c>; see <see cref="ToLocaleStringEnNoCommas"/>.
    /// </summary>
    public static string Invoke(double x)
    {
        return Math.Abs(x = Js.Round(x)) >= 1e21
            ? ToLocaleStringEnNoCommas(x)
            : Js.NumberToString(x);
    }

    /// <summary>
    /// Exactly what V8 (ICU, locale "en") returns for <c>x.toLocaleString("en").replace(/,/g, "")</c> when
    /// |x| ≥ 1e21 (or x is ±Infinity / NaN): ICU formats the shortest round-trip decimal digits of x (the same digits
    /// as <c>String(x)</c>) padded with zeros to the integer length — e.g. 2**70 → "1180591620717411300000" — and
    /// renders Infinity as "∞" (U+221E). Verified against node 24 (V8 / ICU).
    /// </summary>
    internal static string ToLocaleStringEnNoCommas(double x)
    {
        if (double.IsNaN(x)) return "NaN";
        string sign = x < 0 || Js.IsNegativeZero(x) ? "-" : "";
        if (double.IsInfinity(x)) return sign + (char)0x221E;
        x = Math.Abs(x);
        if (x < 1e21) return sign + Js.ToFixed(x, 0); // not reached from formatDecimal (only |x| ≥ 1e21)
        string e = Js.ToExponential(x); // shortest digits: d[.ddd]e+N
        int i = e.IndexOf('e', StringComparison.Ordinal);
        string coefficient = e.Substring(0, i);
        string digits = coefficient.Length > 1 ? coefficient[0] + coefficient.Substring(2) : coefficient;
        int exponent = (int)Js.ToNumber(e.Substring(i + 1));
        var sb = new StringBuilder(sign, exponent + 2);
        sb.Append(digits);
        sb.Append('0', exponent + 1 - digits.Length);
        return sb.ToString();
    }

    /// <summary>
    /// Computes the decimal coefficient and exponent of the specified number x with significant digits p, where x is
    /// positive and p is in [1, 21] or undefined (null; 0 also counts as undefined, as in JS <c>p ? … : …</c>).
    /// For example, Parts(1.23) returns ("123", 0). Returns null for NaN, ±Infinity and ±0.
    /// </summary>
    public static (string Coefficient, double Exponent)? Parts(double x, int? p = null)
    {
        if (!Js.IsFinite(x) || x == 0) return null; // NaN, ±Infinity, ±0
        string s = p is int pp && pp != 0 ? Js.ToExponential(x, pp - 1) : Js.ToExponential(x);
        int i = s.IndexOf('e', StringComparison.Ordinal);
        string coefficient = s.Substring(0, i);

        // The string returned by toExponential either has the form \d\.\d+e[-+]\d+
        // (e.g., 1.2e+3) or the form \de[-+]\d+ (e.g., 1e+3).
        return (
            coefficient.Length > 1 ? coefficient[0] + coefficient.Substring(2) : coefficient,
            Js.ToNumber(s.Substring(i + 1))
        );
    }
}
