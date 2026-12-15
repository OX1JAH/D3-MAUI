// Port of d3-format/src/formatRounded.js
namespace D3Net;

/// <summary>The "r" format type: rounds to p significant digits in fixed-point notation.</summary>
internal static class FormatRounded
{
    public static string Invoke(double x, int p)
    {
        var d = FormatDecimal.Parts(x, p);
        if (d is not { } parts) return Js.NumberToString(x);
        string coefficient = parts.Coefficient;
        int exponent = (int)parts.Exponent;
        return exponent < 0 ? "0." + new string('0', -exponent - 1) + coefficient
            : coefficient.Length > exponent + 1 ? coefficient.Substring(0, exponent + 1) + "." + coefficient.Substring(exponent + 1)
            : coefficient + new string('0', exponent - coefficient.Length + 1);
    }
}
