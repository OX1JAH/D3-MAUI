// Port of d3-hierarchy/test/treemap/index-test.js
using System.Text.Json.Nodes;
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyTreemapIndexTest
{
    private static readonly JsonNode simple = ReadJson("simple2.json");

    private static double? DefaultValue(JsonNode d) => JsonNumber(d, "value");
    private static double AscendingValue(HierarchyNode a, HierarchyNode b) => (a.Value - b.Value) ?? double.NaN;
    private static double DescendingValue(HierarchyNode a, HierarchyNode b) => (b.Value - a.Value) ?? double.NaN;

    private static readonly (double, double, double, double)[] SizeExpected =
    [
        (0.00, 6.00, 0.00, 4.00),
        (0.00, 3.00, 0.00, 2.00),
        (0.00, 3.00, 2.00, 4.00),
        (3.00, 4.71, 0.00, 2.33),
        (4.71, 6.00, 0.00, 2.33),
        (3.00, 5.40, 2.33, 3.17),
        (3.00, 5.40, 3.17, 4.00),
        (5.40, 6.00, 2.33, 4.00),
    ];

    // it("treemap() has the expected defaults", ...)
    [Fact]
    public void Treemap_has_the_expected_defaults()
    {
        var t = D3.Treemap();
        Assert.Equal((TreemapTile)D3.TreemapSquarify, t.Tile());
        Assert.Equal([1, 1], t.Size());
        Assert.False(t.Round());
    }

    // it("treemap.round(round) observes the specified rounding", ...)
    [Fact]
    public void Treemap_round_observes_the_specified_rounding()
    {
        var t = D3.Treemap().Size([600, 400]).Round(true);
        var root = t.Invoke(D3.Hierarchy(simple).Sum(DefaultValue).Sort(DescendingValue));
        var nodes = root.Descendants().Select(Round).ToArray();
        Assert.True(t.Round());
        Assert.Equal(
        [
            (0, 600, 0, 400),
            (0, 300, 0, 200),
            (0, 300, 200, 400),
            (300, 471, 0, 233),
            (471, 600, 0, 233),
            (300, 540, 233, 317),
            (300, 540, 317, 400),
            (540, 600, 233, 400),
        ], nodes);
    }

    // it("treemap.round(round) coerces the specified round to boolean", ...)
    [Fact]
    public void Treemap_round_coerces_the_specified_round_to_boolean()
    {
        // JS: treemap().round("yes") — the C# setter takes a bool; the JS coercion is !!x.
        var t = D3.Treemap().Round(Js.Truthy("yes"));
        Assert.True(t.Round());
    }

    // it("treemap.padding(padding) sets the inner and outer padding to the specified value", ...)
    [Fact]
    public void Treemap_padding_sets_the_inner_and_outer_padding_to_the_specified_value()
    {
        // JS: treemap().padding("42") — the C# setter takes a number; the JS coercion is +x.
        var t = D3.Treemap().Padding(Js.ToNumber("42"));
        Assert.Equal(42, t.Padding()(null!));
        Assert.Equal(42, t.PaddingInner()(null!));
        Assert.Equal(42, t.PaddingOuter()(null!));
        Assert.Equal(42, t.PaddingTop()(null!));
        Assert.Equal(42, t.PaddingRight()(null!));
        Assert.Equal(42, t.PaddingBottom()(null!));
        Assert.Equal(42, t.PaddingLeft()(null!));
    }

    // it("treemap.paddingInner(padding) observes the specified padding", ...)
    [Fact]
    public void Treemap_paddingInner_observes_the_specified_padding()
    {
        var t = D3.Treemap().Size([6, 4]).PaddingInner(0.5);
        var root = t.Invoke(D3.Hierarchy(simple).Sum(DefaultValue).Sort(DescendingValue));
        var nodes = root.Descendants().Select(Round).ToArray();
        Assert.Equal(0.5, t.PaddingInner()(null!));
        Assert.Equal([6, 4], t.Size());
        Assert.Equal(
        [
            (0.00, 6.00, 0.00, 4.00),
            (0.00, 2.75, 0.00, 1.75),
            (0.00, 2.75, 2.25, 4.00),
            (3.25, 4.61, 0.00, 2.13),
            (5.11, 6.00, 0.00, 2.13),
            (3.25, 5.35, 2.63, 3.06),
            (3.25, 5.35, 3.56, 4.00),
            (5.85, 6.00, 2.63, 4.00),
        ], nodes);
    }

    // it("treemap.paddingOuter(padding) observes the specified padding", ...)
    [Fact]
    public void Treemap_paddingOuter_observes_the_specified_padding()
    {
        var t = D3.Treemap().Size([6, 4]).PaddingOuter(0.5);
        var root = t.Invoke(D3.Hierarchy(simple).Sum(DefaultValue).Sort(DescendingValue));
        var nodes = root.Descendants().Select(Round).ToArray();
        Assert.Equal(0.5, t.PaddingOuter()(null!));
        Assert.Equal(0.5, t.PaddingTop()(null!));
        Assert.Equal(0.5, t.PaddingRight()(null!));
        Assert.Equal(0.5, t.PaddingBottom()(null!));
        Assert.Equal(0.5, t.PaddingLeft()(null!));
        Assert.Equal([6, 4], t.Size());
        Assert.Equal(
        [
            (0.00, 6.00, 0.00, 4.00),
            (0.50, 3.00, 0.50, 2.00),
            (0.50, 3.00, 2.00, 3.50),
            (3.00, 4.43, 0.50, 2.25),
            (4.43, 5.50, 0.50, 2.25),
            (3.00, 5.00, 2.25, 2.88),
            (3.00, 5.00, 2.88, 3.50),
            (5.00, 5.50, 2.25, 3.50),
        ], nodes);
    }

    // it("treemap.size(size) observes the specified size", ...)
    [Fact]
    public void Treemap_size_observes_the_specified_size()
    {
        var t = D3.Treemap().Size([6, 4]);
        var root = t.Invoke(D3.Hierarchy(simple).Sum(DefaultValue).Sort(DescendingValue));
        var nodes = root.Descendants().Select(Round).ToArray();
        Assert.Equal([6, 4], t.Size());
        Assert.Equal(SizeExpected, nodes);
    }

    // it("treemap.size(size) coerces the specified size to numbers", ...)
    [Fact]
    public void Treemap_size_coerces_the_specified_size_to_numbers()
    {
        // JS: treemap().size(["6", {valueOf() { return 4; }}]) — the C# setter takes numbers; the JS coercion is +x.
        var t = D3.Treemap().Size([Js.ToNumber("6"), 4]);
        Assert.Equal(6, t.Size()[0]);
        Assert.Equal(4, t.Size()[1]);
    }

    // it("treemap.size(size) makes defensive copies", ...)
    [Fact]
    public void Treemap_size_makes_defensive_copies()
    {
        double[] size = [6, 4];
        var t = D3.Treemap().Size(size);
        size[1] = 100;
        var root = t.Invoke(D3.Hierarchy(simple).Sum(DefaultValue).Sort(DescendingValue));
        var nodes = root.Descendants().Select(Round).ToArray();
        Assert.Equal([6, 4], t.Size());
        t.Size()[1] = 100;
        Assert.Equal([6, 4], t.Size());
        Assert.Equal(SizeExpected, nodes);
    }

    // it("treemap.tile(tile) observes the specified tile function", ...)
    [Fact]
    public void Treemap_tile_observes_the_specified_tile_function()
    {
        var t = D3.Treemap().Size([6, 4]).Tile(D3.TreemapSlice);
        var root = t.Invoke(D3.Hierarchy(simple).Sum(DefaultValue).Sort(DescendingValue));
        var nodes = root.Descendants().Select(Round).ToArray();
        Assert.Equal((TreemapTile)D3.TreemapSlice, t.Tile());
        Assert.Equal(
        [
            (0.00, 6.00, 0.00, 4.00),
            (0.00, 6.00, 0.00, 1.00),
            (0.00, 6.00, 1.00, 2.00),
            (0.00, 6.00, 2.00, 2.67),
            (0.00, 6.00, 2.67, 3.17),
            (0.00, 6.00, 3.17, 3.50),
            (0.00, 6.00, 3.50, 3.83),
            (0.00, 6.00, 3.83, 4.00),
        ], nodes);
    }

    // it("treemap(data) observes the specified values", ...)
    [Fact]
    public void Treemap_observes_the_specified_values()
    {
        Func<JsonNode, double?> foo = d => JsonNumber(d, "foo");
        var t = D3.Treemap().Size([6, 4]);
        var root = t.Invoke(D3.Hierarchy(ReadJson("simple3.json")).Sum(foo).Sort(DescendingValue));
        var nodes = root.Descendants().Select(Round).ToArray();
        Assert.Equal([6, 4], t.Size());
        Assert.Equal(SizeExpected, nodes);
    }

    // it("treemap(data) observes the specified sibling order", ...)
    [Fact]
    public void Treemap_observes_the_specified_sibling_order()
    {
        var t = D3.Treemap();
        var root = t.Invoke(D3.Hierarchy(simple).Sum(DefaultValue).Sort(AscendingValue));
        Assert.Equal([24, 1, 2, 2, 3, 4, 6, 6], root.Descendants().Select(d => d.Value).ToArray());
    }
}
