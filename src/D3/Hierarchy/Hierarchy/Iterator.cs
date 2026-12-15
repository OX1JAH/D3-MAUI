// Port of d3-hierarchy/src/hierarchy/iterator.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Returns an iterator over this node and its descendants in breadth-first order (JS <c>node[Symbol.iterator]</c>).
    /// </summary>
    public IEnumerator<HierarchyNode<T>> GetEnumerator()
    {
        HierarchyNode<T>? node = this;
        List<HierarchyNode<T>> current, next = [node];
        List<HierarchyNode<T>>? children;
        int i, n;
        do
        {
            current = next; current.Reverse(); next = [];
            while ((node = HierarchyBuilder.Pop(current)) != null)
            {
                yield return node;
                if ((children = node.Children) != null)
                {
                    for (i = 0, n = children.Count; i < n; ++i)
                    {
                        next.Add(children[i]);
                    }
                }
            }
        } while (next.Count != 0);
    }
}
