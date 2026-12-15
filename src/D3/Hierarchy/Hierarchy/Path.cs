// Port of d3-hierarchy/src/hierarchy/path.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Returns the shortest path through the hierarchy from this node to the specified target node: up to the least
    /// common ancestor, then down to the target. Port of <c>node.path(target)</c>.
    /// </summary>
    public List<HierarchyNode<T>> Path(HierarchyNode<T> end)
    {
        HierarchyNode<T> start = this;
        var ancestor = LeastCommonAncestor(start, end);
        var nodes = new List<HierarchyNode<T>> { start };
        while (start != ancestor)
        {
            start = start.Parent!;
            nodes.Add(start);
        }
        var k = nodes.Count;
        while (end != ancestor)
        {
            nodes.Insert(k, end);
            end = end.Parent!;
        }
        return nodes;
    }

    private static HierarchyNode<T>? LeastCommonAncestor(HierarchyNode<T> a, HierarchyNode<T> b)
    {
        if (a == b) return a;
        var aNodes = a.Ancestors();
        var bNodes = b.Ancestors();
        HierarchyNode<T>? c = null;
        HierarchyNode<T>? x = HierarchyBuilder.Pop(aNodes);
        HierarchyNode<T>? y = HierarchyBuilder.Pop(bNodes);
        while (x == y)
        {
            c = x;
            x = HierarchyBuilder.Pop(aNodes);
            y = HierarchyBuilder.Pop(bNodes);
        }
        return c;
    }
}
