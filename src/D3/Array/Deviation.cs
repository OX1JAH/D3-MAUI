// Port of d3-array/src/deviation.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the standard deviation (square root of the bias-corrected variance) of the given iterable of numbers;
    /// null (JS undefined) if there are fewer than two numbers.
    /// </summary>
    public static double? Deviation<T>(IEnumerable<T> values) => ArrayDeviation.Sqrt(Variance(values));

    /// <summary>Returns the standard deviation of valueof(d) over the given iterable.</summary>
    public static double? Deviation<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => ArrayDeviation.Sqrt(Variance(values, valueof));

    /// <summary>Returns the standard deviation of valueof(d, i) over the given iterable.</summary>
    public static double? Deviation<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => ArrayDeviation.Sqrt(Variance(values, valueof));

    /// <summary>Returns the standard deviation of valueof(d, i, values) over the given iterable.</summary>
    public static double? Deviation<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof) => ArrayDeviation.Sqrt(Variance(values, valueof));
}

internal static class ArrayDeviation
{
    /// <summary>JS <c>v ? Math.sqrt(v) : v</c>.</summary>
    public static double? Sqrt(double? v) => v is { } x && ArrayJs.Truthy(x) ? Math.Sqrt(x) : v;
}
