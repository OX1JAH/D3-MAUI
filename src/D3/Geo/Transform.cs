// Port of d3-geo/src/transform.js
namespace D3Net;

/// <summary>
/// The methods of a custom geometric transform for <see cref="D3.GeoTransform"/> (JS <c>{point(x, y) {…}, …}</c>).
/// Each delegate receives the <see cref="GeoTransformStream"/> as its first argument (JS <c>this</c>); use
/// <see cref="GeoTransformStream.Stream"/> (JS <c>this.stream</c>) to pass geometry downstream. A method left null
/// keeps the default, which passes the call through unchanged (the default <c>point</c> forwards only x and y).
/// </summary>
public sealed class GeoTransformMethods
{
    /// <summary>The <c>point(x, y, z)</c> method.</summary>
    public Action<GeoTransformStream, double, double, double>? Point { get; init; }

    /// <summary>The <c>sphere()</c> method.</summary>
    public Action<GeoTransformStream>? Sphere { get; init; }

    /// <summary>The <c>lineStart()</c> method.</summary>
    public Action<GeoTransformStream>? LineStart { get; init; }

    /// <summary>The <c>lineEnd()</c> method.</summary>
    public Action<GeoTransformStream>? LineEnd { get; init; }

    /// <summary>The <c>polygonStart()</c> method.</summary>
    public Action<GeoTransformStream>? PolygonStart { get; init; }

    /// <summary>The <c>polygonEnd()</c> method.</summary>
    public Action<GeoTransformStream>? PolygonEnd { get; init; }
}

/// <summary>A stream created by a <see cref="GeoTransform"/> (JS <c>TransformStream</c>).</summary>
public sealed class GeoTransformStream : IGeoStream
{
    private readonly GeoTransformMethods _methods;

    internal GeoTransformStream(GeoTransformMethods methods, IGeoStream stream)
    {
        _methods = methods;
        Stream = stream;
    }

    /// <summary>The output stream (JS <c>this.stream</c>).</summary>
    public IGeoStream Stream { get; set; }

    /// <inheritdoc/>
    public void Point(double x, double y, double z = double.NaN)
    {
        if (_methods.Point != null) _methods.Point(this, x, y, z);
        else Stream.Point(x, y);
    }

    /// <inheritdoc/>
    public void Sphere()
    {
        if (_methods.Sphere != null) _methods.Sphere(this);
        else Stream.Sphere();
    }

    /// <inheritdoc/>
    public void LineStart()
    {
        if (_methods.LineStart != null) _methods.LineStart(this);
        else Stream.LineStart();
    }

    /// <inheritdoc/>
    public void LineEnd()
    {
        if (_methods.LineEnd != null) _methods.LineEnd(this);
        else Stream.LineEnd();
    }

    /// <inheritdoc/>
    public void PolygonStart()
    {
        if (_methods.PolygonStart != null) _methods.PolygonStart(this);
        else Stream.PolygonStart();
    }

    /// <inheritdoc/>
    public void PolygonEnd()
    {
        if (_methods.PolygonEnd != null) _methods.PolygonEnd(this);
        else Stream.PolygonEnd();
    }
}

/// <summary>A custom geometric transform (JS <c>{stream: transformer(methods)}</c>), usable as a <see cref="GeoPath"/> projection.</summary>
public sealed class GeoTransform : IGeoStreamTransform
{
    private readonly Func<IGeoStream, IGeoStream> _stream;

    internal GeoTransform(GeoTransformMethods methods) => _stream = GeoTransformer.Transformer(methods);

    /// <summary>Returns a new <see cref="GeoTransformStream"/> wrapping the specified output stream.</summary>
    public IGeoStream Stream(IGeoStream stream) => _stream(stream);
}

internal static class GeoTransformer
{
    internal static Func<IGeoStream, IGeoStream> Transformer(GeoTransformMethods methods) =>
        stream => new GeoTransformStream(methods, stream);

    /// <summary>
    /// <c>transformer({point: function(x, y) {…}})</c> as used internally (projection/index.js, identity.js,
    /// resample.js): only <c>point</c> is customized; the others pass through.
    /// </summary>
    internal static Func<IGeoStream, IGeoStream> PointTransformer(Action<IGeoStream, double, double> point) =>
        stream => new PointTransformStream(point, stream);

    private sealed class PointTransformStream(Action<IGeoStream, double, double> point, IGeoStream stream) : IGeoStream
    {
        public void Point(double x, double y, double z = double.NaN) => point(stream, x, y);
        public void Sphere() => stream.Sphere();
        public void LineStart() => stream.LineStart();
        public void LineEnd() => stream.LineEnd();
        public void PolygonStart() => stream.PolygonStart();
        public void PolygonEnd() => stream.PolygonEnd();
    }
}

public static partial class D3
{
    /// <summary>
    /// Defines an arbitrary transform using the methods defined on the specified methods object. Any undefined methods
    /// will use pass-through methods that propagate inputs to the output stream.
    /// </summary>
    public static D3Net.GeoTransform GeoTransform(GeoTransformMethods methods) => new(methods);
}
