// Port of d3-quadtree/src/cover.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// Expands the quadtree to cover the specified point ⟨x,y⟩, and returns the quadtree. If the quadtree's extent
    /// already covers the specified point, this method does nothing. If the quadtree has an extent, the extent is
    /// repeatedly doubled to cover the specified point, wrapping the root node as necessary; if the quadtree is
    /// empty, the extent is initialized to [[⌊x⌋, ⌊y⌋], [⌈x⌉, ⌈y⌉]]. Invalid (NaN) points are ignored.
    /// </summary>
    public Quadtree<T> Cover(double x, double y)
    {
        if (double.IsNaN(x = +x) || double.IsNaN(y = +y)) return this; // ignore invalid points

        double x0 = _x0,
            y0 = _y0,
            x1 = _x1,
            y1 = _y1;

        // If the quadtree has no extent, initialize them.
        // Integer extent are necessary so that if we later double the extent,
        // the existing quadrant boundaries don’t change due to floating point error!
        if (double.IsNaN(x0))
        {
            x1 = (x0 = Math.Floor(x)) + 1;
            y1 = (y0 = Math.Floor(y)) + 1;
        }

        // Otherwise, double repeatedly to cover.
        else
        {
            double z = x1 - x0;
            if (z == 0 || double.IsNaN(z)) z = 1; // JS: x1 - x0 || 1
            QuadtreeNode<T>? node = _root;
            QuadtreeNode<T> parent;
            int i;

            while (x0 > x || x >= x1 || y0 > y || y >= y1)
            {
                i = (y < y0 ? 1 : 0) << 1 | (x < x0 ? 1 : 0);
                parent = QuadtreeNode<T>.CreateInternal(); parent[i] = node; node = parent; z *= 2;
                switch (i)
                {
                    case 0: x1 = x0 + z; y1 = y0 + z; break;
                    case 1: x0 = x1 - z; y1 = y0 + z; break;
                    case 2: x1 = x0 + z; y0 = y1 - z; break;
                    case 3: x0 = x1 - z; y0 = y1 - z; break;
                }
            }

            if (_root != null && _root.Length != 0) _root = node;
        }

        _x0 = x0;
        _y0 = y0;
        _x1 = x1;
        _y1 = y1;
        return this;
    }
}
