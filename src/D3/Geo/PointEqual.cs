// Port of d3-geo/src/pointEqual.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoPointEqual
{
    internal static bool PointEqual(double[] a, double[] b) => Abs(a[0] - b[0]) < Epsilon && Abs(a[1] - b[1]) < Epsilon;
}
