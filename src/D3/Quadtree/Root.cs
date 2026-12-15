// Port of d3-quadtree/src/root.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>Returns the root node of the quadtree, or null if the quadtree is empty (JS undefined).</summary>
    public QuadtreeNode<T>? Root()
    {
        return _root;
    }
}
