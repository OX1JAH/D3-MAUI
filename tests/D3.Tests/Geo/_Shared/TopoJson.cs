// Test helper: port of the parts of topojson-client 3.1.0 used by d3-geo's tests
// (src/feature.js, src/mesh.js, src/stitch.js, src/transform.js, src/reverse.js, src/identity.js).
using System.Text.Json;

namespace D3Net.Tests;

/// <summary>A TopoJSON topology loaded from JSON (topology.arcs, topology.transform, topology.objects).</summary>
public sealed class TopoTopology
{
    public required List<double[][]> Arcs { get; init; }
    public double[]? Scale { get; init; }
    public double[]? Translate { get; init; }
    public required Dictionary<string, TopoGeometry> Objects { get; init; }

    public bool HasTransform => Scale != null;

    public static TopoTopology Parse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var arcs = new List<double[][]>();
        foreach (var arc in root.GetProperty("arcs").EnumerateArray())
            arcs.Add(arc.EnumerateArray().Select(GeoJson.Position).ToArray());
        double[]? scale = null, translate = null;
        if (root.TryGetProperty("transform", out var t) && t.ValueKind == JsonValueKind.Object)
        {
            scale = GeoJson.Position(t.GetProperty("scale"));
            translate = GeoJson.Position(t.GetProperty("translate"));
        }
        var objects = new Dictionary<string, TopoGeometry>();
        foreach (var p in root.GetProperty("objects").EnumerateObject()) objects[p.Name] = TopoGeometry.Read(p.Value);
        return new TopoTopology { Arcs = arcs, Scale = scale, Translate = translate, Objects = objects };
    }
}

/// <summary>A TopoJSON geometry object (reference identity matters for mesh filters, as in JS).</summary>
public sealed class TopoGeometry
{
    public required string? Type { get; init; }
    public object? Id { get; init; }
    public Dictionary<string, object?>? Properties { get; init; }
    public bool HasBbox { get; init; }
    public JsonElement Arcs { get; init; }
    public JsonElement Coordinates { get; init; }
    public List<TopoGeometry> Geometries { get; init; } = [];

    internal static TopoGeometry Read(JsonElement o)
    {
        var type = o.TryGetProperty("type", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;
        return new TopoGeometry
        {
            Type = type,
            Id = o.TryGetProperty("id", out var id) ? GeoJson.ToValue(id) : null,
            Properties = o.TryGetProperty("properties", out var p) ? GeoJson.ToValue(p) as Dictionary<string, object?> : null,
            HasBbox = o.TryGetProperty("bbox", out var b) && b.ValueKind != JsonValueKind.Null,
            Arcs = o.TryGetProperty("arcs", out var a) ? a.Clone() : default,
            Coordinates = o.TryGetProperty("coordinates", out var c) ? c.Clone() : default,
            Geometries = type == "GeometryCollection" && o.TryGetProperty("geometries", out var g)
                ? g.EnumerateArray().Select(Read).ToList()
                : []
        };
    }
}

/// <summary>topojson.feature and topojson.mesh.</summary>
public static class TopoJson
{
    /// <summary>topojson.feature(topology, o).</summary>
    public static GeoObject Feature(TopoTopology topology, TopoGeometry o) =>
        o.Type == "GeometryCollection"
            ? new GeoFeatureCollection(o.Geometries.Select(g => FeatureOne(topology, g)).ToList())
            : FeatureOne(topology, o);

    private static GeoFeature FeatureOne(TopoTopology topology, TopoGeometry o) =>
        new(Object(topology, o), o.Properties ?? [], o.Id);

    private static Func<double[], int, double[]> Transform(TopoTopology topology)
    {
        if (!topology.HasTransform) return (p, _) => p;
        double x0 = 0, y0 = 0,
            kx = topology.Scale![0],
            ky = topology.Scale[1],
            dx = topology.Translate![0],
            dy = topology.Translate[1];
        return (input, i) =>
        {
            if (i == 0) x0 = y0 = 0;
            int j = 2, n = input.Length;
            var output = new double[n];
            output[0] = (x0 += input[0]) * kx + dx;
            output[1] = (y0 += input[1]) * ky + dy;
            while (j < n) { output[j] = input[j]; ++j; }
            return output;
        };
    }

    private static void Reverse(List<double[]> array, int n)
    {
        double[] t;
        int j = array.Count, i = j - n;
        while (i < --j) { t = array[i]; array[i++] = array[j]; array[j] = t; }
    }

    /// <summary>topojson object(topology, o): converts a TopoJSON geometry to a GeoJSON geometry (null for unknown types).</summary>
    public static GeoGeometry? Object(TopoTopology topology, TopoGeometry o) =>
        Object(topology, o.Type, o.Arcs.ValueKind == JsonValueKind.Undefined ? null : ToArcIndexes(o.Arcs), o);

