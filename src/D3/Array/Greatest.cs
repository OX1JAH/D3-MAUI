// Port of d3-array/src/greatest.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the greatest element of the given iterable according to natural order (unlike <c>Max</c>, the
    /// elements need not be numbers); default (JS undefined) if there is no comparable element.
    /// </summary>
    public static T? Greatest<T>(IEnumerable<T> values) => Greatest(values, (Func<T, T, double>)Ascending);

    /// <summary>Returns the greatest element of the given iterable of numbers; null (JS undefined) if there is none.</summary>
    public static double? Greatest(IEnumerable<double> values) => ArrayGreatest.Greatest(values, Ascending, out var max) ? max : null;

    /// <summary>Returns the greatest element of the given iterable of numbers according to the comparator; null (JS undefined) if there is none.</summary>
    public static double? Greatest(IEnumerable<double> values, Func<double, double, double> compare) =>
        ArrayGreatest.Greatest(values, compare, out var max) ? max : null;

    /// <summary>
    /// Returns the greatest element of the given iterable according to the specified comparator(a, b); default
    /// (JS undefined) if there is no comparable element.
    /// </summary>
    public static T? Greatest<T>(IEnumerable<T> values, Func<T, T, double> compare) =>
        ArrayGreatest.Greatest(values, compare, out var max) ? max : default;

    /// <summary>
    /// Returns the element of the given iterable whose accessor(d) value is greatest according to natural order;
    /// default (JS undefined) if there is no comparable element.
    /// </summary>
    public static T? Greatest<T, TValue>(IEnumerable<T> values, Func<T, TValue> accessor)
    {
        T max = default!;
        TValue maxValue = default!;
        var defined = false;
        foreach (var element in values)
        {
            var value = accessor(element);
            if (defined
                ? Ascending(value, maxValue) > 0
                : Ascending(value, value) == 0)
            {
                max = element;
                maxValue = value;
                defined = true;
            }
        }
        return max;
    }
}

internal static class ArrayGreatest
{
    public static bool Greatest<T>(IEnumerable<T> values, Func<T, T, double> compare, out T max)
    {
        max = default!;
        var defined = false;
        foreach (var value in values)
        {
            if (defined
                ? compare(value, max) > 0
                : compare(value, value) == 0)
            {
                max = value;
                defined = true;
            }
        }
        return defined;
    }
}
