// Port of d3-array/src/median.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the median of the given iterable of numbers using the R-7 method; null (JS undefined) if there are no numbers.</summary>
    public static double? Median<T>(IEnumerable<T> values) => Quantile(values, 0.5);

    /// <summary>Returns the median of valueof(d) over the given iterable.</summary>
    public static double? Median<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => Quantile(values, 0.5, valueof);

    /// <summary>Returns the median of valueof(d, i) over the given iterable.</summary>
    public static double? Median<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => Quantile(values, 0.5, valueof);

    /// <summary>Returns the median of valueof(d, i, values) over the given iterable.</summary>
    public static double? Median<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof) => Quantile(values, 0.5, valueof);

    /// <summary>Like <see cref="Median{T}(IEnumerable{T})"/>, but returns the index of the element closest to the median (-1 if none).</summary>
    public static int? MedianIndex<T>(IEnumerable<T> values) => QuantileIndex(values, 0.5);

    /// <summary>Like <see cref="Median{T,TValue}(IEnumerable{T}, Func{T,TValue})"/>, but returns the index of the median element.</summary>
    public static int? MedianIndex<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof) => QuantileIndex(values, 0.5, valueof);

    /// <summary>Like <see cref="Median{T,TValue}(IEnumerable{T}, Func{T,int,TValue})"/>, but returns the index of the median element.</summary>
    public static int? MedianIndex<T, TValue>(IEnumerable<T> values, Func<T, int, TValue> valueof) => QuantileIndex(values, 0.5, valueof);

    /// <summary>Like <see cref="Median{T,TValue}(IEnumerable{T}, Func{T,int,IEnumerable{T},TValue})"/>, but returns the index of the median element.</summary>
    public static int? MedianIndex<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof) => QuantileIndex(values, 0.5, valueof);
}
