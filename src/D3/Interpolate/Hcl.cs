// Port of d3-interpolate/src/hcl.js
namespace D3Net;

internal static class InterpolateHclHelpers
{
    public static Func<object?, object?, Func<double, string>> Hcl(Func<double, double, Func<double, double>> hue)
    {
        return (start0, end0) =>
        {
            Hcl start = D3.Hcl(InterpolateColor.ToColor(start0)), end = D3.Hcl(InterpolateColor.ToColor(end0));
            var h = hue(start.H, end.H);
            var c = InterpolateColor.Nogamma(start.C, end.C);
            var l = InterpolateColor.Nogamma(start.L, end.L);
            var opacity = InterpolateColor.Nogamma(start.Opacity, end.Opacity);
            return t =>
            {
                start.H = h(t);
                start.C = c(t);
                start.L = l(t);
                start.Opacity = opacity(t);
                return start + "";
            };
        };
    }

    public static readonly Func<object?, object?, Func<double, string>> Default = Hcl(InterpolateColor.Hue);
    public static readonly Func<object?, object?, Func<double, string>> Long = Hcl(InterpolateColor.Nogamma);
}

public static partial class D3
{
    /// <summary>
    /// Returns a CIELCh_ab color space interpolator between the colors a and b (strings or
    /// <see cref="D3Net.Color"/> objects) using the shortest hue path; the interpolator returns RGB strings. If a
    /// channel of one end is NaN (undefined), the other end's value is used. (JS <c>d3.interpolateHcl(a, b)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateHcl(object? a, object? b) => InterpolateHclHelpers.Default(a, b);

    /// <summary>
    /// Like <see cref="InterpolateHcl"/>, but does not use the shortest path between hues.
    /// (JS <c>d3.interpolateHclLong(a, b)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateHclLong(object? a, object? b) => InterpolateHclHelpers.Long(a, b);
}
