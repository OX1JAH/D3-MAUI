// Port of d3-quadtree/src/add.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// Adds the specified datum to the quadtree, deriving its coordinates ⟨x,y⟩ using the current x- and
    /// y-accessors, and returns the quadtree. If the new point is outside the current extent of the quadtree, the
    /// quadtree is automatically expanded to cover the new point. Points with NaN coordinates are ignored.
    /// </summary>
    public Quadtree<T> Add(T d)
    {
        double x = +_x(d),
            y = +_y(d);
        return add(Cover(x, y), x, y, d);
    }

    private static Quadtree<T> add(Quadtree<T> tree, double x, double y, T d)
    {
        if (double.IsNaN(x) || double.IsNaN(y)) return tree; // ignore invalid points

        QuadtreeNode<T>? parent = null,
            node = tree._root;
        QuadtreeNode<T> leaf = QuadtreeNode<T>.CreateLeaf(d);
        double x0 = tree._x0,
            y0 = tree._y0,
            x1 = tree._x1,
            y1 = tree._y1,
            xm,
            ym,
            xp,
            yp;
        bool right,
            bottom;
        int i = 0,
            j;

        // If the tree is empty, initialize the root as a leaf.
        if (node == null) { tree._root = leaf; return tree; }

        // Find the existing leaf for the new point, or add it.
        while (node.Length != 0)
        {
            if (right = x >= (xm = (x0 + x1) / 2)) x0 = xm; else x1 = xm;
            if (bottom = y >= (ym = (y0 + y1) / 2)) y0 = ym; else y1 = ym;
            parent = node;
            if ((node = node[i = (bottom ? 1 : 0) << 1 | (right ? 1 : 0)]) == null) { parent[i] = leaf; return tree; }
        }

        // Is the new point is exactly coincident with the existing point?
        xp = +tree._x(node.Data);
        yp = +tree._y(node.Data);
        if (x == xp && y == yp)
        {
            leaf.Next = node;
            if (parent != null) parent[i] = leaf; else tree._root = leaf;
            return tree;
        }

        // Otherwise, split the leaf node until the old and new point are separated.
        do
        {
            parent = parent != null ? parent[i] = QuadtreeNode<T>.CreateInternal() : tree._root = QuadtreeNode<T>.CreateInternal();
            if (right = x >= (xm = (x0 + x1) / 2)) x0 = xm; else x1 = xm;
            if (bottom = y >= (ym = (y0 + y1) / 2)) y0 = ym; else y1 = ym;
        } while ((i = (bottom ? 1 : 0) << 1 | (right ? 1 : 0)) == (j = (yp >= ym ? 1 : 0) << 1 | (xp >= xm ? 1 : 0)));
        parent[j] = node;
        parent[i] = leaf;
        return tree;
    }

    /// <summary>
    /// Adds the specified iterable of data to the quadtree, deriving each element's coordinates using the current
    /// x- and y-accessors, and returns this quadtree. This is approximately equivalent to calling
    /// <see cref="Add"/> repeatedly, but more efficient: the extent of the data is computed first, so the quadtree
    /// is expanded once. Points with NaN coordinates are ignored (the y-accessor is not evaluated for an invalid x).
    /// </summary>
    public Quadtree<T> AddAll(IEnumerable<T> data)
    {
        IReadOnlyList<T> list = data as IReadOnlyList<T> ?? data.ToArray();
        int n = list.Count;
        var xz = new double[n];
        var yz = new double[n];
        double x0 = double.PositiveInfinity, y0 = x0, x1 = -x0, y1 = x1;

        // Compute the points and their extent.
        for (int i = 0; i < n; ++i)
        {
            T d;
            double x, y;
            if (double.IsNaN(x = +_x(d = list[i])) || double.IsNaN(y = +_y(d)))
            {
                xz[i] = double.NaN;
                continue;
            }
            xz[i] = x;
            yz[i] = y;
            if (x < x0) x0 = x;
            if (x > x1) x1 = x;
            if (y < y0) y0 = y;
            if (y > y1) y1 = y;
        }

        // If there were no (valid) points, abort.
        if (x0 > x1 || y0 > y1) return this;

        // Expand the tree to cover the new points.
        Cover(x0, y0).Cover(x1, y1);

        // Add the new points.
        for (int i = 0; i < n; ++i)
        {
            add(this, xz[i], yz[i], list[i]);
        }

        return this;
    }
}
