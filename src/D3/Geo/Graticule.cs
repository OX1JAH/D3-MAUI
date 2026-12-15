// Port of d3-geo/src/graticule.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// A graticule generator returned by <see cref="D3.GeoGraticule"/>: a uniform grid of meridians and parallels for
/// showing projection distortion.
/// </summary>
public sealed class GeoGraticule
{
    private double _x1 = double.NaN, _x0 = double.NaN, _X1 = double.NaN, _X0 = double.NaN,
        _y1 = double.NaN, _y0 = double.NaN, _Y1 = double.NaN, _Y0 = double.NaN,
        _dx = 10, _dy = 10, _DX = 90, _DY = 360,
        _precision = 2.5;
    private Func<double, List<double[]>> _x = null!, _y = null!, _X = null!, _Y = null!;

    private static Func<double, List<double[]>> GraticuleX(double y0, double y1, double dy)
    {
        var y = D3.Range(y0, y1 - Epsilon, dy).Append(y1).ToArray();
        return x => y.Select(y => new[] { x, y }).ToList();
    }

    private static Func<double, List<double[]>> GraticuleY(double x0, double x1, double dx)
    {
        var x = D3.Range(x0, x1 - Epsilon, dx).Append(x1).ToArray();
        return y => x.Select(x => new[] { x, y }).ToList();
    }

    internal GeoGraticule()
    {
        ExtentMajor([[-180, -90 + Epsilon], [180, 90 - Epsilon]])
            .ExtentMinor([[-180, -80 - Epsilon], [180, 80 + Epsilon]]);
    }

    /// <summary>Returns a GeoJSON MultiLineString geometry object representing all meridians and parallels for this graticule.</summary>
    public GeoMultiLineString Invoke() => new(LineCoordinates());

    // JS: function lines()
    private List<List<double[]>> LineCoordinates()
    {
        return D3.Range(Ceil(_X0 / _DX) * _DX, _X1, _DX).Select(_X)
            .Concat(D3.Range(Ceil(_Y0 / _DY) * _DY, _Y1, _DY).Select(_Y))
            .Concat(D3.Range(Ceil(_x0 / _dx) * _dx, _x1, _dx).Where(x => Abs(x % _DX) > Epsilon).Select(_x))
            .Concat(D3.Range(Ceil(_y0 / _dy) * _dy, _y1, _dy).Where(y => Abs(y % _DY) > Epsilon).Select(_y))
            .ToList();
    }

    /// <summary>Returns an array of GeoJSON LineString geometry objects, one for each meridian or parallel for this graticule.</summary>
    public List<GeoLineString> Lines() => LineCoordinates().Select(coordinates => new GeoLineString(coordinates)).ToList();

    /// <summary>
    /// Returns a GeoJSON Polygon geometry object representing the outline of this graticule, i.e. along the meridians
    /// and parallels defining its extent.
    /// </summary>
    public GeoPolygon Outline()
    {
        var ring = _X(_X0)
            .Concat(_Y(_Y1).Skip(1))
            .Concat(Enumerable.Reverse(_X(_X1)).Skip(1))
            .Concat(Enumerable.Reverse(_Y(_Y0)).Skip(1))
            .ToList();
        return new GeoPolygon(new List<List<double[]>> { ring });
    }

    /// <summary>Returns the current minor extent [[west, south], [east, north]].</summary>
    public double[][] Extent() => ExtentMinor();

    /// <summary>Sets the major and minor extents of this graticule.</summary>
    public GeoGraticule Extent(double[][] _) => ExtentMajor(_).ExtentMinor(_);

    /// <summary>Returns the current major extent, which defaults to ⟨⟨-180°, -90° + ε⟩, ⟨180°, 90° - ε⟩⟩.</summary>
    public double[][] ExtentMajor() => [[_X0, _Y0], [_X1, _Y1]];

    /// <summary>Sets the major extent of this graticule.</summary>
    public GeoGraticule ExtentMajor(double[][] _)
    {
        double t;
        _X0 = _[0][0]; _X1 = _[1][0];
        _Y0 = _[0][1]; _Y1 = _[1][1];
        if (_X0 > _X1) { t = _X0; _X0 = _X1; _X1 = t; }
        if (_Y0 > _Y1) { t = _Y0; _Y0 = _Y1; _Y1 = t; }
        return Precision(_precision);
    }

    /// <summary>Returns the current minor extent, which defaults to ⟨⟨-180°, -80° - ε⟩, ⟨180°, 80° + ε⟩⟩.</summary>
    public double[][] ExtentMinor() => [[_x0, _y0], [_x1, _y1]];

    /// <summary>Sets the minor extent of this graticule.</summary>
    public GeoGraticule ExtentMinor(double[][] _)
    {
        double t;
        _x0 = _[0][0]; _x1 = _[1][0];
        _y0 = _[0][1]; _y1 = _[1][1];
        if (_x0 > _x1) { t = _x0; _x0 = _x1; _x1 = t; }
        if (_y0 > _y1) { t = _y0; _y0 = _y1; _y1 = t; }
        return Precision(_precision);
    }

    /// <summary>Returns the current minor step [dx, dy].</summary>
    public double[] Step() => StepMinor();

    /// <summary>Sets the major and minor step for this graticule.</summary>
    public GeoGraticule Step(double[] _) => StepMajor(_).StepMinor(_);

    /// <summary>Returns the current major step, which defaults to ⟨90°, 360°⟩.</summary>
    public double[] StepMajor() => [_DX, _DY];

    /// <summary>Sets the major step for this graticule.</summary>
    public GeoGraticule StepMajor(double[] _)
    {
        _DX = _[0]; _DY = _[1];
        return this;
    }

    /// <summary>Returns the current minor step, which defaults to ⟨10°, 10°⟩.</summary>
    public double[] StepMinor() => [_dx, _dy];

    /// <summary>Sets the minor step for this graticule.</summary>
    public GeoGraticule StepMinor(double[] _)
    {
        _dx = _[0]; _dy = _[1];
        return this;
    }

    /// <summary>Returns the current precision, which defaults to 2.5°.</summary>
    public double Precision() => _precision;

    /// <summary>Sets the precision for this graticule, in degrees.</summary>
    public GeoGraticule Precision(double _)
    {
        _precision = _;
        _x = GraticuleX(_y0, _y1, 90);
        _y = GraticuleY(_x0, _x1, _precision);
        _X = GraticuleX(_Y0, _Y1, 90);
        _Y = GraticuleY(_X0, _X1, _precision);
        return this;
    }
}

public static partial class D3
{
    /// <summary>Constructs a geometry generator for creating graticules.</summary>
    public static D3Net.GeoGraticule GeoGraticule() => new();

    /// <summary>
    /// A convenience method for directly generating the default 10° global graticule as a GeoJSON MultiLineString
    /// geometry object. Equivalent to <c>D3.GeoGraticule().Invoke()</c>.
    /// </summary>
    public static GeoMultiLineString GeoGraticule10() => GeoGraticule().Invoke();
}
