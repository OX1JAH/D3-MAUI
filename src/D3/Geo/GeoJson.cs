// No JS source file: d3-geo consumes plain GeoJSON objects (RFC 7946) dispatching on their "type" string. This file
// is the strongly typed C# object model of those objects plus a System.Text.Json loader.
using System.Text.Json;

namespace D3Net;

/// <summary>
/// A GeoJSON object as consumed by d3-geo: a geometry (<see cref="GeoGeometry"/>), a <see cref="GeoFeature"/> or a
/// <see cref="GeoFeatureCollection"/>. Positions are <c>double[]</c> <c>[longitude, latitude]</c> in degrees (an
/// optional third value is passed through as the stream's z).
/// </summary>
public abstract class GeoObject
{
    /// <summary>The GeoJSON <c>type</c> string ("Point", "Feature", "Sphere"…).</summary>
    public abstract string Type { get; }

    /// <summary>Parses GeoJSON text (see <see cref="GeoJson.Parse(string)"/>).</summary>
    public static GeoObject? Parse(string json) => GeoJson.Parse(json);
}

/// <summary>A GeoJSON geometry object (or d3's <see cref="GeoSphere"/>, or an object of an unknown type).</summary>
public abstract class GeoGeometry : GeoObject
{
}

/// <summary>d3's special <c>{type: "Sphere"}</c> geometry: the whole globe.</summary>
public sealed class GeoSphere : GeoGeometry
{
    /// <inheritdoc/>
    public override string Type => "Sphere";
}

/// <summary>A GeoJSON Point.</summary>
public sealed class GeoPoint(double[] coordinates) : GeoGeometry
{
    /// <inheritdoc/>
    public override string Type => "Point";

    /// <summary>The position <c>[longitude, latitude]</c>.</summary>
    public double[] Coordinates { get; set; } = coordinates;
}

/// <summary>A GeoJSON MultiPoint.</summary>
public sealed class GeoMultiPoint(List<double[]> coordinates) : GeoGeometry
{
    /// <summary>Creates a MultiPoint from any sequence of positions (copied).</summary>
    public GeoMultiPoint(IEnumerable<double[]> coordinates) : this(coordinates.ToList()) { }

    /// <inheritdoc/>
    public override string Type => "MultiPoint";

    /// <summary>The positions.</summary>
    public List<double[]> Coordinates { get; set; } = coordinates;
}

/// <summary>A GeoJSON LineString.</summary>
public sealed class GeoLineString(List<double[]> coordinates) : GeoGeometry
{
    /// <summary>Creates a LineString from any sequence of positions (copied).</summary>
    public GeoLineString(IEnumerable<double[]> coordinates) : this(coordinates.ToList()) { }

    /// <inheritdoc/>
    public override string Type => "LineString";

    /// <summary>The positions.</summary>
    public List<double[]> Coordinates { get; set; } = coordinates;
}

/// <summary>A GeoJSON MultiLineString.</summary>
public sealed class GeoMultiLineString(List<List<double[]>> coordinates) : GeoGeometry
{
    /// <summary>Creates a MultiLineString from nested sequences (copied).</summary>
    public GeoMultiLineString(IEnumerable<IEnumerable<double[]>> coordinates)
        : this(coordinates.Select(l => l.ToList()).ToList()) { }

    /// <inheritdoc/>
    public override string Type => "MultiLineString";

    /// <summary>The lines, each a list of positions.</summary>
    public List<List<double[]>> Coordinates { get; set; } = coordinates;
}

/// <summary>A GeoJSON Polygon: a list of linear rings (closed: the first and last positions are equal); the first is the exterior ring, the others are holes.</summary>
public sealed class GeoPolygon(List<List<double[]>> coordinates) : GeoGeometry
{
    /// <summary>Creates a Polygon from nested sequences (copied).</summary>
    public GeoPolygon(IEnumerable<IEnumerable<double[]>> coordinates)
        : this(coordinates.Select(r => r.ToList()).ToList()) { }

    /// <inheritdoc/>
    public override string Type => "Polygon";

    /// <summary>The rings, each a list of positions.</summary>
    public List<List<double[]>> Coordinates { get; set; } = coordinates;
}

