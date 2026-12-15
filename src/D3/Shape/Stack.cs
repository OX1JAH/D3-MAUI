// Port of d3-shape/src/stack.js
using System.Collections;
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// A point of a stacked series: the pair [y0, y1] (lower and upper value) of JS <c>d3.stack()</c>, which is a
/// two-element array <c>[y0, y1]</c> in JS. Indexing (<c>d[0]</c>, <c>d[1]</c>) reads and writes the two values, as
/// stack offsets do in place. It is an <c>IReadOnlyList&lt;double&gt;</c>, so the default accessors of
/// <see cref="Area{T}"/>/<see cref="Line{T}"/> read it as a point [y0, y1].
/// </summary>
public class SeriesPoint : IReadOnlyList<double>
{
    private double _y0, _y1;

    /// <summary>Creates the point [y0, y1].</summary>
    public SeriesPoint(double y0, double y1)
    {
        _y0 = y0;
        _y1 = y1;
    }

    /// <summary>Gets or sets the lower value (index 0) or the upper value (index 1).</summary>
    public double this[int index]
    {
        get => index switch
        {
            0 => _y0,
            1 => _y1,
            _ => throw new ArgumentOutOfRangeException(nameof(index)),
        };
        set
        {
            switch (index)
            {
                case 0: _y0 = value; break;
                case 1: _y1 = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(index));
            }
        }
    }

    /// <summary>Always 2.</summary>
    public int Count => 2;

    /// <inheritdoc/>
    public IEnumerator<double> GetEnumerator()
    {
        yield return _y0;
        yield return _y1;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>JS <c>String([y0, y1])</c>: "y0,y1".</summary>
    public override string ToString() => Js.NumberToString(_y0) + "," + Js.NumberToString(_y1);
}

/// <summary>A point of a stacked series with the corresponding input datum (JS <c>point.data</c>).</summary>
/// <typeparam name="T">The datum type.</typeparam>
public sealed class SeriesPoint<T>(double y0, double y1, T data) : SeriesPoint(y0, y1)
{
    /// <summary>The input datum (row) for this point.</summary>
    public T Data { get; set; } = data;
}

/// <summary>
/// A stacked series (JS: an array of [y0, y1] points with the properties <c>key</c> and <c>index</c>): one series per
/// key, one point per input datum.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
/// <typeparam name="TKey">The key type.</typeparam>
public sealed class Series<T, TKey>(TKey key) : List<SeriesPoint<T>>
{
    /// <summary>The key of this series.</summary>
    public TKey Key { get; } = key;

    /// <summary>The index of this series in the stack order.</summary>
    public int Index { get; set; }
}

/// <summary>
/// A stack offset (JS <c>offset(series, order)</c>): adjusts the baselines (the [y0, y1] points) of the series in
/// place, in the given order. The built-in offsets are <c>D3.StackOffset*</c>.
/// </summary>
public delegate void StackOffset(IReadOnlyList<IReadOnlyList<SeriesPoint>> series, IReadOnlyList<int> order);

/// <summary>
/// A stack order (JS <c>order(series)</c>): returns an array of series indexes giving the stacking order. The
/// built-in orders are <c>D3.StackOrder*</c>.
/// </summary>
public delegate int[] StackOrder(IReadOnlyList<IReadOnlyList<SeriesPoint>> series);

