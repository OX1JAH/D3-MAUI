// Port of d3-hierarchy/src/hierarchy/count.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    private static void CountNode(HierarchyNode<T> node)
    {
        double sum = 0;
        var children = node.Children;
        var i = children?.Count ?? 0;
        if (i == 0) sum = 1;
        else while (--i >= 0) sum += children![i].Value ?? double.NaN;
        node.Value = sum;
    }

    /// <summary>
    /// Computes the number of leaves under this node and assigns it to <see cref="HierarchyNode.Value"/>
    /// (a leaf counts as 1), for this node and every descendant (post-order). Returns this node.
    /// Port of <c>node.count()</c>.
    /// </summary>
    public HierarchyNode<T> Count() => EachAfter(CountNode);
}
