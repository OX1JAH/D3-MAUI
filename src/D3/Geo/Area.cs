// Port of d3-geo/src/area.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// The spherical area stream of area.js. JS keeps its state in module globals (<c>areaRingSum</c>, <c>areaSum</c>,
/// <c>lambda00</c>…, and the mutable <c>areaStream</c> object, shared with bounds.js); here each computation uses its
/// own instance, with identical arithmetic.
/// </summary>
internal sealed class GeoAreaStream : GeoStreamObject
{
    internal Adder AreaRingSum = new();

    internal Adder AreaSum = new();
    private double _lambda00 = double.NaN,
        _phi00 = double.NaN,
        _lambda0 = double.NaN,
        _cosPhi0 = double.NaN,
        _sinPhi0 = double.NaN;

    private readonly Action _areaRingStart, _areaRingEnd;
    private readonly GeoPointFunction _areaPointFirst, _areaPoint;

    internal GeoAreaStream()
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
            AreaRingSum = new Adder();
            LineStart = _areaRingStart;
            LineEnd = _areaRingEnd;
        };
        PolygonEnd = () =>
        {
            var areaRing = AreaRingSum.ValueOf();
            AreaSum.Add(areaRing < 0 ? Tau + areaRing : areaRing);
            LineStart = LineEnd = GeoNoop.Noop;
            Point = GeoNoop.NoopPoint;
        };
        Sphere = () => AreaSum.Add(Tau);
    }

    private void AreaRingStart() => Point = _areaPointFirst;

    private void AreaRingEnd() => AreaPoint(_lambda00, _phi00);

    private void AreaPointFirst(double lambda, double phi, double z = double.NaN)
    {
        Point = _areaPoint;
        _lambda00 = lambda; _phi00 = phi;
        lambda *= Radians; phi *= Radians;
        _lambda0 = lambda; _cosPhi0 = Cos(phi = phi / 2 + QuarterPi); _sinPhi0 = Sin(phi);
    }

    private void AreaPoint(double lambda, double phi, double z = double.NaN)
    {
        lambda *= Radians; phi *= Radians;
        phi = phi / 2 + QuarterPi; // half the angular distance from south pole

        // Spherical excess E for a spherical triangle with vertices: south pole,
        // previous point, current point.  Uses a formula derived from Cagnoli’s
        // theorem.  See Todhunter, Spherical Trig. (1871), Sec. 103, Eq. (2).
        double dLambda = lambda - _lambda0,
            sdLambda = dLambda >= 0 ? 1 : -1,
            adLambda = sdLambda * dLambda,
            cosPhi = Cos(phi),
            sinPhi = Sin(phi),
            k = _sinPhi0 * sinPhi,
            u = _cosPhi0 * cosPhi + k * Cos(adLambda),
            v = k * sdLambda * Sin(adLambda);
        AreaRingSum.Add(Atan2(v, u));

        // Advance the previous points.
        _lambda0 = lambda; _cosPhi0 = cosPhi; _sinPhi0 = sinPhi;
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns the spherical area of the specified GeoJSON object in steradians. This is the spherical equivalent of
    /// <see cref="GeoPath.Area(GeoObject)"/>.
    /// </summary>
    public static double GeoArea(GeoObject? @object)
    {
        var areaStream = new GeoAreaStream { AreaSum = new Adder() };
        GeoStreamImpl.Stream(@object, areaStream);
        return areaStream.AreaSum.ValueOf() * 2;
    }
}
