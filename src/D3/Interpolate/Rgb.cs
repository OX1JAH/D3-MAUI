// Port of d3-interpolate/src/rgb.js
namespace D3Net;

/// <summary>
/// An RGB color interpolator factory: JS <c>d3.interpolateRgb</c> and the result of its <c>.gamma(y)</c>.
/// Call it directly (<c>D3.InterpolateRgb(a, b)</c>) or through <c>Invoke</c>; <c>Gamma(y)</c> is an extension
/// method (<see cref="InterpolatorFactoryExtensions"/>). The ends are color specifier strings or
/// <see cref="Color"/> objects (anything else is stringified like JS and parsed); the interpolator returns the
/// RGB string of the color (<c>rgb(…)</c> or <c>rgba(…)</c>).
/// </summary>
public delegate Func<double, string> RgbInterpolatorFactory(object? a, object? b);

internal static class InterpolateRgbHelpers
{
    public static readonly RgbInterpolatorFactory Default = RgbGamma(1);

    public static RgbInterpolatorFactory RgbGamma(double y)
    {
        var color = InterpolateColor.Gamma(y);

        Func<double, string> rgb(object? start0, object? end0)
        {
            Rgb start = D3.Rgb(InterpolateColor.ToColor(start0)), end = D3.Rgb(InterpolateColor.ToColor(end0));
            var r = color(start.R, end.R);
            var g = color(start.G, end.G);
            var b = color(start.B, end.B);
            var opacity = InterpolateColor.Nogamma(start.Opacity, end.Opacity);
            return t =>
            {
                start.R = r(t);
                start.G = g(t);
                start.B = b(t);
                start.Opacity = opacity(t);
                return start + "";
            };
        }

        return rgb;
    }

    private static Func<IReadOnlyList<object?>, Func<double, string>> RgbSpline(Func<IReadOnlyList<double>, Func<double, double>> spline)
    {
        return colors =>
        {
            int n = colors.Count, i;
            var r0 = new double[n];
            var g0 = new double[n];
            var b0 = new double[n];
            Rgb? color = null;
            for (i = 0; i < n; ++i)
            {
                color = D3.Rgb(InterpolateColor.ToColor(colors[i]));
                r0[i] = Or0(color.R);
                g0[i] = Or0(color.G);
                b0[i] = Or0(color.B);
            }
            var r = spline(r0);
            var g = spline(g0);
            var b = spline(b0);
            if (color is null) throw new InvalidOperationException("Cannot set properties of undefined (setting 'opacity')");
            var last = color;
            last.Opacity = 1;
            return t =>
            {
                last.R = r(t);
                last.G = g(t);
                last.B = b(t);
                return last + "";
            };
        };
    }

    // JS x || 0
    private static double Or0(double x) => InterpolateValue.Truthy(x) ? x : 0;

    public static readonly Func<IReadOnlyList<object?>, Func<double, string>> RgbBasis = RgbSpline(InterpolateBasisHelpers.Basis);
    public static readonly Func<IReadOnlyList<object?>, Func<double, string>> RgbBasisClosed = RgbSpline(InterpolateBasisClosedHelpers.BasisClosed);
}

/// <summary>
/// The extra members of the callable interpolator exports: JS <c>interpolateRgb.gamma</c>,
/// <c>interpolateCubehelix.gamma</c>, <c>interpolateCubehelixLong.gamma</c> and <c>interpolateZoom.rho</c>.
/// </summary>
public static partial class InterpolatorFactoryExtensions
{
    /// <summary>
    /// Returns a new RGB color interpolator factory using the specified gamma (default 1). Gamma correction applies
    /// to the red, green and blue channels (opacity is always interpolated linearly).
    /// (JS <c>interpolateRgb.gamma(gamma)</c>.)
    /// </summary>
    public static RgbInterpolatorFactory Gamma(this RgbInterpolatorFactory rgb, double gamma) =>
        InterpolateRgbHelpers.RgbGamma(gamma);

    /// <summary>JS <c>interpolateRgb.gamma(gamma)</c> with a runtime-typed gamma coerced like JS unary plus.</summary>
    public static RgbInterpolatorFactory Gamma(this RgbInterpolatorFactory rgb, object? gamma) =>
        InterpolateRgbHelpers.RgbGamma(InterpolateValue.ToNumber(gamma));
}

public static partial class D3
{
    /// <summary>
    /// The RGB color space interpolator factory (JS <c>d3.interpolateRgb</c>, gamma 1):
    /// <c>D3.InterpolateRgb(a, b)</c> returns an interpolator between the colors a and b (strings or
    /// <see cref="D3Net.Color"/> objects) returning RGB strings; <c>D3.InterpolateRgb.Gamma(y)</c> returns a
    /// gamma-corrected factory. If a channel of one end is NaN (undefined), the other end's value is used.
    /// </summary>
    public static RgbInterpolatorFactory InterpolateRgb => InterpolateRgbHelpers.Default;

    /// <summary>
    /// Returns a uniform nonrational B-spline interpolator through the specified colors (strings or
    /// <see cref="D3Net.Color"/> objects), in RGB; NaN channels count as 0 and the opacity is always 1.
    /// (JS <c>d3.interpolateRgbBasis(colors)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateRgbBasis(IReadOnlyList<object?> colors) =>
        InterpolateRgbHelpers.RgbBasis(colors);

    /// <summary>
    /// Like <see cref="InterpolateRgbBasis"/>, but cyclical: the control points wrap around.
    /// (JS <c>d3.interpolateRgbBasisClosed(colors)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateRgbBasisClosed(IReadOnlyList<object?> colors) =>
        InterpolateRgbHelpers.RgbBasisClosed(colors);
}
