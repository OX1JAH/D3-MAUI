// Port of d3-selection/src/selection/data.js
using System.Collections;

namespace D3Net;

public partial class Selection
{
    private static void BindIndex(DomEventTarget? parent, DomEventTarget?[] group, DomEventTarget?[] enter, DomEventTarget?[] update,
        DomEventTarget?[] exit, IReadOnlyList<object?> data)
    {
        int i = 0;
        DomEventTarget? node;
        int groupLength = group.Length, dataLength = data.Count;

        // Put any non-null nodes that fit into update.
        // Put any null nodes into enter.
        // Put any remaining data into enter.
        for (; i < dataLength; ++i)
        {
            if ((node = i < groupLength ? group[i] : null) != null) // JS reads past the end as undefined
            {
                node.Datum = data[i];
                update[i] = node;
            }
            else
            {
                enter[i] = new EnterNode(parent, data[i]);
            }
        }

        // Put any non-null nodes that don’t fit into exit.
        for (; i < groupLength; ++i)
        {
            if ((node = group[i]) != null)
            {
                exit[i] = node;
            }
        }
    }

    private static void BindKey(DomEventTarget? parent, DomEventTarget?[] group, DomEventTarget?[] enter, DomEventTarget?[] update,
        DomEventTarget?[] exit, IReadOnlyList<object?> data, SelectionKeyFn key)
    {
        int i;
        DomEventTarget? node;
        var nodeByKeyValue = new Dictionary<string, DomEventTarget>(StringComparer.Ordinal);
        int groupLength = group.Length, dataLength = data.Count;
        var keyValues = new string?[groupLength];
        string keyValue;

        // Compute the key for each node.
        // If multiple nodes have the same key, the duplicates are added to exit.
        for (i = 0; i < groupLength; ++i)
        {
            if ((node = group[i]) != null)
            {
                keyValues[i] = keyValue = SelectionData.KeyString(key(node, node.Datum, i, group));
                if (nodeByKeyValue.ContainsKey(keyValue))
                {
                    exit[i] = node;
                }
                else
                {
                    nodeByKeyValue[keyValue] = node;
                }
            }
        }

        // Compute the key for each datum.
        // If there a node associated with this key, join and add it to update.
        // If there is not (or the key is a duplicate), add it to enter.
        for (i = 0; i < dataLength; ++i)
        {
            keyValue = SelectionData.KeyString(key(parent, data[i], i, data));
            if (nodeByKeyValue.TryGetValue(keyValue, out node))
            {
                update[i] = node;
                node.Datum = data[i];
                nodeByKeyValue.Remove(keyValue);
            }
            else
            {
                enter[i] = new EnterNode(parent, data[i]);
            }
        }

        // Add any remaining nodes that were not bound to data to exit.
        for (i = 0; i < groupLength; ++i)
        {
            if ((node = group[i]) != null && nodeByKeyValue.TryGetValue(keyValues[i]!, out var bound) && ReferenceEquals(bound, node))
            {
                exit[i] = node;
            }
        }
    }

    /// <summary>The data bound to the selected nodes, in order (selection.data()).</summary>
    public List<object?> Data()
    {
        var list = new List<object?>();
        foreach (var node in this) list.Add(node.Datum);
        return list;
    }

    /// <summary>
    /// Joins <paramref name="value"/> (computed per group: JS <c>this</c> = the group's parent) to the selected
    /// elements and returns the update selection; <see cref="Enter"/> and <see cref="Exit"/> then return the enter and
    /// exit selections (selection.data). Without <paramref name="key"/> data is joined by index; with a key function,
    /// by the string value of the key computed for every node and every datum.
    /// </summary>
    public Selection Data(SelectionDataFn value, SelectionKeyFn? key = null)
    {
        var parents = _parents;
        var groups = _groups;
        int m = groups.Length;
        var update = new DomEventTarget?[m][];
        var enter = new DomEventTarget?[m][];
        var exit = new DomEventTarget?[m][];

        for (int j = 0; j < m; ++j)
        {
            var parent = parents[j];
            var group = groups[j];
            int groupLength = group.Length;
            var data = SelectionData.Arraylike(value(parent, parent?.Datum, j, parents));
            int dataLength = data.Count;
            var enterGroup = enter[j] = new DomEventTarget?[dataLength];
            var updateGroup = update[j] = new DomEventTarget?[dataLength];
            var exitGroup = exit[j] = new DomEventTarget?[groupLength];

            if (key != null) BindKey(parent, group, enterGroup, updateGroup, exitGroup, data, key);
            else BindIndex(parent, group, enterGroup, updateGroup, exitGroup, data);

            // Now connect the enter nodes to their following update node, such that
            // appendChild can insert the materialized enter node before this node,
            // rather than at the end of the parent node.
            for (int i0 = 0, i1 = 0; i0 < dataLength; ++i0)
            {
                if (enterGroup[i0] is EnterNode previous)
                {
                    if (i0 >= i1) i1 = i0 + 1;
                    DomEventTarget? next;
                    while ((next = i1 < dataLength ? updateGroup[i1] : null) == null && ++i1 < dataLength) { }
                    previous._next = next;
                }
            }
        }

        var result = new Selection(update, parents) { _enter = enter, _exit = exit };
        return result;
    }

