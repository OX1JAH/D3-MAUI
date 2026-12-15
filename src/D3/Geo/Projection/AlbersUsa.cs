// Port of d3-geo/src/projection/albersUsa.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// The Albers USA composite projection returned by <see cref="D3.GeoAlbersUsa"/>: the lower 48 United States, Alaska
/// and Hawaii, each with its own conic equal-area projection and mutually exclusive clip regions. It supports
/// <see cref="Invoke"/>, <see cref="Invert"/>, <see cref="Stream"/>, <see cref="Precision()"/>, <see cref="Scale()"/>,
/// <see cref="Translate()"/> and the fit methods, as in JS.
/// </summary>
public sealed class GeoAlbersUsaProjection : IGeoProjection, IGeoFittable
{
    private IGeoStream? _cache, _cacheStream;
    private readonly GeoConicProjection _lower48 = D3.GeoAlbers();
    private IGeoStream _lower48Point = null!;
    private readonly GeoConicProjection _alaska = D3.GeoConicEqualArea().Rotate([154, 0]).Center([-2, 58.5]).Parallels([55, 65]); // EPSG:3338
    private IGeoStream _alaskaPoint = null!;
    private readonly GeoConicProjection _hawaii = D3.GeoConicEqualArea().Rotate([157, 0]).Center([-3, 19.9]).Parallels([8, 18]); // ESRI:102007
    private IGeoStream _hawaiiPoint = null!;
    private double[]? _point;
    private readonly GeoStreamObject _pointStream;

    // The projections must have mutually exclusive clip regions on the sphere,
    // as this will avoid emitting interleaving lines and polygons.
    private sealed class Multiplex(IGeoStream[] streams) : IGeoStream
    {
        private readonly int _n = streams.Length;

        public void Point(double x, double y, double z = double.NaN) { var i = -1; while (++i < _n) streams[i].Point(x, y); }
        public void Sphere() { var i = -1; while (++i < _n) streams[i].Sphere(); }
        public void LineStart() { var i = -1; while (++i < _n) streams[i].LineStart(); }
        public void LineEnd() { var i = -1; while (++i < _n) streams[i].LineEnd(); }
        public void PolygonStart() { var i = -1; while (++i < _n) streams[i].PolygonStart(); }
        public void PolygonEnd() { var i = -1; while (++i < _n) streams[i].PolygonEnd(); }
    }

    // A composite projection for the United States, configured by default for
    // 960×500. The projection also works quite well at 960×600 if you change the
    // scale to 1285 and adjust the translate accordingly. The set of standard
    // parallels for each region comes from USGS, which is published here:
    // http://egsc.usgs.gov/isb/pubs/MapProjections/projections.html#albers
    internal GeoAlbersUsaProjection()
    {
        _pointStream = new GeoStreamObject { Point = (x, y, _) => _point = [x, y] };
        Scale(1070);
    }

    /// <summary>Projects the point; returns null if it falls outside the three regions.</summary>
    public double[]? Invoke(double[] coordinates)
    {
        double x = coordinates[0], y = coordinates[1];
        _point = null;
        _lower48Point.Point(x, y);
        if (_point != null) return _point;
        _alaskaPoint.Point(x, y);
        if (_point != null) return _point;
        _hawaiiPoint.Point(x, y);
        return _point;
    }

    /// <summary>Always true.</summary>
    public bool HasInvert => true;

    /// <summary>Inverse-projects the point using the region (lower 48, Alaska or Hawaii) it falls in.</summary>
    public double[]? Invert(double[] coordinates)
    {
        double k = _lower48.Scale();
        double[] t = _lower48.Translate();
        double x = (coordinates[0] - t[0]) / k,
            y = (coordinates[1] - t[1]) / k;
        return (y >= 0.120 && y < 0.234 && x >= -0.425 && x < -0.214 ? _alaska
            : y >= 0.166 && y < 0.234 && x >= -0.214 && x < -0.115 ? _hawaii
            : _lower48).Invert(coordinates);
    }

    /// <summary>Returns a stream that multiplexes the three projections' streams (cached for the same output stream).</summary>
    public IGeoStream Stream(IGeoStream stream) =>
        _cache != null && _cacheStream == stream
            ? _cache
            : _cache = new Multiplex([_lower48.Stream(_cacheStream = stream), _alaska.Stream(stream), _hawaii.Stream(stream)]);

    /// <summary>Returns the precision (of the lower-48 projection).</summary>
    public double Precision() => _lower48.Precision();

