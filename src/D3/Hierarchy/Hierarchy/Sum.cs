// Port of d3-hierarchy/src/hierarchy/sum.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Evaluates the value function for this node and each descendant in post-order traversal, and sets each node's
    /// <see cref="HierarchyNode.Value"/> to the numeric value of its datum (NaN counts as 0) plus the values of its
    /// children. Returns this node. Port of <c>node.sum(value)</c>.
    /// </summary>
    public HierarchyNode<T> Sum(Func<T, double> value) => EachAfter(node =>
    {
        var v = value(node.Data);
        double sum = Js.Truthy(v) ? v : 0; // +value(node.data) || 0
        var children = node.Children;
        var i = children?.Count ?? 0;
        while (--i >= 0) sum += children![i].Value ?? double.NaN;
        node.Value = sum;
    });

    /// <summary>
    /// <see cref="Sum(Func{T, double})"/> with a nullable value: null (JS undefined/null) counts as 0.
    /// </summary>
    public HierarchyNode<T> Sum(Func<T, double?> value) => Sum(d => value(d) ?? double.NaN);
}
