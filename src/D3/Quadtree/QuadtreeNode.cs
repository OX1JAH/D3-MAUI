// No JS file: the C# shape of d3-quadtree's nodes (JS uses plain arrays and objects; see below).
namespace D3Net;

/// <summary>
/// A node of a <see cref="Quadtree{T}"/>. In JS, internal nodes are sparse arrays of length 4 and leaves are
/// <c>{data, next}</c> objects; here both are this one class:
/// <list type="bullet">
/// <item>Internal node: <see cref="Length"/> == 4; children via the indexer <c>node[i]</c> (null = JS hole/undefined),
/// with i = 0 top-left, 1 top-right, 2 bottom-left, 3 bottom-right.</item>
/// <item>Leaf: <see cref="Length"/> == 0 (JS <c>node.length</c> is undefined, i.e. falsy); <see cref="Data"/> is the
/// datum and <see cref="Next"/> the next leaf in the list of coincident points (null when none).</item>
/// </list>
/// JS code freely attaches extra properties to nodes (d3-force sets <c>x</c>, <c>y</c>, <c>value</c> and <c>r</c>
/// inside <c>visitAfter</c>); those are the mutable fields <see cref="X"/>, <see cref="Y"/>, <see cref="Value"/>,
/// <see cref="R"/> (NaN until set, as JS undefined coerces to NaN), plus a free <see cref="Tag"/> slot for any
/// other per-node user state. These extra fields are not copied by <see cref="Quadtree{T}.Copy"/> (as in JS).
/// </summary>
public sealed class QuadtreeNode<T>
{
    private readonly QuadtreeNode<T>?[]? children;

    private QuadtreeNode(QuadtreeNode<T>?[]? children, T data)
    {
        this.children = children;
        Data = data;
    }

    /// <summary>Creates a new internal node with four empty quadrants (JS <c>new Array(4)</c>).</summary>
    internal static QuadtreeNode<T> CreateInternal() => new(new QuadtreeNode<T>?[4], default!);

    /// <summary>Creates a new leaf node holding the given datum (JS <c>{data: d}</c>).</summary>
    internal static QuadtreeNode<T> CreateLeaf(T data) => new(null, data);

    /// <summary>4 for an internal node, 0 for a leaf (JS <c>node.length</c>; test it as a truthy value).</summary>
    public int Length => children == null ? 0 : 4;

    /// <summary>True for an internal node (JS <c>node.length</c> is truthy).</summary>
    public bool IsInternal => children != null;

    /// <summary>True for a leaf node (JS <c>!node.length</c>).</summary>
    public bool IsLeaf => children == null;

    /// <summary>
    /// The child quadrant i (0..3) of an internal node, or null if that quadrant is empty. On a leaf, getting returns
    /// null (JS <c>leaf[i]</c> is undefined); setting throws.
    /// </summary>
    public QuadtreeNode<T>? this[int i]
    {
        get => children == null ? null : children[i];
        set
        {
            if (children == null) throw new InvalidOperationException("Cannot set a child of a quadtree leaf node.");
            children[i] = value;
        }
    }

    /// <summary>The datum of a leaf node (default for internal nodes, which in JS have no data).</summary>
    public T Data { get; internal set; }

    /// <summary>The next leaf in the list of coincident points, or null.</summary>
    public QuadtreeNode<T>? Next { get; internal set; }

    /// <summary>User slot (d3-force manyBody: the x-coordinate of the node's center of charge). NaN until set.</summary>
    public double X = double.NaN;

    /// <summary>User slot (d3-force manyBody: the y-coordinate of the node's center of charge). NaN until set.</summary>
    public double Y = double.NaN;

    /// <summary>User slot (d3-force manyBody: the aggregate charge strength). NaN until set.</summary>
    public double Value = double.NaN;

    /// <summary>User slot (d3-force collide: the node's radius). NaN until set.</summary>
    public double R = double.NaN;

    /// <summary>Free per-node user slot for any other state a caller wants to attach.</summary>
    public object? Tag;
}
