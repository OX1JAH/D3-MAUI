// Port of d3-format/src/formatPrefixAuto.js
namespace D3Net;

/// <summary>The "s" format type: SI-prefix notation with p significant digits.</summary>
internal static class FormatPrefixAuto
{
    /// <summary>
    /// The JS module-level <c>prefixExponent</c> (null = undefined), written by <see cref="Invoke"/> and read by the
    /// format function right after. Thread-static so concurrent formatting on different threads cannot interfere;
    /// on any single thread it behaves exactly like the JS global (including keeping a stale value).
    /// </summary>
    [ThreadStatic]
    internal static double? PrefixExponent;

    public static string Invoke(double x, int p)
    {
        var d = FormatDecimal.Parts(x, p);
        if (d is not { } parts)
        {
            PrefixExponent = null;
            return Js.ToPrecision(x, p);
        }
        string coefficient = parts.Coefficient;
        double exponent = parts.Exponent;
        double prefixExponent = Js.Max(-8, Js.Min(8, Math.Floor(exponent / 3))) * 3;
        PrefixExponent = prefixExponent;
        int i = (int)(exponent - prefixExponent + 1),
            n = coefficient.Length;
        return i == n ? coefficient
            : i > n ? coefficient + new string('0', i - n)
            : i > 0 ? coefficient.Substring(0, i) + "." + coefficient.Substring(i)
            : "0." + new string('0', -i) + FormatDecimal.Parts(x, Math.Max(0, p + i - 1))!.Value.Coefficient; // less than 1y!
    }
}
