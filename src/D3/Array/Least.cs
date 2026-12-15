// Port of d3-array/src/least.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the least element of the given iterable according to natural order (unlike <c>Min</c>, the elements
    /// need not be numbers); default (JS undefined) if there is no comparable element.
    /// </summary>
    public static T? Least<T>(IEnumerable<T> values) => Least(values, (Func<T, T, double>)Ascending);

    /// <summary>Returns the least element of the given iterable of numbers; null (JS undefined) if there is none.</summary>
    public static double? Least(IEnumerable<double> values) => ArrayLeast.Least(values, Ascending, out var min) ? min : null;

    /// <summary>Returns the least element of the given iterable of numbers according to the comparator; null (JS undefined) if there is none.</summary>
    public static double? Least(IEnumerable<double> values, Func<double, double, double> compare) =>
        ArrayLeast.Least(values, compare, out var min) ? min : null;

    /// <summary>
    /// Returns the least element of the given iterable according to the specified comparator(a, b); default
    /// (JS undefined) if there is no comparable element.
    /// </summary>
    public static T? Least<T>(IEnumerable<T> values, Func<T, T, double> compare) =>
        ArrayLeast.Least(values, compare, out var min) ? min : default;

    /// <summary>
    /// Returns the element of the given iterable whose accessor(d) value is least according to natural order;
    /// default (JS undefined) if there is no comparable element.
    /// </summary>
    public static T? Least<T, TValue>(IEnumerable<T> values, Func<T, TValue> accessor)
    {
        T min = default!;
        TValue minValue = default!;
        var defined = false;
        foreach (var element in values)
        {
            var value = accessor(element);
            if (defined
                ? Ascending(value, minValue) < 0
                : Ascending(value, value) == 0)
            {
                min = element;
                minValue = value;
                defined = true;
            }
        }
        return min;
    }
}

internal static class ArrayLeast
{
    public static bool Least<T>(IEnumerable<T> values, Func<T, T, double> compare, out T min)
    {
        min = default!;
        var defined = false;
        foreach (var value in values)
        {
            if (defined
                ? compare(value, min) < 0
                : compare(value, value) == 0)
            {
                min = value;
                defined = true;
            }
        }
        return defined;
    }
}
