// Port of d3-array/src/extent.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns [min, max] of the given iterable using natural order, ignoring null (undefined), NaN and unorderable values; [null, null] if there are none.</summary>
    public static T?[] Extent<T>(IEnumerable<T> values) where T : struct =>
        ArrayExtent.Extent(values, out var min, out var max) ? new T?[] { min, max } : new T?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static TValue?[] Extent<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) where TValue : struct =>
        ArrayExtent.Extent(values, ArrayJs.A(valueof), out var min, out var max) ? new TValue?[] { min, max } : new TValue?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static TValue?[] Extent<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) where TValue : struct =>
        ArrayExtent.Extent(values, ArrayJs.A(valueof), out var min, out var max) ? new TValue?[] { min, max } : new TValue?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static TValue?[] Extent<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof) where TValue : struct =>
        ArrayExtent.Extent(values, valueof, out var min, out var max) ? new TValue?[] { min, max } : new TValue?[] { null, null };

    /// <summary>Returns [min, max] of the given iterable using natural order, ignoring null (undefined), NaN and unorderable values; [null, null] if there are none.</summary>
    public static T?[] Extent<T>(IEnumerable<T?> values) where T : struct =>
        ArrayExtent.Extent(values, out var min, out var max) ? new T?[] { min, max } : new T?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static TValue?[] Extent<T, TValue>(IEnumerable<T> values, Func<T, TValue?> valueof) where TValue : struct =>
        ArrayExtent.Extent(values, ArrayJs.A(valueof), out var min, out var max) ? new TValue?[] { min, max } : new TValue?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static TValue?[] Extent<T, TValue>(IEnumerable<T> values, Func<T, int, TValue?> valueof) where TValue : struct =>
        ArrayExtent.Extent(values, ArrayJs.A(valueof), out var min, out var max) ? new TValue?[] { min, max } : new TValue?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static TValue?[] Extent<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue?> valueof) where TValue : struct =>
        ArrayExtent.Extent(values, valueof, out var min, out var max) ? new TValue?[] { min, max } : new TValue?[] { null, null };

    /// <summary>Returns [min, max] of the given iterable using natural order, ignoring null (undefined), NaN and unorderable values; [null, null] if there are none.</summary>
    public static string?[] Extent(IEnumerable<string?> values) =>
        ArrayExtent.Extent(values, out var min, out var max) ? new string?[] { min, max } : new string?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static string?[] Extent<T>(IEnumerable<T> values, Func<T, string?> valueof) =>
        ArrayExtent.Extent(values, ArrayJs.A(valueof), out var min, out var max) ? new string?[] { min, max } : new string?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static string?[] Extent<T>(IEnumerable<T> values, Func<T, int, string?> valueof) =>
        ArrayExtent.Extent(values, ArrayJs.A(valueof), out var min, out var max) ? new string?[] { min, max } : new string?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static string?[] Extent<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, string?> valueof) =>
        ArrayExtent.Extent(values, valueof, out var min, out var max) ? new string?[] { min, max } : new string?[] { null, null };

    /// <summary>Returns [min, max] of the given iterable using natural order, ignoring null (undefined), NaN and unorderable values; [null, null] if there are none.</summary>
    public static object?[] Extent(IEnumerable<object?> values) =>
        ArrayExtent.Extent(values, out var min, out var max) ? new object?[] { min, max } : new object?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static object?[] Extent<T>(IEnumerable<T> values, Func<T, object?> valueof) =>
        ArrayExtent.Extent(values, ArrayJs.A(valueof), out var min, out var max) ? new object?[] { min, max } : new object?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static object?[] Extent<T>(IEnumerable<T> values, Func<T, int, object?> valueof) =>
        ArrayExtent.Extent(values, ArrayJs.A(valueof), out var min, out var max) ? new object?[] { min, max } : new object?[] { null, null };

    /// <summary>Returns [min, max] of valueof(d, i, values) over the given iterable, ignoring null, NaN and unorderable values; [null, null] if there are none.</summary>
    public static object?[] Extent<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, object?> valueof) =>
        ArrayExtent.Extent(values, valueof, out var min, out var max) ? new object?[] { min, max } : new object?[] { null, null };
}

internal static class ArrayExtent
{
    public static bool Extent<T>(IEnumerable<T> values, out T min, out T max)
    {
        min = default!;
        max = default!;
        var defined = false;
        foreach (var value in values)
        {
            if (value is not null)
            {
                if (!defined)
                {
                    if (ArrayJs.IsOrderable(value))
                    {
                        min = max = value;
                        defined = true;
                    }
                }
                else
                {
                    if (ArrayJs.Gt(min, value)) min = value;
                    if (ArrayJs.Lt(max, value)) max = value;
                }
            }
        }
        return defined;
    }

    public static bool Extent<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof, out TValue min, out TValue max)
    {
        min = default!;
        max = default!;
        var defined = false;
        var index = -1;
        foreach (var d in values)
        {
            var value = valueof(d, ++index, values);
            if (value is not null)
            {
                if (!defined)
                {
                    if (ArrayJs.IsOrderable(value))
                    {
                        min = max = value;
                        defined = true;
                    }
                }
                else
                {
                    if (ArrayJs.Gt(min, value)) min = value;
                    if (ArrayJs.Lt(max, value)) max = value;
                }
            }
        }
        return defined;
    }
}
