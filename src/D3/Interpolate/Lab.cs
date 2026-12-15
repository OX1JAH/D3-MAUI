// Port of d3-interpolate/src/lab.js
namespace D3Net;

internal static class InterpolateLabHelpers
{
    public static Func<double, string> Lab(object? start0, object? end0)
    {
        Lab start = D3.Lab(InterpolateColor.ToColor(start0)), end = D3.Lab(InterpolateColor.ToColor(end0));
        var l = InterpolateColor.Nogamma(start.L, end.L);
        var a = InterpolateColor.Nogamma(start.A, end.A);
        var b = InterpolateColor.Nogamma(start.B, end.B);
        var opacity = InterpolateColor.Nogamma(start.Opacity, end.Opacity);
        return t =>
        {
            start.L = l(t);
            start.A = a(t);
            start.B = b(t);
            start.Opacity = opacity(t);
            return start + "";
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns a CIELAB color space interpolator between the colors a and b (strings or <see cref="D3Net.Color"/>
    /// objects); the interpolator returns RGB strings. If a channel of one end is NaN (undefined), the other end's
    /// value is used. (JS <c>d3.interpolateLab(a, b)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateLab(object? a, object? b) => InterpolateLabHelpers.Lab(a, b);
}
