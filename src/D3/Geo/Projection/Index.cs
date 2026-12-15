// Port of d3-geo/src/projection/index.js
using static D3Net.GeoMath;

namespace D3Net;

/// <summary>
/// Common interface of every d3-geo projection (<see cref="GeoProjection{TSelf}"/> and its subclasses,
/// <see cref="GeoIdentityProjection"/>, <see cref="GeoAlbersUsaProjection"/>): a callable point transform with an
/// inverse and a <c>stream</c> method.
/// </summary>
public interface IGeoProjection : IGeoStreamTransform
{
    /// <summary>
    /// Returns a new array [x, y] (typically in pixels) representing the projected point of the given point
    /// [longitude, latitude] in degrees, or null where JS returns null (e.g. <c>geoAlbersUsa</c> outside its regions).
    /// </summary>
    double[]? Invoke(double[] point);

    /// <summary>
    /// Returns a new array [longitude, latitude] in degrees representing the unprojected point of the given projected
    /// point. Throws if the projection has no inverse (JS: <c>projection.invert</c> is undefined).
    /// </summary>
    double[]? Invert(double[] point);

    /// <summary>True if the projection has an inverse (JS <c>projection.invert</c> is defined).</summary>
    bool HasInvert { get; }
}

/// <summary>What fit.js needs from a projection: scale, translate, stream and (optionally) clipExtent.</summary>
internal interface IGeoFittable : IGeoStreamTransform
{
    /// <summary>JS <c>projection.clipExtent</c> is defined.</summary>
    bool HasClipExtent { get; }

    double[][]? GetClipExtent();

    void SetClipExtent(double[][]? extent);

    void SetScale(double k);

    void SetTranslate(double[] translate);
}

internal static class GeoProjectionTransforms
{
    internal static readonly Func<IGeoStream, IGeoStream> TransformRadians = GeoTransformer.PointTransformer(
        (stream, x, y) => stream.Point(x * Radians, y * Radians));

    internal static Func<IGeoStream, IGeoStream> TransformRotate(GeoRawProjection rotate) => GeoTransformer.PointTransformer(
        (stream, x, y) =>
        {
            var r = rotate.Invoke(x, y);
            stream.Point(r[0], r[1]);
        });

    private static GeoRawProjection ScaleTranslate(double k, double dx, double dy, double sx, double sy)
    {
        double[] transform(double x, double y)
        {
            x *= sx; y *= sy;
            return [dx + k * x, dy - k * y];
        }
        double[] invert(double x, double y) => [(x - dx) / k * sx, (dy - y) / k * sy];
        return new GeoRawProjection(transform, invert);
    }

    internal static GeoRawProjection ScaleTranslateRotate(double k, double dx, double dy, double sx, double sy, double alpha)
    {
        if (!Js.Truthy(alpha)) return ScaleTranslate(k, dx, dy, sx, sy);
        double cosAlpha = Cos(alpha),
            sinAlpha = Sin(alpha),
            a = cosAlpha * k,
            b = sinAlpha * k,
            ai = cosAlpha / k,
            bi = sinAlpha / k,
            ci = (sinAlpha * dy - cosAlpha * dx) / k,
            fi = (sinAlpha * dx + cosAlpha * dy) / k;
        double[] transform(double x, double y)
        {
            x *= sx; y *= sy;
            return [a * x - b * y + dx, dy - b * x - a * y];
        }
        double[] invert(double x, double y) => [sx * (ai * x - bi * y + ci), sy * (fi - bi * x - ai * y)];
        return new GeoRawProjection(transform, invert);
    }
}

/// <summary>
/// A configurable spherical projection (JS <c>projectionMutator(…)()</c>), the base of every built-in projection
/// except <see cref="GeoIdentityProjection"/> and <see cref="GeoAlbersUsaProjection"/>. <typeparamref name="TSelf"/> is
/// the concrete projection type returned by the chaining setters, so that e.g. <c>D3.GeoConicConformal().ClipAngle(30).Parallels(…)</c>
/// works. Subclass it (calling <see cref="Mutate"/>) to build a projection with extra parameters, as
/// <see cref="GeoConicProjection"/> does.
/// </summary>
public abstract class GeoProjection<TSelf> : IGeoProjection, IGeoFittable where TSelf : GeoProjection<TSelf>
{
    private GeoRawProjection _project = null!;
    private double _k = 150, // scale
        _x = 480, _y = 250, // translate
        _lambda = 0, _phi = 0, // center
        _deltaLambda = 0, _deltaPhi = 0, _deltaGamma = 0; // pre-rotate
    private GeoRawProjection _rotate = null!;
    private double _alpha = 0, // post-rotate angle
        _sx = 1, // reflectX
        _sy = 1, // reflectX
        _theta = 0; // pre-clip angle: JS null is 0 here (null * degrees = 0), JS undefined is NaN
    private Func<IGeoStream, IGeoStream> _preclip = D3.GeoClipAntimeridian;
    private double? _x0 = null, _y0, _x1, _y1; // post-clip extent
    private Func<IGeoStream, IGeoStream> _postclip = GeoIdentityFunction.IdentityStream;
    private double _delta2 = 0.5; // precision
    private Func<IGeoStream, IGeoStream> _projectResample = null!;
    private GeoRawProjection _projectTransform = null!;
    private GeoRawProjection _projectRotateTransform = null!;
    private IGeoStream? _cache, _cacheStream;
    private bool _hasInvert;

