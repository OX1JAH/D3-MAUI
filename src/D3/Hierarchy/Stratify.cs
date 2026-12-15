// Port of d3-hierarchy/src/stratify.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Constructs a new stratify operator with the default settings, for untyped data (plain objects represented as
    /// <c>IDictionary&lt;string, object?&gt;</c> / <c>IReadOnlyDictionary&lt;string, …&gt;</c> such as d3-dsv rows, or
    /// <c>JsonObject</c>). Port of <c>d3.stratify()</c>.
    /// </summary>
    public static Stratify<object?> Stratify() => new();

    /// <summary>Constructs a new stratify operator for data of type <typeparamref name="T"/>. Port of <c>d3.stratify()</c>.</summary>
    public static Stratify<T> Stratify<T>() => new();
}

/// <summary>
/// The stratify operator returned by <see cref="D3.Stratify{T}"/>: converts tabular data (each row with an id and a
/// parent id, or a path) into a hierarchy.
/// </summary>
/// <remarks>
/// The id, parentId and path accessors return any value; like JS (<c>nodeId += ""</c>) it is coerced to a string with
/// JS semantics; null and "" mean "no id". Nodes imputed by <see cref="Path(Func{T, int, IEnumerable{T}, object?})"/>
/// have <c>default(T)</c> (null) data.
/// </remarks>
public sealed class Stratify<T>
{
    private Func<T, int, IEnumerable<T>, object?>? id = DefaultId;
    private Func<T, int, IEnumerable<T>, object?>? parentId = DefaultParentId;
    private Func<T, int, IEnumerable<T>, object?>? path;

    internal Stratify() { }

    // function defaultId(d) { return d.id; }
    private static object? DefaultId(T d, int i, IEnumerable<T> data) => HierarchyArray.Get(d, "id");

    // function defaultParentId(d) { return d.parentId; }
    private static object? DefaultParentId(T d, int i, IEnumerable<T> data) => HierarchyArray.Get(d, "parentId");

    private sealed class Ambiguous : HierarchyNode
    {
        public static readonly Ambiguous Instance = new();
        private protected override object? DataCore => null;
        private protected override HierarchyNode? ParentCore => null;
        private protected override IReadOnlyList<HierarchyNode>? ChildrenCore => null;
    }

    /// <summary>Generates a new hierarchy from the specified tabular data. Throws on missing, ambiguous, multiple or cyclic roots.</summary>
    public HierarchyNode<T> Invoke(IEnumerable<T> data)
    {
        var dataList = data.ToList(); // Array.from(data)
        var nodes = new List<HierarchyNode<T>>(dataList.Count);
        var imputed = new List<bool>(dataList.Count);
        var currentId = id ?? throw new InvalidOperationException("id is not a function");
        var currentParentId = parentId ?? throw new InvalidOperationException("parentId is not a function");
        int n, i;
        HierarchyNode<T>? root = null;
        HierarchyNode<T> node;
        object? nodeId;
        string nodeKey;
        var nodeByKey = new Dictionary<string, HierarchyNode>(StringComparer.Ordinal);
        var parentIds = new List<string?>();

        var items = new List<T>(dataList);
        for (i = 0; i < dataList.Count; ++i) imputed.Add(false);

        if (path != null)
        {
            var I = new List<string>();
            for (i = 0; i < dataList.Count; ++i) I.Add(Normalize(path(dataList[i], i, data)));
            var P = I.Select(Parentof).ToList();
            var S = new HashSet<string>(I, StringComparer.Ordinal) { "" };
            for (var pi = 0; pi < P.Count; ++pi) // for (const i of P): iterates entries pushed during the loop too
            {
                var p = P[pi];
                if (!S.Contains(p))
                {
                    S.Add(p);
                    I.Add(p);
                    P.Add(Parentof(p));
                    items.Add(default!);
                    imputed.Add(true);
                }
            }
            currentId = (_, i, _) => I[i];
            currentParentId = (_, i, _) => P[i];
        }

        for (i = 0, n = items.Count; i < n; ++i)
        {
            var d = items[i];
            nodes.Add(node = new HierarchyNode<T>(d));
            parentIds.Add(null);
            if ((nodeId = currentId(d, i, data)) != null && (nodeKey = Js.ToJsString(nodeId)).Length != 0)
            {
                node.Id = nodeKey;
                nodeByKey[nodeKey] = nodeByKey.ContainsKey(nodeKey) ? Ambiguous.Instance : node;
            }
            if ((nodeId = currentParentId(d, i, data)) != null && (nodeKey = Js.ToJsString(nodeId)).Length != 0)
            {
                parentIds[i] = nodeKey; // node.parent = nodeId
            }
        }

        for (i = 0; i < n; ++i)
        {
            node = nodes[i];
            string? parentKey;
            if ((parentKey = parentIds[i]) != null)
            {
                nodeByKey.TryGetValue(parentKey, out var parent);
                if (parent == null) throw new InvalidOperationException("missing: " + parentKey);
                if (parent == Ambiguous.Instance) throw new InvalidOperationException("ambiguous: " + parentKey);
                var p = (HierarchyNode<T>)parent;
                if (p.Children != null) p.Children.Add(node);
                else p.Children = [node];
                node.Parent = p;
            }
            else
            {
                if (root != null) throw new InvalidOperationException("multiple roots");
                root = node;
            }
        }

        if (root == null) throw new InvalidOperationException("no root");

        // When imputing internal nodes, only introduce roots if needed.
        // Then replace the imputed marker data with null.
        if (path != null)
        {
            while (imputed[nodes.IndexOf(root)] && root.Children!.Count == 1)
            {
                root = root.Children[0]; --n;
            }
            for (var k = nodes.Count - 1; k >= 0; --k)
            {
                node = nodes[k];
                if (!imputed[k]) break;
                node.Data = default!;
            }
        }

        // root.parent = preroot; (preroot = {depth: -1})
        var r = root;
        root.Parent = null;
        root.EachBefore(nd => { nd.Depth = nd == r ? 0 : nd.Parent!.Depth + 1; --n; }).EachBefore(HierarchyBuilder.ComputeHeight);
        root.Parent = null;
        if (n > 0) throw new InvalidOperationException("cycle");

        return root;
    }

