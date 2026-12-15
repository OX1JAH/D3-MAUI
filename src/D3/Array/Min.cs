// Port of d3-array/src/min.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the minimum value in the given iterable using natural order (JS relational comparison), ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static T? Min<T>(IEnumerable<T> values) where T : struct =>
        ArrayMin.Min(values, out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Min<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) where TValue : struct =>
        ArrayMin.Min(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Min<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) where TValue : struct =>
        ArrayMin.Min(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Min<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof) where TValue : struct =>
        ArrayMin.Min(values, valueof, out var m) ? m : null;

    /// <summary>Returns the minimum value in the given iterable using natural order (JS relational comparison), ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static T? Min<T>(IEnumerable<T?> values) where T : struct =>
        ArrayMin.Min(values, out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Min<T, TValue>(IEnumerable<T> values, Func<T, TValue?> valueof) where TValue : struct =>
        ArrayMin.Min(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Min<T, TValue>(IEnumerable<T> values, Func<T, int, TValue?> valueof) where TValue : struct =>
        ArrayMin.Min(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Min<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue?> valueof) where TValue : struct =>
        ArrayMin.Min(values, valueof, out var m) ? m : null;

    /// <summary>Returns the minimum value in the given iterable using natural order (JS relational comparison), ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Min(IEnumerable<string?> values) =>
        ArrayMin.Min(values, out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Min<T>(IEnumerable<T> values, Func<T, string?> valueof) =>
        ArrayMin.Min(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Min<T>(IEnumerable<T> values, Func<T, int, string?> valueof) =>
        ArrayMin.Min(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Min<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, string?> valueof) =>
        ArrayMin.Min(values, valueof, out var m) ? m : null;

    /// <summary>Returns the minimum value in the given iterable using natural order (JS relational comparison), ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Min(IEnumerable<object?> values) =>
        ArrayMin.Min(values, out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Min<T>(IEnumerable<T> values, Func<T, object?> valueof) =>
        ArrayMin.Min(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Min<T>(IEnumerable<T> values, Func<T, int, object?> valueof) =>
        ArrayMin.Min(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the minimum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Min<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, object?> valueof) =>
        ArrayMin.Min(values, valueof, out var m) ? m : null;
}

internal static class ArrayMin
{
    public static bool Min<T>(IEnumerable<T> values, out T min)
    {
        min = default!;
        var defined = false;
        foreach (var value in values)
        {
            if (value is not null
                && (defined ? ArrayJs.Gt(min, value) : ArrayJs.IsOrderable(value)))
            {
                min = value;
                defined = true;
            }
        }
        return defined;
    }

    public static bool Min<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof, out TValue min)
    {
        min = default!;
        var defined = false;
        var index = -1;
        foreach (var d in values)
        {
            var value = valueof(d, ++index, values);
            if (value is not null
                && (defined ? ArrayJs.Gt(min, value) : ArrayJs.IsOrderable(value)))
            {
                min = value;
                defined = true;
            }
        }
        return defined;
    }
}