    private static object ToArcIndexes(JsonElement e) =>
        e.ValueKind == JsonValueKind.Array ? e.EnumerateArray().Select(ToArcIndexes).ToList() : e.GetInt32();

    private static GeoGeometry? Object(TopoTopology topology, string? type, object? arcsSpec, TopoGeometry? o)
    {
        var transformPoint = Transform(topology);
        var arcs = topology.Arcs;

        void arc(int i, List<double[]> points)
        {
            if (points.Count != 0) points.RemoveAt(points.Count - 1);
            var a = arcs[i < 0 ? ~i : i];
            int k = 0, n = a.Length;
            for (; k < n; ++k) points.Add(transformPoint(a[k], k));
            if (i < 0) Reverse(points, n);
        }

        double[] point(double[] p) => transformPoint(p, 0);

        List<double[]> line(List<object> arcList)
        {
            var points = new List<double[]>();
            for (int i = 0, n = arcList.Count; i < n; ++i) arc((int)arcList[i], points);
            if (points.Count < 2 && points.Count > 0) points.Add(points[0]); // This should never happen per the specification.
            return points;
        }

        List<double[]> ring(List<object> arcList)
        {
            var points = line(arcList);
            while (points.Count < 4) points.Add(points[0]); // This may happen if an arc has only two points.
            return points;
        }

        List<List<double[]>> polygon(List<object> arcList) => arcList.Select(a => ring((List<object>)a)).ToList();

        GeoGeometry? geometry(string? t, object? a, TopoGeometry? g)
        {
            switch (t)
            {
                case "GeometryCollection": return new GeoGeometryCollection(g!.Geometries.Select(c => geometry(c.Type, c.Arcs.ValueKind == JsonValueKind.Undefined ? null : ToArcIndexes(c.Arcs), c)).ToList());
                case "Point": return new GeoPoint(point(GeoJson.Position(g!.Coordinates)));
                case "MultiPoint": return new GeoMultiPoint(g!.Coordinates.EnumerateArray().Select(p => point(GeoJson.Position(p))).ToList());
                case "LineString": return new GeoLineString(line((List<object>)a!));
                case "MultiLineString": return new GeoMultiLineString(((List<object>)a!).Select(l => line((List<object>)l)).ToList());
                case "Polygon": return new GeoPolygon(polygon((List<object>)a!));
                case "MultiPolygon": return new GeoMultiPolygon(((List<object>)a!).Select(p => polygon((List<object>)p)).ToList());
                default: return null;
            }
        }

        return geometry(type, arcsSpec, o);
    }

    /// <summary>topojson.mesh(topology, object, filter).</summary>
    public static GeoMultiLineString Mesh(TopoTopology topology, TopoGeometry @object, Func<TopoGeometry, TopoGeometry, bool>? filter = null)
    {
        var arcs = ExtractArcs(@object, filter);
        var stitched = Stitch(topology, arcs);
        var spec = stitched.Select(f => (object)f.Cast<object>().ToList()).ToList();
        return (GeoMultiLineString)Object(topology, "MultiLineString", spec, null)!;
    }

    private static List<int> ExtractArcs(TopoGeometry @object, Func<TopoGeometry, TopoGeometry, bool>? filter)
    {
        var arcs = new List<int>();
        var geomsByArc = new SortedDictionary<int, List<(int i, TopoGeometry g)>>();
        TopoGeometry geom = @object;

        void extract0(int i)
        {
            var j = i < 0 ? ~i : i;
            if (!geomsByArc.TryGetValue(j, out var list)) geomsByArc[j] = list = [];
            list.Add((i, geom));
        }

        void extract1(JsonElement a) { foreach (var x in a.EnumerateArray()) extract0(x.GetInt32()); }
        void extract2(JsonElement a) { foreach (var x in a.EnumerateArray()) extract1(x); }
        void extract3(JsonElement a) { foreach (var x in a.EnumerateArray()) extract2(x); }

        void geometry(TopoGeometry o)
        {
            geom = o;
            switch (o.Type)
            {
                case "GeometryCollection": o.Geometries.ForEach(geometry); break;
                case "LineString": extract1(o.Arcs); break;
                case "MultiLineString": case "Polygon": extract2(o.Arcs); break;
                case "MultiPolygon": extract3(o.Arcs); break;
            }
        }

        geometry(@object);

        foreach (var geoms in geomsByArc.Values)
        {
            if (filter == null) arcs.Add(geoms[0].i);
            else if (filter(geoms[0].g, geoms[^1].g)) arcs.Add(geoms[0].i);
        }

        return arcs;
    }

    private sealed class Fragment
    {
        public List<int> Items = [];
        public string? Start, End; // JS f.start / f.end, used only as object keys (String(point))
    }

    private static string Key(double[] p) => string.Join(",", p.Select(Js.NumberToString));

    private static string Key(string? s) => s ?? "undefined";

