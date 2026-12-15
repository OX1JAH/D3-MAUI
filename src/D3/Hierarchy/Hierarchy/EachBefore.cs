// Port of d3-hierarchy/src/hierarchy/eachBefore.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Invokes the callback for this node and each descendant in pre-order traversal (parents before children).
    /// Returns this node. Port of <c>node.eachBefore(function)</c>.
    /// </summary>
    public HierarchyNode<T> EachBefore(Action<HierarchyNode<T>> callback) => EachBefore((node, _, _) => callback(node));

    /// <summary>Invokes <c>callback(node, index)</c> in pre-order traversal.</summary>
    public HierarchyNode<T> EachBefore(Action<HierarchyNode<T>, int> callback) => EachBefore((node, i, _) => callback(node, i));

    /// <summary>Invokes <c>callback(node, index, this)</c> in pre-order traversal.</summary>
    public HierarchyNode<T> EachBefore(Action<HierarchyNode<T>, int, HierarchyNode<T>> callback)
    {
        HierarchyNode<T>? node = this;
        var nodes = new List<HierarchyNode<T>> { node };
        List<HierarchyNode<T>>? children;
        int i, index = -1;
        while ((node = HierarchyBuilder.Pop(nodes)) != null)
        {
            callback(node, ++index, this);
            if ((children = node.Children) != null)
            {
                for (i = children.Count - 1; i >= 0; --i)
                {
                    nodes.Add(children[i]);
                }
            }
        }
        return this;
    }
}
