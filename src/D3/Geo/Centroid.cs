// Port of d3-geo/src/centroid.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// The spherical centroid computation of centroid.js. JS keeps its accumulators in module globals; here each call
/// uses its own instance, with identical arithmetic.
/// </summary>
internal sealed class GeoCentroidCalc
{
    private double _W0, _W1,
        _X0, _Y0, _Z0,
        _X1, _Y1, _Z1;
    private Adder _X2 = new(), _Y2 = new(), _Z2 = new();
    private double _lambda00 = double.NaN, _phi00 = double.NaN, // first point
        _x0 = double.NaN, _y0 = double.NaN, _z0 = double.NaN; // previous point

    private readonly GeoStreamObject _centroidStream = new();
    private readonly GeoPointFunction _centroidPoint, _centroidLinePointFirst, _centroidLinePoint, _centroidRingPointFirst, _centroidRingPoint;
    private readonly Action _centroidLineStart, _centroidLineEnd, _centroidRingStart, _centroidRingEnd;

    internal GeoCentroidCalc()
    {
        _centroidPoint = CentroidPoint;
        _centroidLinePointFirst = CentroidLinePointFirst;
        _centroidLinePoint = CentroidLinePoint;
        _centroidRingPointFirst = CentroidRingPointFirst;
        _centroidRingPoint = CentroidRingPoint;
        _centroidLineStart = CentroidLineStart;
        _centroidLineEnd = CentroidLineEnd;
        _centroidRingStart = CentroidRingStart;
        _centroidRingEnd = CentroidRingEnd;

        var centroidStream = _centroidStream;
        centroidStream.Sphere = GeoNoop.Noop;
        centroidStream.Point = _centroidPoint;
        centroidStream.LineStart = _centroidLineStart;
        centroidStream.LineEnd = _centroidLineEnd;
        centroidStream.PolygonStart = () =>
        {
            centroidStream.LineStart = _centroidRingStart;
            centroidStream.LineEnd = _centroidRingEnd;
        };
        centroidStream.PolygonEnd = () =>
        {
            centroidStream.LineStart = _centroidLineStart;
            centroidStream.LineEnd = _centroidLineEnd;
        };
    }

    // Arithmetic mean of Cartesian vectors.
    private void CentroidPoint(double lambda, double phi, double z = double.NaN)
    {
        lambda *= Radians; phi *= Radians;
        var cosPhi = Cos(phi);
        CentroidPointCartesian(cosPhi * Cos(lambda), cosPhi * Sin(lambda), Sin(phi));
    }

    private void CentroidPointCartesian(double x, double y, double z)
    {
        ++_W0;
        _X0 += (x - _X0) / _W0;
        _Y0 += (y - _Y0) / _W0;
        _Z0 += (z - _Z0) / _W0;
    }

    private void CentroidLineStart() => _centroidStream.Point = _centroidLinePointFirst;

    private void CentroidLinePointFirst(double lambda, double phi, double _ = double.NaN)
    {
        lambda *= Radians; phi *= Radians;
        var cosPhi = Cos(phi);
        _x0 = cosPhi * Cos(lambda);
        _y0 = cosPhi * Sin(lambda);
        _z0 = Sin(phi);
        _centroidStream.Point = _centroidLinePoint;
        CentroidPointCartesian(_x0, _y0, _z0);
    }

    private void CentroidLinePoint(double lambda, double phi, double _ = double.NaN)
    {
        lambda *= Radians; phi *= Radians;
        double cosPhi = Cos(phi),
            x = cosPhi * Cos(lambda),
            y = cosPhi * Sin(lambda),
            z = Sin(phi),
            w1 = _y0 * z - _z0 * y,
            w2 = _z0 * x - _x0 * z,
            w3 = _x0 * y - _y0 * x,
            w = Atan2(Sqrt(w1 * w1 + w2 * w2 + w3 * w3), _x0 * x + _y0 * y + _z0 * z);
        _W1 += w;
        _X1 += w * (_x0 + (_x0 = x));
        _Y1 += w * (_y0 + (_y0 = y));
        _Z1 += w * (_z0 + (_z0 = z));
        CentroidPointCartesian(_x0, _y0, _z0);
    }

    private void CentroidLineEnd() => _centroidStream.Point = _centroidPoint;

    // See J. E. Brock, The Inertia Tensor for a Spherical Triangle,
    // J. Applied Mechanics 42, 239 (1975).
    private void CentroidRingStart() => _centroidStream.Point = _centroidRingPointFirst;

    private void CentroidRingEnd()
    {
        CentroidRingPoint(_lambda00, _phi00);
        _centroidStream.Point = _centroidPoint;
    }

    private void CentroidRingPointFirst(double lambda, double phi, double _ = double.NaN)
    {
        _lambda00 = lambda; _phi00 = phi;
        lambda *= Radians; phi *= Radians;
        _centroidStream.Point = _centroidRingPoint;
        var cosPhi = Cos(phi);
        _x0 = cosPhi * Cos(lambda);
        _y0 = cosPhi * Sin(lambda);
        _z0 = Sin(phi);
        CentroidPointCartesian(_x0, _y0, _z0);
    }

    private void CentroidRingPoint(double lambda, double phi, double _ = double.NaN)
    {
        lambda *= Radians; phi *= Radians;
        double cosPhi = Cos(phi),
            x = cosPhi * Cos(lambda),
            y = cosPhi * Sin(lambda),
            z = Sin(phi),
            cx = _y0 * z - _z0 * y,
            cy = _z0 * x - _x0 * z,
            cz = _x0 * y - _y0 * x,
            m = Hypot(cx, cy, cz),
            w = Asin(m), // line weight = angle
            v = Js.Truthy(m) ? -w / m : m; // area weight multiplier
        _X2.Add(v * cx);
        _Y2.Add(v * cy);
        _Z2.Add(v * cz);
        _W1 += w;
        _X1 += w * (_x0 + (_x0 = x));
        _Y1 += w * (_y0 + (_y0 = y));
        _Z1 += w * (_z0 + (_z0 = z));
        CentroidPointCartesian(_x0, _y0, _z0);
    }

    internal double[] Centroid(GeoObject? @object)
    {
        _W0 = _W1 =
        _X0 = _Y0 = _Z0 =
        _X1 = _Y1 = _Z1 = 0;
        _X2 = new Adder();
        _Y2 = new Adder();
        _Z2 = new Adder();
        GeoStreamImpl.Stream(@object, _centroidStream);

        double x = _X2.ValueOf(),
            y = _Y2.ValueOf(),
            z = _Z2.ValueOf(),
            m = Hypot(x, y, z);

        // If the area-weighted ccentroid is undefined, fall back to length-weighted ccentroid.
        if (m < Epsilon2)
        {
            x = _X1; y = _Y1; z = _Z1;
            // If the feature has zero length, fall back to arithmetic mean of point vectors.
            if (_W1 < Epsilon) { x = _X0; y = _Y0; z = _Z0; }
            m = Hypot(x, y, z);
            // If the feature still has an undefined ccentroid, then return.
            if (m < Epsilon2) return [double.NaN, double.NaN];
        }

        return [Atan2(y, x) * Degrees, Asin(z / m) * Degrees];
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns the spherical centroid of the specified GeoJSON object. This is the spherical equivalent of
    /// <see cref="GeoPath.Centroid(GeoObject)"/>.
    /// </summary>
    public static double[] GeoCentroid(GeoObject? @object) => new GeoCentroidCalc().Centroid(@object);
}
