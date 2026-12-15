// Port of d3-geo/src/path/index.js
namespace D3Net;

/// <summary>
/// A geographic path generator returned by <see cref="D3.GeoPath"/>: takes a GeoJSON geometry or feature object and
/// generates an SVG path data string or renders to a <see cref="IPathContext"/>.
/// </summary>
public sealed class GeoPath
{
    private double? _digits = 3;
    private object _pointRadius = 4.5; // double, or Func<object?[], double>
    private IGeoStreamTransform? _projection;
    private Func<IGeoStream, IGeoStream> _projectionStream = GeoIdentityFunction.IdentityStream;
    private IPathContext? _context;
    private IGeoPathRenderStream _contextStream = null!;

    internal GeoPath(IGeoStreamTransform? projection, IPathContext? context)
    {
        _context = context;
        Projection(projection).Digits(_digits).Context(context);
    }

    /// <summary>
    /// Renders the given object, which may be any GeoJSON feature or geometry object. If a rendering context is
    /// specified, returns null after drawing into it; otherwise returns the SVG path data string, or null if the
    /// object produces no output.
    /// </summary>
    public string? Invoke(GeoObject? @object) => Invoke(@object, []);

    /// <summary>
    /// Renders the given object; additional arguments are passed to the point radius accessor (see
    /// <see cref="PointRadius(Func{object?[], double})"/>), whose argument array starts with the object.
    /// </summary>
    public string? Invoke(GeoObject? @object, params object?[] arguments)
    {
        if (@object != null)
        {
            if (_pointRadius is Func<object?[], double> f) _contextStream.PointRadius(+f([@object, .. arguments]));
            GeoStreamImpl.Stream(@object, _projectionStream(_contextStream));
        }
        return _contextStream.Result();
    }

    /// <summary>
    /// Renders a GeoJSON MultiPolygon such as a d3-contour result (JS <c>path(contour)</c>): like
    /// <see cref="Invoke(GeoObject)"/>, without copying the coordinates.
    /// </summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public string? Invoke(IGeoJsonMultiPolygon? @object) => Invoke(@object, []);

    /// <summary>
    /// Like <see cref="Invoke(GeoObject, object[])"/> for a GeoJSON MultiPolygon such as a d3-contour result. A
    /// <see cref="PointRadius(Func{object?[], double})"/> accessor receives the object itself first, as in JS.
    /// </summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public string? Invoke(IGeoJsonMultiPolygon? @object, params object?[] arguments)
    {
        if (@object != null)
        {
            if (_pointRadius is Func<object?[], double> f) _contextStream.PointRadius(+f([@object, .. arguments]));
            GeoStreamImpl.Stream(GeoJsonMultiPolygonInterop.ToGeoObject(@object), _projectionStream(_contextStream));
        }
        return _contextStream.Result();
    }

    /// <summary>JS <c>path()</c> with no argument: returns the current result (null).</summary>
    public string? Invoke() => _contextStream.Result();

    /// <summary>Returns the projected planar area (typically in square pixels) for the specified GeoJSON object.</summary>
    public double Area(GeoObject? @object)
    {
        var pathArea = new GeoPathAreaStream();
        GeoStreamImpl.Stream(@object, _projectionStream(pathArea));
        return pathArea.Result();
    }

    /// <summary>Returns the projected planar length (typically in pixels) for the specified GeoJSON object.</summary>
    public double Measure(GeoObject? @object)
    {
        var pathMeasure = new GeoPathMeasureStream();
        GeoStreamImpl.Stream(@object, _projectionStream(pathMeasure));
        return pathMeasure.Result();
    }

    /// <summary>Returns the projected planar bounding box [[x0, y0], [x1, y1]] for the specified GeoJSON object.</summary>
    public double[][] Bounds(GeoObject? @object)
    {
        var pathBounds = new GeoPathBoundsStream();
        GeoStreamImpl.Stream(@object, _projectionStream(pathBounds));
        return pathBounds.Result();
    }

    /// <summary>Returns the projected planar centroid [x, y] for the specified GeoJSON object.</summary>
    public double[] Centroid(GeoObject? @object)
    {
        var pathCentroid = new GeoPathCentroidStream();
        GeoStreamImpl.Stream(@object, _projectionStream(pathCentroid));
        return pathCentroid.Result();
    }

