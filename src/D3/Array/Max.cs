// Port of d3-array/src/max.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the maximum value in the given iterable using natural order (JS relational comparison), ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static T? Max<T>(IEnumerable<T> values) where T : struct =>
        ArrayMax.Max(values, out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Max<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) where TValue : struct =>
        ArrayMax.Max(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Max<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) where TValue : struct =>
        ArrayMax.Max(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Max<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof) where TValue : struct =>
        ArrayMax.Max(values, valueof, out var m) ? m : null;

    /// <summary>Returns the maximum value in the given iterable using natural order (JS relational comparison), ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static T? Max<T>(IEnumerable<T?> values) where T : struct =>
        ArrayMax.Max(values, out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Max<T, TValue>(IEnumerable<T> values, Func<T, TValue?> valueof) where TValue : struct =>
        ArrayMax.Max(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Max<T, TValue>(IEnumerable<T> values, Func<T, int, TValue?> valueof) where TValue : struct =>
        ArrayMax.Max(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static TValue? Max<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue?> valueof) where TValue : struct =>
        ArrayMax.Max(values, valueof, out var m) ? m : null;

    /// <summary>Returns the maximum value in the given iterable using natural order (JS relational comparison), ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Max(IEnumerable<string?> values) =>
        ArrayMax.Max(values, out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Max<T>(IEnumerable<T> values, Func<T, string?> valueof) =>
        ArrayMax.Max(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Max<T>(IEnumerable<T> values, Func<T, int, string?> valueof) =>
        ArrayMax.Max(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static string? Max<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, string?> valueof) =>
        ArrayMax.Max(values, valueof, out var m) ? m : null;

    /// <summary>Returns the maximum value in the given iterable using natural order (JS relational comparison), ignoring null (undefined), NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Max(IEnumerable<object?> values) =>
        ArrayMax.Max(values, out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Max<T>(IEnumerable<T> values, Func<T, object?> valueof) =>
        ArrayMax.Max(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Max<T>(IEnumerable<T> values, Func<T, int, object?> valueof) =>
        ArrayMax.Max(values, ArrayJs.A(valueof), out var m) ? m : null;

    /// <summary>Returns the maximum of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; null (JS undefined) if there are none.</summary>
    public static object? Max<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, object?> valueof) =>
        ArrayMax.Max(values, valueof, out var m) ? m : null;
}

internal static class ArrayMax
{
    public static bool Max<T>(IEnumerable<T> values, out T max)
    {
        max = default!;
        var defined = false;
        foreach (var value in values)
        {
            if (value is not null
                && (defined ? ArrayJs.Lt(max, value) : ArrayJs.IsOrderable(value)))
            {
                max = value;
                defined = true;
            }
        }
        return defined;
    }

    public static bool Max<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof, out TValue max)
    {
        max = default!;
        var defined = false;
        var index = -1;
        foreach (var d in values)
        {
            var value = valueof(d, ++index, values);
            if (value is not null
                && (defined ? ArrayJs.Lt(max, value) : ArrayJs.IsOrderable(value)))
            {
                max = value;
                defined = true;
            }
        }
        return defined;
    }
}
