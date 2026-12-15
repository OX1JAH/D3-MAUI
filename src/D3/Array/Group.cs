// Port of d3-array/src/group.js
namespace D3Net;

// Typed API: one overload per nesting depth (1–3 keys) with key accessors Func<T, K>, returning nested
// InternMap / lists of tuples. The JS-like variadic form (any number of keys, accessors (d, i, values) returning
// object?) is also provided and returns untyped (object) results exactly shaped like the JS ones.
public static partial class D3
{
    // ---------------------------------------------------------------------------------------------------------
    // group(values, ...keys)
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Groups the specified iterable of values into an InternMap from key to list of values.</summary>
    public static InternMap<K1, List<T>> Group<T, K1>(IEnumerable<T> values, Func<T, K1> key1) =>
        ArrayGroup.Regroup(values, key1, g => g);

    /// <summary>Groups the values into a nested InternMap by key1, then key2.</summary>
    public static InternMap<K1, InternMap<K2, List<T>>> Group<T, K1, K2>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2) =>
        ArrayGroup.Regroup(values, key1, g => ArrayGroup.Regroup(g, key2, g2 => g2));

    /// <summary>Groups the values into a nested InternMap by key1, then key2, then key3.</summary>
    public static InternMap<K1, InternMap<K2, InternMap<K3, List<T>>>> Group<T, K1, K2, K3>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2, Func<T, K3> key3) =>
        ArrayGroup.Regroup(values, key1, g => ArrayGroup.Regroup(g, key2, g2 => ArrayGroup.Regroup(g2, key3, g3 => g3)));

    /// <summary>
    /// JS-like variadic group: nested <c>InternMap&lt;object?, object?&gt;</c> for any number of keys (each key is
    /// called with (d, i, values)); with no keys, returns the values as a list.
    /// </summary>
    public static object Group<T>(IEnumerable<T> values, params Func<T, int, IEnumerable<T>, object?>[] keys) =>
        ArrayGroup.Nest(values, m => m, v => v, keys);

    // ---------------------------------------------------------------------------------------------------------
    // groups(values, ...keys)
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Like <see cref="Group{T,K1}"/>, but returns a list of (key, values) tuples instead of a map.</summary>
    public static List<(K1, List<T>)> Groups<T, K1>(IEnumerable<T> values, Func<T, K1> key1) =>
        ArrayGroup.Entries(Group(values, key1));

    /// <summary>Like <see cref="Group{T,K1,K2}"/>, but returns nested lists of (key, value) tuples.</summary>
    public static List<(K1, List<(K2, List<T>)>)> Groups<T, K1, K2>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2) =>
        ArrayGroup.Entries(ArrayGroup.Regroup(values, key1, g => ArrayGroup.Entries(ArrayGroup.Regroup(g, key2, g2 => g2))));

    /// <summary>Like <see cref="Group{T,K1,K2,K3}"/>, but returns nested lists of (key, value) tuples.</summary>
    public static List<(K1, List<(K2, List<(K3, List<T>)>)>)> Groups<T, K1, K2, K3>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2, Func<T, K3> key3) =>
        ArrayGroup.Entries(ArrayGroup.Regroup(values, key1, g => ArrayGroup.Entries(ArrayGroup.Regroup(g, key2,
            g2 => ArrayGroup.Entries(ArrayGroup.Regroup(g2, key3, g3 => g3))))));

    /// <summary>JS-like variadic groups: nested lists of <c>object?[] { key, value }</c> pairs.</summary>
    public static object Groups<T>(IEnumerable<T> values, params Func<T, int, IEnumerable<T>, object?>[] keys) =>
        ArrayGroup.Nest(values, ArrayGroup.ArrayFrom, v => v, keys);

    // ---------------------------------------------------------------------------------------------------------
    // flatGroup(values, ...keys)
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Like <see cref="Groups{T,K1}"/>: a flat list of (key, values) tuples.</summary>
    public static List<(K1, List<T>)> FlatGroup<T, K1>(IEnumerable<T> values, Func<T, K1> key1) => Groups(values, key1);

    /// <summary>Like <see cref="Groups{T,K1,K2}"/>, but returns a flat list of (key1, key2, values) tuples.</summary>
    public static List<(K1, K2, List<T>)> FlatGroup<T, K1, K2>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2) =>
        Groups(values, key1, key2).SelectMany(g => g.Item2.Select(h => (g.Item1, h.Item1, h.Item2))).ToList();

    /// <summary>Like <see cref="Groups{T,K1,K2,K3}"/>, but returns a flat list of (key1, key2, key3, values) tuples.</summary>
    public static List<(K1, K2, K3, List<T>)> FlatGroup<T, K1, K2, K3>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2, Func<T, K3> key3) =>
        Groups(values, key1, key2, key3).SelectMany(g => g.Item2.SelectMany(h => h.Item2.Select(k => (g.Item1, h.Item1, k.Item1, k.Item2)))).ToList();

    /// <summary>JS-like variadic flatGroup: a flat list of <c>object?[] { key1, …, keyN, values }</c>.</summary>
    public static List<object?[]> FlatGroup<T>(IEnumerable<T> values, params Func<T, int, IEnumerable<T>, object?>[] keys) =>
        ArrayGroup.Flatten((List<object?[]>)Groups(values, keys), keys.Length);

    // ---------------------------------------------------------------------------------------------------------
    // rollup(values, reduce, ...keys)
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Groups and reduces the values into an InternMap from key to reduce(group).</summary>
    public static InternMap<K1, R> Rollup<T, R, K1>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1) =>
        ArrayGroup.Regroup(values, key1, reduce);

    /// <summary>Groups by key1 then key2 and reduces each leaf group.</summary>
    public static InternMap<K1, InternMap<K2, R>> Rollup<T, R, K1, K2>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1, Func<T, K2> key2) =>
        ArrayGroup.Regroup(values, key1, g => ArrayGroup.Regroup(g, key2, reduce));

    /// <summary>Groups by key1, key2 then key3 and reduces each leaf group.</summary>
    public static InternMap<K1, InternMap<K2, InternMap<K3, R>>> Rollup<T, R, K1, K2, K3>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1, Func<T, K2> key2, Func<T, K3> key3) =>
        ArrayGroup.Regroup(values, key1, g => ArrayGroup.Regroup(g, key2, g2 => ArrayGroup.Regroup(g2, key3, reduce)));

    /// <summary>JS-like variadic rollup returning nested <c>InternMap&lt;object?, object?&gt;</c>.</summary>
    public static object? Rollup<T, R>(IEnumerable<T> values, Func<List<T>, R> reduce, params Func<T, int, IEnumerable<T>, object?>[] keys) =>
        ArrayGroup.Nest(values, m => m, v => (object?)reduce(v), keys);

    // ---------------------------------------------------------------------------------------------------------
    // rollups(values, reduce, ...keys)
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Like <see cref="Rollup{T,R,K1}"/>, but returns a list of (key, value) tuples.</summary>
    public static List<(K1, R)> Rollups<T, R, K1>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1) =>
        ArrayGroup.Entries(Rollup(values, reduce, key1));

    /// <summary>Like <see cref="Rollup{T,R,K1,K2}"/>, but returns nested lists of (key, value) tuples.</summary>
    public static List<(K1, List<(K2, R)>)> Rollups<T, R, K1, K2>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1, Func<T, K2> key2) =>
        ArrayGroup.Entries(ArrayGroup.Regroup(values, key1, g => ArrayGroup.Entries(ArrayGroup.Regroup(g, key2, reduce))));

    /// <summary>Like <see cref="Rollup{T,R,K1,K2,K3}"/>, but returns nested lists of (key, value) tuples.</summary>
    public static List<(K1, List<(K2, List<(K3, R)>)>)> Rollups<T, R, K1, K2, K3>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1, Func<T, K2> key2, Func<T, K3> key3) =>
        ArrayGroup.Entries(ArrayGroup.Regroup(values, key1, g => ArrayGroup.Entries(ArrayGroup.Regroup(g, key2,
            g2 => ArrayGroup.Entries(ArrayGroup.Regroup(g2, key3, reduce))))));

    /// <summary>JS-like variadic rollups: nested lists of <c>object?[] { key, value }</c> pairs.</summary>
    public static object? Rollups<T, R>(IEnumerable<T> values, Func<List<T>, R> reduce, params Func<T, int, IEnumerable<T>, object?>[] keys) =>
        ArrayGroup.Nest(values, ArrayGroup.ArrayFrom, v => (object?)reduce(v), keys);

    // ---------------------------------------------------------------------------------------------------------
    // flatRollup(values, reduce, ...keys)
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Like <see cref="Rollups{T,R,K1}"/>: a flat list of (key, value) tuples.</summary>
    public static List<(K1, R)> FlatRollup<T, R, K1>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1) => Rollups(values, reduce, key1);

    /// <summary>Like <see cref="Rollups{T,R,K1,K2}"/>, but returns a flat list of (key1, key2, value) tuples.</summary>
    public static List<(K1, K2, R)> FlatRollup<T, R, K1, K2>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1, Func<T, K2> key2) =>
        Rollups(values, reduce, key1, key2).SelectMany(g => g.Item2.Select(h => (g.Item1, h.Item1, h.Item2))).ToList();

    /// <summary>Like <see cref="Rollups{T,R,K1,K2,K3}"/>, but returns a flat list of (key1, key2, key3, value) tuples.</summary>
    public static List<(K1, K2, K3, R)> FlatRollup<T, R, K1, K2, K3>(IEnumerable<T> values, Func<List<T>, R> reduce, Func<T, K1> key1, Func<T, K2> key2, Func<T, K3> key3) =>
        Rollups(values, reduce, key1, key2, key3).SelectMany(g => g.Item2.SelectMany(h => h.Item2.Select(k => (g.Item1, h.Item1, k.Item1, k.Item2)))).ToList();

    /// <summary>JS-like variadic flatRollup: a flat list of <c>object?[] { key1, …, keyN, value }</c>.</summary>
    public static List<object?[]> FlatRollup<T, R>(IEnumerable<T> values, Func<List<T>, R> reduce, params Func<T, int, IEnumerable<T>, object?>[] keys) =>
        ArrayGroup.Flatten((List<object?[]>)Rollups(values, reduce, keys)!, keys.Length);

    // ---------------------------------------------------------------------------------------------------------
    // index(values, ...keys) / indexes(values, ...keys)
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Like <see cref="Group{T,K1}"/>, but maps each key to a single value; throws if a key is not unique.</summary>
    public static InternMap<K1, T> Index<T, K1>(IEnumerable<T> values, Func<T, K1> key1) =>
        ArrayGroup.Regroup(values, key1, ArrayGroup.Unique);

    /// <summary>Like <see cref="Group{T,K1,K2}"/>, but maps each key path to a single value; throws if not unique.</summary>
    public static InternMap<K1, InternMap<K2, T>> Index<T, K1, K2>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2) =>
        ArrayGroup.Regroup(values, key1, g => ArrayGroup.Regroup(g, key2, ArrayGroup.Unique));

    /// <summary>Like <see cref="Group{T,K1,K2,K3}"/>, but maps each key path to a single value; throws if not unique.</summary>
    public static InternMap<K1, InternMap<K2, InternMap<K3, T>>> Index<T, K1, K2, K3>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2, Func<T, K3> key3) =>
        ArrayGroup.Regroup(values, key1, g => ArrayGroup.Regroup(g, key2, g2 => ArrayGroup.Regroup(g2, key3, ArrayGroup.Unique)));

    /// <summary>JS-like variadic index returning nested <c>InternMap&lt;object?, object?&gt;</c>.</summary>
    public static object? Index<T>(IEnumerable<T> values, params Func<T, int, IEnumerable<T>, object?>[] keys) =>
        ArrayGroup.Nest(values, m => m, v => (object?)ArrayGroup.Unique(v), keys);

    /// <summary>Like <see cref="Index{T,K1}"/>, but returns a list of (key, value) tuples.</summary>
    public static List<(K1, T)> Indexes<T, K1>(IEnumerable<T> values, Func<T, K1> key1) =>
        ArrayGroup.Entries(Index(values, key1));

    /// <summary>Like <see cref="Index{T,K1,K2}"/>, but returns nested lists of (key, value) tuples.</summary>
    public static List<(K1, List<(K2, T)>)> Indexes<T, K1, K2>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2) =>
        ArrayGroup.Entries(ArrayGroup.Regroup(values, key1, g => ArrayGroup.Entries(ArrayGroup.Regroup(g, key2, ArrayGroup.Unique))));

    /// <summary>Like <see cref="Index{T,K1,K2,K3}"/>, but returns nested lists of (key, value) tuples.</summary>
    public static List<(K1, List<(K2, List<(K3, T)>)>)> Indexes<T, K1, K2, K3>(IEnumerable<T> values, Func<T, K1> key1, Func<T, K2> key2, Func<T, K3> key3) =>
        ArrayGroup.Entries(ArrayGroup.Regroup(values, key1, g => ArrayGroup.Entries(ArrayGroup.Regroup(g, key2,
            g2 => ArrayGroup.Entries(ArrayGroup.Regroup(g2, key3, ArrayGroup.Unique))))));

    /// <summary>JS-like variadic indexes: nested lists of <c>object?[] { key, value }</c> pairs.</summary>
    public static object? Indexes<T>(IEnumerable<T> values, params Func<T, int, IEnumerable<T>, object?>[] keys) =>
        ArrayGroup.Nest(values, ArrayGroup.ArrayFrom, v => (object?)ArrayGroup.Unique(v), keys);
}

