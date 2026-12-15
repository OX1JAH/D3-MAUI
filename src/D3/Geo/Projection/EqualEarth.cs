// Port of d3-geo/src/projection/equalEarth.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoEqualEarth
{
    private const double A1 = 1.340264,
        A2 = -0.081106,
        A3 = 0.000893,
        A4 = 0.003796;
    private static readonly double M = Sqrt(3) / 2;
    private const int Iterations = 12;

    private static double[] Forward(double lambda, double phi)
    {
        double l = Asin(M * Sin(phi)), l2 = l * l, l6 = l2 * l2 * l2;
        return
        [
            lambda * Cos(l) / (M * (A1 + 3 * A2 * l2 + l6 * (7 * A3 + 9 * A4 * l2))),
            l * (A1 + A2 * l2 + l6 * (A3 + A4 * l2))
        ];
    }

    private static double[] Invert(double x, double y)
    {
        double l = y, l2 = l * l, l6 = l2 * l2 * l2;
        double delta, fy, fpy;
        for (int i = 0; i < Iterations; ++i)
        {
            fy = l * (A1 + A2 * l2 + l6 * (A3 + A4 * l2)) - y;
            fpy = A1 + 3 * A2 * l2 + l6 * (7 * A3 + 9 * A4 * l2);
            l -= delta = fy / fpy; l2 = l * l; l6 = l2 * l2 * l2;
            if (Abs(delta) < Epsilon2) break;
        }
        return
        [
            M * x * (A1 + 3 * A2 * l2 + l6 * (7 * A3 + 9 * A4 * l2)) / Cos(l),
            Asin(Sin(l) / M)
        ];
    }

    internal static readonly GeoRawProjection Raw = new(Forward, Invert);
}

public static partial class D3
{
    /// <summary>The raw Equal Earth projection, by Bojan Šavrič et al., 2018.</summary>
    public static GeoRawProjection GeoEqualEarthRaw => D3Net.GeoEqualEarth.Raw;

    /// <summary>The Equal Earth projection, an equal-area projection, by Bojan Šavrič et al., 2018.</summary>
    public static D3Net.GeoProjection GeoEqualEarth() =>
        GeoProjection(GeoEqualEarthRaw)
            .Scale(177.158);
}