    /// <summary>selection.data(values[, key]) with the same data for every group.</summary>
    public Selection Data<T>(IEnumerable<T> values, SelectionKeyFn? key = null) =>
        Data(SelectionConstant.Data(values ?? throw SelectionData.NullData()), key);

    /// <summary>selection.data(values, key) with a key computed from a typed datum (<c>d =&gt; d.Name</c>).
    /// For existing nodes the key function receives their current datum (converted to <typeparamref name="T"/>,
    /// <c>default</c> when they have none).</summary>
    public Selection Data<T>(IEnumerable<T> values, Func<T, object?> key) =>
        Data(values, (SelectionKeyFn)((n, d, i, g) => key(SelectionFns.As<T>(d))));

    /// <summary>selection.data(function[, key]) with a <c>d =&gt; …</c> values function (d = the parent's datum).</summary>
    public Selection Data(Func<object?, IEnumerable?> value, SelectionKeyFn? key = null) =>
        Data((p, d, j, ps) => value(d), key);

    /// <summary>selection.data(function[, key]) with a <c>(d, j) =&gt; …</c> values function.</summary>
    public Selection Data(Func<object?, int, IEnumerable?> value, SelectionKeyFn? key = null) =>
        Data((p, d, j, ps) => value(d, j), key);

    /// <summary>selection.data(function, key) with a <c>d =&gt; …</c> values function and a <c>d =&gt; …</c> key.</summary>
    public Selection Data(Func<object?, IEnumerable?> value, Func<object?, object?> key) =>
        Data((p, d, j, ps) => value(d), (n, d, i, g) => key(d));

    /// <summary>selection.data(function) with a typed parent datum, e.g. <c>Data((Series s) =&gt; s.Values)</c>.</summary>
    public Selection Data<TParent, T>(Func<TParent, IEnumerable<T>?> value) =>
        Data((p, d, j, ps) => value(SelectionFns.As<TParent>(d)));

    /// <summary>selection.data(function, key) with a typed parent datum and a typed key.</summary>
    public Selection Data<TParent, T>(Func<TParent, IEnumerable<T>?> value, Func<T, object?> key) =>
        Data((p, d, j, ps) => value(SelectionFns.As<TParent>(d)), (n, d, i, g) => key(SelectionFns.As<T>(d)));
}

/// <summary>Helpers of selection.data (internal).</summary>
internal static class SelectionData
{
    /// <summary>JS <c>key + ""</c>; C# null stands for JS undefined (a missing key).</summary>
    public static string KeyString(object? key) => key is null ? "undefined" : Js.ToJsString(key);

    public static Exception NullData() => new ArgumentNullException("value", "Cannot use 'in' operator to search for 'length' in null");

    // Given some data, this returns an array-like view of it: an object that
    // exposes a length property and allows numeric indexing. Note that unlike
    // selectAll, this isn’t worried about “live” collections because the resulting
    // array will only be used briefly while data is being bound. (It is possible to
    // cause the data to change while iterating by using a key function, but please
    // don’t; we’d rather avoid a gratuitous copy.)
    public static IReadOnlyList<object?> Arraylike(IEnumerable? data)
    {
        switch (data)
        {
            case null: throw NullData();
            case string s: return s.Select(c => (object?)c.ToString()).ToList(); // Array.from(string)
            case IReadOnlyList<object?> list: return list; // Array, NodeList, array-like
            case IList list: return new ListView(list);
            default:
                var result = new List<object?>();
                foreach (var o in data) result.Add(o); // Map, Set, iterable, or anything else
                return result;
        }
    }

    private sealed class ListView(IList list) : IReadOnlyList<object?>
    {
        public object? this[int index] => list[index];
        public int Count => list.Count;
        public IEnumerator<object?> GetEnumerator() { foreach (var o in list) yield return o; }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
