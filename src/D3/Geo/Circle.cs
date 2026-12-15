// Port of d3-geo/src/circle.js
using static D3Net.GeoCartesian;
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoCircleStream
{
    // Generates a circle centered at [0°, 0°], with a given radius and precision.
    internal static void CircleStream(IGeoStream stream, double radius, double delta, double direction, double[]? from = null, double[]? to = null)
    {
        if (!Js.Truthy(delta)) return;
        double cosRadius = Cos(radius),
            sinRadius = Sin(radius),
            step = direction * delta,
            t0, t1;
        if (from == null)
        {
            t0 = radius + direction * Tau;
            t1 = radius - step / 2;
        }
        else
        {
            t0 = CircleRadius(cosRadius, from);
            t1 = CircleRadius(cosRadius, to!);
            if (direction > 0 ? t0 < t1 : t0 > t1) t0 += direction * Tau;
        }
        for (double t = t0; direction > 0 ? t > t1 : t < t1; t -= step)
        {
            var point = Spherical([cosRadius, -sinRadius * Cos(t), -sinRadius * Sin(t)]);
            stream.Point(point[0], point[1]);
        }
    }

    // Returns the signed angle of a cartesian point relative to [cosRadius, 0, 0].
    private static double CircleRadius(double cosRadius, double[] point)
    {
        point = Cartesian(point); point[0] -= cosRadius;
        CartesianNormalizeInPlace(point);
        var radius = Acos(-point[1]);
        return ((-point[2] < 0 ? -radius : radius) + Tau - Epsilon) % Tau;
    }
}

/// <summary>
/// A circle generator returned by <see cref="D3.GeoCircle"/>: generates a GeoJSON Polygon approximating a circle on
/// the surface of the sphere. The accessors receive the arguments passed to <see cref="Invoke"/>.
/// </summary>
public sealed class GeoCircle
{
    private Func<object?[], double[]> _center = GeoConstant.Constant<double[]>([0, 0]);
    private Func<object?[], double> _radius = GeoConstant.Constant(90.0);
    private Func<object?[], double> _precision = GeoConstant.Constant(2.0);
    private List<double[]>? _ring;
    private Func<double, double, double[]?>? _rotate;
    private readonly GeoStreamObject _stream;

    internal GeoCircle()
    {
        _stream = new GeoStreamObject { Point = Point };
    }

    private void Point(double x, double y, double z = double.NaN)
    {
        double[] p;
        _ring!.Add(p = _rotate!(x, y)!);
        p[0] *= Degrees; p[1] *= Degrees;
    }

    /// <summary>
    /// Returns a new GeoJSON geometry object of type “Polygon” approximating a circle on the surface of a sphere, with
    /// the current center, radius and precision. Any arguments are passed to the accessors.
    /// </summary>
    public GeoPolygon Invoke(params object?[] arguments)
    {
        double[] c = _center(arguments);
        double r = _radius(arguments) * Radians,
            p = _precision(arguments) * Radians;
        _ring = [];
        _rotate = GeoRotationImpl.RotateRadians(-c[0] * Radians, -c[1] * Radians, 0).InvertFunction;
        GeoCircleStream.CircleStream(_stream, r, p, 1);
        var result = new GeoPolygon(new List<List<double[]>> { _ring });
        _ring = null;
        _rotate = null;
        return result;
    }

    /// <summary>Returns the current center accessor, which defaults to a function returning [0, 0].</summary>
    public Func<object?[], double[]> Center() => _center;

    /// <summary>Sets the circle center to the specified point [longitude, latitude] in degrees.</summary>
    public GeoCircle Center(double[] _)
    {
        _center = GeoConstant.Constant<double[]>([_[0], _[1]]);
        return this;
    }

    /// <summary>Sets the circle center accessor.</summary>
    public GeoCircle Center(Func<object?[], double[]> _)
    {
        _center = _;
        return this;
    }

    /// <summary>Returns the current radius accessor, which defaults to a function returning 90.</summary>
    public Func<object?[], double> Radius() => _radius;

    /// <summary>Sets the circle radius to the specified angle in degrees.</summary>
    public GeoCircle Radius(double _)
    {
        _radius = GeoConstant.Constant(_);
        return this;
    }

    /// <summary>Sets the circle radius accessor.</summary>
    public GeoCircle Radius(Func<object?[], double> _)
    {
        _radius = _;
        return this;
    }

    /// <summary>Returns the current precision accessor, which defaults to a function returning 2.</summary>
    public Func<object?[], double> Precision() => _precision;

    /// <summary>Sets the circle precision to the specified angle in degrees (the step of the generated ring).</summary>
    public GeoCircle Precision(double _)
    {
        _precision = GeoConstant.Constant(_);
        return this;
    }

    /// <summary>Sets the circle precision accessor.</summary>
    public GeoCircle Precision(Func<object?[], double> _)
    {
        _precision = _;
        return this;
    }
}

public static partial class D3
{
    /// <summary>Returns a new circle generator.</summary>
    public static D3Net.GeoCircle GeoCircle() => new();
}
