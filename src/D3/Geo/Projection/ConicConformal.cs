// Port of d3-geo/src/projection/conicConformal.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoConicConformal
{
    private static double Tany(double y) => Tan((HalfPi + y) / 2);

    internal static GeoRawProjection ConicConformalRaw(double y0, double y1)
    {
        double cy0 = Cos(y0),
            n = y0 == y1 ? Sin(y0) : Log(cy0 / Cos(y1)) / Log(Tany(y1) / Tany(y0)),
            f = cy0 * Pow(Tany(y0), n) / n;

        if (!Js.Truthy(n)) return GeoMercator.Raw;

        double[] project(double x, double y)
        {
            if (f > 0) { if (y < -HalfPi + Epsilon) y = -HalfPi + Epsilon; }
            else { if (y > HalfPi - Epsilon) y = HalfPi - Epsilon; }
            var r = f / Pow(Tany(y), n);
            return [r * Sin(n * x), f - r * Cos(n * x)];
        }

        double[] invert(double x, double y)
        {
            double fy = f - y, r = Sign(n) * Sqrt(x * x + fy * fy),
                l = Atan2(x, Abs(fy)) * Sign(fy);
            if (fy * n < 0)
                l -= Pi * Sign(x) * Sign(fy);
            return [l / n, 2 * Atan(Pow(f / r, 1 / n)) - HalfPi];
        }

        return new GeoRawProjection(project, invert);
    }
}

public static partial class D3
{
    /// <summary>The raw conic conformal projection for the given standard parallels φ0 and φ1 in radians.</summary>
    public static GeoRawProjection GeoConicConformalRaw(double phi0, double phi1) => D3Net.GeoConicConformal.ConicConformalRaw(phi0, phi1);

    /// <summary>The conic conformal projection. The parallels default to [30°, 30°] resulting in flat top.</summary>
    public static GeoConicProjection GeoConicConformal() =>
        new GeoConicProjection(D3Net.GeoConicConformal.ConicConformalRaw)
            .Scale(109.5)
            .Parallels([30, 30]);
}
