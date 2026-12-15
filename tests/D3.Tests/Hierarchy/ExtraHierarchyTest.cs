// Extra tests for d3-hierarchy node methods, Map input and stratify coercion.
// Every expected value comes from node d3@7.9.2 (d3-hierarchy 3.1.3, d3-array 3.2.4); the node script is quoted
// in each test's comment.
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class ExtraHierarchyTest
{
    // const t = {name:"r",children:[{name:"a",children:[{name:"a1",value:1},{name:"a2",value:"2"},{name:"a3"}]},
    //   {name:"b",children:[{name:"b1",children:[{name:"b11",value:NaN},{name:"b12",value:4}]}]},{name:"c",value:-3}]};
    private static Dictionary<string, object?> T() => O(("name", "r"), ("children", new object[]
    {
        O(("name", "a"), ("children", new object[] { O(("name", "a1"), ("value", 1.0)), O(("name", "a2"), ("value", "2")), O(("name", "a3")) })),
        O(("name", "b"), ("children", new object[] { O(("name", "b1"), ("children", new object[] { O(("name", "b11"), ("value", double.NaN)), O(("name", "b12"), ("value", 4.0)) })) })),
        O(("name", "c"), ("value", -3.0)),
    }));

    private static string Nm(HierarchyNode<Dictionary<string, object?>> n) => (string)n.Data["name"]!;

    private static HierarchyNode<Dictionary<string, object?>> Summed() =>
        D3.Hierarchy(T()).Sum(d => Js.ToNumber(d.TryGetValue("value", out var v) ? v : double.NaN)); // +d.value

    // expected value from node d3@7.9.2: d3.hierarchy(t).sum(d => d.value)
    [Fact]
    public void Sum_coerces_values_like_JS()
    {
        var r = Summed();
        Assert.Equal(
            [("r", 4), ("a", 3), ("b", 4), ("c", -3), ("a1", 1), ("a2", 2), ("a3", 0), ("b1", 4), ("b11", 0), ("b12", 4)],
            r.Descendants().Select(n => (Nm(n), n.Value!.Value)).ToArray());
    }

    // expected value from node d3@7.9.2: path / ancestors / leaves / eachAfter index
    [Fact]
    public void Path_ancestors_leaves_and_traversal_indexes_match_node()
    {
        var r = Summed();
        HierarchyNode<Dictionary<string, object?>> Find(string name) => r.Find(d => Nm(d) == name)!;
        string P(HierarchyNode<Dictionary<string, object?>> a, HierarchyNode<Dictionary<string, object?>> b) => string.Join(",", a.Path(b).Select(Nm));
        Assert.Equal("a2,a,r,b,b1,b11", P(Find("a2"), Find("b11")));
        Assert.Equal("b11,b1,b12", P(Find("b11"), Find("b12")));
        Assert.Equal("a", P(Find("a"), Find("a")));
        Assert.Equal("r,b,b1,b12", P(r, Find("b12")));
        Assert.Equal("b12,b1,b,r", P(Find("b12"), r));
        Assert.Equal("b12,b1,b,r", string.Join(",", Find("b12").Ancestors().Select(Nm)));
        Assert.Equal("a1,a2,a3,b11,b12,c", string.Join(",", r.Leaves().Select(Nm)));
        var a = new List<string>();
        r.EachAfter((d, i) => a.Add(Nm(d) + i));
        Assert.Equal("a10,a21,a32,a3,b114,b125,b16,b7,c8,r9", string.Join(",", a));
        var e = new List<string>();
        r.EachBefore((d, i, that) => { Assert.Same(r, that); e.Add(Nm(d) + i); });
        Assert.Equal("r0,a1,a12,a23,a34,b5,b16,b117,b128,c9", string.Join(",", e));
    }

    // expected value from node d3@7.9.2: r.sort((a, b) => b.value - a.value || (a.data.name < b.data.name ? -1 : 1))
    [Fact]
    public void Sort_is_stable_and_recursive()
    {
        var r = Summed();
        r.Sort((a, b) => Js.Truthy((b.Value - a.Value) ?? double.NaN) ? (b.Value - a.Value) ?? double.NaN : (Js.StringLess(Nm(a), Nm(b)) ? -1 : 1));
        Assert.Equal("r,b,a,c,b1,a2,a1,a3,b12,b11", string.Join(",", r.Descendants().Select(Nm)));
    }

    // expected value from node d3@7.9.2: find("b").copy() after the sort above
    [Fact]
    public void Copy_of_a_subtree_resets_depth_and_parent()
    {
        var r = Summed();
        r.Sort((a, b) => Js.Truthy((b.Value - a.Value) ?? double.NaN) ? (b.Value - a.Value) ?? double.NaN : (Js.StringLess(Nm(a), Nm(b)) ? -1 : 1));
        var b = r.Find(d => Nm(d) == "b")!;
        var cp = b.Copy();
        Assert.Equal(
            [("b", 0, 2, 4.0, (string?)null), ("b1", 1, 1, 4.0, "b"), ("b12", 2, 0, 4.0, "b1"), ("b11", 2, 0, 0.0, "b1")],
            cp.Descendants().Select(n => (Nm(n), n.Depth, n.Height, n.Value!.Value, n.Parent == null ? null : Nm(n.Parent))).ToArray());
        Assert.NotSame(b, cp);
        Assert.Same(b.Data, cp.Data);
        // a copy of an un-summed hierarchy has no values (node.data.value === undefined)
        Assert.All(D3.Hierarchy(T()).Copy(), n => Assert.Null(n.Value));
    }

    // expected value from node d3@7.9.2: d3.hierarchy(t).count()
    [Fact]
    public void Count_counts_leaves()
    {
        Assert.Equal([6, 3, 2, 1, 1, 1, 1, 2, 1, 1], D3.Hierarchy(T()).Count().Descendants().Select(n => n.Value!.Value).ToArray());
    }

#if HAS_ARRAY
    private sealed record Row(string a, string b, double v);

    private static readonly Row[] Rows = [new("x", "p", 1), new("y", "q", 2), new("x", "q", 3), new("x", "p", 4), new("z", "p", 5)];

    private static string Label(HierarchyNode<object?> n) => n.Data is object?[] e ? Js.ToJsString(e[0] ?? "undefined") : "v" + Js.NumberToString(((Row)n.Data!).v);

    // expected value from node d3@7.9.2: d3.hierarchy(d3.group(data, d => d.a, d => d.b)).sum(d => d.v)
    [Fact]
    public void Hierarchy_of_a_group_map()
    {
        var h = D3.Hierarchy(D3.Group(Rows, d => d.a, d => d.b)).Sum(d => d is Row r ? r.v : double.NaN);
        Assert.Equal(
            [("undefined", 0, 3, 15.0), ("x", 1, 2, 8), ("y", 1, 2, 2), ("z", 1, 2, 5), ("p", 2, 1, 5), ("q", 2, 1, 3), ("q", 2, 1, 2), ("p", 2, 1, 5),
             ("v1", 3, 0, 1), ("v4", 3, 0, 4), ("v3", 3, 0, 3), ("v2", 3, 0, 2), ("v5", 3, 0, 5)],
            h.Descendants().Select(n => (Label(n), n.Depth, n.Height, n.Value!.Value)).ToArray());
        var root = (object?[])h.Data!;
        Assert.Equal(2, root.Length);
        Assert.Null(root[0]);
    }

    // expected value from node d3@7.9.2: d3.hierarchy(d3.rollup(data, v => v.length, d => d.a, d => d.b))
    [Fact]
    public void Hierarchy_of_a_rollup_map_treats_non_iterable_values_as_leaves()
    {
        var h = D3.Hierarchy(D3.Rollup(Rows, v => v.Count, d => d.a, d => d.b));
        Assert.Equal(
            ["undefined=map", "x=map", "y=map", "z=map", "p=2", "q=1", "q=1", "p=1"],
            h.Descendants().Select(n =>
            {
                var e = (object?[])n.Data!;
                return Js.ToJsString(e[0] ?? "undefined") + "=" + (e[1] is int i ? Js.NumberToString(i) : "map");
            }).ToArray());
        Assert.Equal([2, 1, 1, 1, 0, 0, 0, 0], h.Descendants().Select(n => n.Height).ToArray());
        // The untyped entry point detects a Map at runtime (JS: data instanceof Map).
        var h2 = D3.Hierarchy<object?>(D3.Rollup(Rows, v => v.Count, d => d.a, d => d.b));
        Assert.Equal(8, h2.Descendants().Count);
    }
#endif

    private sealed class P(string p)
    {
        public override string ToString() => p;
    }

    // expected value from node d3@7.9.2:
    // d3.stratify().path(d => d.p)([{p: new P("/a/b")}, {p: new P("a/c/")}, {p: 42}])  (P#toString returns p)
    [Fact]
    public void Stratify_path_coerces_objects_and_numbers_to_strings()
    {
        var s = D3.Stratify().Path(d => Prop(d, "p")).Invoke([O(("p", new P("/a/b"))), O(("p", new P("a/c/"))), O(("p", 42.0))]);
        Assert.Equal(
            [("/", 0, 2, (string?)null), ("/42", 1, 0, "42"), ("/a", 1, 1, null), ("/a/b", 2, 0, "/a/b"), ("/a/c", 2, 0, "a/c/")],
            s.Descendants().Select(n => (n.Id!, n.Depth, n.Height, n.Data == null ? null : Js.ToJsString(Prop(n.Data, "p")))).ToArray());
    }

    // expected value from node d3@7.9.2:
    // d3.stratify().id((d, i) => i).parentId((d, i) => i ? (i - 1) >> 1 : null)(Array.from({length: 6}, (_, i) => ({i})))
    [Fact]
    public void Stratify_with_index_accessors_builds_a_heap()
    {
        var s = D3.Stratify<int>().Id((d, i) => i).ParentId((d, i) => i != 0 ? (i - 1) >> 1 : null).Invoke(Enumerable.Range(0, 6));
        Assert.Equal(
            [("0", 0, 2), ("1", 1, 1), ("2", 1, 1), ("3", 2, 0), ("4", 2, 0), ("5", 2, 0)],
            s.Descendants().Select(n => (n.Id!, n.Depth, n.Height)).ToArray());
    }

    // node.find() returns undefined when nothing matches; the iterator is lazy and breadth-first.
    [Fact]
    public void Find_returns_null_when_nothing_matches()
    {
        var r = Summed();
        Assert.Null(r.Find(d => Nm(d) == "nope"));
        Assert.Equal(["r", "a", "b"], r.Take(3).Select(Nm).ToArray());
    }

    // JS: treemap.tile(null) throws (required); pack.radius(null) restores the default (optional).
    [Fact]
    public void Treemap_tile_requires_a_function_and_pack_radius_is_optional()
    {
        Assert.Throws<ArgumentException>(() => D3.Treemap().Tile(null!));
        var p = D3.Pack().Radius(_ => 1);
        Assert.NotNull(p.Radius());
        Assert.Null(p.Radius(null).Radius());
    }
}
