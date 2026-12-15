// Port of d3-hierarchy/test/treemap/flare-test.js
using System.Text.Json.Nodes;
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyTreemapFlareTest
{
    // it("treemap(flare) produces the expected result with a squarified ratio of φ", ...)
    [Fact]
    public void Treemap_flare_produces_the_expected_result_with_a_squarified_ratio_of_phi() =>
        Test("flare.csv", "flare-phi.json", D3.TreemapSquarify);

    // it("treemap(flare) produces the expected result with a squarified ratio of 1", ...)
    [Fact]
    public void Treemap_flare_produces_the_expected_result_with_a_squarified_ratio_of_1() =>
        Test("flare.csv", "flare-one.json", D3.TreemapSquarify.Ratio(1));

    /// <summary>The flare stratify + sum + sort pipeline shared by the flare tests.</summary>
    public static HierarchyNode<DsvRow> FlareRoot(string inputFile)
    {
        var stratifier = D3.Stratify<DsvRow>()
            .ParentId(d =>
            {
                var id = d["id"]!;
                var i = id.LastIndexOf('.');
                return i >= 0 ? id[..i] : null;
            });
        var data = D3.CsvParse(ReadText(inputFile));
        return stratifier.Invoke(data)
            .Sum(d => Js.ToNumber(d["value"]))
            .Sort((a, b) => Js.Truthy((b.Value - a.Value) ?? double.NaN) ? (b.Value - a.Value) ?? double.NaN
                : string.Compare(a.Data["id"]!, b.Data["id"]!, StringComparison.InvariantCulture)); // localeCompare
    }

    private static void Test(string inputFile, string expectedFile, TreemapTile tile)
    {
        var treemaper = D3.Treemap()
            .Tile(tile)
            .Size([960, 500]);
        var expected = ReadJson(expectedFile);
        var actual = treemaper.Invoke(FlareRoot(inputFile));
        AssertNode(actual, expected);
    }

    // The JS test deletes id/parent/data/_squarify/height from actual, renames x,y,dx,dy → x0,y0,x1,y1 in expected
    // (reversing children: a D3 3.x bug) and compares {name, depth, value, x0, y0, x1, y1, children} deeply.
    private static void AssertNode(HierarchyNode<DsvRow> node, JsonNode expected)
    {
        var id = node.Data["id"]!;
        var name = id[(id.LastIndexOf('.') + 1)..];
        var keys = expected.AsObject().Select(p => p.Key).OrderBy(k => k, StringComparer.Ordinal).ToArray();
        Assert.Equal(node.Children != null
            ? ["children", "depth", "dx", "dy", "name", "value", "x", "y"]
            : new[] { "depth", "dx", "dy", "name", "value", "x", "y" }, keys);
        Assert.Equal(expected["name"]!.GetValue<string>(), name);
        Assert.Equal(expected["depth"]!.GetValue<double>(), node.Depth);
        Assert.Equal(expected["value"]!.GetValue<double>(), node.Value);
        double x = expected["x"]!.GetValue<double>(), y = expected["y"]!.GetValue<double>(),
            dx = expected["dx"]!.GetValue<double>(), dy = expected["dy"]!.GetValue<double>();
        Assert.Equal(R2(x), R2(node.X0));
        Assert.Equal(R2(y), R2(node.Y0));
        Assert.Equal(R2(x + dx), R2(node.X1));
        Assert.Equal(R2(y + dy), R2(node.Y1));
        if (node.Children != null)
        {
            var children = expected["children"]!.AsArray().Reverse().ToList(); // D3 3.x bug
            Assert.Equal(children.Count, node.Children.Count);
            for (var i = 0; i < children.Count; ++i) AssertNode(node.Children[i], children[i]!);
        }
    }
}
