// Port of d3-hierarchy/src/hierarchy/eachAfter.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Invokes the callback for this node and each descendant in post-order traversal (children before parents).
    /// Returns this node. Port of <c>node.eachAfter(function)</c>.
    /// </summary>
    public HierarchyNode<T> EachAfter(Action<HierarchyNode<T>> callback) => EachAfter((node, _, _) => callback(node));

    /// <summary>Invokes <c>callback(node, index)</c> in post-order traversal.</summary>
    public HierarchyNode<T> EachAfter(Action<HierarchyNode<T>, int> callback) => EachAfter((node, i, _) => callback(node, i));

    /// <summary>Invokes <c>callback(node, index, this)</c> in post-order traversal.</summary>
    public HierarchyNode<T> EachAfter(Action<HierarchyNode<T>, int, HierarchyNode<T>> callback)
    {
        HierarchyNode<T>? node = this;
        var nodes = new List<HierarchyNode<T>> { node };
        var next = new List<HierarchyNode<T>>();
        List<HierarchyNode<T>>? children;
        int i, n, index = -1;
        while ((node = HierarchyBuilder.Pop(nodes)) != null)
        {
            next.Add(node);
            if ((children = node.Children) != null)
            {
                for (i = 0, n = children.Count; i < n; ++i)
                {
                    nodes.Add(children[i]);
                }
            }
        }
        while ((node = HierarchyBuilder.Pop(next)) != null)
        {
            callback(node, ++index, this);
        }
        return this;
    }
}