/// <summary>
/// A GeoJSON MultiPolygon. The coordinates have the same shape as d3-contour's <c>ContourMultiPolygon.Coordinates</c>
/// (<c>List&lt;List&lt;List&lt;double[]&gt;&gt;&gt;</c>), so a contour can be adapted without copying:
/// <c>new GeoMultiPolygon(contour.Coordinates)</c>.
/// </summary>
public sealed class GeoMultiPolygon(List<List<List<double[]>>> coordinates) : GeoGeometry
{
    /// <summary>Creates a MultiPolygon from nested sequences (copied).</summary>
    public GeoMultiPolygon(IEnumerable<IEnumerable<IEnumerable<double[]>>> coordinates)
        : this(coordinates.Select(p => p.Select(r => r.ToList()).ToList()).ToList()) { }

    /// <inheritdoc/>
    public override string Type => "MultiPolygon";

    /// <summary>The polygons, each a list of rings.</summary>
    public List<List<List<double[]>>> Coordinates { get; set; } = coordinates;
}

/// <summary>A GeoJSON GeometryCollection. Null entries are allowed and ignored, as in d3.</summary>
public sealed class GeoGeometryCollection(List<GeoGeometry?> geometries) : GeoGeometry
{
    /// <summary>Creates a GeometryCollection from any sequence of geometries (copied).</summary>
    public GeoGeometryCollection(IEnumerable<GeoGeometry?> geometries) : this(geometries.ToList()) { }

    /// <inheritdoc/>
    public override string Type => "GeometryCollection";

    /// <summary>The geometries.</summary>
    public List<GeoGeometry?> Geometries { get; set; } = geometries;
}

/// <summary>
/// An object whose <c>type</c> d3-geo does not know (e.g. <c>{type: "Unknown"}</c>), or a Feature/FeatureCollection
/// found where a geometry is expected. d3-geo ignores it.
/// </summary>
public sealed class GeoUnknown(string type) : GeoGeometry
{
    /// <inheritdoc/>
    public override string Type { get; } = type;
}

/// <summary>A GeoJSON Feature. A null geometry is allowed (the feature is then ignored by d3-geo).</summary>
public sealed class GeoFeature(GeoGeometry? geometry, Dictionary<string, object?>? properties = null, object? id = null) : GeoObject
{
    /// <inheritdoc/>
    public override string Type => "Feature";

    /// <summary>The geometry, or null.</summary>
    public GeoGeometry? Geometry { get; set; } = geometry;

    /// <summary>The properties (JSON values: null, bool, double, string, <c>List&lt;object?&gt;</c>, <c>Dictionary&lt;string, object?&gt;</c>), or null.</summary>
    public Dictionary<string, object?>? Properties { get; set; } = properties;

    /// <summary>The identifier (string or double), or null.</summary>
    public object? Id { get; set; } = id;
}

/// <summary>A GeoJSON FeatureCollection.</summary>
public sealed class GeoFeatureCollection(List<GeoFeature> features) : GeoObject
{
    /// <summary>Creates a FeatureCollection from any sequence of features (copied).</summary>
    public GeoFeatureCollection(IEnumerable<GeoFeature> features) : this(features.ToList()) { }

    /// <inheritdoc/>
    public override string Type => "FeatureCollection";

    /// <summary>The features.</summary>
    public List<GeoFeature> Features { get; set; } = features;
}

