// Port of d3-hierarchy/src/hierarchy/sort.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Sorts the children of this node and of every descendant, in pre-order traversal, using the specified comparator
    /// (a stable sort, as JS <c>array.sort</c>). Returns this node. Port of <c>node.sort(compare)</c>.
    /// </summary>
    public HierarchyNode<T> Sort(Func<HierarchyNode<T>, HierarchyNode<T>, double> compare) => EachBefore(node =>
    {
        if (node.Children != null)
        {
            Js.StableSort(node.Children, compare);
        }
    });
}
