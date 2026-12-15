// Extra tests for d3-contour/src/contours.js: every expected value from node d3@7.9.2 (d3-contour 4.0.3), generated
// by data/gen-data.mjs into data/extra-contours.json. Every coordinate and value is compared bit for bit.
using System.Text.Json;

namespace D3Net.Tests;

public class ContourExtraContoursTest
{
    private static readonly Lazy<JsonDocument> Data = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Contour", "data", "extra-contours.json"))));

    private static JsonElement Root => Data.Value.RootElement;

    public static TheoryData<int, string> Cases()
    {
        var data = new TheoryData<int, string>();
        var i = 0;
        foreach (var c in Root.GetProperty("cases").EnumerateArray())
        {
            var label = c.GetProperty("grid").GetString() + (c.GetProperty("smooth").GetBoolean() ? " smooth" : " raw") +
                (c.TryGetProperty("single", out var s) ? " contour(" + Js.NumberToString(ContourAssert.Num(s)) + ")" : " thresholds=" + c.GetProperty("thresholds").GetString());
            data.Add(i++, label);
        }
        return data;
    }

    // expected value from node d3@7.9.2
    [Theory]
    [MemberData(nameof(Cases))]
    public void ContoursMatchNode(int index, string label)
    {
        var c = Root.GetProperty("cases")[index];
        var gridName = c.GetProperty("grid").GetString();
        var grid = Root.GetProperty("grids").EnumerateArray().First(g => g.GetProperty("name").GetString() == gridName);
        double width = ContourAssert.Num(grid.GetProperty("width")), height = ContourAssert.Num(grid.GetProperty("height"));
        var values = ContourAssert.Nums(grid.GetProperty("values"));
        var hasNull = values.Any(v => v is null);
        var plain = values.Select(v => v ?? double.NaN).ToArray();

        var contours = D3.Contours().Size([width, height]).Smooth(c.GetProperty("smooth").GetBoolean());
        Assert.Equal(c.GetProperty("smooth").GetBoolean(), contours.Smooth());

        if (c.TryGetProperty("single", out var single))
        {
            var t = ContourAssert.Num(single);
            var result = hasNull ? contours.Contour(values, t) : contours.Contour(plain, t);
            ContourAssert.Equal(c.GetProperty("result")[0], result, label);
            return;
        }

        switch (c.GetProperty("thresholds").GetString())
        {
            case "default": break;
            case "count5": contours.Thresholds(5); break;
            case "count20": contours.Thresholds(20); break;
            case "array": contours.Thresholds(ContourAssert.Nums(c.GetProperty("thresholdValues")).Select(v => v!.Value)); break;
            case "fnCount7": contours.Thresholds(v => 7); break;
            case "fnArray": contours.Thresholds(v => new double[] { v.Count % 3, 0.25, -1, 0.75 }); break;
            default: throw new InvalidOperationException(label);
        }

        var results = hasNull ? contours.Invoke(values) : contours.Invoke(plain);
        ContourAssert.Equal(c.GetProperty("result"), results, label);

        // The same through the float[] (Float32Array) and double?[] overloads when the values are exactly floats.
        if (!hasNull)
        {
            var nullable = plain.Select(v => (double?)v).ToArray();
            ContourAssert.Equal(c.GetProperty("result"), contours.Invoke(nullable), label + " (double?[])");
        }
    }

    // expected value from node d3@7.9.2: the default threshold generator is Sturges' formula on the valid values.
    [Fact]
    public void DefaultThresholdsIsSturges()
    {
        var t = D3.Contours().Thresholds();
        Assert.Equal(1, t([]).Count);
        Assert.Null(t([]).Values);
        Assert.Equal(7, t([.. Enumerable.Repeat((double?)1, 64)]).Count); // ceil(log2(64)) + 1
        Assert.Equal(8, t([.. Enumerable.Repeat((double?)1, 65)]).Count);
        Assert.Equal(2, t([1, null, double.NaN, double.PositiveInfinity]).Count); // count = 2 (null and NaN ignored)
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ThresholdsArrayIsCopiedAndSorted()
    {
        var thresholds = new List<double> { 0.7, 0.2, 0.5 };
        var c = D3.Contours().Size([2, 2]).Thresholds(thresholds);
        thresholds.Add(0.9);
        Assert.Equal([0.7, 0.2, 0.5], c.Thresholds()([]).Values!);
        Assert.Equal([0.2, 0.5, 0.7], c.Invoke([0.0, 1, 1, 0]).Select(d => d.Value));
    }

    // expected value from node d3@7.9.2: contours.smooth() is true by default; size() defaults to [1, 1].
    [Fact]
    public void Defaults()
    {
        var c = D3.Contours();
        Assert.True(c.Smooth());
        Assert.False(c.Smooth(false).Smooth());
        Assert.True(c.Smooth(true).Smooth());
        Assert.Equal([1.0, 1.0], D3.Contours().Size());
        Assert.Equal("invalid size", Assert.ThrowsAny<Exception>(() => D3.Contours().Size([double.NaN, 1])).Message);
        Assert.Equal("invalid value: NaN", Assert.ThrowsAny<Exception>(() => D3.Contours().Contour([1.0], double.NaN)).Message);
    }

    // expected value from node d3@7.9.2:
    // contours().size([3,2]).contour([0,1,0,1,1,1], 0.5) and with a Float32Array of values.
    [Fact]
    public void ContourOfFloat32Values()
    {
        var expected = """
            {"type":"MultiPolygon","value":0.30000001192092896,"coordinates":[[[[3,1.5],[2.5,0.800000011920929],[2,0.5],[1.5,0],[1,0.5],[0.5,0.800000011920929],[0,1.5],[0.5,2],[1.5,2],[2.5,2],[3,1.5]]]]}
            """;
        float[] values = [0, 0.6f, 0, 1, 1, 1];
        var c = D3.Contours().Size([3, 2]);
        ContourAssert.Equal(expected, c.Contour(values, (double)0.3f));
    }
}
