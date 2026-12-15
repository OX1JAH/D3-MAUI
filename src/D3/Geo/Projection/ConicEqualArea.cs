// Port of d3-geo/src/projection/conicEqualArea.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoConicEqualArea
{
    internal static GeoRawProjection ConicEqualAreaRaw(double y0, double y1)
    {
        double sy0 = Sin(y0), n = (sy0 + Sin(y1)) / 2;

        // Are the parallels symmetrical around the Equator?
        if (Abs(n) < Epsilon) return GeoCylindricalEqualArea.CylindricalEqualAreaRaw(y0);

        double c = 1 + sy0 * (2 * n - sy0), r0 = Sqrt(c) / n;

        double[] project(double x, double y)
        {
            var r = Sqrt(c - 2 * n * Sin(y)) / n;
            return [r * Sin(x *= n), r0 - r * Cos(x)];
        }

        double[] invert(double x, double y)
        {
            double r0y = r0 - y,
                l = Atan2(x, Abs(r0y)) * Sign(r0y);
            if (r0y * n < 0)
                l -= Pi * Sign(x) * Sign(r0y);
            return [l / n, Asin((c - (x * x + r0y * r0y) * n * n) / (2 * n))];
        }

        return new GeoRawProjection(project, invert);
    }
}

public static partial class D3
{
    /// <summary>The raw Albers’ equal-area conic projection for the given standard parallels φ0 and φ1 in radians.</summary>
    public static GeoRawProjection GeoConicEqualAreaRaw(double phi0, double phi1) => D3Net.GeoConicEqualArea.ConicEqualAreaRaw(phi0, phi1);

    /// <summary>The Albers’ equal-area conic projection.</summary>
    public static GeoConicProjection GeoConicEqualArea() =>
        new GeoConicProjection(D3Net.GeoConicEqualArea.ConicEqualAreaRaw)
            .Scale(155.424)
            .Center([0, 33.6442]);
}
