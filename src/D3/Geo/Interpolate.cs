// Port of d3-geo/src/interpolate.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// An interpolator returned by <see cref="D3.GeoInterpolate"/>: given t in [0, 1], returns the point along the great
/// arc between the two points. Also exposes <see cref="Distance"/> (JS <c>interpolate.distance</c>).
/// </summary>
public sealed class GeoInterpolator
{
    private readonly Func<double, double[]> _interpolate;

    internal GeoInterpolator(Func<double, double[]> interpolate, double distance)
    {
        _interpolate = interpolate;
        Distance = distance;
    }

    /// <summary>Returns the interpolated point [longitude, latitude] in degrees for parameter t.</summary>
    public double[] Invoke(double t) => _interpolate(t);

    /// <summary>The great-arc distance between the two points in radians.</summary>
    public double Distance { get; }

    /// <summary>The interpolator as a function.</summary>
    public static implicit operator Func<double, double[]>(GeoInterpolator interpolator) => interpolator._interpolate;
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator function given two points a and b. Each point must be specified as a two-element array
    /// [longitude, latitude] in degrees. The returned interpolator function takes a single argument t, where t is a
    /// number ranging from 0 to 1; a value of 0 returns the point a, while a value of 1 returns the point b.
    /// Intermediate values interpolate from a to b along the great arc that passes through both a and b.
    /// </summary>
    public static GeoInterpolator GeoInterpolate(double[] a, double[] b)
    {
        double x0 = a[0] * Radians,
            y0 = a[1] * Radians,
            x1 = b[0] * Radians,
            y1 = b[1] * Radians,
            cy0 = Cos(y0),
            sy0 = Sin(y0),
            cy1 = Cos(y1),
            sy1 = Sin(y1),
            kx0 = cy0 * Cos(x0),
            ky0 = cy0 * Sin(x0),
            kx1 = cy1 * Cos(x1),
            ky1 = cy1 * Sin(x1),
            d = 2 * Asin(Sqrt(Haversin(y1 - y0) + cy0 * cy1 * Haversin(x1 - x0))),
            k = Sin(d);

        Func<double, double[]> interpolate = Js.Truthy(d)
            ? t =>
            {
                double B = Sin(t *= d) / k,
                    A = Sin(d - t) / k,
                    x = A * kx0 + B * kx1,
                    y = A * ky0 + B * ky1,
                    z = A * sy0 + B * sy1;
                return
                [
                    Atan2(y, x) * Degrees,
                    Atan2(z, Sqrt(x * x + y * y)) * Degrees
                ];
            }
            : _ => [x0 * Degrees, y0 * Degrees];

        return new GeoInterpolator(interpolate, d);
    }
}
