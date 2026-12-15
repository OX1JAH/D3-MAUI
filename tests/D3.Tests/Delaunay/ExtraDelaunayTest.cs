// Extra tests (no JS counterpart): every observable output of Delaunay and Voronoi must be identical to the JS.
// expected value from node d3@7.9.2 (d3-delaunay 6.0.6 sources from upstream/, with upstream/delaunator 5.1.0 and
// robust-predicates 3.0.3), dumped to data/expected.json by data/gen-data.mjs. The script also runs every case through
// d3-main/node_modules/d3-delaunay (dist) and found no difference.
// Numbers are encoded as JS String(x) ("-0" for negative zero), so string equality is bit equality.
using System.Text.Json;

namespace D3Net.Tests;

public class ExtraDelaunayTest
{
    private static readonly Lazy<Dictionary<string, JsonElement>> all = new(() =>
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Delaunay", "data", "expected.json")));
        return doc.RootElement.EnumerateArray().ToDictionary(c => c.GetProperty("name").GetString()!, c => c.Clone());
    });

    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var name in all.Value.Keys) data.Add(name);
        return data;
    }

    // The LCG of gen-data.mjs: s = (s * 1664525 + 1013904223) >>> 0; return s / 2^32.
    private static Func<double> Lcg(uint seed)
    {
        var s = seed;
        return () => (s = (uint)((s * 1664525UL + 1013904223UL) & 0xFFFFFFFFUL)) / 4294967296.0;
    }

    private static string Enc(double x) => Js.IsNegativeZero(x) ? "-0" : Js.NumberToString(x);

    private static string[]? EncArr(double[]? a) => a?.Select(Enc).ToArray();

    private static string[][]? EncPoly(IEnumerable<double[]>? p) => p?.Select(q => q.Select(Enc).ToArray()).ToArray();

    private static double Dec(JsonElement e) => Js.ToNumber(e.GetString());

    private static void Check(JsonElement expected, string field, object? actual)
    {
        // Polygons built from out-of-range JS reads hold `undefined` (Polygon pushes the raw [x, y]); C# has NaN there
        // (the only representational difference; such points render as "NaN" in path strings in both).
        var e = expected.GetProperty(field).GetRawText().Replace("\"undefined\"", "\"NaN\"");
        var a = JsonSerializer.Serialize(actual);
        if (e != a) Assert.Fail($"{field}: expected {Trim(e)} but got {Trim(a)}");
    }

    private static string Trim(string s) => s.Length > 400 ? s[..400] + "…" : s;

    private static void Snapshot(JsonElement expected, Delaunay delaunay, Voronoi voronoi, List<(double x, double y, int i)> queries)
    {
        var n = delaunay.Points.Length / 2;
        Check(expected, "points", EncArr(delaunay.Points));
        Check(expected, "triangles", delaunay.Triangles);
        Check(expected, "halfedges", delaunay.Halfedges);
        Check(expected, "hull", delaunay.Hull);
        Check(expected, "inedges", delaunay.Inedges);
        Check(expected, "collinear", delaunay.Collinear);
        Check(expected, "render", delaunay.Render());
        Check(expected, "renderHull", delaunay.RenderHull());
        Check(expected, "renderPoints", delaunay.RenderPoints());
        Check(expected, "renderPoints3", delaunay.RenderPoints(3.5));
        Check(expected, "hullPolygon", EncPoly(delaunay.HullPolygon()));
        var nt = delaunay.Triangles.Length / 3;
        Check(expected, "renderTriangle", Enumerable.Range(0, nt).Select(i => delaunay.RenderTriangle(i)).ToArray());
        Check(expected, "trianglePolygons", delaunay.TrianglePolygons().Select(EncPoly).ToArray());
        Check(expected, "delaunayNeighbors", Enumerable.Range(0, n).Select(i => delaunay.Neighbors(i).ToArray()).ToArray());
        Check(expected, "circumcenters", EncArr(voronoi.Circumcenters));
        Check(expected, "vectors", EncArr(voronoi.Vectors));
        Check(expected, "voronoiRender", voronoi.Render());
        Check(expected, "renderBounds", voronoi.RenderBounds());
        Check(expected, "renderCell", Enumerable.Range(0, n).Select(i => voronoi.RenderCell(i)).ToArray());
        Check(expected, "cellPolygon", Enumerable.Range(0, n).Select(i => EncPoly(voronoi.CellPolygon(i))).ToArray());
        Check(expected, "cellPolygonsIndex", voronoi.CellPolygons().Select(c => c.Index).ToArray());
        Check(expected, "voronoiNeighbors", Enumerable.Range(0, n).Select(i => voronoi.Neighbors(i).ToArray()).ToArray());
        Check(expected, "find", queries.Select(q => delaunay.Find(q.x, q.y, q.i)).ToArray());
        Check(expected, "contains", queries.Select(q => n > 0 ? new[] { 0, 1, 2 }.Select(k => voronoi.Contains((q.i + k) % n, q.x, q.y)).ToArray() : []).ToArray());
    }

    // render, renderHull, renderPoints, renderTriangle, hullPolygon, trianglePolygons, neighbors, find (Delaunay);
    // circumcenters, vectors, render, renderBounds, renderCell, cellPolygon, cellPolygons, neighbors, contains
    // (Voronoi) — for random, grid, collinear, duplicate, 0–3 point and issue inputs, with various bounds, before and
    // (for one case) after voronoi.update().
    [Theory]
    [MemberData(nameof(Cases))]
    public void MatchesJs(string name)
    {
        var c = all.Value[name];
        var points = c.GetProperty("input").EnumerateArray().Select(p => p.EnumerateArray().Select(Dec).ToArray()).ToArray();
        var bounds = c.GetProperty("bounds").ValueKind == JsonValueKind.Null ? null : c.GetProperty("bounds").EnumerateArray().Select(Dec).ToArray();
        var queries = c.GetProperty("queries").EnumerateArray()
            .Select(q => q.EnumerateArray().Select(Dec).ToArray()).Select(q => (q[0], q[1], (int)q[2])).ToList();

        var delaunay = Delaunay.From(points);
        var voronoi = bounds != null ? delaunay.Voronoi(bounds) : delaunay.Voronoi();
        Snapshot(c.GetProperty("initial"), delaunay, voronoi, queries);

        if (c.TryGetProperty("updated", out var updated))
        {
            // for (let i = 0; i < p.length; ++i) p[i] = p[i] * 0.9 + (i % 2 ? 5 : 10) + Math.sin(i);
            var p = delaunay.Points;
            for (var i = 0; i < p.Length; ++i) p[i] = p[i] * 0.9 + (i % 2 != 0 ? 5 : 10) + Js.Sin(i);
            Assert.Same(voronoi, voronoi.Update());
            Snapshot(updated, delaunay, voronoi, queries);
        }
    }

    // The seeded inputs regenerated in C# with the same LCG are bit-identical to the ones node used.
    [Fact]
    public void LcgInputsMatchJs()
    {
        var checkedCases = 0;
        foreach (var c in all.Value.Values)
        {
            var gen = c.GetProperty("gen");
            if (gen.ValueKind == JsonValueKind.Null) continue;
            var r = Lcg(gen.GetProperty("seed").GetUInt32());
            var n = gen.GetProperty("n").GetInt32();
            double[][] points;
            if (gen.TryGetProperty("k", out var kk))
            {
                var k = kk.GetDouble();
                points = Enumerable.Range(0, n).Select(_ => { var x = Math.Floor(r() * k); var y = Math.Floor(r() * k); return new[] { x, y }; }).ToArray();
            }
            else
            {
                double x0 = gen.GetProperty("x0").GetDouble(), y0 = gen.GetProperty("y0").GetDouble(), w = gen.GetProperty("w").GetDouble(), h = gen.GetProperty("h").GetDouble();
                points = Enumerable.Range(0, n).Select(_ => { var x = x0 + r() * w; var y = y0 + r() * h; return new[] { x, y }; }).ToArray();
            }
            Assert.Equal(c.GetProperty("input").GetRawText(), JsonSerializer.Serialize(EncPoly(points)));
            ++checkedCases;
        }
        Assert.Equal(8, checkedCases);
    }

    // Invalid bounds throw like the JS (new Error("invalid bounds")); a missing element is undefined (NaN).
    // expected value from node d3@7.9.2
    [Fact]
    public void InvalidBoundsThrow()
    {
        var delaunay = Delaunay.From([[0, 0], [1, 1]]);
        Assert.Equal("invalid bounds", Assert.Throws<ArgumentException>(() => delaunay.Voronoi([1, 0, 0, 1])).Message);
        Assert.Equal("invalid bounds", Assert.Throws<ArgumentException>(() => delaunay.Voronoi([0, 1, 1, 0])).Message);
        Assert.Equal("invalid bounds", Assert.Throws<ArgumentException>(() => delaunay.Voronoi([0, 0, double.NaN, 1])).Message);
        Assert.Equal("invalid bounds", Assert.Throws<ArgumentException>(() => delaunay.Voronoi([0, 0, 1])).Message);
        var v = new Voronoi(delaunay, [0, 0, 0, 0]);
        Assert.Equal("M0,0h0v0h0Z", v.RenderBounds());
    }
}
