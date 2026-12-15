// JS-semantics helpers (no D3 source file): JS Map and Set — insertion-ordered, SameValueZero keys.
// Mirrors ECMAScript 2024 §24.1 (Map) and §24.2 (Set), minus live iteration during mutation.
using System.Collections;

namespace D3Net;

/// <summary>
/// JS <c>Map</c>: keys kept in insertion order (re-setting an existing key keeps its position; deleting and re-adding
/// moves it to the end); keys compared with SameValueZero (NaN equals NaN; -0 is stored as +0) for double/float
/// keys, otherwise with <see cref="EqualityComparer{T}.Default"/> (reference equality for objects, as in JS).
/// Unlike JS, mutating the map while enumerating it throws (JS iterators see live changes).
/// For d3's key-coercing maps use <c>InternMap</c> from the InternMap module instead.
/// </summary>
internal sealed class JsMap<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    where TKey : notnull
{
    private readonly OrderedDictionary<TKey, TValue> map = new();

    /// <summary>JS <c>new Map()</c>.</summary>
    public JsMap()
    {
    }

    /// <summary>JS <c>new Map(entries)</c>: later duplicates overwrite earlier values but keep the first position.</summary>
    public JsMap(IEnumerable<KeyValuePair<TKey, TValue>> entries)
    {
        foreach (var e in entries) Set(e.Key, e.Value);
    }

    /// <summary>JS <c>map.size</c>.</summary>
    public int Size => map.Count;

    /// <summary>JS <c>map.has(key)</c>.</summary>
    public bool Has(TKey key) => map.ContainsKey(JsKey.Normalize(key));

    /// <summary>JS <c>map.get(key)</c>: the value, or <c>default</c> (JS undefined) when absent. Use <see cref="TryGet"/> to distinguish.</summary>
    public TValue? Get(TKey key) => map.TryGetValue(JsKey.Normalize(key), out var v) ? v : default;

    /// <summary>Get with presence flag (JS <c>map.has(key)</c> + <c>map.get(key)</c>).</summary>
    public bool TryGet(TKey key, out TValue value) => map.TryGetValue(JsKey.Normalize(key), out value!);

    /// <summary>JS <c>map.set(key, value)</c>; returns this.</summary>
    public JsMap<TKey, TValue> Set(TKey key, TValue value)
    {
        map[JsKey.Normalize(key)] = value;
        return this;
    }

    /// <summary>JS <c>map.delete(key)</c>: true if the key was present.</summary>
    public bool Delete(TKey key) => map.Remove(JsKey.Normalize(key));

    /// <summary>JS <c>map.clear()</c>.</summary>
    public void Clear() => map.Clear();

    /// <summary>JS <c>map.keys()</c> in insertion order.</summary>
    public IEnumerable<TKey> Keys() => map.Keys;

    /// <summary>JS <c>map.values()</c> in insertion order.</summary>
    public IEnumerable<TValue> Values() => map.Values;

    /// <summary>JS <c>map.entries()</c> / iteration, in insertion order.</summary>
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => map.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// JS <c>Set</c>: values kept in insertion order (re-adding keeps the position; deleting and re-adding moves to the
/// end); SameValueZero equality (NaN equals NaN; -0 is stored as +0) for double/float values, otherwise
/// <see cref="EqualityComparer{T}.Default"/>. Mutating while enumerating throws (unlike JS).
/// </summary>
internal sealed class JsSet<T> : IEnumerable<T>
    where T : notnull
{
    private readonly OrderedDictionary<T, bool> set = new();

    /// <summary>JS <c>new Set()</c>.</summary>
    public JsSet()
    {
    }

    /// <summary>JS <c>new Set(values)</c>.</summary>
    public JsSet(IEnumerable<T> values)
    {
        foreach (T v in values) Add(v);
    }

    /// <summary>JS <c>set.size</c>.</summary>
    public int Size => set.Count;

    /// <summary>JS <c>set.has(value)</c>.</summary>
    public bool Has(T value) => set.ContainsKey(JsKey.Normalize(value));

    /// <summary>JS <c>set.add(value)</c>; returns this.</summary>
    public JsSet<T> Add(T value)
    {
        set.TryAdd(JsKey.Normalize(value), true);
        return this;
    }

    /// <summary>JS <c>set.delete(value)</c>: true if the value was present.</summary>
    public bool Delete(T value) => set.Remove(JsKey.Normalize(value));

    /// <summary>JS <c>set.clear()</c>.</summary>
    public void Clear() => set.Clear();

    /// <summary>JS <c>set.values()</c> / iteration, in insertion order.</summary>
    public IEnumerator<T> GetEnumerator() => set.Keys.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>SameValueZero key normalization shared by <see cref="JsMap{TKey, TValue}"/> and <see cref="JsSet{T}"/>.</summary>
internal static class JsKey
{
    /// <summary>Maps -0 to +0 for double/float keys (JS Map/Set store -0 as +0); other keys are returned unchanged.</summary>
    public static T Normalize<T>(T key)
    {
        if (typeof(T) == typeof(double))
        {
            double d = (double)(object)key!;
            if (d == 0) return (T)(object)0.0;
        }
        else if (typeof(T) == typeof(float))
        {
            float f = (float)(object)key!;
            if (f == 0) return (T)(object)0.0f;
        }
        else if (key is double od && od == 0)
        {
            return (T)(object)0.0; // boxed double in an object-keyed map
        }
        return key;
    }
}
