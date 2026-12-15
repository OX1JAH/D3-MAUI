// Port of d3-geo/src/path/bounds.js
namespace D3Net;

/// <summary>
/// The planar bounds stream of path/bounds.js (also used by projection/fit.js). JS uses one module-level stream;
/// here each call uses a fresh instance.
/// </summary>
internal sealed class GeoPathBoundsStream : GeoStreamObject
{
    private double _x0 = double.PositiveInfinity,
        _y0 = double.PositiveInfinity,
        _x1 = double.NegativeInfinity,
        _y1 = double.NegativeInfinity;

    internal GeoPathBoundsStream()
    {
        Point = BoundsPoint;
        LineStart = GeoNoop.Noop;
        LineEnd = GeoNoop.Noop;
        PolygonStart = GeoNoop.Noop;
        PolygonEnd = GeoNoop.Noop;
    }

    internal double[][] Result()
    {
        double[][] bounds = [[_x0, _y0], [_x1, _y1]];
        _x1 = _y1 = -(_y0 = _x0 = double.PositiveInfinity);
        return bounds;
    }

    private void BoundsPoint(double x, double y, double z = double.NaN)
    {
        if (x < _x0) _x0 = x;
        if (x > _x1) _x1 = x;
        if (y < _y0) _y0 = y;
        if (y > _y1) _y1 = y;
    }
}
