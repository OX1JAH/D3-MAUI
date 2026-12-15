// Port of d3-hierarchy/src/hierarchy/leaves.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Returns the array of leaf nodes in traversal (pre-order) order; leaves are nodes with no children.
    /// Port of <c>node.leaves()</c>.
    /// </summary>
    public List<HierarchyNode<T>> Leaves()
    {
        var leaves = new List<HierarchyNode<T>>();
        EachBefore(node =>
        {
            if (node.Children == null)
            {
                leaves.Add(node);
            }
        });
        return leaves;
    }
}
