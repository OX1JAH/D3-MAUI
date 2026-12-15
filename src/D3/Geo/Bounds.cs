// Port of d3-geo/src/bounds.js
using static D3Net.GeoCartesian;
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// The spherical bounds computation of bounds.js. JS keeps its state in module globals; here each call uses its own
/// instance (including its own area stream, which JS shares with area.js), with identical arithmetic.
/// </summary>
internal sealed class GeoBoundsCalc
{
    private double _lambda0, _phi0, _lambda1, _phi1, // bounds
        _lambda2 = double.NaN, // previous lambda-coordinate
        _lambda00 = double.NaN, _phi00 = double.NaN; // first point
    private double[]? _p0; // previous 3D point
    private Adder _deltaSum = new();
    private List<double[]>? _ranges;
    private double[]? _range;

    private readonly GeoAreaStream _areaStream = new();
    private readonly GeoStreamObject _boundsStream = new();
    private readonly GeoPointFunction _boundsPoint, _linePoint, _boundsRingPoint;
    private readonly Action _boundsLineStart, _boundsLineEnd, _boundsRingStart, _boundsRingEnd;

    internal GeoBoundsCalc()
    {
        _boundsPoint = BoundsPoint;
        _linePoint = LinePoint;
        _boundsRingPoint = BoundsRingPoint;
        _boundsLineStart = BoundsLineStart;
        _boundsLineEnd = BoundsLineEnd;
        _boundsRingStart = BoundsRingStart;
        _boundsRingEnd = BoundsRingEnd;

        var boundsStream = _boundsStream;
        boundsStream.Point = _boundsPoint;
        boundsStream.LineStart = _boundsLineStart;
        boundsStream.LineEnd = _boundsLineEnd;
        boundsStream.PolygonStart = () =>
        {
            boundsStream.Point = _boundsRingPoint;
            boundsStream.LineStart = _boundsRingStart;
            boundsStream.LineEnd = _boundsRingEnd;
            _deltaSum = new Adder();
            ((IGeoStream)_areaStream).PolygonStart();
        };
        boundsStream.PolygonEnd = () =>
        {
            ((IGeoStream)_areaStream).PolygonEnd();
            boundsStream.Point = _boundsPoint;
            boundsStream.LineStart = _boundsLineStart;
            boundsStream.LineEnd = _boundsLineEnd;
            if (_areaStream.AreaRingSum.ValueOf() < 0) { _lambda0 = -(_lambda1 = 180); _phi0 = -(_phi1 = 90); }
            else if (_deltaSum.ValueOf() > Epsilon) _phi1 = 90;
            else if (_deltaSum.ValueOf() < -Epsilon) _phi0 = -90;
            _range![0] = _lambda0; _range[1] = _lambda1;
        };
        boundsStream.Sphere = () =>
        {
            _lambda0 = -(_lambda1 = 180); _phi0 = -(_phi1 = 90);
        };
    }

    private void BoundsPoint(double lambda, double phi, double z = double.NaN)
    {
        _ranges!.Add(_range = [_lambda0 = lambda, _lambda1 = lambda]);
        if (phi < _phi0) _phi0 = phi;
        if (phi > _phi1) _phi1 = phi;
    }

    private void LinePoint(double lambda, double phi, double z = double.NaN)
    {
        var p = Cartesian([lambda * Radians, phi * Radians]);
        if (_p0 != null)
        {
            var normal = CartesianCross(_p0, p);
            double[] equatorial = [normal[1], -normal[0], 0];
            var inflection = CartesianCross(equatorial, normal);
            CartesianNormalizeInPlace(inflection);
            inflection = Spherical(inflection);
            double delta = lambda - _lambda2,
                sign = delta > 0 ? 1 : -1,
                lambdai = inflection[0] * Degrees * sign,
                phii;
            bool antimeridian = Abs(delta) > 180;
            if (antimeridian ^ (sign * _lambda2 < lambdai && lambdai < sign * lambda))
            {
                phii = inflection[1] * Degrees;
                if (phii > _phi1) _phi1 = phii;
            }
            else
            {
                // JS: else if (lambdai = (lambdai + 360) % 360 - 180, antimeridian ^ (…)) {…} else {…}
                lambdai = (lambdai + 360) % 360 - 180;
                if (antimeridian ^ (sign * _lambda2 < lambdai && lambdai < sign * lambda))
                {
                    phii = -inflection[1] * Degrees;
                    if (phii < _phi0) _phi0 = phii;
                }
                else
                {
                    if (phi < _phi0) _phi0 = phi;
                    if (phi > _phi1) _phi1 = phi;
                }
            }
            if (antimeridian)
            {
                if (lambda < _lambda2)
                {
                    if (Angle(_lambda0, lambda) > Angle(_lambda0, _lambda1)) _lambda1 = lambda;
                }
                else
                {
                    if (Angle(lambda, _lambda1) > Angle(_lambda0, _lambda1)) _lambda0 = lambda;
                }
            }
            else
            {
                if (_lambda1 >= _lambda0)
                {
                    if (lambda < _lambda0) _lambda0 = lambda;
                    if (lambda > _lambda1) _lambda1 = lambda;
                }
                else
                {
                    if (lambda > _lambda2)
                    {
                        if (Angle(_lambda0, lambda) > Angle(_lambda0, _lambda1)) _lambda1 = lambda;
                    }
                    else
                    {
                        if (Angle(lambda, _lambda1) > Angle(_lambda0, _lambda1)) _lambda0 = lambda;
                    }
                }
            }
        }
        else
        {
            _ranges!.Add(_range = [_lambda0 = lambda, _lambda1 = lambda]);
        }
        if (phi < _phi0) _phi0 = phi;
        if (phi > _phi1) _phi1 = phi;
        _p0 = p; _lambda2 = lambda;
    }