    /// <summary>Creates an unconfigured projection; the subclass constructor must call <see cref="Mutate"/>.</summary>
    protected GeoProjection() { }

    private TSelf Self => (TSelf)this;

    /// <summary>
    /// Sets the raw projection and recomputes the projection (the function returned by JS
    /// <c>projectionMutator(projectAt)</c>: <c>project = projectAt(…); projection.invert = project.invert &amp;&amp; invert; return recenter();</c>).
    /// </summary>
    protected internal TSelf Mutate(GeoRawProjection project)
    {
        _project = project;
        _hasInvert = project.HasInvert;
        return Recenter();
    }

    /// <summary>
    /// Returns a new array [x, y] (typically in pixels) representing the projected point of the given point. The point
    /// must be specified as a two-element array [longitude, latitude] in degrees.
    /// </summary>
    public double[] Invoke(double[] point) => _projectRotateTransform.Invoke(point[0] * Radians, point[1] * Radians);

    double[]? IGeoProjection.Invoke(double[] point) => Invoke(point);

    /// <summary>True if the raw projection has an inverse (JS <c>projection.invert</c> is defined).</summary>
    public bool HasInvert => _hasInvert;

    /// <summary>
    /// Returns a new array [longitude, latitude] in degrees representing the unprojected point of the given projected
    /// point. Throws if the raw projection is not invertible (JS: <c>projection.invert</c> is undefined).
    /// </summary>
    public double[]? Invert(double[] point)
    {
        if (!_hasInvert) throw new InvalidOperationException("projection.invert is not a function");
        var p = _projectRotateTransform.Invert(point[0], point[1]);
        return p != null ? [p[0] * Degrees, p[1] * Degrees] : null;
    }

    /// <summary>
    /// Returns a projection stream for the specified output stream. Any input geometry is projected before being
    /// streamed to the output stream. A typical projection involves several geometry transformations: the input
    /// geometry is first converted to radians, rotated on three axes, clipped to the small circle or cut along the
    /// antimeridian, and lastly projected to the plane with adaptive resampling, scale and translation. The stream is
    /// cached for the same output stream.
    /// </summary>
    public IGeoStream Stream(IGeoStream stream) =>
        _cache != null && _cacheStream == stream
            ? _cache
            : _cache = GeoProjectionTransforms.TransformRadians(GeoProjectionTransforms.TransformRotate(_rotate)(_preclip(_projectResample(_postclip(_cacheStream = stream)))));

    /// <summary>Returns the current spherical clipping function (defaults to <see cref="D3.GeoClipAntimeridian"/>).</summary>
    public Func<IGeoStream, IGeoStream> Preclip() => _preclip;

    /// <summary>Sets the projection’s spherical clipping to the specified function.</summary>
    public TSelf Preclip(Func<IGeoStream, IGeoStream> _)
    {
        _preclip = _;
        _theta = double.NaN; // JS theta = undefined
        return Reset();
    }

    /// <summary>Returns the current cartesian clipping function (defaults to the identity).</summary>
    public Func<IGeoStream, IGeoStream> Postclip() => _postclip;

    /// <summary>Sets the projection’s cartesian clipping to the specified function.</summary>
    public TSelf Postclip(Func<IGeoStream, IGeoStream> _)
    {
        _postclip = _;
        _x0 = _y0 = _x1 = _y1 = null;
        return Reset();
    }

    /// <summary>
    /// Returns the current small-circle clipping radius in degrees, which defaults to 0 (JS <c>null * degrees</c>,
    /// antimeridian cutting), or NaN after <see cref="Preclip(Func{IGeoStream, IGeoStream})"/> (JS <c>undefined * degrees</c>).
    /// </summary>
    public double ClipAngle() => _theta * Degrees;

