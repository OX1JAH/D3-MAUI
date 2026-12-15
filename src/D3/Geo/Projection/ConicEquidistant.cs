// Port of d3-geo/src/projection/conicEquidistant.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoConicEquidistant
{
    internal static GeoRawProjection ConicEquidistantRaw(double y0, double y1)
    {
        double cy0 = Cos(y0),
            n = y0 == y1 ? Sin(y0) : (cy0 - Cos(y1)) / (y1 - y0),
            g = cy0 / n + y0;

        if (Abs(n) < Epsilon) return GeoEquirectangular.Raw;

        double[] project(double x, double y)
        {
            double gy = g - y, nx = n * x;
            return [gy * Sin(nx), g - gy * Cos(nx)];
        }

        double[] invert(double x, double y)
        {
            double gy = g - y,
                l = Atan2(x, Abs(gy)) * Sign(gy);
            if (gy * n < 0)
                l -= Pi * Sign(x) * Sign(gy);
            return [l / n, g - Sign(n) * Sqrt(x * x + gy * gy)];
        }

        return new GeoRawProjection(project, invert);
    }
}

public static partial class D3
{
    /// <summary>The raw conic equidistant projection for the given standard parallels φ0 and φ1 in radians.</summary>
    public static GeoRawProjection GeoConicEquidistantRaw(double phi0, double phi1) => D3Net.GeoConicEquidistant.ConicEquidistantRaw(phi0, phi1);

    /// <summary>The conic equidistant projection.</summary>
    public static GeoConicProjection GeoConicEquidistant() =>
        new GeoConicProjection(D3Net.GeoConicEquidistant.ConicEquidistantRaw)
            .Scale(131.154)
            .Center([0, 13.9389]);
}
