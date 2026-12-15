// Extra tests for d3-contour/src/density.js: every expected value from node d3@7.9.2 (d3-contour 4.0.3), generated
// by data/gen-data.mjs into data/extra-density.json. Every coordinate and value is compared bit for bit.
using System.Text.Json;

namespace D3Net.Tests;

public class ContourExtraDensityTest
{
    private static readonly Lazy<JsonDocument> Data = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Contour", "data", "extra-density.json"))));

    private static JsonElement Root => Data.Value.RootElement;

    private static double[][] Points(JsonElement e) =>
        e.EnumerateArray().Select(p => ContourAssert.Nums(p).Select(v => v!.Value).ToArray()).ToArray();

    public static TheoryData<int, string> Cases()
    {
        var data = new TheoryData<int, string>();
        var i = 0;
        foreach (var c in Root.GetProperty("cases").EnumerateArray()) data.Add(i++, c.GetProperty("spec").GetRawText());
        return data;
    }

    // Mirrors makeDensity() in gen-data.mjs.
    private static ContourDensity<double[]> MakeDensity(JsonElement spec)
    {
        var d = D3.ContourDensity();
        if (spec.TryGetProperty("weight", out var weight))
        {
            if (weight.ValueKind == JsonValueKind.True) d.Weight(p => p[2]);
            else if (weight.ValueKind == JsonValueKind.String && weight.GetString() == "const") d.Weight(2.5);
        }
        if (spec.TryGetProperty("size", out var size)) d.Size(ContourAssert.Nums(size).Select(v => v!.Value).ToArray());
        if (spec.TryGetProperty("cellSize", out var cellSize)) d.CellSize(ContourAssert.Num(cellSize));
        if (spec.TryGetProperty("bandwidth", out var bandwidth)) d.Bandwidth(ContourAssert.Num(bandwidth));
        if (spec.TryGetProperty("thresholds", out var thresholds))
        {
            if (thresholds.ValueKind == JsonValueKind.String && thresholds.GetString() == "fnMaxFrac")
            {
                var pow4k = Js.Pow(d.CellSize(), 2);
                d.Thresholds(v => new[] { 0.25, 0.5, 0.75 }.Select(f => (D3.Max(v) ?? double.NaN) * f / pow4k).ToArray());
            }
            else if (thresholds.ValueKind == JsonValueKind.String && thresholds.GetString() == "fnCount")
            {
                d.Thresholds(v => 6);
            }
            else if (thresholds.ValueKind == JsonValueKind.Array)
            {
                d.Thresholds(ContourAssert.Nums(thresholds).Select(v => v!.Value));
            }
            else
            {
                d.Thresholds(ContourAssert.Num(thresholds));
            }
        }
        return d;
    }

    // expected value from node d3@7.9.2
    [Theory]
    [MemberData(nameof(Cases))]
    public void DensityMatchesNode(int index, string label)
    {
        var c = Root.GetProperty("cases")[index];
        var spec = c.GetProperty("spec");
        var setName = spec.GetProperty("set").GetString();
        var points = Points(Root.GetProperty("pointSets").EnumerateArray().First(s => s.GetProperty("name").GetString() == setName).GetProperty("points"));

        var d = MakeDensity(spec);
        Assert.Equal(ContourAssert.Nums(c.GetProperty("size")).Select(v => v!.Value), d.Size());
        ContourAssert.Same(ContourAssert.Num(c.GetProperty("cellSize")), d.CellSize(), label + " cellSize");
        ContourAssert.Same(ContourAssert.Num(c.GetProperty("bandwidth")), d.Bandwidth(), label + " bandwidth");
        ContourAssert.Equal(c.GetProperty("result"), d.Invoke(points), label);

        var cs = MakeDensity(spec).Contours(points);
        var max = cs.Max;
        ContourAssert.Same(ContourAssert.Num(c.GetProperty("max")), max, label + " max");
        double[] ts = [max / 10, max / 2, max * 0.9, max * 2];
        for (var i = 0; i < ts.Length; ++i)
        {
            ContourAssert.Equal(c.GetProperty("singles")[i], cs.Invoke(ts[i]), label + " contours(" + i + ")");
        }
    }

