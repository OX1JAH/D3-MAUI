// Port of d3-hierarchy/src/hierarchy/index.js
using System.Collections;

namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Constructs a root node from the specified hierarchical data. The children accessor defaults to
    /// <c>d =&gt; d.children</c>, read from a plain-object datum (<see cref="IDictionary{TKey, TValue}"/> /
    /// <see cref="IReadOnlyDictionary{TKey, TValue}"/> with string keys, or a <c>System.Text.Json.Nodes.JsonObject</c>);
    /// a non-iterable or missing children value means a leaf. When <typeparamref name="T"/> is <c>object</c> and the
    /// data is an <see cref="InternMap{TKey, TValue}"/> (a JS Map), the Map rules of <see cref="Hierarchy{K, V}(InternMap{K, V})"/>
    /// apply. Port of <c>d3.hierarchy(data)</c>.
    /// </summary>
    public static HierarchyNode<T> Hierarchy<T>(T data) => HierarchyBuilder.Build(data, null);

    /// <summary>
    /// Constructs a root node from the specified hierarchical data, using the given children accessor (null results
    /// or empty sequences mean a leaf). Port of <c>d3.hierarchy(data, children)</c>.
    /// </summary>
    public static HierarchyNode<T> Hierarchy<T>(T data, Func<T, IEnumerable<T>?> children) =>
        HierarchyBuilder.Build(data, children ?? throw new ArgumentNullException(nameof(children)));

    /// <summary>
    /// Constructs a root node from a Map (e.g. the result of <c>D3.Group</c>/<c>D3.Rollup</c>): the root's data is
    /// <c>[undefined, map]</c> (an <c>object?[] { null, map }</c>), every other internal node's data is a
    /// <c>[key, value]</c> entry (<c>object?[]</c>), and the children of an entry are the elements of its value
    /// (the entries of a nested Map, or the items of a list). Port of <c>d3.hierarchy(map)</c>.
    /// </summary>
    public static HierarchyNode<object?> Hierarchy<K, V>(InternMap<K, V> data) =>
        HierarchyBuilder.Build<object?>(new object?[] { null, data }, HierarchyBuilder.MapChildren);

    /// <summary>
    /// Constructs a root node from a Map with a custom children accessor. Port of <c>d3.hierarchy(map, children)</c>.
    /// </summary>
    public static HierarchyNode<object?> Hierarchy<K, V>(InternMap<K, V> data, Func<object?, IEnumerable<object?>?> children) =>
        HierarchyBuilder.Build<object?>(new object?[] { null, data }, children);
}

/// <summary>The <c>hierarchy(data, children)</c> algorithm and its helpers (<c>objectChildren</c>, <c>mapChildren</c>, <c>computeHeight</c>).</summary>
internal static class HierarchyBuilder
{
    public static HierarchyNode<T> Build<T>(T data, Func<T, IEnumerable<T>?>? children)
    {
        if (typeof(T) == typeof(object) && HierarchyArray.IsMap(data))
        {
            data = (T)(object)new object?[] { null, data };
            children ??= (Func<T, IEnumerable<T>?>)(object)(Func<object?, IEnumerable<object?>?>)MapChildren;
        }
        else
        {
            children ??= ObjectChildren<T>;
        }

        var root = new HierarchyNode<T>(data);
        HierarchyNode<T>? node;
        var nodes = new List<HierarchyNode<T>> { root };
        HierarchyNode<T> child;
        IEnumerable<T>? childs;
        List<T> list;
        int i, n;

        while ((node = Pop(nodes)) != null)
        {
            // if ((childs = children(node.data)) && (n = (childs = Array.from(childs)).length))
            if ((childs = children(node.Data)) != null && (n = (list = childs.ToList()).Count) != 0)
            {
                var nodeChildren = new List<HierarchyNode<T>>(n);
                for (i = 0; i < n; ++i) nodeChildren.Add(null!);
                node.Children = nodeChildren;
                for (i = n - 1; i >= 0; --i)
                {
                    nodes.Add(child = nodeChildren[i] = new HierarchyNode<T>(list[i]));
                    child.Parent = node;
                    child.Depth = node.Depth + 1;
                }
            }
        }

        return root.EachBefore(ComputeHeight);
    }

    internal static TNode? Pop<TNode>(List<TNode> nodes) where TNode : class
    {
        if (nodes.Count == 0) return null;
        var last = nodes[^1];
        nodes.RemoveAt(nodes.Count - 1);
        return last;
    }

    // function objectChildren(d) { return d.children; }  (then Array.from, cast to T)
    public static IEnumerable<T>? ObjectChildren<T>(T d)
    {
        var c = HierarchyArray.Get(d, "children");
        if (!Js.Truthy(c)) return null;
        return HierarchyArray.From(c).Select(x => (T)x!);
    }

    // function mapChildren(d) { return Array.isArray(d) ? d[1] : null; }
    public static IEnumerable<object?>? MapChildren(object? d)
    {
        if (d is not object?[] a) return null;
        var c = a.Length > 1 ? a[1] : null;
        return Js.Truthy(c) ? HierarchyArray.From(c) : null;
    }

    // export function computeHeight(node) { ... }
    public static void ComputeHeight(HierarchyNode node)
    {
        var height = 0;
        HierarchyNode? n = node;
        do n.Height = height;
        while ((n = n.Parent) != null && (n.Height < ++height));
    }
}