/// <summary>Loads GeoJSON text or <see cref="JsonElement"/>s into the <see cref="GeoObject"/> model.</summary>
public static class GeoJson
{
    /// <summary>
    /// Parses GeoJSON text. JSON <c>null</c> gives null; an object with an unknown or missing <c>type</c> gives a
    /// <see cref="GeoUnknown"/> (ignored by d3-geo, as in JS).
    /// </summary>
    public static GeoObject? Parse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        return FromJson(doc.RootElement);
    }

    /// <summary>Converts a parsed JSON value (see <see cref="Parse(string)"/>).</summary>
    public static GeoObject? FromJson(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object) return null;
        var type = TypeOf(element);
        switch (type)
        {
            case "Feature":
                return ReadFeature(element);
            case "FeatureCollection":
            {
                var features = new List<GeoFeature>();
                if (element.TryGetProperty("features", out var fs) && fs.ValueKind == JsonValueKind.Array)
                    foreach (var f in fs.EnumerateArray())
                        features.Add(ReadFeature(f));
                return new GeoFeatureCollection(features);
            }
            default:
                return GeometryFromJson(element);
        }
    }

    /// <summary>Converts a parsed JSON value in geometry position (a Feature here is an unknown geometry, as in d3).</summary>
    public static GeoGeometry? GeometryFromJson(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object) return null;
        var type = TypeOf(element);
        element.TryGetProperty("coordinates", out var c);
        switch (type)
        {
            case "Sphere": return new GeoSphere();
            case "Point": return new GeoPoint(Position(c));
            case "MultiPoint": return new GeoMultiPoint(Positions(c));
            case "LineString": return new GeoLineString(Positions(c));
            case "MultiLineString": return new GeoMultiLineString(Positions2(c));
            case "Polygon": return new GeoPolygon(Positions2(c));
            case "MultiPolygon":
            {
                var list = new List<List<List<double[]>>>();
                if (c.ValueKind == JsonValueKind.Array)
                    foreach (var p in c.EnumerateArray()) list.Add(Positions2(p));
                return new GeoMultiPolygon(list);
            }
            case "GeometryCollection":
            {
                var list = new List<GeoGeometry?>();
                if (element.TryGetProperty("geometries", out var gs) && gs.ValueKind == JsonValueKind.Array)
                    foreach (var g in gs.EnumerateArray()) list.Add(GeometryFromJson(g));
                return new GeoGeometryCollection(list);
            }
            default: return new GeoUnknown(type ?? "");
        }
    }

    /// <summary>Converts a JSON value to a plain .NET value: null, bool, double, string, <c>List&lt;object?&gt;</c> or <c>Dictionary&lt;string, object?&gt;</c>.</summary>
    public static object? ToValue(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Null:
            case JsonValueKind.Undefined: return null;
            case JsonValueKind.True: return true;
            case JsonValueKind.False: return false;
            case JsonValueKind.Number: return element.GetDouble();
            case JsonValueKind.String: return element.GetString();
            case JsonValueKind.Array: return element.EnumerateArray().Select(ToValue).ToList();
            default:
            {
                var d = new Dictionary<string, object?>();
                foreach (var p in element.EnumerateObject()) d[p.Name] = ToValue(p.Value);
                return d;
            }
        }
    }

    private static string? TypeOf(JsonElement element) =>
        element.TryGetProperty("type", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;

    private static GeoFeature ReadFeature(JsonElement f)
    {
        GeoGeometry? geometry = null;
        Dictionary<string, object?>? properties = null;
        object? id = null;
        if (f.ValueKind == JsonValueKind.Object)
        {
            if (f.TryGetProperty("geometry", out var g)) geometry = GeometryFromJson(g);
            if (f.TryGetProperty("properties", out var p)) properties = ToValue(p) as Dictionary<string, object?>;
            if (f.TryGetProperty("id", out var i)) id = ToValue(i);
        }
        return new GeoFeature(geometry, properties, id);
    }

    /// <summary>Reads a JSON position; non-numbers become NaN.</summary>
    public static double[] Position(JsonElement c)
    {
        if (c.ValueKind != JsonValueKind.Array) return [];
        var p = new double[c.GetArrayLength()];
        var i = 0;
        foreach (var v in c.EnumerateArray()) p[i++] = v.ValueKind == JsonValueKind.Number ? v.GetDouble() : double.NaN;
        return p;
    }

    private static List<double[]> Positions(JsonElement c)
    {
        var list = new List<double[]>();
        if (c.ValueKind == JsonValueKind.Array)
            foreach (var p in c.EnumerateArray()) list.Add(Position(p));
        return list;
    }

    private static List<List<double[]>> Positions2(JsonElement c)
    {
        var list = new List<List<double[]>>();
        if (c.ValueKind == JsonValueKind.Array)
            foreach (var p in c.EnumerateArray()) list.Add(Positions(p));
        return list;
    }
}