    /// <summary>
    /// Sets the projection’s clipping circle radius to the specified angle in degrees. If the angle is null, zero or
    /// NaN, switches to antimeridian cutting rather than small-circle clipping.
    /// </summary>
    public TSelf ClipAngle(double? _)
    {
        var a = _ ?? 0;
        _preclip = Js.Truthy(a) ? GeoClipCircleImpl.ClipCircle(_theta = a * Radians) : SetThetaNull();
        return Reset();
    }

    private Func<IGeoStream, IGeoStream> SetThetaNull()
    {
        _theta = 0;
        return D3.GeoClipAntimeridian;
    }

    /// <summary>Returns the current viewport clip extent [[x0, y0], [x1, y1]], which defaults to null.</summary>
    public virtual double[][]? ClipExtent() => _x0 == null ? null : [[_x0.Value, _y0!.Value], [_x1!.Value, _y1!.Value]];

    /// <summary>
    /// Sets the projection’s viewport clip extent to the specified bounds in pixels [[x0, y0], [x1, y1]]; null removes
    /// any viewport clip extent.
    /// </summary>
    public virtual TSelf ClipExtent(double[][]? _)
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

    /// <summary>Returns the current scale factor; the default scale is projection-specific.</summary>
    public virtual double Scale() => _k;

    /// <summary>Sets the projection’s scale factor and recomputes the projection.</summary>
    public virtual TSelf Scale(double _)
    {
        _k = _;
        return Recenter();
    }

    /// <summary>Returns the current translation offset [tx, ty], which defaults to [480, 250].</summary>
    public virtual double[] Translate() => [_x, _y];

    /// <summary>Sets the projection’s translation offset (the pixel coordinates of the projection’s center).</summary>
    public virtual TSelf Translate(double[] _)
    {
        _x = _[0]; _y = _[1];
        return Recenter();
    }

    /// <summary>Returns the current center [longitude, latitude] in degrees, which defaults to [0°, 0°].</summary>
    public virtual double[] Center() => [_lambda * Degrees, _phi * Degrees];

    /// <summary>Sets the projection’s center to the specified [longitude, latitude] in degrees.</summary>
    public virtual TSelf Center(double[] _)
    {
        _lambda = _[0] % 360 * Radians; _phi = _[1] % 360 * Radians;
        return Recenter();
    }

    /// <summary>Returns the current rotation angles [lambda, phi, gamma] in degrees, which defaults to [0, 0, 0].</summary>
    public virtual double[] Rotate() => [_deltaLambda * Degrees, _deltaPhi * Degrees, _deltaGamma * Degrees];

    /// <summary>
    /// Sets the projection’s three-axis spherical rotation to the specified angles, which must be a two- or
    /// three-element array of numbers [lambda, phi, gamma] in degrees (gamma defaults to 0).
    /// </summary>
    public virtual TSelf Rotate(double[] _)
    {
        _deltaLambda = _[0] % 360 * Radians; _deltaPhi = _[1] % 360 * Radians; _deltaGamma = _.Length > 2 ? _[2] % 360 * Radians : 0;
        return Recenter();
    }

    /// <summary>Returns the projection’s current post-projection planar rotation angle in degrees, which defaults to 0°.</summary>
    public double Angle() => _alpha * Degrees;

    /// <summary>Sets the projection’s post-projection planar rotation angle to the specified angle in degrees.</summary>
    public TSelf Angle(double _)
    {
        _alpha = _ % 360 * Radians;
        return Recenter();
    }

    /// <summary>Returns true if x-reflection is enabled, which defaults to false.</summary>
    public bool ReflectX() => _sx < 0;

    /// <summary>Sets whether or not the x-dimension is reflected (negated) in the output.</summary>
    public TSelf ReflectX(bool _)
    {
        _sx = _ ? -1 : 1;
        return Recenter();
    }

    /// <summary>Returns true if y-reflection is enabled, which defaults to false.</summary>
    public bool ReflectY() => _sy < 0;

    /// <summary>Sets whether or not the y-dimension is reflected (negated) in the output.</summary>
    public TSelf ReflectY(bool _)
    {
        _sy = _ ? -1 : 1;
        return Recenter();
    }

    /// <summary>Returns the projection’s current resampling precision in pixels, which defaults to √0.5 ≅ 0.70710.</summary>
    public double Precision() => Sqrt(_delta2);

    /// <summary>
    /// Sets the threshold for the projection’s adaptive resampling to the specified value in pixels; 0 disables
    /// adaptive resampling.
    /// </summary>
    public TSelf Precision(double _)
    {
        _projectResample = GeoResample.Resample(_projectTransform, _delta2 = _ * _);
        return Reset();
    }

