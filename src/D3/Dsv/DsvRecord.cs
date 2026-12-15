// No JS source file: the C# representation of the plain JS objects and arrays that d3-dsv produces
// (row objects created by dsv.js objectConverter, and the rows array with its `columns` property).
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace D3Net;

/// <summary>
/// An ordered, string-keyed record with JavaScript object semantics, as produced and consumed by d3-dsv:
/// reading a missing key returns null (JS <c>undefined</c>) instead of throwing, assigning a key adds or replaces
/// it, and keys enumerate in JS property order — array-index keys (<c>"0"</c>, <c>"1"</c>, … up to 2³²−2) first in
/// ascending numeric order, then all other keys in insertion order.
/// </summary>
/// <typeparam name="TValue">The value type: <c>string</c> for parsed rows (<see cref="DsvRow"/>), <c>object?</c> for
/// runtime-typed records (<see cref="DsvObject"/>).</typeparam>
public abstract class DsvRecord<TValue> : IDictionary<string, TValue>, IReadOnlyDictionary<string, TValue>
{
    private readonly OrderedDictionary<string, TValue> _d = new(StringComparer.Ordinal);
    private int _indexKeyCount;

    /// <summary>
    /// Gets or sets the value of the property named <paramref name="key"/> (JS <c>row[key]</c>). Getting a missing
    /// key returns null (JS <c>undefined</c>); setting adds the key (at the end of the insertion order) or replaces
    /// its value in place.
    /// </summary>
    public TValue? this[string key]
    {
        get => _d.TryGetValue(key, out var value) ? value : default;
        set => Set(key, value!);
    }

    private void Set(string key, TValue value)
    {
        if (!_d.ContainsKey(key) && IsArrayIndex(key)) _indexKeyCount++;
        _d[key] = value;
    }

    /// <summary>Number of properties.</summary>
    public int Count => _d.Count;

    /// <summary>The property names in JS enumeration order (JS <c>Object.keys</c> / <c>for…in</c>).</summary>
    public IEnumerable<string> Keys => OrderedKeys();

    /// <summary>The property values in JS enumeration order (JS <c>Object.values</c>).</summary>
    public IEnumerable<TValue> Values => OrderedKeys().Select(k => _d[k]);

    /// <summary>JS <c>key in row</c> (own properties).</summary>
    public bool ContainsKey(string key) => _d.ContainsKey(key);

    /// <summary>Gets the value of an existing property.</summary>
    public bool TryGetValue(string key, [MaybeNullWhen(false)] out TValue value) => _d.TryGetValue(key, out value);

    /// <summary>Adds a new property; throws if it already exists.</summary>
    public void Add(string key, TValue value)
    {
        if (_d.ContainsKey(key)) throw new ArgumentException($"An item with the same key has already been added. Key: {key}");
        Set(key, value);
    }

    /// <summary>JS <c>delete row[key]</c>.</summary>
    public bool Remove(string key)
    {
        if (!_d.Remove(key)) return false;
        if (IsArrayIndex(key)) _indexKeyCount--;
        return true;
    }

    /// <summary>Removes every property.</summary>
    public void Clear()
    {
        _d.Clear();
        _indexKeyCount = 0;
    }

    /// <summary>Enumerates the properties in JS enumeration order.</summary>
    public IEnumerator<KeyValuePair<string, TValue>> GetEnumerator()
    {
        foreach (var key in OrderedKeys()) yield return new KeyValuePair<string, TValue>(key, _d[key]);
    }

    private IEnumerable<string> OrderedKeys()
    {
        if (_indexKeyCount == 0) return _d.Keys.ToList();
        var index = _d.Keys.Where(IsArrayIndex).OrderBy(k => uint.Parse(k, System.Globalization.CultureInfo.InvariantCulture));
        return index.Concat(_d.Keys.Where(k => !IsArrayIndex(k))).ToList();
    }

