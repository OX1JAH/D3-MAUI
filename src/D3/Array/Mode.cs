// Port of d3-array/src/mode.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the mode (most frequent value, the first one on ties) of the given iterable, ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none. Values are interned like InternMap keys.</summary>
    public static T? Mode<T>(IEnumerable<T> values) where T : struct =>
        ArrayMode.Mode(values, out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Mode<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) where TValue : struct =>
        ArrayMode.Mode(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Mode<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) where TValue : struct =>
        ArrayMode.Mode(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Mode<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof) where TValue : struct =>
        ArrayMode.Mode(values, valueof, out var m) ? m : null;

    /// <summary>Returns the mode (most frequent value, the first one on ties) of the given iterable, ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none. Values are interned like InternMap keys.</summary>
    public static T? Mode<T>(IEnumerable<T?> values) where T : struct =>
        ArrayMode.Mode(values, out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Mode<T, TValue>(IEnumerable<T> values, Func<T, TValue?> valueof) where TValue : struct =>
        ArrayMode.Mode(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Mode<T, TValue>(IEnumerable<T> values, Func<T, int, TValue?> valueof) where TValue : struct =>
        ArrayMode.Mode(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Mode<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue?> valueof) where TValue : struct =>
        ArrayMode.Mode(values, valueof, out var m) ? m : null;

    /// <summary>Returns the mode (most frequent value, the first one on ties) of the given iterable, ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none. Values are interned like InternMap keys.</summary>
    public static string? Mode(IEnumerable<string?> values) =>
        ArrayMode.Mode(values, out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Mode<T>(IEnumerable<T> values, Func<T, string?> valueof) =>
        ArrayMode.Mode(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Mode<T>(IEnumerable<T> values, Func<T, int, string?> valueof) =>
        ArrayMode.Mode(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Mode<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, string?> valueof) =>
        ArrayMode.Mode(values, valueof, out var m) ? m : null;

    /// <summary>Returns the mode (most frequent value, the first one on ties) of the given iterable, ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none. Values are interned like InternMap keys.</summary>
    public static object? Mode(IEnumerable<object?> values) =>
        ArrayMode.Mode(values, out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Mode<T>(IEnumerable<T> values, Func<T, object?> valueof) =>
        ArrayMode.Mode(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Mode<T>(IEnumerable<T> values, Func<T, int, object?> valueof) =>
        ArrayMode.Mode(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the mode of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Mode<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, object?> valueof) =>
        ArrayMode.Mode(values, valueof, out var m) ? m : null;
}

internal static class ArrayMode
{
    public static bool Mode<T>(IEnumerable<T> values, out T mode)
    {
        var counts = new InternMap<T, int>();
        foreach (var value in values)
        {
            if (value is not null && ArrayJs.Ge(value, value))
            {
                counts.Set(value, counts.Get(value) + 1);
            }
        }
        return Result(counts, out mode);
    }

    public static bool Mode<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof, out TValue mode)
    {
        var counts = new InternMap<TValue, int>();
        var index = -1;
        foreach (var d in values)
        {
            var value = valueof(d, ++index, values);
            if (value is not null && ArrayJs.Ge(value, value))
            {
                counts.Set(value, counts.Get(value) + 1);
            }
        }
        return Result(counts, out mode);
    }

    private static bool Result<T>(InternMap<T, int> counts, out T modeValue)
    {
        modeValue = default!;
        var defined = false;
        var modeCount = 0;
        foreach (var (value, count) in counts)
        {
            if (count > modeCount)
            {
                modeCount = count;
                modeValue = value;
                defined = true;
            }
        }
        return defined;
    }
}
