// Port of d3-geo/src/path/centroid.js
using static D3Net.GeoMath;

namespace D3Net;

// TODO Enforce positive area for exterior, negative area for interior?

/// <summary>
/// The planar centroid stream of path/centroid.js. JS uses one module-level stream with module-level accumulators;
/// here each <see cref="GeoPath.Centroid(GeoObject)"/> call uses a fresh instance, with identical arithmetic.
/// </summary>
internal sealed class GeoPathCentroidStream : GeoStreamObject
{
    private double _X0 = 0,
        _Y0 = 0,
        _Z0 = 0,
        _X1 = 0,
        _Y1 = 0,
        _Z1 = 0,
        _X2 = 0,
        _Y2 = 0,
        _Z2 = 0,
        _x00 = double.NaN,
        _y00 = double.NaN,
        _x0 = double.NaN,
        _y0 = double.NaN;

    private readonly GeoPointFunction _centroidPoint, _centroidPointFirstLine, _centroidPointLine, _centroidPointFirstRing, _centroidPointRing;
    private readonly Action _centroidLineStart, _centroidLineEnd, _centroidRingStart, _centroidRingEnd;

    internal GeoPathCentroidStream()
    {
        _centroidPoint = CentroidPoint;
        _centroidPointFirstLine = CentroidPointFirstLine;
        _centroidPointLine = CentroidPointLine;
        _centroidPointFirstRing = CentroidPointFirstRing;
        _centroidPointRing = CentroidPointRing;
        _centroidLineStart = CentroidLineStart;
        _centroidLineEnd = CentroidLineEnd;
        _centroidRingStart = CentroidRingStart;
        _centroidRingEnd = CentroidRingEnd;

        Point = _centroidPoint;
        LineStart = _centroidLineStart;
        LineEnd = _centroidLineEnd;
        PolygonStart = () =>
        {
            LineStart = _centroidRingStart;
            LineEnd = _centroidRingEnd;
        };
        PolygonEnd = () =>
        {
            Point = _centroidPoint;
            LineStart = _centroidLineStart;
            LineEnd = _centroidLineEnd;
        };
    }

    internal double[] Result()
    {
        double[] centroid = Js.Truthy(_Z2) ? [_X2 / _Z2, _Y2 / _Z2]
            : Js.Truthy(_Z1) ? [_X1 / _Z1, _Y1 / _Z1]
            : Js.Truthy(_Z0) ? [_X0 / _Z0, _Y0 / _Z0]
            : [double.NaN, double.NaN];
        _X0 = _Y0 = _Z0 =
        _X1 = _Y1 = _Z1 =
        _X2 = _Y2 = _Z2 = 0;
        return centroid;
    }

    private void CentroidPoint(double x, double y, double z = double.NaN)
    {
        _X0 += x;
        _Y0 += y;
        ++_Z0;
    }

    private void CentroidLineStart() => Point = _centroidPointFirstLine;

    private void CentroidPointFirstLine(double x, double y, double z = double.NaN)
    {
        Point = _centroidPointLine;
        CentroidPoint(_x0 = x, _y0 = y);
    }

    private void CentroidPointLine(double x, double y, double _ = double.NaN)
    {
        double dx = x - _x0, dy = y - _y0, z = Sqrt(dx * dx + dy * dy);
        _X1 += z * (_x0 + x) / 2;
        _Y1 += z * (_y0 + y) / 2;
        _Z1 += z;
        CentroidPoint(_x0 = x, _y0 = y);
    }

    private void CentroidLineEnd() => Point = _centroidPoint;

    private void CentroidRingStart() => Point = _centroidPointFirstRing;

    private void CentroidRingEnd() => CentroidPointRing(_x00, _y00);

    private void CentroidPointFirstRing(double x, double y, double z = double.NaN)
    {
        Point = _centroidPointRing;
        CentroidPoint(_x00 = _x0 = x, _y00 = _y0 = y);
    }

    private void CentroidPointRing(double x, double y, double _ = double.NaN)
    {
        double dx = x - _x0,
            dy = y - _y0,
            z = Sqrt(dx * dx + dy * dy);

        _X1 += z * (_x0 + x) / 2;
        _Y1 += z * (_y0 + y) / 2;
        _Z1 += z;

        z = _y0 * x - _x0 * y;
        _X2 += z * (_x0 + x);
        _Y2 += z * (_y0 + y);
        _Z2 += z * 3;
        CentroidPoint(_x0 = x, _y0 = y);
    }
}
