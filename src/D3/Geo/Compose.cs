// Port of d3-geo/src/compose.js
namespace D3Net;

internal static class GeoCompose
{
    internal static GeoRawProjection Compose(GeoRawProjection a, GeoRawProjection b)
    {
        double[] compose(double x, double y)
        {
            var p = a.Invoke(x, y);
            return b.Invoke(p[0], p[1]);
        }

        if (a.HasInvert && b.HasInvert)
            return new GeoRawProjection(compose, (x, y) =>
            {
                var p = b.Invert(x, y);
                return p != null ? a.Invert(p[0], p[1]) : null;
            });

        return new GeoRawProjection(compose);
    }
}
