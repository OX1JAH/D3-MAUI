// Port of d3-hierarchy/src/hierarchy/links.js
namespace D3Net;

/// <summary>A link <c>{source, target}</c> between a parent node and one of its children.</summary>
/// <param name="Source">The parent node.</param>
/// <param name="Target">The child node.</param>
public sealed record HierarchyLink<T>(HierarchyNode<T> Source, HierarchyNode<T> Target);

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Returns an array of links for this node and its descendants (breadth-first), where each link's source is the
    /// parent and target is the child. Port of <c>node.links()</c>.
    /// </summary>
    public List<HierarchyLink<T>> Links()
    {
        var root = this;
        var links = new List<HierarchyLink<T>>();
        root.Each(node =>
        {
            if (node != root) // Don’t include the root’s parent, if any.
            {
                links.Add(new HierarchyLink<T>(node.Parent!, node));
            }
        });
        return links;
    }
}
