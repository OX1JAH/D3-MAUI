// Port of d3-hierarchy/src/hierarchy/each.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Invokes the callback for this node and each descendant in breadth-first order. Returns this node.
    /// Port of <c>node.each(function)</c> (JS <c>that</c> is replaced by closures).
    /// </summary>
    public HierarchyNode<T> Each(Action<HierarchyNode<T>> callback) => Each((node, _, _) => callback(node));

    /// <summary>Invokes <c>callback(node, index)</c> in breadth-first order (index = traversal order).</summary>
    public HierarchyNode<T> Each(Action<HierarchyNode<T>, int> callback) => Each((node, i, _) => callback(node, i));

    /// <summary>Invokes <c>callback(node, index, this)</c> in breadth-first order.</summary>
    public HierarchyNode<T> Each(Action<HierarchyNode<T>, int, HierarchyNode<T>> callback)
    {
        var index = -1;
        foreach (var node in this)
        {
            callback(node, ++index, this);
        }
        return this;
    }
}
