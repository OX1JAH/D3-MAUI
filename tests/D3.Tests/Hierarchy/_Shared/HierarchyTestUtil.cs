// Shared helpers for the d3-hierarchy tests (JS plain objects, treemap/round.js).
using System.Text.Json.Nodes;

namespace D3Net.Tests;

/// <summary>Helpers for d3-hierarchy tests.</summary>
public static class HierarchyTestUtil
{
    /// <summary>A JS plain object literal <c>{k: v, …}</c>.</summary>
    public static Dictionary<string, object?> O(params (string Key, object? Value)[] props)
    {
        var o = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (k, v) in props) o[k] = v;
        return o;
    }

    /// <summary>JS <c>Math.round(x * 100) / 100</c>.</summary>
    public static double R2(double x) => Js.Round(x * 100) / 100;

    /// <summary>test/treemap/round.js: <c>{x0, y0, x1, y1}</c> rounded to 2 decimals.</summary>
    public static (double x0, double x1, double y0, double y1) Round(HierarchyNode d) => (R2(d.X0), R2(d.X1), R2(d.Y0), R2(d.Y1));

    /// <summary>The plain <c>{value, children: [{value}, …]}</c> objects passed directly to the tiling functions.</summary>
    public static HierarchyNode<object?> TileRoot(double value, params double[] children) => new(null)
    {
        Value = value,
        Children = children.Select(v => new HierarchyNode<object?>(null) { Value = v }).ToList(),
    };

    /// <summary>Asserts root.children.map(round) deep-equals the expected rows (x0, x1, y0, y1).</summary>
    public static void AssertRects(IEnumerable<HierarchyNode> nodes, params (double x0, double x1, double y0, double y1)[] expected) =>
        Assert.Equal(expected, nodes.Select(Round).ToArray());

    /// <summary>Reads a JSON test data file.</summary>
    public static JsonNode ReadJson(string name) => JsonNode.Parse(File.ReadAllText(TestPaths.Data("Hierarchy", "data", name)))!;

    /// <summary>Reads a text test data file (JS <c>readFileSync(…, "utf8")</c>).</summary>
    public static string ReadText(string name) => File.ReadAllText(TestPaths.Data("Hierarchy", "data", name));

    /// <summary>JS <c>d.value</c> on a JSON object (undefined → null).</summary>
    public static double? JsonNumber(JsonNode? d, string key) => d?[key] is JsonValue v && v.TryGetValue(out double x) ? x : null;

    /// <summary>JS <c>d.id</c>-style string read on a plain object (Dictionary).</summary>
    public static object? Prop(object? d, string key) => d is IDictionary<string, object?> o && o.TryGetValue(key, out var v) ? v : null;
}
