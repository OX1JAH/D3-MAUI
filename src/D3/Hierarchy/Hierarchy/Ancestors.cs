// Port of d3-hierarchy/src/hierarchy/ancestors.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Returns the array of ancestors nodes, starting with this node, then followed by each parent up to the root.
    /// Port of <c>node.ancestors()</c>.
    /// </summary>
    public List<HierarchyNode<T>> Ancestors()
    {
        HierarchyNode<T>? node = this;
        var nodes = new List<HierarchyNode<T>> { node };
        while ((node = node.Parent) != null)
        {
            nodes.Add(node);
        }
        return nodes;
    }
}
