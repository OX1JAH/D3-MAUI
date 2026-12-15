// Port of d3-quadtree/src/size.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>Returns the total number of data in the quadtree (coincident points counted individually).</summary>
    public int Size()
    {
        var size = 0;
        Visit((node, _, _, _, _) =>
        {
            QuadtreeNode<T>? n = node;
            if (n.Length == 0) do ++size; while ((n = n.Next) != null);
            return false;
        });
        return size;
    }
}