    /// <summary>Returns the id accessor. Defaults to <c>d =&gt; d.id</c>.</summary>
    public Func<T, int, IEnumerable<T>, object?>? Id() => id;

    /// <summary>Sets the id accessor (JS <c>optional</c>: null clears it; the operator then fails when invoked).</summary>
    public Stratify<T> Id(Func<T, int, IEnumerable<T>, object?>? value)
    {
        id = HierarchyAccessors.Optional(value);
        return this;
    }

    /// <summary>Sets the id accessor <c>d =&gt; …</c>.</summary>
    public Stratify<T> Id(Func<T, object?> value) => Id((d, _, _) => value(d));

    /// <summary>Sets the id accessor <c>(d, i) =&gt; …</c>.</summary>
    public Stratify<T> Id(Func<T, int, object?> value) => Id((d, i, _) => value(d, i));

    /// <summary>Returns the parent id accessor. Defaults to <c>d =&gt; d.parentId</c>.</summary>
    public Func<T, int, IEnumerable<T>, object?>? ParentId() => parentId;

    /// <summary>Sets the parent id accessor (null clears it).</summary>
    public Stratify<T> ParentId(Func<T, int, IEnumerable<T>, object?>? value)
    {
        parentId = HierarchyAccessors.Optional(value);
        return this;
    }

    /// <summary>Sets the parent id accessor <c>d =&gt; …</c>.</summary>
    public Stratify<T> ParentId(Func<T, object?> value) => ParentId((d, _, _) => value(d));

    /// <summary>Sets the parent id accessor <c>(d, i) =&gt; …</c>.</summary>
    public Stratify<T> ParentId(Func<T, int, object?> value) => ParentId((d, i, _) => value(d, i));

    /// <summary>Returns the path accessor, or null (the default).</summary>
    public Func<T, int, IEnumerable<T>, object?>? Path() => path;

    /// <summary>
    /// Sets the path accessor: each datum's slash-separated path (e.g. "/a/b"), from which ids and parent ids are
    /// derived and missing internal nodes imputed. Null removes it (ids and parent ids are used again).
    /// </summary>
    public Stratify<T> Path(Func<T, int, IEnumerable<T>, object?>? value)
    {
        path = HierarchyAccessors.Optional(value);
        return this;
    }

    /// <summary>Sets the path accessor <c>d =&gt; …</c>.</summary>
    public Stratify<T> Path(Func<T, object?> value) => Path((d, _, _) => value(d));

    /// <summary>Sets the path accessor <c>(d, i) =&gt; …</c>.</summary>
    public Stratify<T> Path(Func<T, int, object?> value) => Path((d, i, _) => value(d, i));

    // To normalize a path, we coerce to a string, strip the trailing slash if any
    // (as long as the trailing slash is not immediately preceded by another slash),
    // and add leading slash if missing.
    private static string Normalize(object? pathValue)
    {
        var p = pathValue is null ? "undefined" : Js.ToJsString(pathValue); // `${path}` (C# null = JS undefined)
        var i = p.Length;
        if (Slash(p, i - 1) && !Slash(p, i - 2)) p = p[..^1];
        return p.Length > 0 && p[0] == '/' ? p : "/" + p;
    }

    // Walk backwards to find the first slash that is not the leading slash, e.g.:
    // "/foo/bar" ⇥ "/foo", "/foo" ⇥ "/", "/" ↦ "". (The root is special-cased
    // because the id of the root must be a truthy value.)
    private static string Parentof(string p)
    {
        var i = p.Length;
        if (i < 2) return "";
        while (--i > 1) if (Slash(p, i)) break;
        return p[..i];
    }

    // Slashes can be escaped; to determine whether a slash is a path delimiter, we
    // count the number of preceding backslashes escaping the forward slash: an odd
    // number indicates an escaped forward slash.
    private static bool Slash(string p, int i)
    {
        if (i >= 0 && i < p.Length && p[i] == '/')
        {
            var k = 0;
            while (i > 0 && p[--i] == '\\') ++k;
            if ((k & 1) == 0) return true;
        }
        return false;
    }
}
