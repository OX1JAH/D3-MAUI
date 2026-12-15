// Port of d3-geo/src/path/measure.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// The planar length stream of path/measure.js. JS uses one module-level stream with module-level accumulators;
/// here each <see cref="GeoPath.Measure(GeoObject)"/> call uses a fresh instance, with identical arithmetic.
/// </summary>
internal sealed class GeoPathMeasureStream : GeoStreamObject
{
    private Adder _lengthSum = new();
    private bool _lengthRing;
    private double _x00 = double.NaN,
        _y00 = double.NaN,
        _x0 = double.NaN,
        _y0 = double.NaN;
    private readonly GeoPointFunction _lengthPointFirst, _lengthPoint;

    internal GeoPathMeasureStream()
    {
        _lengthPointFirst = LengthPointFirst;
        _lengthPoint = LengthPoint;
        Point = GeoNoop.NoopPoint;
        LineStart = () => Point = _lengthPointFirst;
        LineEnd = () =>
        {
            if (_lengthRing) LengthPoint(_x00, _y00);
            Point = GeoNoop.NoopPoint;
        };
        PolygonStart = () => _lengthRing = true;
        PolygonEnd = () => _lengthRing = false;
    }

    internal double Result()
    {
        var length = _lengthSum.ValueOf();
        _lengthSum = new Adder();
        return length;
    }

    private void LengthPointFirst(double x, double y, double z = double.NaN)
    {
        Point = _lengthPoint;
        _x00 = _x0 = x; _y00 = _y0 = y;
    }

    private void LengthPoint(double x, double y, double z = double.NaN)
    {
        _x0 -= x; _y0 -= y;
        _lengthSum.Add(Sqrt(_x0 * _x0 + _y0 * _y0));
        _x0 = x; _y0 = y;
    }
}
