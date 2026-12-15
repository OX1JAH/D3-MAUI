// Port of internmap/src/index.js
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace D3Net;

// IValueOf moved to src/D3/Core/IValueOf.cs by the orchestrator (JsDate in Core implements it).

/// <summary>
/// A <c>Map</c> (insertion-ordered dictionary) whose keys are interned: keys are compared by their primitive
/// value (<c>key(value)</c>, by default <see cref="InternMapKey.KeyOf"/>, i.e. JavaScript <c>valueOf</c>), so that
/// for example two <see cref="DateTime"/> instances for the same instant, or a date and its millisecond
/// timestamp, are the same key. The first key seen for a primitive value is the one that is kept.
/// Iteration is in insertion order, like a JavaScript <c>Map</c>; null keys are allowed.
/// </summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public class InternMap<TKey, TValue> : IReadOnlyDictionary<TKey, TValue>
{
    private readonly InternTable<TKey, TValue> _table = new();
    private readonly Func<TKey, object?> _key;

    /// <summary>Constructs a new empty map using the default key function (JavaScript <c>valueOf</c>).</summary>
    public InternMap() : this((IEnumerable<KeyValuePair<TKey, TValue>>?)null, null) { }

    /// <summary>Constructs a new empty map using the specified key function.</summary>
    public InternMap(Func<TKey, object?> key) : this((IEnumerable<KeyValuePair<TKey, TValue>>?)null, key) { }

    /// <summary>
    /// Constructs a new map with the given entries (may be null) and optional key function, which defaults to
    /// <see cref="InternMapKey.KeyOf"/>. Like JS <c>new InternMap(entries, key)</c>.
    /// </summary>
    public InternMap(IEnumerable<KeyValuePair<TKey, TValue>>? entries, Func<TKey, object?>? key = null)
    {
        _key = key ?? (k => InternMapKey.KeyOf(k));
        if (entries != null) foreach (var (k, v) in entries) Set(k, v);
    }

    /// <summary>Constructs a new map with the given entries given as tuples (may be null) and optional key function.</summary>
    public InternMap(IEnumerable<(TKey Key, TValue Value)>? entries, Func<TKey, object?>? key = null)
    {
        _key = key ?? (k => InternMapKey.KeyOf(k));
        if (entries != null) foreach (var (k, v) in entries) Set(k, v);
    }

    /// <summary>The number of entries (JS <c>map.size</c>).</summary>
    public int Size => _table.Count;

    /// <summary>The number of entries (same as <see cref="Size"/>).</summary>
    public int Count => _table.Count;

    /// <summary>Returns the value for the given key, or <c>default</c> (JS <c>undefined</c>) if there is none.</summary>
    public TValue? Get(TKey key)
    {
        return _table.TryGet(_key(key), out var entry) ? entry.Value : default;
    }

    /// <summary>Returns true if the map has an entry for the given (interned) key.</summary>
    public bool Has(TKey key)
    {
        return _table.TryGet(_key(key), out _);
    }

    /// <summary>
    /// Sets the value for the given key; if a key with the same primitive value already exists, that original key
    /// is kept (and its position in the iteration order). Returns this map.
    /// </summary>
    public InternMap<TKey, TValue> Set(TKey key, TValue value)
    {
        var k = _key(key);
        if (_table.TryGet(k, out var entry)) entry.Value = value;
        else _table.Add(k, key, value);
        return this;
    }

    /// <summary>Deletes the entry for the given (interned) key. Returns true if an entry was removed.</summary>
    public bool Delete(TKey key)
    {
        return _table.Remove(_key(key));
    }

    /// <summary>Removes all entries.</summary>
    public void Clear() => _table.Clear();

    /// <summary>Returns the keys in insertion order (JS <c>map.keys()</c>).</summary>
    public IEnumerable<TKey> Keys()
    {
        foreach (var e in _table) yield return e.Key;
    }

    /// <summary>Returns the values in insertion order (JS <c>map.values()</c>).</summary>
    public IEnumerable<TValue> Values()
    {
        foreach (var e in _table) yield return e.Value;
    }

    /// <summary>Returns the entries in insertion order (JS <c>map.entries()</c>).</summary>
    public IEnumerable<KeyValuePair<TKey, TValue>> Entries()
    {
        foreach (var e in _table) yield return new KeyValuePair<TKey, TValue>(e.Key, e.Value);
    }

    /// <summary>Calls <paramref name="callback"/>(value, key, map) for each entry in insertion order.</summary>
    public void ForEach(Action<TValue, TKey, InternMap<TKey, TValue>> callback)
    {
        foreach (var e in _table) callback(e.Value, e.Key, this);
    }

    /// <summary>Returns the entries in insertion order (JS <c>map[Symbol.iterator]()</c>).</summary>
    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() => Entries().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Returns true if the map has an entry for the given key (same as <see cref="Has"/>).</summary>
    public bool ContainsKey(TKey key) => Has(key);

    /// <summary>Gets the value for the given key, if any.</summary>
    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        if (_table.TryGet(_key(key), out var entry))
        {
            value = entry.Value;
            return true;
        }
        value = default;
        return false;
    }

    /// <summary>Gets or sets the value for the given key. Getting a missing key throws <see cref="KeyNotFoundException"/>.</summary>
    public TValue this[TKey key]
    {
        get => TryGetValue(key, out var value) ? value : throw new KeyNotFoundException();
        set => Set(key, value);
    }

    IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => Keys();

    IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => Values();
}