    private static List<List<int>> Stitch(TopoTopology topology, List<int> arcs)
    {
        var stitchedArcs = new HashSet<int>();
        var fragmentByStart = new JsMap<string, Fragment>();
        var fragmentByEnd = new JsMap<string, Fragment>();
        var fragments = new List<List<int>>();
        var emptyIndex = -1;

        // Stitch empty arcs first, since they may be subsumed by other arcs.
        for (var j = 0; j < arcs.Count; ++j)
        {
            var i = arcs[j];
            var arc = topology.Arcs[i < 0 ? ~i : i];
            if (arc.Length < 3 && !Js.Truthy(arc[1][0]) && !Js.Truthy(arc[1][1]))
            {
                var t = arcs[++emptyIndex]; arcs[emptyIndex] = i; arcs[j] = t;
            }
        }

        (double[] start, double[] end) ends(int i)
        {
            var arc = topology.Arcs[i < 0 ? ~i : i];
            var p0 = arc[0];
            double[] p1;
            if (topology.HasTransform)
            {
                p1 = [0, 0];
                foreach (var dp in arc) { p1[0] += dp[0]; p1[1] += dp[1]; }
            }
            else p1 = arc[^1];
            return i < 0 ? (p1, p0) : (p0, p1);
        }

        foreach (var i in arcs)
        {
            var e = ends(i);
            string start = Key(e.start), end = Key(e.end);
            Fragment? f, g;

            if ((f = fragmentByEnd.Get(start)) != null)
            {
                fragmentByEnd.Delete(Key(f.End));
                f.Items.Add(i);
                f.End = end;
                if ((g = fragmentByStart.Get(end)) != null)
                {
                    fragmentByStart.Delete(Key(g.Start));
                    var fg = g == f ? f : new Fragment { Items = [.. f.Items, .. g.Items] };
                    fg.Start = f.Start; fg.End = g.End;
                    fragmentByEnd.Set(Key(fg.End), fg);
                    fragmentByStart.Set(Key(fg.Start), fg);
                }
                else
                {
                    fragmentByEnd.Set(Key(f.End), f);
                    fragmentByStart.Set(Key(f.Start), f);
                }
            }
            else if ((f = fragmentByStart.Get(end)) != null)
            {
                fragmentByStart.Delete(Key(f.Start));
                f.Items.Insert(0, i);
                f.Start = start;
                if ((g = fragmentByEnd.Get(start)) != null)
                {
                    fragmentByEnd.Delete(Key(g.End));
                    var gf = g == f ? f : new Fragment { Items = [.. g.Items, .. f.Items] };
                    gf.Start = g.Start; gf.End = f.End;
                    fragmentByEnd.Set(Key(gf.End), gf);
                    fragmentByStart.Set(Key(gf.Start), gf);
                }
                else
                {
                    fragmentByEnd.Set(Key(f.End), f);
                    fragmentByStart.Set(Key(f.Start), f);
                }
            }
            else
            {
                f = new Fragment { Items = [i], Start = start, End = end };
                fragmentByEnd.Set(end, f);
                fragmentByStart.Set(start, f);
            }
        }

        void flush(JsMap<string, Fragment> byEnd, JsMap<string, Fragment> byStart)
        {
            foreach (var f in byEnd.Values().ToList())
            {
                byStart.Delete(Key(f.Start));
                f.Start = null;
                f.End = null;
                foreach (var i in f.Items) stitchedArcs.Add(i < 0 ? ~i : i);
                fragments.Add(f.Items);
            }
        }

        flush(fragmentByEnd, fragmentByStart);
        flush(fragmentByStart, fragmentByEnd);
        foreach (var i in arcs) if (!stitchedArcs.Contains(i < 0 ? ~i : i)) fragments.Add([i]);

        return fragments;
    }
}

/// <summary>Loads the test data files (cached).</summary>
public static class GeoTestData
{
    private static readonly Lazy<TopoTopology> UsTopo = new(() => TopoTopology.Parse(File.ReadAllText(TestPaths.Data("Geo", "data", "us-10m.json"))));

    /// <summary>test/data/us-10m.json as a topology.</summary>
    public static TopoTopology Us10m => UsTopo.Value;

    private static string World50mPath => TestPaths.Data("Geo", "data", "world-50m.json");

    /// <summary>True if world-atlas world/50m.json was provided (see <see cref="WorldFactAttribute"/>).</summary>
    public static bool HasWorld50m => File.Exists(World50mPath);

    private static readonly Lazy<TopoTopology> WorldTopo = new(() => TopoTopology.Parse(File.ReadAllText(World50mPath)));

    /// <summary>world-atlas@1.1.4 world/50m.json as a topology.</summary>
    public static TopoTopology World50m => WorldTopo.Value;

    /// <summary>JSON.parse(readFileSync("./test/data/ny.json")).</summary>
    public static GeoObject Ny() => GeoJson.Parse(File.ReadAllText(TestPaths.Data("Geo", "data", "ny.json")))!;
}