/// <summary>Internal helpers of stack.js.</summary>
internal static class ShapeStack
{
    // function stackValue(d, key) { return d[key]; } — then coerced with unary + (C# null = JS undefined → NaN).
    internal static double Value<T, TKey>(T d, TKey key)
    {
        switch (d)
        {
            case IReadOnlyDictionary<TKey, double> m: return m.TryGetValue(key, out double v) ? v : double.NaN;
            case IReadOnlyDictionary<TKey, double?> m: return m.TryGetValue(key, out double? nv) ? nv ?? double.NaN : double.NaN;
            case IReadOnlyDictionary<TKey, object?> m: return m.TryGetValue(key, out object? ov) ? Coerce(ov) : double.NaN;
            case IDictionary<TKey, double> m: return m.TryGetValue(key, out double v2) ? v2 : double.NaN;
            case IDictionary<TKey, object?> m: return m.TryGetValue(key, out object? ov2) ? Coerce(ov2) : double.NaN;
        }
        // Arrays indexed by a numeric key (JS d[0] or d["0"]).
        int i = ArrayIndex(key);
        return d switch
        {
            null => throw new InvalidOperationException($"Cannot read properties of undefined (reading '{Js.ToJsString(key)}')"),
            IReadOnlyList<double> l => i >= 0 && i < l.Count ? l[i] : double.NaN,
            IReadOnlyList<double?> l => i >= 0 && i < l.Count ? l[i] ?? double.NaN : double.NaN,
            IReadOnlyList<object?> l => i >= 0 && i < l.Count ? Coerce(l[i]) : double.NaN,
            IList l => i >= 0 && i < l.Count ? Coerce(l[i]) : double.NaN,
            _ => double.NaN,
        };
    }

    // The array index denoted by a property key (a JS canonical numeric string or an integral number), or -1.
    private static int ArrayIndex<TKey>(TKey key)
    {
        switch (key)
        {
            case int i: return i;
            case long l: return l >= 0 && l <= int.MaxValue ? (int)l : -1;
            case double d: return d >= 0 && d <= int.MaxValue && d == Math.Floor(d) ? (int)d : -1;
            case string s:
                double n = Js.ToNumber(s);
                return n >= 0 && n <= int.MaxValue && n == Math.Floor(n) && Js.NumberToString(n) == s ? (int)n : -1;
            default: return -1;
        }
    }

    private static double Coerce(object? v) => v is null ? double.NaN : Js.ToNumber(v);
}

/// <summary>Shared default value accessor of <see cref="Stack{T, TKey}"/> (one instance per type pair).</summary>
internal static class ShapeStack<T, TKey>
{
    internal static readonly Func<T, TKey, int, IReadOnlyList<T>, double> Value = (d, key, _, _) => ShapeStack.Value(d, key);
}

/// <summary>
/// A stack generator (JS <c>d3.stack()</c>): computes stacked series (for stacked bar or area charts) from tabular
/// data: for each key a <see cref="Series{T, TKey}"/> with one [y0, y1] <see cref="SeriesPoint{T}"/> per datum.
/// Create one with <see cref="D3.Stack()"/> (rows <c>IReadOnlyDictionary&lt;string, double&gt;</c> keyed by
/// string) or <see cref="D3.Stack{T, TKey}()"/>, set the <see cref="Keys(IEnumerable{TKey})"/>, then call
/// <see cref="Invoke"/>.
/// </summary>
/// <typeparam name="T">The datum (row) type.</typeparam>
/// <typeparam name="TKey">The key (column) type.</typeparam>
public sealed class Stack<T, TKey>
{
    private Func<IReadOnlyList<T>, object?[], IEnumerable<TKey>> _keys = static (_, _) => [];
    private StackOrder _order = ShapeOrderNone.Instance;
    private StackOffset _offset = ShapeOffsetNone.Instance;
    private Func<T, TKey, int, IReadOnlyList<T>, double> _value = ShapeStack<T, TKey>.Value;

    internal Stack()
    {
    }

