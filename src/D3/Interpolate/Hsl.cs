// Port of d3-interpolate/src/hsl.js
namespace D3Net;

internal static class InterpolateHslHelpers
{
    public static Func<object?, object?, Func<double, string>> Hsl(Func<double, double, Func<double, double>> hue)
    {
        return (start0, end0) =>
        {
            Hsl start = D3.Hsl(InterpolateColor.ToColor(start0)), end = D3.Hsl(InterpolateColor.ToColor(end0));
            var h = hue(start.H, end.H);
            var s = InterpolateColor.Nogamma(start.S, end.S);
            var l = InterpolateColor.Nogamma(start.L, end.L);
            var opacity = InterpolateColor.Nogamma(start.Opacity, end.Opacity);
            return t =>
            {
                start.H = h(t);
                start.S = s(t);
                start.L = l(t);
                start.Opacity = opacity(t);
                return start + "";
            };
        };
    }

    public static readonly Func<object?, object?, Func<double, string>> Default = Hsl(InterpolateColor.Hue);
    public static readonly Func<object?, object?, Func<double, string>> Long = Hsl(InterpolateColor.Nogamma);
}

public static partial class D3
{
    /// <summary>
    /// Returns an HSL color space interpolator between the colors a and b (strings or <see cref="D3Net.Color"/>
    /// objects) using the shortest hue path; the interpolator returns RGB strings. If a channel of one end is NaN
    /// (undefined), the other end's value is used. (JS <c>d3.interpolateHsl(a, b)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateHsl(object? a, object? b) => InterpolateHslHelpers.Default(a, b);

    /// <summary>
    /// Like <see cref="InterpolateHsl"/>, but does not use the shortest path between hues.
    /// (JS <c>d3.interpolateHslLong(a, b)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateHslLong(object? a, object? b) => InterpolateHslHelpers.Long(a, b);
}