/// <summary>
/// The non-generic view of a hierarchy node: the structure (<see cref="Parent"/>, <see cref="Children"/>,
/// <see cref="Depth"/>, <see cref="Height"/>) and every field the layouts read or assign (<see cref="Value"/>,
/// <see cref="X"/>, <see cref="Y"/>, <see cref="X0"/>, <see cref="Y0"/>, <see cref="X1"/>, <see cref="Y1"/>,
/// <see cref="R"/>, <see cref="Id"/>). Layout accessors (separation, padding, radius) and treemap tiling functions
/// receive nodes of this type; cast to <see cref="HierarchyNode{T}"/> to reach the typed data.
/// </summary>
public abstract class HierarchyNode : IPackCircle
{
    private protected HierarchyNode() { }

    /// <summary>The associated data (untyped view of <see cref="HierarchyNode{T}.Data"/>).</summary>
    public object? Data => DataCore;

    /// <summary>The parent node, or null for the root (untyped view).</summary>
    public HierarchyNode? Parent => ParentCore;

    /// <summary>The children, or null for leaves (untyped view; JS <c>undefined</c> = null).</summary>
    public IReadOnlyList<HierarchyNode>? Children => ChildrenCore;

    private protected abstract object? DataCore { get; }
    private protected abstract HierarchyNode? ParentCore { get; }
    private protected abstract IReadOnlyList<HierarchyNode>? ChildrenCore { get; }

    /// <summary>Zero for the root node, increasing by one for each descendant generation.</summary>
    public int Depth { get; set; }

    /// <summary>Zero for leaf nodes; the greatest distance from any descendant leaf for internal nodes.</summary>
    public int Height { get; set; }

    /// <summary>
    /// The summed value of the node and its descendants, set by <c>Sum</c> or <c>Count</c>; null (JS undefined)
    /// until then. Layouts read null as NaN.
    /// </summary>
    public double? Value { get; set; }

    /// <summary>The node id assigned by <see cref="Stratify{T}"/>; null (JS undefined) otherwise.</summary>
    public string? Id { get; set; }

    /// <summary>x-coordinate (cluster, tree, pack). NaN (JS undefined) until a layout sets it.</summary>
    public double X { get; set; } = double.NaN;

    /// <summary>y-coordinate (cluster, tree, pack). NaN (JS undefined) until a layout sets it.</summary>
    public double Y { get; set; } = double.NaN;

    /// <summary>Left edge (treemap, partition). NaN until a layout sets it.</summary>
    public double X0 { get; set; } = double.NaN;

    /// <summary>Top edge (treemap, partition). NaN until a layout sets it.</summary>
    public double Y0 { get; set; } = double.NaN;

    /// <summary>Right edge (treemap, partition). NaN until a layout sets it.</summary>
    public double X1 { get; set; } = double.NaN;

    /// <summary>Bottom edge (treemap, partition). NaN until a layout sets it.</summary>
    public double Y1 { get; set; } = double.NaN;

    /// <summary>Radius (pack). NaN until a layout sets it.</summary>
    public double R { get; set; } = double.NaN;

    /// <summary>The rows remembered by <see cref="D3.TreemapResquarify"/> (JS <c>node._squarify</c>).</summary>
    internal TreemapRows? Squarify { get; set; }
}

/// <summary>
/// A node of a hierarchy (the JS class <c>Node</c>, renamed to avoid clashing with other "Node" types).
/// Created by <see cref="D3.Hierarchy{T}(T)"/> or <see cref="Stratify{T}"/>. Enumerating a node yields it and its
/// descendants in breadth-first order (JS <c>node[Symbol.iterator]</c>).
/// </summary>
public sealed partial class HierarchyNode<T> : HierarchyNode, IEnumerable<HierarchyNode<T>>
{
    /// <summary>Creates a node with the given data, depth 0, height 0 and no parent (JS <c>new Node(data)</c>).</summary>
    public HierarchyNode(T data)
    {
        Data = data;
        Depth = Height = 0;
        Parent = null;
    }

    /// <summary>The associated data.</summary>
    public new T Data { get; set; }

    /// <summary>The parent node, or null for the root node.</summary>
    public new HierarchyNode<T>? Parent { get; set; }

    /// <summary>An array of child nodes, if any; null (JS undefined) for leaf nodes.</summary>
    public new List<HierarchyNode<T>>? Children { get; set; }

    private protected override object? DataCore => Data;
    private protected override HierarchyNode? ParentCore => Parent;
    private protected override IReadOnlyList<HierarchyNode>? ChildrenCore => Children;

    /// <summary>
    /// Returns a deep copy of the subtree starting at this node. The copy's nodes share the same data; the copy's
    /// root has depth 0 and no parent. Values are copied; layout fields are not. Port of <c>node.copy()</c>.
    /// </summary>
    public HierarchyNode<T> Copy()
    {
        // return hierarchy(this).eachBefore(copyData);
        var copy = HierarchyBuilder.Build<HierarchyNode<T>>(this, d => d.Children);
        HierarchyNode<T>? result = null;
        var map = new Dictionary<HierarchyNode<HierarchyNode<T>>, HierarchyNode<T>>(ReferenceEqualityComparer.Instance);
        copy.EachBefore(node =>
        {
            // copyData: if (node.data.value !== undefined) node.value = node.data.value; node.data = node.data.data;
            var n = new HierarchyNode<T>(node.Data.Data) { Depth = node.Depth, Height = node.Height };
            if (node.Data.Value != null) n.Value = node.Data.Value;
            map[node] = n;
            if (node.Parent != null)
            {
                var p = map[node.Parent];
                n.Parent = p;
                (p.Children ??= []).Add(n);
            }
            else result = n;
        });
        return result!;
    }

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