    /// <summary>Like <see cref="Area(GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>path.area(contour)</c>).</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public double Area(IGeoJsonMultiPolygon? @object) => Area(GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="Measure(GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>path.measure(contour)</c>).</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public double Measure(IGeoJsonMultiPolygon? @object) => Measure(GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="Bounds(GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>path.bounds(contour)</c>).</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public double[][] Bounds(IGeoJsonMultiPolygon? @object) => Bounds(GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="Centroid(GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result (JS <c>path.centroid(contour)</c>).</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public double[] Centroid(IGeoJsonMultiPolygon? @object) => Centroid(GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Returns the current projection, which defaults to null (the identity transformation).</summary>
    public IGeoStreamTransform? Projection() => _projection;

    /// <summary>
    /// Sets the current projection: a projection, a <see cref="D3.GeoTransform"/>, or anything with a stream method;
    /// null uses the identity transformation.
    /// </summary>
    public GeoPath Projection(IGeoStreamTransform? _)
    {
        if (_ == null)
        {
            _projection = null;
            _projectionStream = GeoIdentityFunction.IdentityStream;
        }
        else
        {
            _projectionStream = (_projection = _).Stream;
        }
        return this;
    }

    /// <summary>Returns the current render context, which defaults to null.</summary>
    public IPathContext? Context() => _context;

    /// <summary>
    /// Sets the current render context; null makes the path generator return SVG path data strings.
    /// </summary>
    public GeoPath Context(IPathContext? _)
    {
        _contextStream = _ == null ? new GeoPathString(NullContext()) : new GeoPathContext(_context = _);
        if (_pointRadius is double r) _contextStream.PointRadius(r);
        return this;
    }

    private double? NullContext()
    {
        _context = null;
        return _digits;
    }

    /// <summary>Returns the current radius (a number) or radius accessor (a <c>Func&lt;object?[], double&gt;</c>), which defaults to 4.5.</summary>
    public object PointRadius() => _pointRadius;

    /// <summary>Sets the radius used to display Point and MultiPoint geometries to the specified number.</summary>
    public GeoPath PointRadius(double _)
    {
        _contextStream.PointRadius(+_);
        _pointRadius = +_;
        return this;
    }

    /// <summary>
    /// Sets the radius accessor; it is invoked for each object rendered, with the JS <c>arguments</c> of the path call
    /// (the object first).
    /// </summary>
    public GeoPath PointRadius(Func<object?[], double> _)
    {
        _pointRadius = _;
        return this;
    }

    /// <summary>Sets the radius accessor as a function of the rendered object.</summary>
    public GeoPath PointRadius(Func<GeoObject?, double> _) => PointRadius(args => _(GeoJsonMultiPolygonInterop.AsGeoObject(args[0])));

    /// <summary>Returns the current number of fractional digits, which defaults to 3 (null = no rounding).</summary>
    public double? Digits() => _digits;

    /// <summary>
    /// Sets the number of fractional digits for coordinates generated in SVG path strings (floored); null disables
    /// rounding. Throws (JS <c>RangeError</c>) <c>invalid digits: …</c> if the value is NaN or negative.
    /// </summary>
    public GeoPath Digits(double? _)
    {
        if (_ == null) _digits = null;
        else
        {
            double d = Math.Floor(_.Value);
            if (!(d >= 0)) throw new ArgumentOutOfRangeException(null, $"invalid digits: {Js.NumberToString(_.Value)}");
            _digits = d;
        }
        if (_context == null) _contextStream = new GeoPathString(_digits);
        return this;
    }

    /// <summary>Sets the digits from a string, coerced as JS <c>Math.floor(_)</c> does (e.g. "3", " 3", "" → 0).</summary>
    public GeoPath Digits(string? _)
    {
        if (_ == null) return Digits((double?)null);
        double d = Math.Floor(Js.ToNumber(_));
        if (!(d >= 0)) throw new ArgumentOutOfRangeException(null, $"invalid digits: {_}");
        return Digits(d);
    }
}

public static partial class D3
{
    /// <summary>
    /// Creates a new geographic path generator with the default settings. If projection is specified, sets the current
    /// projection. If context is specified, sets the current context.
    /// </summary>
    public static D3Net.GeoPath GeoPath(IGeoStreamTransform? projection = null, IPathContext? context = null) => new(projection, context);
}
