// Port of d3-geo/src/length.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// The great-arc length computation of length.js. JS keeps its state in module globals; here each call uses its own
/// instance, with identical arithmetic.
/// </summary>
internal sealed class GeoLengthCalc
{
    private Adder _lengthSum = new();
    private double _lambda0 = double.NaN, _sinPhi0 = double.NaN, _cosPhi0 = double.NaN;

    private readonly GeoStreamObject _lengthStream = new();
    private readonly GeoPointFunction _lengthPointFirst, _lengthPoint;
    private readonly Action _lengthLineEnd;

    internal GeoLengthCalc()
    {
        _lengthPointFirst = LengthPointFirst;
        _lengthPoint = LengthPoint;
        _lengthLineEnd = LengthLineEnd;
        _lengthStream.Sphere = GeoNoop.Noop;
        _lengthStream.Point = GeoNoop.NoopPoint;
        _lengthStream.LineStart = LengthLineStart;
        _lengthStream.LineEnd = GeoNoop.Noop;
        _lengthStream.PolygonStart = GeoNoop.Noop;
        _lengthStream.PolygonEnd = GeoNoop.Noop;
    }

    private void LengthLineStart()
    {
        _lengthStream.Point = _lengthPointFirst;
        _lengthStream.LineEnd = _lengthLineEnd;
    }

    private void LengthLineEnd()
    {
        _lengthStream.Point = GeoNoop.NoopPoint;
        _lengthStream.LineEnd = GeoNoop.Noop;
    }

    private void LengthPointFirst(double lambda, double phi, double z = double.NaN)
    {
        lambda *= Radians; phi *= Radians;
        _lambda0 = lambda; _sinPhi0 = Sin(phi); _cosPhi0 = Cos(phi);
        _lengthStream.Point = _lengthPoint;
    }

    private void LengthPoint(double lambda, double phi, double _ = double.NaN)
    {
        lambda *= Radians; phi *= Radians;
        double sinPhi = Sin(phi),
            cosPhi = Cos(phi),
            delta = Abs(lambda - _lambda0),
            cosDelta = Cos(delta),
            sinDelta = Sin(delta),
            x = cosPhi * sinDelta,
            y = _cosPhi0 * sinPhi - _sinPhi0 * cosPhi * cosDelta,
            z = _sinPhi0 * sinPhi + _cosPhi0 * cosPhi * cosDelta;
        _lengthSum.Add(Atan2(Sqrt(x * x + y * y), z));
        _lambda0 = lambda; _sinPhi0 = sinPhi; _cosPhi0 = cosPhi;
    }

    internal double Length(GeoObject? @object)
    {
        _lengthSum = new Adder();
        GeoStreamImpl.Stream(@object, _lengthStream);
        return _lengthSum.ValueOf();
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns the great-arc length of the specified GeoJSON object in radians. For polygons, returns the perimeter of
    /// the exterior ring plus that of any interior rings. This is the spherical equivalent of <see cref="GeoPath.Measure(GeoObject)"/>.
    /// </summary>
    public static double GeoLength(GeoObject? @object) => new GeoLengthCalc().Length(@object);
}
