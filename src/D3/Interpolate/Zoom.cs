// Port of d3-interpolate/src/zoom.js
namespace D3Net;

/// <summary>
/// A zoom interpolator factory: JS <c>d3.interpolateZoom</c> and the result of its <c>.rho(rho)</c>. Call it
/// directly (<c>D3.InterpolateZoom(p0, p1)</c>) or through <c>Invoke</c>; <c>Rho(rho)</c> is an extension method
/// (<see cref="InterpolatorFactoryExtensions"/>). Each view is <c>[cx, cy, width]</c>.
/// </summary>
public delegate ZoomInterpolator ZoomInterpolatorFactory(IReadOnlyList<double> p0, IReadOnlyList<double> p1);

/// <summary>
/// The interpolator returned by <see cref="D3.InterpolateZoom"/>: a function t → <c>[cx, cy, width]</c>
/// (<see cref="Invoke"/>, a new array per call) that also carries the recommended transition
/// <see cref="Duration"/> in milliseconds (JS <c>i.duration</c>).
/// </summary>
public sealed class ZoomInterpolator
{
    private readonly Func<double, double[]> i;

    internal ZoomInterpolator(Func<double, double[]> i, double duration)
    {
        this.i = i;
        Duration = duration;
    }

    /// <summary>The recommended duration of the zoom transition in milliseconds (JS <c>i.duration</c>; writable as in JS).</summary>
    public double Duration { get; set; }

    /// <summary>Returns the view <c>[cx, cy, width]</c> at t (JS <c>i(t)</c>).</summary>
    public double[] Invoke(double t) => i(t);

    /// <summary>The interpolator as a plain function.</summary>
    public static implicit operator Func<double, double[]>(ZoomInterpolator interpolator) => interpolator.i;
}

internal static class InterpolateZoomHelpers
{
    private const double epsilon2 = 1e-12;
    private const double SQRT2 = 1.4142135623730951; // Math.SQRT2

    private static double cosh(double x)
    {
        return ((x = Js.Exp(x)) + 1 / x) / 2;
    }

    private static double sinh(double x)
    {
        return ((x = Js.Exp(x)) - 1 / x) / 2;
    }

    private static double tanh(double x)
    {
        return ((x = Js.Exp(2 * x)) - 1) / (x + 1);
    }

    public static readonly ZoomInterpolatorFactory Default = ZoomRho(SQRT2, 2, 4);

    private static double At(IReadOnlyList<double> p, int i) => i < p.Count ? p[i] : double.NaN;

    public static ZoomInterpolatorFactory ZoomRho(double rho, double rho2, double rho4)
    {
        // p0 = [ux0, uy0, w0]
        // p1 = [ux1, uy1, w1]
        ZoomInterpolator zoom(IReadOnlyList<double> p0, IReadOnlyList<double> p1)
        {
            double ux0 = At(p0, 0), uy0 = At(p0, 1), w0 = At(p0, 2),
                ux1 = At(p1, 0), uy1 = At(p1, 1), w1 = At(p1, 2),
                dx = ux1 - ux0,
                dy = uy1 - uy0,
                d2 = dx * dx + dy * dy,
                S;
            Func<double, double[]> i;

            // Special case for u0 ≅ u1.
            if (d2 < epsilon2)
            {
                S = Js.Log(w1 / w0) / rho;
                var s0 = S;
                i = t => [
                    ux0 + t * dx,
                    uy0 + t * dy,
                    w0 * Js.Exp(rho * t * s0)
                ];
            }

            // General case.
            else
            {
                double d1 = Math.Sqrt(d2),
                    b0 = (w1 * w1 - w0 * w0 + rho4 * d2) / (2 * w0 * rho2 * d1),
                    b1 = (w1 * w1 - w0 * w0 - rho4 * d2) / (2 * w1 * rho2 * d1),
                    r0 = Js.Log(Math.Sqrt(b0 * b0 + 1) - b0),
                    r1 = Js.Log(Math.Sqrt(b1 * b1 + 1) - b1);
                S = (r1 - r0) / rho;
                var s1 = S;
                i = t =>
                {
                    double s = t * s1,
                        coshr0 = cosh(r0),
                        u = w0 / (rho2 * d1) * (coshr0 * tanh(rho * s + r0) - sinh(r0));
                    return [
                        ux0 + u * dx,
                        uy0 + u * dy,
                        w0 * coshr0 / cosh(rho * s + r0)
                    ];
                };
            }

            return new ZoomInterpolator(i, Math.Abs(S) * 1000 * rho / SQRT2);
        }

        return zoom;
    }

    // zoom.rho = function(_) { var _1 = Math.max(1e-3, +_), _2 = _1 * _1, _4 = _2 * _2; return zoomRho(_1, _2, _4); };
    public static ZoomInterpolatorFactory Rho(double _)
    {
        double _1 = Js.Max(1e-3, _), _2 = _1 * _1, _4 = _2 * _2;
        return ZoomRho(_1, _2, _4);
    }
}

public static partial class InterpolatorFactoryExtensions
{
    /// <summary>
    /// Returns a new zoom interpolator factory using the specified curvature rho (clamped below to 0.001; the
    /// default is √2). Values near 0 give an almost linear interpolation. (JS <c>interpolateZoom.rho(rho)</c>.)
    /// </summary>
    public static ZoomInterpolatorFactory Rho(this ZoomInterpolatorFactory zoom, double rho) =>
        InterpolateZoomHelpers.Rho(rho);

    /// <summary>JS <c>interpolateZoom.rho(rho)</c> with a runtime-typed rho coerced like JS unary plus.</summary>
    public static ZoomInterpolatorFactory Rho(this ZoomInterpolatorFactory zoom, object? rho) =>
        InterpolateZoomHelpers.Rho(InterpolateValue.ToNumber(rho));
}

public static partial class D3
{
    /// <summary>
    /// The zoom interpolator factory (JS <c>d3.interpolateZoom</c>, after van Wijk and Nuij, "Smooth and efficient
    /// zooming and panning", rho = √2): <c>D3.InterpolateZoom(p0, p1)</c> with views <c>[cx, cy, width]</c> returns a
    /// <see cref="ZoomInterpolator"/> (call <c>Invoke(t)</c>; read <c>Duration</c>);
    /// <c>D3.InterpolateZoom.Rho(rho)</c> returns a factory with another curvature.
    /// </summary>
    public static ZoomInterpolatorFactory InterpolateZoom => InterpolateZoomHelpers.Default;
}