    /// <summary>
    /// Generates a stack for the given array of data, returning an array of series, one per key, in key order.
    /// Any additional <paramref name="args"/> are passed to the keys accessor (JS passes all of stack’s arguments).
    /// </summary>
    public List<Series<T, TKey>> Invoke(IEnumerable<T> data, params object?[] args)
    {
        IReadOnlyList<T> d = ShapeArray.From(data);
        List<Series<T, TKey>> sz = _keys(d, args).Select(key => new Series<T, TKey>(key)).ToList();
        int i, n = sz.Count, j = -1;
        int[] oz;

        foreach (T di in d)
        {
            for (i = 0, ++j; i < n; ++i)
            {
                sz[i].Add(new SeriesPoint<T>(0, _value(di, sz[i].Key, j, d), di));
            }
        }

        for (i = 0, oz = _order(sz); i < n; ++i)
        {
            sz[oz[i]].Index = i;
        }

        _offset(sz, oz);
        return sz;
    }

    /// <summary>Returns the current keys accessor, which defaults to the empty array.</summary>
    public Func<IReadOnlyList<T>, object?[], IEnumerable<TKey>> Keys() => _keys;

    /// <summary>Sets the keys to the specified array (copied) and returns this stack generator.</summary>
    public Stack<T, TKey> Keys(IEnumerable<TKey> keys)
    {
        TKey[] k = keys.ToArray(); // constant(Array.from(_))
        return Keys((_, _) => k);
    }

    /// <summary>Sets the keys accessor (receives the data) and returns this stack generator.</summary>
    public Stack<T, TKey> Keys(Func<IReadOnlyList<T>, IEnumerable<TKey>> keys) => Keys((data, _) => keys(data));

    /// <summary>Sets the keys accessor (receives the data and the extra arguments of <see cref="Invoke"/>) and returns this stack generator.</summary>
    public Stack<T, TKey> Keys(Func<IReadOnlyList<T>, object?[], IEnumerable<TKey>> keys) { _keys = keys; return this; }

    /// <summary>Returns the current value accessor, which defaults to <c>(d, key) =&gt; d[key]</c>.</summary>
    public Func<T, TKey, int, IReadOnlyList<T>, double> Value() => _value;

    /// <summary>Sets the value accessor (datum, key, index, data) and returns this stack generator.</summary>
    public Stack<T, TKey> Value(Func<T, TKey, int, IReadOnlyList<T>, double> value) { _value = value; return this; }

    /// <summary>Sets the value accessor (datum, key) and returns this stack generator.</summary>
    public Stack<T, TKey> Value(Func<T, TKey, double> value) => Value((d, key, _, _) => value(d, key));

    /// <summary>Sets the value to a constant and returns this stack generator.</summary>
    public Stack<T, TKey> Value(double value) => Value((_, _, _, _) => value);

    /// <summary>Returns the current order function, which defaults to <see cref="D3.StackOrderNone"/>.</summary>
    public StackOrder Order() => _order;

    /// <summary>Sets the order function (null: <see cref="D3.StackOrderNone"/>) and returns this stack generator.</summary>
    [OverloadResolutionPriority(1)]
    public Stack<T, TKey> Order(StackOrder? order) { _order = order ?? ShapeOrderNone.Instance; return this; }

    /// <summary>Sets a constant order (series indexes, copied) and returns this stack generator.</summary>
    public Stack<T, TKey> Order(IEnumerable<int> order)
    {
        int[] o = order.ToArray();
        return Order(_ => o);
    }

    /// <summary>Returns the current offset function, which defaults to <see cref="D3.StackOffsetNone"/>.</summary>
    public StackOffset Offset() => _offset;

    /// <summary>Sets the offset function (null: <see cref="D3.StackOffsetNone"/>) and returns this stack generator.</summary>
    public Stack<T, TKey> Offset(StackOffset? offset) { _offset = offset ?? ShapeOffsetNone.Instance; return this; }
}

public static partial class D3
{
    /// <summary>Constructs a new stack generator with the default settings, for rows that map string keys to numbers.</summary>
    public static Stack<IReadOnlyDictionary<string, double>, string> Stack() => new();

    /// <summary>Constructs a new stack generator with the default settings for row type <typeparamref name="T"/> and key type <typeparamref name="TKey"/>.</summary>
    public static Stack<T, TKey> Stack<T, TKey>() => new();
}