internal static class ArrayGroup
{
    public static T Unique<T>(List<T> values)
    {
        if (values.Count != 1) throw new InvalidOperationException("duplicate key");
        return values[0];
    }

    /// <summary>One level of <c>nest</c>: groups values by key (in first-seen order), then reduces each group.</summary>
    public static InternMap<K, R> Regroup<T, K, R>(IEnumerable<T> values, Func<T, K> keyof, Func<List<T>, R> reduce)
    {
        var groups = new InternMap<K, List<T>>();
        foreach (var value in values)
        {
            var key = keyof(value);
            var group = groups.Get(key);
            if (group != null) group.Add(value);
            else groups.Set(key, [value]);
        }
        var result = new InternMap<K, R>();
        foreach (var (key, group) in groups)
        {
            result.Set(key, reduce(group));
        }
        return result;
    }

    /// <summary><c>Array.from(map)</c> as a list of (key, value) tuples.</summary>
    public static List<(K, V)> Entries<K, V>(InternMap<K, V> map) => map.Select(e => (e.Key, e.Value)).ToList();

    /// <summary><c>Array.from(map)</c> for the untyped variadic API: a list of <c>object?[] { key, value }</c>.</summary>
    public static object ArrayFrom(InternMap<object?, object?> map) => map.Select(e => new object?[] { e.Key, e.Value }).ToList();

