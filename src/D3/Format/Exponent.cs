// Port of d3-format/src/exponent.js
namespace D3Net;

/// <summary>The decimal exponent of a number (e.g. 1234 → 3), NaN for 0, ±Infinity and NaN.</summary>
internal static class FormatExponent
{
    public static double Invoke(double x)
    {
        var d = FormatDecimal.Parts(Math.Abs(x));
        return d is { } parts ? parts.Exponent : double.NaN;
    }
}
