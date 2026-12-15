// d3-selection test support (no JS file): the "passes the selector function data, index and group" result checks.
namespace D3Net.Tests;

/// <summary>A recorded call (this, d, i, nodes) of a selection callback.</summary>
internal sealed record SelectionCall(DomEventTarget Node, object? D, int I, DomEventTarget?[] Nodes);

internal static class SelectionCallAssert
{
    public static void Equal(IReadOnlyList<(DomEventTarget? Node, object? D, int I, DomEventTarget?[] Nodes)> expected, IReadOnlyList<SelectionCall> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int k = 0; k < expected.Count; k++)
        {
            Assert.Same(expected[k].Node, actual[k].Node);
            Assert.Equal(expected[k].D, actual[k].D);
            Assert.Equal(expected[k].I, actual[k].I);
            Assert.Equal(expected[k].Nodes, actual[k].Nodes);
        }
    }

    /// <summary>JS <c>[0, 1].map(j =&gt; "child-" + i + "-" + j)</c>.</summary>
    public static System.Collections.IEnumerable ChildData(int i) => new[] { 0, 1 }.Select(j => "child-" + i + "-" + j).ToArray();
}
