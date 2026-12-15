// Port of d3-interpolate/src/cubehelix.js
namespace D3Net;

/// <summary>
/// A Cubehelix color interpolator factory using the shortest hue path: JS <c>d3.interpolateCubehelix</c> and the
/// result of its <c>.gamma(y)</c>. Call it directly or through <c>Invoke</c>; <c>Gamma(y)</c> is an extension
/// method. The interpolator returns RGB strings.
/// </summary>
public delegate Func<double, string> CubehelixInterpolatorFactory(object? a, object? b);

/// <summary>
/// A Cubehelix color interpolator factory that does not use the shortest hue path: JS
/// <c>d3.interpolateCubehelixLong</c> and the result of its <c>.gamma(y)</c>.
/// </summary>
public delegate Func<double, string> CubehelixLongInterpolatorFactory(object? a, object? b);

internal static class InterpolateCubehelixHelpers
{
    public static readonly CubehelixInterpolatorFactory Default = new(Cubehelix(InterpolateColor.Hue, 1));
    public static readonly CubehelixLongInterpolatorFactory Long = new(Cubehelix(InterpolateColor.Nogamma, 1));

    // function cubehelix(hue) { return (function cubehelixGamma(y) { … })(1); }
    public static Func<object?, object?, Func<double, string>> Cubehelix(Func<double, double, Func<double, double>> hue, double y)
    {
        return (start0, end0) =>
        {
            Cubehelix start = D3.Cubehelix(InterpolateColor.ToColor(start0)), end = D3.Cubehelix(InterpolateColor.ToColor(end0));
            var h = hue(start.H, end.H);
            var s = InterpolateColor.Nogamma(start.S, end.S);
            var l = InterpolateColor.Nogamma(start.L, end.L);
            var opacity = InterpolateColor.Nogamma(start.Opacity, end.Opacity);
            return t =>
            {
                start.H = h(t);
                start.S = s(t);
                start.L = l(Js.Pow(t, y));
                start.Opacity = opacity(t);
                return start + "";
            };
        };
    }
}

public static partial class InterpolatorFactoryExtensions
{
    /// <summary>
    /// Returns a new Cubehelix interpolator factory using the specified gamma (applied to lightness via
    /// <c>t ** gamma</c>). (JS <c>interpolateCubehelix.gamma(gamma)</c>.)
    /// </summary>
    public static CubehelixInterpolatorFactory Gamma(this CubehelixInterpolatorFactory cubehelix, double gamma) =>
        new(InterpolateCubehelixHelpers.Cubehelix(InterpolateColor.Hue, gamma));

    /// <summary>JS <c>interpolateCubehelix.gamma(gamma)</c> with a runtime-typed gamma coerced like JS unary plus.</summary>
    public static CubehelixInterpolatorFactory Gamma(this CubehelixInterpolatorFactory cubehelix, object? gamma) =>
        cubehelix.Gamma(InterpolateValue.ToNumber(gamma));

    /// <summary>
    /// Returns a new long-path Cubehelix interpolator factory using the specified gamma.
    /// (JS <c>interpolateCubehelixLong.gamma(gamma)</c>.)
    /// </summary>
    public static CubehelixLongInterpolatorFactory Gamma(this CubehelixLongInterpolatorFactory cubehelix, double gamma) =>
        new(InterpolateCubehelixHelpers.Cubehelix(InterpolateColor.Nogamma, gamma));

    /// <summary>JS <c>interpolateCubehelixLong.gamma(gamma)</c> with a runtime-typed gamma coerced like JS unary plus.</summary>
    public static CubehelixLongInterpolatorFactory Gamma(this CubehelixLongInterpolatorFactory cubehelix, object? gamma) =>
        cubehelix.Gamma(InterpolateValue.ToNumber(gamma));
}

public static partial class D3
{
    /// <summary>
    /// The Cubehelix color space interpolator factory (JS <c>d3.interpolateCubehelix</c>, gamma 1, shortest hue
    /// path): <c>D3.InterpolateCubehelix(a, b)</c> returns an interpolator returning RGB strings;
    /// <c>D3.InterpolateCubehelix.Gamma(y)</c> returns a gamma-corrected factory. If a channel of one end is NaN
    /// (undefined), the other end's value is used.
    /// </summary>
    public static CubehelixInterpolatorFactory InterpolateCubehelix => InterpolateCubehelixHelpers.Default;

    /// <summary>
    /// Like <see cref="InterpolateCubehelix"/>, but does not use the shortest path between hues.
    /// (JS <c>d3.interpolateCubehelixLong</c>.)
    /// </summary>
    public static CubehelixLongInterpolatorFactory InterpolateCubehelixLong => InterpolateCubehelixHelpers.Long;
}