    /// <summary>The literal port of <c>nest(values, map, reduce, keys)</c> for the untyped variadic API.</summary>
    public static object Nest<T>(IEnumerable<T> values, Func<InternMap<object?, object?>, object> map, Func<List<T>, object?> reduce,
        Func<T, int, IEnumerable<T>, object?>[] keys)
    {
        object? regroup(IEnumerable<T> values, int i)
        {
            if (i >= keys.Length) return reduce(values as List<T> ?? values.ToList());
            var groups = new InternMap<object?, object?>();
            var keyof = keys[i++];
            var index = -1;
            foreach (var value in values)
            {
                var key = keyof(value, ++index, values);
                var group = (List<T>?)groups.Get(key);
                if (group != null) group.Add(value);
                else groups.Set(key, new List<T> { value });
            }
            foreach (var (key, group) in groups)
            {
                groups.Set(key, regroup((List<T>)group!, i));
            }
            return map(groups);
        }
        return regroup(values, 0)!;
    }

    /// <summary>The literal port of <c>flatten(groups, keys)</c> for the untyped variadic API.</summary>
    public static List<object?[]> Flatten(List<object?[]> groups, int keys)
    {
        for (int i = 1, n = keys; i < n; ++i)
        {
            groups = groups.SelectMany(g =>
            {
                var last = (List<object?[]>)g[^1]!;
                var prefix = g[..^1];
                return last.Select(kv => prefix.Concat(new[] { kv[0], kv[1] }).ToArray());
            }).ToList();
        }
        return groups;
    }
}
