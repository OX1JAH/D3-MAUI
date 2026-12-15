// Port of d3-geo/src/projection/azimuthal.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoAzimuthal
{
    internal static Func<double, double, double[]> AzimuthalRaw(Func<double, double> scale) =>
        (x, y) =>
        {
            double cx = Cos(x),
                cy = Cos(y),
                k = scale(cx * cy);
            if (k == double.PositiveInfinity) return [2, 0];
            return
            [
                k * cy * Sin(x),
                k * Sin(y)
            ];
        };

    internal static Func<double, double, double[]?> AzimuthalInvert(Func<double, double> angle) =>
        (x, y) =>
        {
            double z = Sqrt(x * x + y * y),
                c = angle(z),
                sc = Sin(c),
                cc = Cos(c);
            return
            [
                Atan2(x * sc, z * cc),
                Asin(Js.Truthy(z) ? y * sc / z : z)
            ];
        };
}
