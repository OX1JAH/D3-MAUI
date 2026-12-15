// Port of d3-interpolate/src/color.js
namespace D3Net;

/// <summary>
/// color.js: the per-channel interpolators shared by the color space interpolators (linear, gamma-corrected
/// exponential, and shortest-path hue), with the "use the other end when one end is NaN" rule.
/// </summary>
internal static class InterpolateColor
{
    private static Func<double, double> Linear(double a, double d)
    {
        return t => a + t * d;
    }

    private static Func<double, double> Exponential(double a, double b, double y)
    {
        a = Js.Pow(a, y); b = Js.Pow(b, y) - a; y = 1 / y;
        return t => Js.Pow(a + t * b, y);
    }

    public static Func<double, double> Hue(double a, double b)
    {
        var d = b - a;
        return InterpolateValue.Truthy(d)
            ? Linear(a, d > 180 || d < -180 ? d - 360 * Js.Round(d / 360) : d)
            : InterpolateConstant.Constant(double.IsNaN(a) ? b : a);
    }

    public static Func<double, double, Func<double, double>> Gamma(double y)
    {
        return y == 1 ? Nogamma : (a, b) =>
            InterpolateValue.Truthy(b - a) ? Exponential(a, b, y) : InterpolateConstant.Constant(double.IsNaN(a) ? b : a);
    }

    public static Func<double, double> Nogamma(double a, double b)
    {
        var d = b - a;
        return InterpolateValue.Truthy(d) ? Linear(a, d) : InterpolateConstant.Constant(double.IsNaN(a) ? b : a);
    }

    /// <summary>
    /// The color specifier coercion of d3-color's converters (<c>colorRgb(x)</c> etc.): a <see cref="Color"/> as is,
    /// a string parsed, null (undefined) and anything else stringified like JS <c>x + ""</c> and parsed.
    /// </summary>
    public static Color? ToColor(object? x) => x switch
    {
        Color c => c,
        string s => D3.Color(s),
        null => null,
        _ => D3.Color(InterpolateValue.ToStr(x)),
    };
}
