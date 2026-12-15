// Port of d3-geo/src/cartesian.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>3D Cartesian vector helpers of d3-geo/src/cartesian.js.</summary>
internal static class GeoCartesian
{
    internal static double[] Spherical(double[] cartesian) =>
        [Atan2(cartesian[1], cartesian[0]), Asin(cartesian[2])];

    internal static double[] Cartesian(double[] spherical)
    {
        double lambda = spherical[0], phi = spherical[1], cosPhi = Cos(phi);
        return [cosPhi * Cos(lambda), cosPhi * Sin(lambda), Sin(phi)];
    }

    internal static double CartesianDot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

    internal static double[] CartesianCross(double[] a, double[] b) =>
        [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];

    // TODO return a
    internal static void CartesianAddInPlace(double[] a, double[] b)
    {
        a[0] += b[0]; a[1] += b[1]; a[2] += b[2];
    }

    internal static double[] CartesianScale(double[] vector, double k) => [vector[0] * k, vector[1] * k, vector[2] * k];

    // TODO return d
    internal static void CartesianNormalizeInPlace(double[] d)
    {
        var l = Sqrt(d[0] * d[0] + d[1] * d[1] + d[2] * d[2]);
        d[0] /= l; d[1] /= l; d[2] /= l;
    }
}
