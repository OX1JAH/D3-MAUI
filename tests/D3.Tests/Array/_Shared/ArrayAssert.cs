// Port of d3-array/test/asserts.js, plus the node:assert semantics the d3-array tests rely on.
using System.Collections;
using System.Runtime.CompilerServices;

namespace D3Net.Tests;

/// <summary>
/// Assertions with JS <c>assert.strictEqual</c> / <c>assert.deepStrictEqual</c> semantics: numbers are compared with
/// <c>Object.is</c> (NaN equals NaN, +0 differs from -0, all .NET numeric types are JS numbers), sequences (arrays,
/// lists, sets, maps) element by element, tuples / KeyValuePairs / Bins as arrays, everything else with Equals.
/// </summary>
public static class ArrayAssert
{
    /// <summary>assert.strictEqual(actual, expected) for numbers (Object.is).</summary>
    public static void StrictEqual(double? expected, double? actual)
    {
        if (!SameNumber(expected, actual)) throw new Xunit.Sdk.XunitException($"Expected {Show(expected)} but got {Show(actual)}");
    }

    /// <summary>assert.deepStrictEqual(actual, expected).</summary>
    public static void DeepStrictEqual(object? expected, object? actual)
    {
        var path = new List<string>();
        if (!DeepEqual(expected, actual, path))
            throw new Xunit.Sdk.XunitException($"Expected {Show(expected)} but got {Show(actual)} (at {string.Join("", path)})");
    }

    /// <summary>Port of assertSetEqual(actual, expected): actual is a set with exactly the (interned) expected values.</summary>
    public static void SetEqual<T>(InternSet<T> actual, IEnumerable<T> expected)
    {
        var e = new InternSet<T>(expected);
        foreach (var a in actual) Assert.True(e.Has(a), $"unexpected {a}");
        foreach (var x in e) Assert.True(actual.Has(x), $"expected {x}");
    }

    private static bool IsNumber(object? x) => x is double or float or int or long or short or byte or sbyte or uint or ulong or ushort or decimal;

    private static bool SameNumber(double? a, double? b)
    {
        if (a is null || b is null) return a is null && b is null;
        double x = a.Value, y = b.Value;
        if (double.IsNaN(x)) return double.IsNaN(y);
        return BitConverter.DoubleToInt64Bits(x) == BitConverter.DoubleToInt64Bits(y);
    }

    private static bool DeepEqual(object? e, object? a, List<string> path)
    {
        if (e is null || a is null) return e is null && a is null;
        if (IsNumber(e) && IsNumber(a)) return SameNumber(Convert.ToDouble(e), Convert.ToDouble(a));
        if (e is string || a is string) return Equals(e, a);
        if (e is char || a is char) return Equals(e, a);
        var es = AsSequence(e);
        var @as = AsSequence(a);
        if (es != null && @as != null)
        {
            if (es.Count != @as.Count)
            {
                path.Add($".length({es.Count} vs {@as.Count})");
                return false;
            }
            for (var i = 0; i < es.Count; ++i)
            {
                if (!DeepEqual(es[i], @as[i], path))
                {
                    path.Insert(0, $"[{i}]");
                    return false;
                }
            }
            return true;
        }
        return Equals(e, a);
    }

    private static List<object?>? AsSequence(object x)
    {
        switch (x)
        {
            case ITuple t:
            {
                var list = new List<object?>();
                for (var i = 0; i < t.Length; ++i) list.Add(t[i]);
                return list;
            }
            case IEnumerable seq when x is not string:
            {
                var list = new List<object?>();
                foreach (var item in seq) list.Add(item is not null && item.GetType().IsGenericType && item.GetType().GetGenericTypeDefinition() == typeof(KeyValuePair<,>)
                    ? KeyValue(item)
                    : item);
                // A Bin is an array with x0 and x1 properties: compare them too (as trailing elements).
                var type = x.GetType();
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Bin<>))
                {
                    list.Add(("x0", type.GetProperty("X0")!.GetValue(x)));
                    list.Add(("x1", type.GetProperty("X1")!.GetValue(x)));
                }
                return list;
            }
            default:
                if (x.GetType().IsGenericType && x.GetType().GetGenericTypeDefinition() == typeof(KeyValuePair<,>)) return KeyValue(x);
                return null;
        }
    }

    private static List<object?> KeyValue(object kv)
    {
        var t = kv.GetType();
        return [t.GetProperty("Key")!.GetValue(kv), t.GetProperty("Value")!.GetValue(kv)];
    }

    private static string Show(object? x)
    {
        if (x is null) return "undefined";
        if (x is double d) return d.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
        if (x is string s) return "\"" + s + "\"";
        var seq = AsSequence(x);
        if (seq != null) return "[" + string.Join(", ", seq.Select(Show)) + "]";
        return x.ToString() ?? "?";
    }
}

/// <summary>Port of d3-array/test/OneTimeNumber.js: an object whose valueOf returns its value once, then NaN.</summary>
public sealed class OneTimeNumber(double value) : IValueOf
{
    private double _value = value;

    /// <summary>Returns the value and replaces it by NaN.</summary>
    public object? ValueOf()
    {
        var v = _value;
        _value = double.NaN;
        return v;
    }
}

/// <summary>The JS object <c>{valueOf: () => NaN}</c> (or any constant valueOf).</summary>
public sealed class ValueOfObject(object? value) : IValueOf
{
    /// <summary>Returns the constant value.</summary>
    public object? ValueOf() => value;

    /// <summary>The JS object <c>{valueOf: () => NaN}</c>.</summary>
    public static ValueOfObject NaN() => new(double.NaN);
}

/// <summary>
/// The closest C# equivalent of a sparse JS array (e.g. <c>const a = []; a[1 &lt;&lt; 30] = 1;</c>): a read-only list
/// with a given length whose elements are mostly missing (default).
/// </summary>
public sealed class SparseList<T> : IReadOnlyList<T>
{
    private readonly Dictionary<int, T> _items = new();

    /// <summary>The JS array length.</summary>
    public int Count { get; private set; }

    /// <summary>Gets (default when missing) or sets an element, growing the length like a JS array.</summary>
    public T this[int index]
    {
        get => _items.TryGetValue(index, out var v) ? v : default!;
        set
        {
            _items[index] = value;
            if (index >= Count) Count = index + 1;
        }
    }

    /// <summary>Enumerates the elements (missing ones as default).</summary>
    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; ++i) yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