    private void BoundsLineStart() => _boundsStream.Point = _linePoint;

    private void BoundsLineEnd()
    {
        _range![0] = _lambda0; _range[1] = _lambda1;
        _boundsStream.Point = _boundsPoint;
        _p0 = null;
    }

    private void BoundsRingPoint(double lambda, double phi, double z = double.NaN)
    {
        if (_p0 != null)
        {
            var delta = lambda - _lambda2;
            _deltaSum.Add(Abs(delta) > 180 ? delta + (delta > 0 ? 360 : -360) : delta);
        }
        else
        {
            _lambda00 = lambda; _phi00 = phi;
        }
        ((IGeoStream)_areaStream).Point(lambda, phi);
        LinePoint(lambda, phi);
    }

    private void BoundsRingStart() => ((IGeoStream)_areaStream).LineStart();

    private void BoundsRingEnd()
    {
        BoundsRingPoint(_lambda00, _phi00);
        ((IGeoStream)_areaStream).LineEnd();
        if (Abs(_deltaSum.ValueOf()) > Epsilon) _lambda0 = -(_lambda1 = 180);
        _range![0] = _lambda0; _range[1] = _lambda1;
        _p0 = null;
    }

    // Finds the left-right distance between two longitudes.
    // This is almost the same as (lambda1 - lambda0 + 360°) % 360°, except that we want
    // the distance between ±180° to be 360°.
    private static double Angle(double lambda0, double lambda1) =>
        (lambda1 -= lambda0) < 0 ? lambda1 + 360 : lambda1;

    private static double RangeCompare(double[] a, double[] b) => a[0] - b[0];

    private static bool RangeContains(double[] range, double x) =>
        range[0] <= range[1] ? range[0] <= x && x <= range[1] : x < range[0] || range[1] < x;

    internal double[][] Bounds(GeoObject? feature)
    {
        int i, n;
        double[] a, b;
        List<double[]> merged;
        double deltaMax, delta;

        _phi1 = _lambda1 = -(_lambda0 = _phi0 = double.PositiveInfinity);
        _ranges = [];
        GeoStreamImpl.Stream(feature, _boundsStream);

        // First, sort ranges by their minimum longitudes.
        if ((n = _ranges.Count) != 0)
        {
            Js.StableSort(_ranges, RangeCompare);

            // Then, merge any ranges that overlap.
            for (i = 1, a = _ranges[0], merged = [a]; i < n; ++i)
            {
                b = _ranges[i];
                if (RangeContains(a, b[0]) || RangeContains(a, b[1]))
                {
                    if (Angle(a[0], b[1]) > Angle(a[0], a[1])) a[1] = b[1];
                    if (Angle(b[0], a[1]) > Angle(a[0], a[1])) a[0] = b[0];
                }
                else
                {
                    merged.Add(a = b);
                }
            }

            // Finally, find the largest gap between the merged ranges.
            // The final bounding box will be the inverse of this gap.
            for (deltaMax = double.NegativeInfinity, n = merged.Count - 1, i = 0, a = merged[n]; i <= n; a = b, ++i)
            {
                b = merged[i];
                if ((delta = Angle(a[1], b[0])) > deltaMax) { deltaMax = delta; _lambda0 = b[0]; _lambda1 = a[1]; }
            }
        }

        _ranges = null;
        _range = null;

        return _lambda0 == double.PositiveInfinity || _phi0 == double.PositiveInfinity
            ? [[double.NaN, double.NaN], [double.NaN, double.NaN]]
            : [[_lambda0, _phi0], [_lambda1, _phi1]];
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns the spherical bounding box for the specified GeoJSON object: a two-dimensional array of numbers
    /// [[left, bottom], [right, top]], where left is the minimum longitude, bottom is the minimum latitude, right is
    /// maximum longitude, and top is the maximum latitude. All coordinates are given in degrees. If the bounding box
    /// crosses the antimeridian, left may exceed right. Returns [[NaN, NaN], [NaN, NaN]] for an empty object.
    /// </summary>
    public static double[][] GeoBounds(GeoObject? feature) => new GeoBoundsCalc().Bounds(feature);
}