    // expected value from node d3@7.9.2: the upstream snapshot data (faithful.tsv) with the scaleLinear positions
    // precomputed in node, default thresholds (as in "contourDensity(data) returns nice default thresholds").
    [Fact]
    public void FaithfulDefaultThresholds()
    {
        var f = Root.GetProperty("faithful");
        var points = Points(f.GetProperty("points"));
        var contour = D3.ContourDensity().Size([960, 500]).Bandwidth(30).Invoke(points);
        ContourAssert.Equal(f.GetProperty("default"), contour, "faithful default");
        Assert.Equal(D3.Ticks(0.0002, 0.0059, 30), contour.Select(c => c.Value));
    }

    // expected value from node d3@7.9.2: the data of the faithfulContours snapshot (thresholds(30)).
    [Fact]
    public void FaithfulThirtyThresholds()
    {
        var f = Root.GetProperty("faithful");
        var points = Points(f.GetProperty("points"));
        var contour = D3.ContourDensity().Size([960, 500]).Bandwidth(30).Thresholds(30).Invoke(points);
        ContourAssert.Equal(f.GetProperty("thresholds30"), contour, "faithful thresholds(30)");
    }

    // expected value from node d3@7.9.2: the data of the faithfulContour snapshot (density.contours(data)).
    [Fact]
    public void FaithfulContoursPreservesThresholdsAndMax()
    {
        var f = Root.GetProperty("faithful");
        var points = Points(f.GetProperty("points"));
        var contour = D3.ContourDensity().Size([960, 500]).Bandwidth(30).Contours(points);
        ContourAssert.Same(ContourAssert.Num(f.GetProperty("max")), contour.Max, "faithful max");
        ContourAssert.Equal(f.GetProperty("contour0002"), contour.Invoke(0.002), "faithful contour(0.002)");
        foreach (var value in D3.Ticks(0.0002, 0.006, 30))
        {
            Assert.Equal(value, contour.Invoke(value).Value);
        }
    }

    // expected value from node d3@7.9.2: accessors, defaults and validation.
    [Fact]
    public void AccessorsDefaultsAndValidation()
    {
        var d = D3.ContourDensity();
        Assert.Equal([960.0, 500.0], d.Size());
        Assert.Equal(4, d.CellSize());
        Assert.Equal(20.493901531919196, d.Bandwidth());
        Assert.Equal(20, d.Thresholds()([]).Count);
        Assert.Equal(3, d.X()([3, 4], 0, []));
        Assert.Equal(4, d.Y()([3, 4], 0, []));
        Assert.Equal(1, d.Weight()([3, 4], 0, []));
        Assert.Equal(7, d.X(7).X()([3, 4], 0, []));
        Assert.Equal(8, d.CellSize(15.9).CellSize());
        Assert.Equal(1, d.CellSize(1).CellSize());
        Assert.Equal(0, d.Bandwidth(0).Bandwidth());
        Assert.Equal(10, d.Bandwidth(10).Bandwidth());
        Assert.Equal("invalid cell size", Assert.ThrowsAny<Exception>(() => d.CellSize(0.5)).Message);
        Assert.Equal("invalid cell size", Assert.ThrowsAny<Exception>(() => d.CellSize(double.NaN)).Message);
        Assert.Equal("invalid bandwidth", Assert.ThrowsAny<Exception>(() => d.Bandwidth(-1)).Message);
        Assert.Equal("invalid size", Assert.ThrowsAny<Exception>(() => d.Size([double.NaN, 1])).Message);
    }

    // expected value from node d3@7.9.2: accessors receive (d, i, data), called in the order x, y, weight.
    [Fact]
    public void AccessorsReceiveIndexAndData()
    {
        var calls = new List<string>();
        double[][] points = [[10, 20], [30, 40]];
        D3.ContourDensity()
            .X((p, i, data) => { calls.Add("x" + i + (ReferenceEquals(data, points) ? "" : "?")); return p[0]; })
            .Y((p, i) => { calls.Add("y" + i); return p[1]; })
            .Weight(p => { calls.Add("w"); return 1; })
            .Invoke(points);
        Assert.Equal(["x0", "y0", "w", "x1", "y1", "w"], calls);
    }
}
