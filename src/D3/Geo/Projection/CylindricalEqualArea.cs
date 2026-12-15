// Port of d3-geo/src/projection/cylindricalEqualArea.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoCylindricalEqualArea
{
    internal static GeoRawProjection CylindricalEqualAreaRaw(double phi0)
    {
        var cosPhi0 = Cos(phi0);

        double[] forward(double lambda, double phi) => [lambda * cosPhi0, Sin(phi) / cosPhi0];

        double[] invert(double x, double y) => [x / cosPhi0, Asin(y * cosPhi0)];

        return new GeoRawProjection(forward, invert);
    }
}
