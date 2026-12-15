// Test helper (no JS file): expected-tree literals and deep comparison mirroring assert.deepStrictEqual on
// d3-quadtree nodes (JS sparse arrays of length 4 and {data, next} objects).
namespace D3Net.Tests;

/// <summary>An expected quadtree node: a leaf <c>{data, next}</c> or an internal node (4 children, null = hole).</summary>
public abstract class QuadtreeSpec
{
    /// <summary>Leaf literal <c>{data: [x, y]}</c> (optionally with <c>next</c>).</summary>
    public static QuadtreeLeafSpec L(double x, double y, QuadtreeLeafSpec? next = null) => new(new[] { x, y }, next);

    /// <summary>Leaf literal <c>{data: d}</c> for any datum (optionally with <c>next</c>).</summary>
    public static QuadtreeLeafSpec L(object data, QuadtreeLeafSpec? next = null) => new(data, next);

    /// <summary>Internal node literal <c>[c0, c1, c2, c3]</c> with null for holes.</summary>
    public static QuadtreeInternalSpec N(QuadtreeSpec? c0, QuadtreeSpec? c1, QuadtreeSpec? c2, QuadtreeSpec? c3) => new([c0, c1, c2, c3]);
}

/// <summary>Expected leaf.</summary>
public sealed class QuadtreeLeafSpec(object data, QuadtreeLeafSpec? next) : QuadtreeSpec
{
    /// <summary>The expected datum.</summary>
    public object Data { get; } = data;
    /// <summary>The expected next coincident leaf.</summary>
    public QuadtreeLeafSpec? Next { get; } = next;
}

/// <summary>Expected internal node.</summary>
public sealed class QuadtreeInternalSpec(QuadtreeSpec?[] children) : QuadtreeSpec
{
    /// <summary>The four expected children.</summary>
    public QuadtreeSpec?[] Children { get; } = children;
}

/// <summary>Deep-equality assertions for quadtrees.</summary>
public static class QuadtreeAsserts
{
    /// <summary>JS deepStrictEqual on data: number arrays element-wise with Object.is, otherwise Equals.</summary>
    public static bool DataEquals(object? expected, object? actual)
    {
        if (expected is double[] e && actual is double[] a)
        {
            if (e.Length != a.Length) return false;
            for (int i = 0; i < e.Length; ++i)
                if (BitConverter.DoubleToInt64Bits(e[i]) != BitConverter.DoubleToInt64Bits(a[i]) && !(double.IsNaN(e[i]) && double.IsNaN(a[i])))
                    return false;
            return true;
        }
        return Equals(expected, actual);
    }

    private static string Show(object? d) => d is double[] a ? "[" + string.Join(", ", a.Select(v => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture))) + "]" : d?.ToString() ?? "null";

    /// <summary>Asserts that the actual node deeply equals the expected literal (null = undefined).</summary>
    public static void NodeEqual<T>(QuadtreeSpec? expected, QuadtreeNode<T>? actual, string path = "root")
    {
        switch (expected)
        {
            case null:
                Assert.True(actual == null, $"{path}: expected undefined, got a node");
                break;
            case QuadtreeLeafSpec leaf:
                Assert.True(actual != null, $"{path}: expected leaf {Show(leaf.Data)}, got undefined");
                Assert.True(actual!.Length == 0, $"{path}: expected leaf {Show(leaf.Data)}, got internal node");
                Assert.True(DataEquals(leaf.Data, actual.Data), $"{path}: expected data {Show(leaf.Data)}, got {Show(actual.Data)}");
                NodeEqual(leaf.Next, actual.Next, path + ".next");
                break;
            case QuadtreeInternalSpec node:
                Assert.True(actual != null, $"{path}: expected internal node, got undefined");
                Assert.True(actual!.Length == 4, $"{path}: expected internal node, got leaf {Show(actual.Data)}");
                for (int i = 0; i < 4; ++i) NodeEqual(node.Children[i], actual[i], $"{path}[{i}]");
                break;
        }
    }

    /// <summary>Asserts that two actual nodes are deeply equal (same structure and data).</summary>
    public static void NodesEqual<T>(QuadtreeNode<T>? expected, QuadtreeNode<T>? actual, string path = "root")
    {
        if (expected == null) { Assert.True(actual == null, $"{path}: expected undefined"); return; }
        Assert.True(actual != null, $"{path}: expected a node, got undefined");
        Assert.Equal(expected.Length, actual!.Length);
        if (expected.Length == 0)
        {
            Assert.True(DataEquals(expected.Data, actual.Data), $"{path}: data differ");
            NodesEqual(expected.Next, actual.Next, path + ".next");
        }
        else for (int i = 0; i < 4; ++i) NodesEqual(expected[i], actual[i], $"{path}[{i}]");
    }

    /// <summary>JS assert.deepStrictEqual(tree1, tree2): same accessors, extent and node structure.</summary>
    public static void TreeEqual<T>(Quadtree<T> expected, Quadtree<T> actual)
    {
        Assert.Same(expected.X(), actual.X());
        Assert.Same(expected.Y(), actual.Y());
        ExtentEqual(expected.Extent(), actual.Extent());
        NodesEqual(expected.Root(), actual.Root());
    }

    /// <summary>deepStrictEqual on extents (null = undefined).</summary>
    public static void ExtentEqual(double[][]? expected, double[][]? actual)
    {
        if (expected == null) { Assert.Null(actual); return; }
        Assert.NotNull(actual);
        Assert.Equal(expected.Length, actual!.Length);
        for (int i = 0; i < expected.Length; ++i)
            Assert.True(DataEquals(expected[i], actual[i]), $"extent[{i}]: expected {Show(expected[i])}, got {Show(actual[i])}");
    }

    /// <summary>deepStrictEqual on a list of [x, y] data.</summary>
    public static void DataListEqual(IReadOnlyList<double[]> expected, IReadOnlyList<double[]> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; ++i)
            Assert.True(DataEquals(expected[i], actual[i]), $"data[{i}]: expected {Show(expected[i])}, got {Show(actual[i])}");
    }
}