/// <summary>An <see cref="InternMap{TKey,TValue}"/> with untyped (<c>object?</c>) keys and values, like a JavaScript <c>InternMap</c>.</summary>
public class InternMap : InternMap<object?, object?>
{
    /// <summary>Constructs a new empty map.</summary>
    public InternMap() { }

    /// <summary>Constructs a new empty map using the specified key function.</summary>
    public InternMap(Func<object?, object?> key) : base(key) { }

    /// <summary>Constructs a new map with the given entries (may be null) and optional key function.</summary>
    public InternMap(IEnumerable<KeyValuePair<object?, object?>>? entries, Func<object?, object?>? key = null) : base(entries, key) { }

    /// <summary>Constructs a new map with the given entries given as tuples (may be null) and optional key function.</summary>
    public InternMap(IEnumerable<(object? Key, object? Value)>? entries, Func<object?, object?>? key = null) : base(entries, key) { }
}

/// <summary>
/// A <c>Set</c> (insertion-ordered) whose values are interned by their primitive value (<c>key(value)</c>, by
/// default <see cref="InternMapKey.KeyOf"/>, i.e. JavaScript <c>valueOf</c>). The first value seen for a primitive
/// value is the one that is kept. Null values are allowed.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
public class InternSet<T> : IReadOnlyCollection<T>
{
    private readonly InternTable<T, bool> _table = new();
    private readonly Func<T, object?> _key;

    /// <summary>Constructs a new empty set using the default key function.</summary>
    public InternSet() : this(null, null) { }

    /// <summary>Constructs a new empty set using the specified key function.</summary>
    public InternSet(Func<T, object?> key) : this(null, key) { }

    /// <summary>Constructs a new set with the given values (may be null) and optional key function.</summary>
    public InternSet(IEnumerable<T>? values, Func<T, object?>? key = null)
    {
        _key = key ?? (v => InternMapKey.KeyOf(v));
        if (values != null) foreach (var value in values) Add(value);
    }

    /// <summary>The number of values (JS <c>set.size</c>).</summary>
    public int Size => _table.Count;

    /// <summary>The number of values (same as <see cref="Size"/>).</summary>
    public int Count => _table.Count;

    /// <summary>Returns true if the set contains the given (interned) value.</summary>
    public bool Has(T value) => _table.TryGet(_key(value), out _);

    /// <summary>Adds the value unless a value with the same primitive value is already present. Returns this set.</summary>
    public InternSet<T> Add(T value)
    {
        var k = _key(value);
        if (!_table.TryGet(k, out _)) _table.Add(k, value, true);
        return this;
    }

    /// <summary>Deletes the given (interned) value. Returns true if a value was removed.</summary>
    public bool Delete(T value) => _table.Remove(_key(value));

    /// <summary>Removes all values.</summary>
    public void Clear() => _table.Clear();

    /// <summary>Returns the values in insertion order (JS <c>set.values()</c>).</summary>
    public IEnumerable<T> Values()
    {
        foreach (var e in _table) yield return e.Key;
    }

    /// <summary>Returns the values in insertion order (JS <c>set.keys()</c>, same as <see cref="Values"/>).</summary>
    public IEnumerable<T> Keys() => Values();

    /// <summary>Returns [value, value] pairs in insertion order (JS <c>set.entries()</c>).</summary>
    public IEnumerable<(T, T)> Entries()
    {
        foreach (var e in _table) yield return (e.Key, e.Key);
    }

    /// <summary>Calls <paramref name="callback"/>(value, value, set) for each value in insertion order.</summary>
    public void ForEach(Action<T, T, InternSet<T>> callback)
    {
        foreach (var e in _table) callback(e.Key, e.Key, this);
    }

    /// <summary>Returns the values in insertion order.</summary>
    public IEnumerator<T> GetEnumerator() => Values().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>An <see cref="InternSet{T}"/> with untyped (<c>object?</c>) values, like a JavaScript <c>InternSet</c>.</summary>
public class InternSet : InternSet<object?>
{
    /// <summary>Constructs a new empty set.</summary>
    public InternSet() { }

    /// <summary>Constructs a new empty set using the specified key function.</summary>
    public InternSet(Func<object?, object?> key) : base(key) { }