    /// <summary>
    /// Sets the projection’s scale and translate to fit the specified GeoJSON object in the center of the given extent
    /// [[x0, y0], [x1, y1]]. Any clip extent is ignored when determining the new scale and translate.
    /// </summary>
    public TSelf FitExtent(double[][] extent, GeoObject? @object)
    {
        GeoFit.FitExtent(this, extent, @object);
        return Self;
    }

    /// <summary>A convenience method for <see cref="FitExtent(double[][], GeoObject)"/> where the top-left corner of the extent is [0, 0].</summary>
    public TSelf FitSize(double[] size, GeoObject? @object)
    {
        GeoFit.FitSize(this, size, @object);
        return Self;
    }

    /// <summary>A convenience method for <see cref="FitSize(double[], GeoObject)"/> where the height is automatically chosen from the aspect ratio of object and the given constraint on width.</summary>
    public TSelf FitWidth(double width, GeoObject? @object)
    {
        GeoFit.FitWidth(this, width, @object);
        return Self;
    }

    /// <summary>A convenience method for <see cref="FitSize(double[], GeoObject)"/> where the width is automatically chosen from the aspect ratio of object and the given constraint on height.</summary>
    public TSelf FitHeight(double height, GeoObject? @object)
    {
        GeoFit.FitHeight(this, height, @object);
        return Self;
    }

    /// <summary>Like <see cref="FitExtent(double[][], GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public TSelf FitExtent(double[][] extent, IGeoJsonMultiPolygon? @object) => FitExtent(extent, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitSize(double[], GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public TSelf FitSize(double[] size, IGeoJsonMultiPolygon? @object) => FitSize(size, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitWidth(double, GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public TSelf FitWidth(double width, IGeoJsonMultiPolygon? @object) => FitWidth(width, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    /// <summary>Like <see cref="FitHeight(double, GeoObject)"/> for a GeoJSON MultiPolygon such as a d3-contour result.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
    public TSelf FitHeight(double height, IGeoJsonMultiPolygon? @object) => FitHeight(height, GeoJsonMultiPolygonInterop.ToGeoObject(@object));

    private TSelf Recenter()
    {
        var p = _project.Invoke(_lambda, _phi);
        var center = GeoProjectionTransforms.ScaleTranslateRotate(_k, 0, 0, _sx, _sy, _alpha).Invoke(p[0], p[1]);
        var transform = GeoProjectionTransforms.ScaleTranslateRotate(_k, _x - center[0], _y - center[1], _sx, _sy, _alpha);
        _rotate = GeoRotationImpl.RotateRadians(_deltaLambda, _deltaPhi, _deltaGamma);
        _projectTransform = GeoCompose.Compose(_project, transform);
        _projectRotateTransform = GeoCompose.Compose(_rotate, _projectTransform);
        _projectResample = GeoResample.Resample(_projectTransform, _delta2);
        return Reset();
    }

    private TSelf Reset()
    {
        _cache = _cacheStream = null;
        return Self;
    }

    bool IGeoFittable.HasClipExtent => true;

    double[][]? IGeoFittable.GetClipExtent() => ClipExtent();

    void IGeoFittable.SetClipExtent(double[][]? extent) => ClipExtent(extent);

    void IGeoFittable.SetScale(double k) => Scale(k);

    void IGeoFittable.SetTranslate(double[] translate) => Translate(translate);
}

/// <summary>
/// A projection created by <see cref="D3.GeoProjection(GeoRawProjection)"/> or a <see cref="D3.GeoProjectionMutator{TArgs}"/>,
/// and the type of most built-in projections (equirectangular, orthographic…).
/// </summary>
public sealed class GeoProjection : GeoProjection<GeoProjection>
{
    internal GeoProjection() { }
}

public static partial class D3
{
    /// <summary>Constructs a new projection from the specified raw projection.</summary>
    public static D3Net.GeoProjection GeoProjection(GeoRawProjection project) => new D3Net.GeoProjection().Mutate(project);

    /// <summary>
    /// Constructs a new projection from the specified raw projection factory and returns a “mutate” function to call
    /// whenever the raw projection changes. The factory must return a raw projection. The returned function returns the
    /// associated projection (always the same object), recomputed for the raw projection obtained from the arguments.
    /// </summary>
    public static Func<TArgs, D3Net.GeoProjection> GeoProjectionMutator<TArgs>(Func<TArgs, GeoRawProjection> projectAt)
    {
        var projection = new D3Net.GeoProjection();
        return args => projection.Mutate(projectAt(args));
    }
}