    /// <summary>
    /// True if <paramref name="key"/> is a JS array index: the canonical decimal form of an integer in
    /// [0, 2³² − 2]. V8 enumerates such keys before all other keys, in ascending order.
    /// </summary>
    internal static bool IsArrayIndex(string key)
    {
        if (key.Length == 0 || key.Length > 10) return false;
        if (key[0] == '0') return key.Length == 1;
        ulong v = 0;
        foreach (char c in key)
        {
            if (c < '0' || c > '9') return false;
            v = v * 10 + (ulong)(c - '0');
        }
        return v <= 4294967294UL;
    }

    // Explicit interface members (standard .NET dictionary contracts).
    TValue IDictionary<string, TValue>.this[string key]
    {
        get => _d[key];
        set => Set(key, value);
    }

    TValue IReadOnlyDictionary<string, TValue>.this[string key] => _d[key];
    ICollection<string> IDictionary<string, TValue>.Keys => OrderedKeys().ToList();
    ICollection<TValue> IDictionary<string, TValue>.Values => Values.ToList();
    bool ICollection<KeyValuePair<string, TValue>>.IsReadOnly => false;
    void ICollection<KeyValuePair<string, TValue>>.Add(KeyValuePair<string, TValue> item) => Add(item.Key, item.Value);

    bool ICollection<KeyValuePair<string, TValue>>.Contains(KeyValuePair<string, TValue> item) =>
        _d.TryGetValue(item.Key, out var v) && EqualityComparer<TValue>.Default.Equals(v, item.Value);

    void ICollection<KeyValuePair<string, TValue>>.CopyTo(KeyValuePair<string, TValue>[] array, int arrayIndex)
    {
        foreach (var kv in this) array[arrayIndex++] = kv;
    }

    bool ICollection<KeyValuePair<string, TValue>>.Remove(KeyValuePair<string, TValue> item) =>
        ((ICollection<KeyValuePair<string, TValue>>)this).Contains(item) && Remove(item.Key);

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// A row parsed by <see cref="Dsv.Parse(string)"/> (<see cref="D3.CsvParse(string)"/>, <see cref="D3.TsvParse(string)"/>):
/// the JS object <c>{column: value, …}</c> whose values are all strings. Index it by column name: <c>row["height"]</c>
/// (null if the row has no such property, as JS <c>undefined</c>).
/// </summary>
public sealed class DsvRow : DsvRecord<string>
{
}

/// <summary>
/// A JS-like object with runtime-typed values (<c>string</c>, <c>double</c>, <c>bool</c>, <see cref="DateTime"/>,
/// null, or anything else): the result of <see cref="D3.AutoType(DsvRow)"/>, and a convenient row type for
/// <see cref="Dsv.Format{TValue}"/>.
/// </summary>
public sealed class DsvObject : DsvRecord<object?>
{
    /// <summary>Creates an empty object.</summary>
    public DsvObject()
    {
    }

    /// <summary>Creates an object with the same properties (in the same order) as <paramref name="source"/>.</summary>
    public DsvObject(IEnumerable<KeyValuePair<string, string>> source)
    {
        foreach (var kv in source) this[kv.Key] = kv.Value;
    }

    /// <summary>Creates an object with the same properties (in the same order) as <paramref name="source"/>.</summary>
    public DsvObject(IEnumerable<KeyValuePair<string, object?>> source)
    {
        foreach (var kv in source) this[kv.Key] = kv.Value;
    }
}

/// <summary>
/// The array returned by <see cref="Dsv.Parse(string)"/>: a list of rows with a <see cref="Columns"/> property
/// (JS <c>rows.columns</c>) listing the column names in input order.
/// </summary>
public sealed class DsvRowList<T> : List<T>
{
    /// <summary>The column names, in the order of the header row (JS <c>rows.columns</c>).</summary>
    public IReadOnlyList<string> Columns { get; set; } = [];
}