    /// <summary>Constructs a new set with the given values (may be null) and optional key function.</summary>
    public InternSet(IEnumerable<object?>? values, Func<object?, object?>? key = null) : base(values, key) { }
}

/// <summary>The default interning key function of <see cref="InternMap{TKey,TValue}"/> and <see cref="InternSet{T}"/>.</summary>
public static class InternMapKey
{
    /// <summary>
    /// Port of <c>keyof</c>: returns <c>value.valueOf()</c> for objects and the value itself for primitives.
    /// C# mapping: <see cref="IValueOf"/> → <see cref="IValueOf.ValueOf"/>; <see cref="JsDate"/>, <see cref="DateTime"/>
    /// and <see cref="DateTimeOffset"/> → the JS time value (milliseconds since the Unix epoch) as a <see cref="double"/>
    /// (like JS <c>Date.prototype.valueOf</c>, via <see cref="JsDate.TimeFromDateTime"/>: a Utc DateTime is an instant,
    /// an Unspecified one is wall-clock time in <see cref="JsDate.LocalTimeZone"/>, truncated to whole milliseconds), so
    /// a JsDate, a DateTime and a DateTimeOffset for the same instant are the same key; every built-in numeric type →
    /// <see cref="double"/> (JS has one
    /// number type); anything else (strings, null, other objects) → itself, compared with <c>Equals</c>.
    /// </summary>
    public static object? KeyOf(object? value)
    {
        switch (value)
        {
            case null: return null;
            case double: return value;
            case string: return value;
            case JsDate date: return date.GetTime();
            case IValueOf v: return v.ValueOf();
            case DateTime dt: return JsDate.TimeFromDateTime(dt);
            case DateTimeOffset dto: return JsDate.TimeFromDateTimeOffset(dto);
            case int i: return (double)i;
            case long l: return (double)l;
            case float f: return (double)f;
            case short s: return (double)s;
            case byte b: return (double)b;
            case sbyte sb: return (double)sb;
            case ushort us: return (double)us;
            case uint ui: return (double)ui;
            case ulong ul: return (double)ul;
            case decimal m: return (double)m;
            default: return value;
        }
    }
}

/// <summary>
/// Insertion-ordered hash table keyed by interned primitive keys with JavaScript SameValueZero semantics
/// (NaN equals NaN, +0 equals -0, null allowed). Backed by a doubly linked list whose removed nodes keep their
/// forward link so that iteration while mutating behaves like a live JavaScript Map iterator.
/// </summary>
internal sealed class InternTable<TKey, TValue> : IEnumerable<InternTable<TKey, TValue>.Entry>
{
    internal sealed class Entry
    {
        public required object? Primitive;
        public required TKey Key;
        public required TValue Value;
        public Entry? Next;
        public Entry? Previous;
        public bool Removed;
    }

    private readonly Dictionary<SameValueZeroKey, Entry> _index = new();
    private Entry? _head;
    private Entry? _tail;

    public int Count => _index.Count;

    public bool TryGet(object? primitive, [MaybeNullWhen(false)] out Entry entry)
    {
        return _index.TryGetValue(new SameValueZeroKey(primitive), out entry);
    }

    public void Add(object? primitive, TKey key, TValue value)
    {
        var entry = new Entry { Primitive = primitive, Key = key, Value = value, Previous = _tail };
        if (_tail != null) _tail.Next = entry;
        else _head = entry;
        _tail = entry;
        _index.Add(new SameValueZeroKey(primitive), entry);
    }

    public bool Remove(object? primitive)
    {
        if (!_index.Remove(new SameValueZeroKey(primitive), out var entry)) return false;
        entry.Removed = true;
        if (entry.Previous != null) entry.Previous.Next = entry.Next;
        else _head = entry.Next;
        if (entry.Next != null) entry.Next.Previous = entry.Previous;
        else _tail = entry.Previous;
        // entry.Next is kept so that a live iterator positioned on this entry can continue.
        return true;
    }

    public void Clear()
    {
        for (var e = _head; e != null; e = e.Next) e.Removed = true;
        _index.Clear();
        _head = _tail = null;
    }

    public IEnumerator<Entry> GetEnumerator()
    {
        var e = _head;
        while (e != null)
        {
            if (!e.Removed) yield return e;
            e = e.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>A dictionary key with JavaScript SameValueZero equality on interned primitive values.</summary>
internal readonly struct SameValueZeroKey(object? value) : IEquatable<SameValueZeroKey>
{
    public readonly object? Value = value;

    public bool Equals(SameValueZeroKey other)
    {
        var a = Value;
        var b = other.Value;
        if (a is double x && b is double y) return x == y || (double.IsNaN(x) && double.IsNaN(y));
        if (a is null) return b is null;
        if (b is null) return false;
        return a.Equals(b);
    }

    public override bool Equals(object? obj) => obj is SameValueZeroKey other && Equals(other);

    public override int GetHashCode()
    {
        return Value switch
        {
            null => 0,
            double d when double.IsNaN(d) => 0x7ff80000,
            double d when d == 0 => 0,
            _ => Value.GetHashCode()
        };
    }
}
