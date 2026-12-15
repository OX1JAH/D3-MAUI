// Port of d3-quadtree/src/data.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>Returns a list of all data in the quadtree (pre-order; coincident points in list order).</summary>
    public List<T> Data()
    {
        var data = new List<T>();
        Visit((node, _, _, _, _) =>
        {
            QuadtreeNode<T>? n = node;
            if (n.Length == 0) do data.Add(n.Data); while ((n = n.Next) != null);
            return false;
        });
        return data;
    }
}
