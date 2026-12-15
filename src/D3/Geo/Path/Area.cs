// Port of d3-geo/src/path/area.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// The planar area stream of path/area.js. JS uses one module-level stream object with module-level accumulators;
/// here each <see cref="GeoPath.Area(GeoObject)"/> call uses a fresh instance, with identical arithmetic.
/// </summary>
internal sealed class GeoPathAreaStream : GeoStreamObject
{
    private Adder _areaSum = new(),
        _areaRingSum = new();
    private double _x00 = double.NaN,
        _y00 = double.NaN,
        _x0 = double.NaN,
        _y0 = double.NaN;
    private readonly Action _areaRingStart, _areaRingEnd;
    private readonly GeoPointFunction _areaPointFirst, _areaPoint;

    internal GeoPathAreaStream()
    {
        _areaRingStart = AreaRingStart;
        _areaRingEnd = AreaRingEnd;
        _areaPointFirst = AreaPointFirst;
        _areaPoint = AreaPoint;
        Point = GeoNoop.NoopPoint;
        LineStart = GeoNoop.Noop;
        LineEnd = GeoNoop.Noop;
        PolygonStart = () =>
        {
            LineStart = _areaRingStart;
            LineEnd = _areaRingEnd;
        };
        PolygonEnd = () =>
        {
            LineStart = LineEnd = GeoNoop.Noop;
            Point = GeoNoop.NoopPoint;
            _areaSum.Add(Abs(_areaRingSum.ValueOf()));
            _areaRingSum = new Adder();
        };
    }

    internal double Result()
    {
        var area = _areaSum.ValueOf() / 2;
        _areaSum = new Adder();
        return area;
    }

    private void AreaRingStart() => Point = _areaPointFirst;

    private void AreaPointFirst(double x, double y, double z = double.NaN)
    {
        Point = _areaPoint;
        _x00 = _x0 = x; _y00 = _y0 = y;
    }

    private void AreaPoint(double x, double y, double z = double.NaN)
    {
        _areaRingSum.Add(_y0 * x - _x0 * y);
        _x0 = x; _y0 = y;
    }

    private void AreaRingEnd() => AreaPoint(_x00, _y00);
}
