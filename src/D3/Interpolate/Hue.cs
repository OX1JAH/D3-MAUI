// Port of d3-interpolate/src/hue.js
namespace D3Net;

internal static class InterpolateHueHelpers
{
    public static Func<double, double> Hue(double a, double b)
    {
        var i = InterpolateColor.Hue(a, b);
        return t =>
        {
            var x = i(t);
            return x - 360 * Math.Floor(x / 360);
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two hue angles a and b (degrees) along the shortest path; the result is
    /// normalized to [0, 360). If one end is NaN the other is used. (JS <c>d3.interpolateHue(a, b)</c>.)
    /// </summary>
    public static Func<double, double> InterpolateHue(double a, double b) => InterpolateHueHelpers.Hue(a, b);

    /// <summary>
    /// JS <c>d3.interpolateHue(a, b)</c> with runtime-typed ends coerced like JS unary plus (a C# null is JS
    /// undefined, i.e. NaN).
    /// </summary>
    public static Func<double, double> InterpolateHue(object? a, object? b) =>
        InterpolateHueHelpers.Hue(InterpolateValue.ToNumber(a), InterpolateValue.ToNumber(b));
}