    /// <summary>Sets the precision of the three projections.</summary>
    public GeoAlbersUsaProjection Precision(double _)
    {
        _lower48.Precision(_); _alaska.Precision(_); _hawaii.Precision(_);
        return Reset();
    }

    /// <summary>Returns the scale (of the lower-48 projection), which defaults to 1070.</summary>
    public double Scale() => _lower48.Scale();

    /// <summary>Sets the scale (Alaska is scaled by 0.35).</summary>
    public GeoAlbersUsaProjection Scale(double _)
    {
        _lower48.Scale(_); _alaska.Scale(_ * 0.35); _hawaii.Scale(_);
        return Translate(_lower48.Translate());
    }

    /// <summary>Returns the translate (of the lower-48 projection), which defaults to [480, 250].</summary>
    public double[] Translate() => _lower48.Translate();

    /// <summary>Sets the translate, positioning Alaska and Hawaii relative to the lower 48 and updating the clip extents.</summary>
    public GeoAlbersUsaProjection Translate(double[] _)
    {
        double k = _lower48.Scale(), x = +_[0], y = +_[1];

        _lower48Point = _lower48
            .Translate(_)
            .ClipExtent([[x - 0.455 * k, y - 0.238 * k], [x + 0.455 * k, y + 0.238 * k]])
            .Stream(_pointStream);

        _alaskaPoint = _alaska
            .Translate([x - 0.307 * k, y + 0.201 * k])
            .ClipExtent([[x - 0.425 * k + Epsilon, y + 0.120 * k + Epsilon], [x - 0.214 * k - Epsilon, y + 0.234 * k - Epsilon]])
            .Stream(_pointStream);

        _hawaiiPoint = _hawaii
            .Translate([x - 0.205 * k, y + 0.212 * k])
            .ClipExtent([[x - 0.214 * k + Epsilon, y + 0.166 * k + Epsilon], [x - 0.115 * k - Epsilon, y + 0.234 * k - Epsilon]])
            .Stream(_pointStream);

        return Reset();
    }

    /// <summary>Sets scale and translate to fit the object in the extent [[x0, y0], [x1, y1]].</summary>
    public GeoAlbersUsaProjection FitExtent(double[][] extent, GeoObject? @object)
    {
        GeoFit.FitExtent(this, extent, @object);
        return this;
    }

    /// <summary>Sets scale and translate to fit the object in [[0, 0], size].</summary>
    public GeoAlbersUsaProjection FitSize(double[] size, GeoObject? @object)
    {
        GeoFit.FitSize(this, size, @object);
        return this;
    }

    /// <summary>Sets scale and translate to fit the object to the given width.</summary>
    public GeoAlbersUsaProjection FitWidth(double width, GeoObject? @object)
    {
        GeoFit.FitWidth(this, width, @object);
        return this;
    }

    /// <summary>Sets scale and translate to fit the object to the given height.</summary>
    public GeoAlbersUsaProjection FitHeight(double height, GeoObject? @object)
    {
        GeoFit.FitHeight(this, height, @object);
        return this;
    }

    /// <summary>Like <see cref="FitExtent(double[][], GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public GeoAlbersUsaProjection FitExtent(double[][] extent, IGeoJsonMultiPolygon? @object) => FitExtent(extent, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitSize(double[], GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public GeoAlbersUsaProjection FitSize(double[] size, IGeoJsonMultiPolygon? @object) => FitSize(size, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitWidth(double, GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public GeoAlbersUsaProjection FitWidth(double width, IGeoJsonMultiPolygon? @object) => FitWidth(width, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitHeight(double, GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public GeoAlbersUsaProjection FitHeight(double height, IGeoJsonMultiPolygon? @object) => FitHeight(height, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    private GeoAlbersUsaProjection Reset()
    {
        _cache = _cacheStream = null;
        return this;
    }

    bool IGeoFittable.HasClipExtent => false;

    double[][]? IGeoFittable.GetClipExtent() => null;

    void IGeoFittable.SetClipExtent(double[][]? extent) => throw new InvalidOperationException("projection.clipExtent is not a function");

    void IGeoFittable.SetScale(double k) => Scale(k);

    void IGeoFittable.SetTranslate(double[] translate) => Translate(translate);
}

public static partial class D3
{
    /// <summary>
    /// A U.S.-centric composite projection of three conic equal-area projections: <see cref="GeoAlbers"/> for the
    /// lower forty-eight states, and separate conic equal-area projections for Alaska and Hawaii.
    /// </summary>
    public static GeoAlbersUsaProjection GeoAlbersUsa() => new();
}
