// Port of d3-contour/test/snapshot.js and d3-contour/test/snapshots/index.js (with test/jsdom.js: the jsdom
// environment and a fetch that reads files under test/).
//
// The two upstream snapshot tests render an SVG chart through d3-axis, d3-dsv, d3-fetch, d3-geo, d3-scale and
// d3-selection (plus the htl `svg` template and js-beautify) and compare it with test/output/<name>.svg. They are
// ported below, gated on those modules. In addition, ContourSnapshotPathsTest (ungated, at the end of the file)
// checks the part that d3-contour produces: every contour path of both snapshot files is regenerated from the
// density contours, serialized exactly as d3-geo's geoPath() does for planar MultiPolygons (3 decimal digits), and
// compared character for character with the snapshot.
using System.Text;
using System.Text.RegularExpressions;

namespace D3Net.Tests;

#if HAS_GEO && HAS_SCALE && HAS_AXIS && HAS_SELECTION && HAS_FETCH && HAS_DSV
public class ContourSnapshotTest
{
    // Gated because the isolated Contour work project does not compile Geo/Scale/Axis/Selection/Fetch/Dsv; these run
    // in the full test project and in .work/Cleanup3/ContourFull.Work.csproj. Deviations from snapshots/index.js:
    // the htl svg template is built with D3.Create/Append (same elements and attribute order). As in JS, each contour
    // is passed straight to geoPath() (ContourMultiPolygon is an IGeoJsonMultiPolygon, which GeoPath accepts).
    private static async Task<List<(double Waiting, double Eruptions)>> Faithful()
    {
        var rows = await D3.Tsv(TestPaths.Data("Contour", "data", "faithful.tsv"), (DsvRow r) => D3.AutoType(r));
        return rows.Select(d => (Convert.ToDouble(d["waiting"]), Convert.ToDouble(d["eruptions"]))).ToList();
    }

    private const double Width = 960, Height = 500, MarginTop = 20, MarginRight = 30, MarginBottom = 30, MarginLeft = 40;

    private static async Task<string> Chart(string stroke, Func<List<(double Waiting, double Eruptions)>, Func<double, double>, Func<double, double>, IEnumerable<string?>> paths)
    {
        var faithful = await Faithful();

        var x = D3.ScaleLinear()
            .Domain(D3.Extent(faithful, d => d.Waiting).Cast<object?>()).Nice()
            .RangeRound([MarginLeft, Width - MarginRight]);

        var y = D3.ScaleLinear()
            .Domain(D3.Extent(faithful, d => d.Eruptions).Cast<object?>()).Nice()
            .RangeRound([Height - MarginBottom, MarginTop]);

        var svg = D3.Create("svg")
            .Attr("viewBox", "0 0 " + Js.NumberToString(Width) + " " + Js.NumberToString(Height))
            .Attr("width", Width)
            .Attr("height", Height)
            .Attr("style", "max-width: 100%; height: auto; height: intrinsic;");
        svg.Append("g").Attr("transform", "translate(" + Js.NumberToString(MarginLeft) + ",0)").Call(D3.AxisLeft(y)).Call(g => g.Select(".domain").Remove());
        svg.Append("g").Attr("transform", "translate(0," + Js.NumberToString(Height - MarginBottom) + ")").Call(D3.AxisBottom(x)).Call(g => g.Select(".domain").Remove());
        var circles = svg.Append("g");
        foreach (var d in faithful) circles.Append("circle").Attr("cx", x.Invoke(d.Waiting)).Attr("cy", y.Invoke(d.Eruptions)).Attr("r", 2);
        var g2 = svg.Append("g").Attr("fill", "none").Attr("stroke", stroke);
        foreach (var p in paths(faithful, x.Invoke, y.Invoke))
        {
            var path = g2.Append("path");
            if (p is not null) path.Attr("d", p);
        }
        svg.Attr("xmlns", "http://www.w3.org/2000/svg").Attr("xmlns:xlink", "http://www.w3.org/1999/xlink");
        return ((DomElement)svg.Node()!).OuterHTML;
    }

    // js-beautify (indent_size 2) is not available: both sides are compared with the whitespace between tags removed.
    private static string Normalize(string svg) => Regex.Replace(svg, @">\s+<", "><").Trim();

    private static void AssertSnapshot(string name, string actual)
    {
        var expected = File.ReadAllText(TestPaths.Data("Contour", "data", "output", name + ".svg"));
        // The C# markup has no whitespace text nodes between tags (js-beautify only adds/reflows such whitespace), so
        // only the expected side is really normalized.
        Assert.DoesNotMatch(@">\s+<", actual);
        Assert.Equal(Normalize(expected), Normalize(actual));
    }

