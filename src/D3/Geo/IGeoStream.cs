// No JS source file: the C# form of d3-geo's implicit "stream" protocol (README "Streams"), used by
// stream.js, transform.js, clip/*, projection/* and path/*.
namespace D3Net;

/// <summary>
/// A geometry stream: the d3-geo stream protocol. Instead of materializing intermediate representations, streams
/// transform geometry through function calls. <see cref="D3.GeoStream(GeoObject, IGeoStream)"/> converts a GeoJSON object to a sequence of
/// calls on a stream; projections, clips, transforms and <see cref="GeoPath"/> are pipelines of streams.
/// </summary>
/// <remarks>
/// The call sequence is exactly the JavaScript one: a point outside a line or polygon is <c>point</c>; a line is
/// <c>lineStart</c>, <c>point</c>…, <c>lineEnd</c>; a polygon is <c>polygonStart</c>, then each ring as a line (the
/// closing coordinate of each ring is not emitted), then <c>polygonEnd</c>; the sphere is <c>sphere</c>.
/// </remarks>
public interface IGeoStream
{
    /// <summary>
    /// Indicates a point with the specified coordinates <paramref name="x"/> and <paramref name="y"/> (and optionally
    /// <paramref name="z"/>). The coordinate system is unspecified and implementation-dependent; for example,
    /// projection streams require spherical coordinates in degrees as input. Outside the context of a polygon or line,
    /// a point indicates a point geometry object (Point or MultiPoint). Within a line or polygon ring, the point
    /// indicates a control point. A JS <c>undefined</c> third argument is <see cref="double.NaN"/>.
    /// </summary>
    void Point(double x, double y, double z = double.NaN);

    /// <summary>Indicates the sphere (the globe; the unit sphere centered at ⟨0,0,0⟩).</summary>
    void Sphere();

    /// <summary>Indicates the start of a line or ring. Within a polygon, indicates the start of a ring.</summary>
    void LineStart();

    /// <summary>Indicates the end of a line or ring. Within a polygon, indicates the end of a ring.</summary>
    void LineEnd();

    /// <summary>Indicates the start of a polygon. The first line of a polygon indicates the exterior ring, and any subsequent lines indicate interior holes.</summary>
    void PolygonStart();

    /// <summary>Indicates the end of a polygon.</summary>
    void PolygonEnd();
}

/// <summary>The signature of a stream's <c>point</c> method (JS <c>point(x, y[, z])</c>).</summary>
public delegate void GeoPointFunction(double x, double y, double z = double.NaN);

/// <summary>
/// Something that has a <c>stream</c> method — a projection, a <see cref="D3.GeoTransform"/> transform,
/// <see cref="D3.GeoIdentity"/>, <see cref="D3.GeoClipExtent"/>… — as accepted by <see cref="GeoPath.Projection(IGeoStreamTransform?)"/>.
/// </summary>
public interface IGeoStreamTransform
{
    /// <summary>
    /// Returns a stream that transforms the geometry it receives and passes the result to the specified output
    /// <paramref name="stream"/>. Implementations may return a cached stream when called repeatedly with the same
    /// output stream (identity comparison), as d3's projections do.
    /// </summary>
    IGeoStream Stream(IGeoStream stream);
}

/// <summary>
/// A stream whose methods are settable delegates — the C# form of a JavaScript object literal such as
/// <c>{point(x, y) {…}, lineStart() {…}}</c>. A method left null behaves like a missing JS method: calling it throws
/// (<c>stream.lineStart is not a function</c>). Delegates may be reassigned at any time, as d3's own streams do.
/// </summary>
public class GeoStreamObject : IGeoStream
{
    /// <summary>The <c>point(x, y, z)</c> method.</summary>
    public GeoPointFunction? Point { get; set; }

    /// <summary>The <c>sphere()</c> method.</summary>
    public Action? Sphere { get; set; }

    /// <summary>The <c>lineStart()</c> method.</summary>
    public Action? LineStart { get; set; }

    /// <summary>The <c>lineEnd()</c> method.</summary>
    public Action? LineEnd { get; set; }

    /// <summary>The <c>polygonStart()</c> method.</summary>
    public Action? PolygonStart { get; set; }

    /// <summary>The <c>polygonEnd()</c> method.</summary>
    public Action? PolygonEnd { get; set; }

    void IGeoStream.Point(double x, double y, double z) => (Point ?? throw NotAFunction("point"))(x, y, z);

    void IGeoStream.Sphere() => (Sphere ?? throw NotAFunction("sphere"))();

    void IGeoStream.LineStart() => (LineStart ?? throw NotAFunction("lineStart"))();

    void IGeoStream.LineEnd() => (LineEnd ?? throw NotAFunction("lineEnd"))();

    void IGeoStream.PolygonStart() => (PolygonStart ?? throw NotAFunction("polygonStart"))();

    void IGeoStream.PolygonEnd() => (PolygonEnd ?? throw NotAFunction("polygonEnd"))();

    private static InvalidOperationException NotAFunction(string name) => new($"stream.{name} is not a function");
}
