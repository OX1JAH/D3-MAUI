// Port of d3-geo/src/projection/identity.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// The identity transform returned by <see cref="D3.GeoIdentity"/>: a pure 2D transform (scale, translate, reflect,
/// angle, clip extent, fit) for projecting already-planar geometry.
/// </summary>
public sealed class GeoIdentityProjection : IGeoProjection, IGeoFittable
{
    private double _k = 1, _tx = 0, _ty = 0, _sx = 1, _sy = 1, // scale, translate and reflect
        _alpha = 0, _ca = double.NaN, _sa = double.NaN; // angle
    private double? _x0 = null, _y0, _x1, _y1; // clip extent
    private double _kx = 1, _ky = 1;
    private readonly Func<IGeoStream, IGeoStream> _transform;
    private Func<IGeoStream, IGeoStream> _postclip = GeoIdentityFunction.IdentityStream;
    private IGeoStream? _cache, _cacheStream;

    internal GeoIdentityProjection()
    {
        _transform = GeoTransformer.PointTransformer((stream, x, y) =>
        {
            var p = Invoke([x, y]);
            stream.Point(p[0], p[1]);
        });
    }

    private GeoIdentityProjection Reset()
    {
        _kx = _k * _sx;
        _ky = _k * _sy;
        _cache = _cacheStream = null;
        return this;
    }

    /// <summary>Returns the transformed point [x, y].</summary>
    public double[] Invoke(double[] p)
    {
        double x = p[0] * _kx, y = p[1] * _ky;
        if (Js.Truthy(_alpha))
        {
            var t = y * _ca - x * _sa;
            x = x * _ca + y * _sa;
            y = t;
        }
        return [x + _tx, y + _ty];
    }

    double[]? IGeoProjection.Invoke(double[] point) => Invoke(point);

    /// <summary>Always true.</summary>
    public bool HasInvert => true;

    /// <summary>Returns the inverse-transformed point.</summary>
    public double[] Invert(double[] p)
    {
        double x = p[0] - _tx, y = p[1] - _ty;
        if (Js.Truthy(_alpha))
        {
            var t = y * _ca + x * _sa;
            x = x * _ca - y * _sa;
            y = t;
        }
        return [x / _kx, y / _ky];
    }

    double[]? IGeoProjection.Invert(double[] point) => Invert(point);

    /// <summary>Returns a transform stream for the specified output stream (cached for the same output stream).</summary>
    public IGeoStream Stream(IGeoStream stream) =>
        _cache != null && _cacheStream == stream ? _cache : _cache = _transform(_postclip(_cacheStream = stream));

    /// <summary>Returns the current cartesian clipping function.</summary>
    public Func<IGeoStream, IGeoStream> Postclip() => _postclip;

    /// <summary>Sets the cartesian clipping function.</summary>
    public GeoIdentityProjection Postclip(Func<IGeoStream, IGeoStream> _)
    {
        _postclip = _;
        _x0 = _y0 = _x1 = _y1 = null;
        return Reset();
    }

    /// <summary>Returns the current clip extent, or null.</summary>
    public double[][]? ClipExtent() => _x0 == null ? null : [[_x0.Value, _y0!.Value], [_x1!.Value, _y1!.Value]];

    /// <summary>Sets the clip extent [[x0, y0], [x1, y1]]; null removes it.</summary>
    public GeoIdentityProjection ClipExtent(double[][]? _)
    {
        if (_ == null)
        {
            _x0 = _y0 = _x1 = _y1 = null;
            _postclip = GeoIdentityFunction.IdentityStream;
        }
        else
        {
            _postclip = GeoClipRectangleImpl.ClipRectangle((_x0 = _[0][0]).Value, (_y0 = _[0][1]).Value, (_x1 = _[1][0]).Value, (_y1 = _[1][1]).Value);
        }
        return Reset();
    }

    /// <summary>Returns the current scale factor, which defaults to 1.</summary>
    public double Scale() => _k;

