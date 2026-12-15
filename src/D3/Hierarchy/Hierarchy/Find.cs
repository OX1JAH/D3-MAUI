// Port of d3-hierarchy/src/hierarchy/find.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Returns the first node, in breadth-first order from this node, for which the filter returns true;
    /// null (JS undefined) if none. Port of <c>node.find(filter)</c>.
    /// </summary>
    public HierarchyNode<T>? Find(Func<HierarchyNode<T>, bool> filter) => Find((node, _, _) => filter(node));

    /// <summary>Find with <c>filter(node, index)</c>.</summary>
    public HierarchyNode<T>? Find(Func<HierarchyNode<T>, int, bool> filter) => Find((node, i, _) => filter(node, i));

    /// <summary>Find with <c>filter(node, index, this)</c>.</summary>
    public HierarchyNode<T>? Find(Func<HierarchyNode<T>, int, HierarchyNode<T>, bool> filter)
    {
        var index = -1;
        foreach (var node in this)
        {
            if (filter(node, ++index, this))
            {
                return node;
            }
        }
        return null;
    }
}
