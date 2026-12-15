// Port of d3-hierarchy/test/pack/flare-test.js
using System.Text.Json.Nodes;
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyPackFlareTest
{
    // it("pack(flare) produces the expected result", ...)
    [Fact]
    public void Pack_flare_produces_the_expected_result() => Test("flare.csv", "flare-pack.json");

    private static void Test(string inputFile, string expectedFile)
    {
        var packer = D3.Pack()
            .Size([960, 960]);
        var expected = ReadJson(expectedFile);
        var actual = packer.Invoke(HierarchyTreemapFlareTest.FlareRoot(inputFile));
        AssertNode(actual, expected);
    }

    // The JS test deletes id/parent/data/depth/height from actual, rounds x, y, r to 2 decimals on both sides and
    // compares {name, value, x, y, r, children} deeply.
    private static void AssertNode(HierarchyNode<DsvRow> node, JsonNode expected)
    {
        var id = node.Data["id"]!;
        var name = id[(id.LastIndexOf('.') + 1)..];
        var keys = expected.AsObject().Select(p => p.Key).OrderBy(k => k, StringComparer.Ordinal).ToArray();
        Assert.Equal(node.Children != null
            ? ["children", "name", "r", "value", "x", "y"]
            : new[] { "name", "r", "value", "x", "y" }, keys);
        Assert.Equal(expected["name"]!.GetValue<string>(), name);
        Assert.Equal(expected["value"]!.GetValue<double>(), node.Value);
        Assert.Equal(R2(expected["x"]!.GetValue<double>()), R2(node.X));
        Assert.Equal(R2(expected["y"]!.GetValue<double>()), R2(node.Y));
        Assert.Equal(R2(expected["r"]!.GetValue<double>()), R2(node.R));
        if (node.Children != null)
        {
            var children = expected["children"]!.AsArray();
            Assert.Equal(children.Count, node.Children.Count);
            for (var i = 0; i < children.Count; ++i) AssertNode(node.Children[i], children[i]!);
        }
    }
}