    // it(`snapshot faithfulContours`)
    [Fact]
    public async Task SnapshotFaithfulContours()
    {
        var path = D3.GeoPath();
        var svg = await Chart("blue", (faithful, x, y) =>
            D3.ContourDensity<(double Waiting, double Eruptions)>()
                .X(d => x(d.Waiting))
                .Y(d => y(d.Eruptions))
                .Size([Width, Height])
                .Bandwidth(30)
                .Thresholds(30)
                .Invoke(faithful)
                .Select(c => path.Invoke(c)));
        AssertSnapshot("faithfulContours", svg);
    }

    // it(`snapshot faithfulContour`)
    [Fact]
    public async Task SnapshotFaithfulContour()
    {
        var path = D3.GeoPath();
        var svg = await Chart("red", (faithful, x, y) =>
        {
            var contour = D3.ContourDensity<(double Waiting, double Eruptions)>()
                .X(d => x(d.Waiting))
                .Y(d => y(d.Eruptions))
                .Size([Width, Height])
                .Bandwidth(30)
                .Contours(faithful);
            var thresholds = D3.Ticks(0, contour.Max, 30).Skip(1);
            return thresholds.Select(t => path.Invoke(contour.Invoke(t)));
        });
        AssertSnapshot("faithfulContour", svg);
    }
}
#endif

/// <summary>
/// Extra (ungated) check of the snapshot files: the contour paths. Expected values are the upstream snapshot files
/// test/output/faithfulContours.svg and faithfulContour.svg (generated by d3@7.9.2). The scale positions of the points
/// come from node (data/extra-density.json, "faithful.points").
/// </summary>
public class ContourSnapshotPathsTest
{
    private static double[][] FaithfulPoints()
    {
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Contour", "data", "extra-density.json")));
        return doc.RootElement.GetProperty("faithful").GetProperty("points").EnumerateArray()
            .Select(p => ContourAssert.Nums(p).Select(v => v!.Value).ToArray()).ToArray();
    }

    // d3-geo geoPath() (null projection, digits 3) for a planar MultiPolygon: each ring is "M…L…Z" without its closing
    // point; numbers are Math.round(x * 1000) / 1000; an empty geometry gives null.
    private static string? GeoPathString(ContourMultiPolygon geometry)
    {
        var s = new StringBuilder();
        static string R(double x) => Js.NumberToString(Js.Round(x * 1000) / 1000);
        foreach (var polygon in geometry.Coordinates)
        {
            foreach (var ring in polygon)
            {
                for (var i = 0; i < ring.Count - 1; ++i)
                {
                    s.Append(i == 0 ? 'M' : 'L').Append(R(ring[i][0])).Append(',').Append(R(ring[i][1]));
                }
                s.Append('Z');
            }
        }
        return s.Length > 0 ? s.ToString() : null;
    }

    private static List<string?> SnapshotPaths(string name, string stroke)
    {
        var svg = File.ReadAllText(TestPaths.Data("Contour", "data", "output", name + ".svg"));
        var start = svg.IndexOf($"<g fill=\"none\" stroke=\"{stroke}\">", StringComparison.Ordinal);
        Assert.True(start >= 0);
        var group = svg[start..svg.IndexOf("</g>", start, StringComparison.Ordinal)];
        return Regex.Matches(group, @"<path( d=""([^""]*)"")?>").Select(m => m.Groups[2].Success ? m.Groups[2].Value : null).ToList();
    }

    // expected value from upstream test/output/faithfulContours.svg (d3@7.9.2)
    [Fact]
    public void FaithfulContoursPathsMatchSnapshot()
    {
        var contours = D3.ContourDensity().Size([960, 500]).Bandwidth(30).Thresholds(30).Invoke(FaithfulPoints());
        var expected = SnapshotPaths("faithfulContours", "blue");
        Assert.Equal(29, expected.Count);
        Assert.Equal(expected, contours.Select(GeoPathString));
    }

    // expected value from upstream test/output/faithfulContour.svg (d3@7.9.2)
    [Fact]
    public void FaithfulContourPathsMatchSnapshot()
    {
        var contour = D3.ContourDensity().Size([960, 500]).Bandwidth(30).Contours(FaithfulPoints());
        var thresholds = D3.Ticks(0, contour.Max, 30).Skip(1);
        var expected = SnapshotPaths("faithfulContour", "red");
        Assert.Equal(29, expected.Count);
        Assert.Equal(expected, thresholds.Select(t => GeoPathString(contour.Invoke(t))));
    }
}