    /// <summary>Sets the scale factor.</summary>
    public GeoIdentityProjection Scale(double _)
    {
        _k = _;
        return Reset();
    }

    /// <summary>Returns the current translation, which defaults to [0, 0].</summary>
    public double[] Translate() => [_tx, _ty];

    /// <summary>Sets the translation.</summary>
    public GeoIdentityProjection Translate(double[] _)
    {
        _tx = _[0]; _ty = _[1];
        return Reset();
    }

    /// <summary>Returns the current rotation angle in degrees, which defaults to 0.</summary>
    public double Angle() => _alpha * Degrees;

    /// <summary>Sets the rotation angle in degrees.</summary>
    public GeoIdentityProjection Angle(double _)
    {
        _alpha = _ % 360 * Radians; _sa = Sin(_alpha); _ca = Cos(_alpha);
        return Reset();
    }

    /// <summary>Returns true if x-reflection is enabled.</summary>
    public bool ReflectX() => _sx < 0;

    /// <summary>Sets whether the x-dimension is reflected.</summary>
    public GeoIdentityProjection ReflectX(bool _)
    {
        _sx = _ ? -1 : 1;
        return Reset();
    }

    /// <summary>Returns true if y-reflection is enabled.</summary>
    public bool ReflectY() => _sy < 0;

    /// <summary>Sets whether the y-dimension is reflected.</summary>
    public GeoIdentityProjection ReflectY(bool _)
    {
        _sy = _ ? -1 : 1;
        return Reset();
    }

    /// <summary>Sets scale and translate to fit the object in the extent [[x0, y0], [x1, y1]].</summary>
    public GeoIdentityProjection FitExtent(double[][] extent, GeoObject? @object)
    {
        GeoFit.FitExtent(this, extent, @object);
        return this;
    }

    /// <summary>Sets scale and translate to fit the object in [[0, 0], size].</summary>
    public GeoIdentityProjection FitSize(double[] size, GeoObject? @object)
    {
        GeoFit.FitSize(this, size, @object);
        return this;
    }

    /// <summary>Sets scale and translate to fit the object to the given width.</summary>
    public GeoIdentityProjection FitWidth(double width, GeoObject? @object)
    {
        GeoFit.FitWidth(this, width, @object);
        return this;
    }

    /// <summary>Sets scale and translate to fit the object to the given height.</summary>
    public GeoIdentityProjection FitHeight(double height, GeoObject? @object)
    {
        GeoFit.FitHeight(this, height, @object);
        return this;
    }

    /// <summary>Like <see cref="FitExtent(double[][], GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public GeoIdentityProjection FitExtent(double[][] extent, IGeoJsonMultiPolygon? @object) => FitExtent(extent, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitSize(double[], GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public GeoIdentityProjection FitSize(double[] size, IGeoJsonMultiPolygon? @object) => FitSize(size, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitWidth(double, GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public GeoIdentityProjection FitWidth(double width, IGeoJsonMultiPolygon? @object) => FitWidth(width, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitHeight(double, GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public GeoIdentityProjection FitHeight(double height, IGeoJsonMultiPolygon? @object) => FitHeight(height, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    bool IGeoFittable.HasClipExtent => true;

    double[][]? IGeoFittable.GetClipExtent() => ClipExtent();

    void IGeoFittable.SetClipExtent(double[][]? extent) => ClipExtent(extent);

    void IGeoFittable.SetScale(double k) => Scale(k);

    void IGeoFittable.SetTranslate(double[] translate) => Translate(translate);
}

public static partial class D3
{
    /// <summary>
    /// The identity transform can be used to scale, translate and clip planar geometry. It implements
    /// projection.scale, projection.translate, projection.fitExtent, projection.fitSize, projection.fitWidth,
    /// projection.fitHeight, projection.clipExtent, projection.angle, projection.reflectX and projection.reflectY.
    /// </summary>
    public static GeoIdentityProjection GeoIdentity() => new();
}
