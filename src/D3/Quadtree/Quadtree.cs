// Port of d3-quadtree/src/quadtree.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new, empty quadtree of <c>[x, y]</c> points with an empty extent and the default x- and
    /// y-accessors (<c>d =&gt; d[0]</c>, <c>d =&gt; d[1]</c>).
    /// </summary>
    public static Quadtree<double[]> Quadtree()
    {
        return Quadtree<double[]>(null, null, null);
    }

    /// <summary>
    /// Creates a new, empty quadtree with an empty extent and the default x- and y-accessors (which read
    /// <c>d[0]</c> / <c>d[1]</c> when T is an <c>IReadOnlyList&lt;double&gt;</c>, and NaN otherwise).
    /// </summary>
    public static Quadtree<T> Quadtree<T>()
    {
        return Quadtree<T>(null, null, null);
    }

    /// <summary>
    /// Creates a new quadtree with the default accessors; if nodes is not null, adds them (as by
    /// <see cref="Quadtree{T}.AddAll"/>).
    /// </summary>
    public static Quadtree<T> Quadtree<T>(IEnumerable<T>? nodes)
    {
        return Quadtree(nodes, null, null);
    }

    /// <summary>
    /// Creates a new quadtree with the specified x- and y-accessors (null = default) and, if nodes is not null,
    /// adds them; equivalent to <c>D3.Quadtree&lt;T&gt;().X(x).Y(y).AddAll(nodes)</c>.
    /// </summary>
    public static Quadtree<T> Quadtree<T>(IEnumerable<T>? nodes, Func<T, double>? x, Func<T, double>? y)
    {
        var tree = new Quadtree<T>(x ?? D3Net.Quadtree<T>.defaultX, y ?? D3Net.Quadtree<T>.defaultY, double.NaN, double.NaN, double.NaN, double.NaN);
        return nodes == null ? tree : tree.AddAll(nodes);
    }
}

/// <summary>
/// A quadtree recursively partitions two-dimensional space into squares, dividing each square into four
/// equally-sized squares. Each distinct point exists in a unique leaf node; coincident points are represented by a
/// linked list. Quadtrees can accelerate various spatial operations, such as the Barnes–Hut approximation for
/// computing many-body forces, collision detection, and searching for nearby points.
/// See <see cref="QuadtreeNode{T}"/> for the node representation.
/// </summary>
public sealed partial class Quadtree<T>
{
    private Func<T, double> _x;
    private Func<T, double> _y;
    private double _x0;
    private double _y0;
    private double _x1;
    private double _y1;
    private QuadtreeNode<T>? _root;

    internal Quadtree(Func<T, double> x, Func<T, double> y, double x0, double y0, double x1, double y1)
    {
        _x = x;
        _y = y;
        _x0 = x0;
        _y0 = y0;
        _x1 = x1;
        _y1 = y1;
        _root = null;
    }

    private static QuadtreeNode<T> leaf_copy(QuadtreeNode<T> leaf)
    {
        QuadtreeNode<T> copy = QuadtreeNode<T>.CreateLeaf(leaf.Data), next = copy;
        QuadtreeNode<T>? l = leaf;
        while ((l = l.Next) != null) next = next.Next = QuadtreeNode<T>.CreateLeaf(l.Data);
        return copy;
    }

    /// <summary>
    /// Returns a copy of the quadtree. All nodes in the returned quadtree are identical copies of the corresponding
    /// node in the quadtree; however, any data in the quadtree is shared by reference and not copied.
    /// </summary>
    public Quadtree<T> Copy()
    {
        var copy = new Quadtree<T>(_x, _y, _x0, _y0, _x1, _y1);
        QuadtreeNode<T>? node = _root, child;

        if (node == null) return copy;

        if (node.Length == 0) { copy._root = leaf_copy(node); return copy; }

        var nodes = new List<(QuadtreeNode<T> source, QuadtreeNode<T> target)> { (node, copy._root = QuadtreeNode<T>.CreateInternal()) };
        while (nodes.Count > 0)
        {
            var n = nodes[^1];
            nodes.RemoveAt(nodes.Count - 1);
            for (var i = 0; i < 4; ++i)
            {
                if ((child = n.source[i]) != null)
                {
                    if (child.Length != 0) nodes.Add((child, n.target[i] = QuadtreeNode<T>.CreateInternal()));
                    else n.target[i] = leaf_copy(child);
                }
            }
        }

        return copy;
    }

    // JS strict equality (===): reference identity for objects, value equality for primitives (value types, strings).
    private static readonly bool valueSemantics = typeof(T).IsValueType || typeof(T) == typeof(string);

    internal static bool StrictEquals(T a, T b) =>
        valueSemantics ? EqualityComparer<T>.Default.Equals(a, b) : ReferenceEquals(a, b);
}
