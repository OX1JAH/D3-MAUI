// Port of d3-quadtree/src/remove.js
namespace D3Net;

public sealed partial class Quadtree<T>
{
    /// <summary>
    /// Removes the specified datum from the quadtree, deriving its coordinates using the current x- and
    /// y-accessors, and returns the quadtree. If the specified datum does not exist in this quadtree (compared with
    /// JS strict equality: reference identity, or value equality for value types and strings), this method does
    /// nothing.
    /// </summary>
    public Quadtree<T> Remove(T d)
    {
        double x, y;
        if (double.IsNaN(x = +_x(d)) || double.IsNaN(y = +_y(d))) return this; // ignore invalid points

        QuadtreeNode<T>? parent = null,
            node = _root,
            retainer = null,
            previous = null,
            next;
        double x0 = _x0,
            y0 = _y0,
            x1 = _x1,
            y1 = _y1,
            xm,
            ym;
        bool right,
            bottom;
        int i = 0,
            j = 0;

        // If the tree is empty, initialize the root as a leaf.
        if (node == null) return this;

        // Find the leaf node for the point.
        // While descending, also retain the deepest parent with a non-removed sibling.
        if (node.Length != 0) while (true)
        {
            if (right = x >= (xm = (x0 + x1) / 2)) x0 = xm; else x1 = xm;
            if (bottom = y >= (ym = (y0 + y1) / 2)) y0 = ym; else y1 = ym;
            parent = node;
            if ((node = node[i = (bottom ? 1 : 0) << 1 | (right ? 1 : 0)]) == null) return this;
            if (node.Length == 0) break;
            if (parent[(i + 1) & 3] != null || parent[(i + 2) & 3] != null || parent[(i + 3) & 3] != null) { retainer = parent; j = i; }
        }

        // Find the point to remove.
        while (!StrictEquals(node.Data, d)) { previous = node; if ((node = node.Next) == null) return this; }
        if ((next = node.Next) != null) node.Next = null;

        // If there are multiple coincident points, remove just the point.
        if (previous != null) { previous.Next = next; return this; }

        // If this is the root point, remove it.
        if (parent == null) { _root = next; return this; }

        // Remove this leaf.
        parent[i] = next;

        // If the parent now contains exactly one leaf, collapse superfluous parents.
        if ((node = parent[0] ?? parent[1] ?? parent[2] ?? parent[3]) != null
            && node == (parent[3] ?? parent[2] ?? parent[1] ?? parent[0])
            && node.Length == 0)
        {
            if (retainer != null) retainer[j] = node;
            else _root = node;
        }

        return this;
    }

    /// <summary>Removes the specified data from the quadtree and returns the quadtree (see <see cref="Remove"/>).</summary>
    public Quadtree<T> RemoveAll(IEnumerable<T> data)
    {
        IReadOnlyList<T> list = data as IReadOnlyList<T> ?? data.ToArray();
        for (int i = 0, n = list.Count; i < n; ++i) Remove(list[i]);
        return this;
    }
}
