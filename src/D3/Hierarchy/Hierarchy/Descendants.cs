// Port of d3-hierarchy/src/hierarchy/descendants.js
namespace D3Net;

public sealed partial class HierarchyNode<T>
{
    /// <summary>
    /// Returns the array of descendant nodes, starting with this node, then followed by each child in topological
    /// (breadth-first) order. Port of <c>node.descendants()</c>.
    /// </summary>
    public List<HierarchyNode<T>> Descendants() => [.. this];
}
