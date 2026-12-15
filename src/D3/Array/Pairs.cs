// Port of d3-array/src/pairs.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the list of adjacent pairs [(a0, a1), (a1, a2), …] of the given iterable.</summary>
    public static List<(T, T)> Pairs<T>(IEnumerable<T> values) => Pairs(values, ArrayPairs.Pair);

    /// <summary>Returns the list of pairof(previous, value) for each adjacent pair of the given iterable.</summary>
    public static List<TResult> Pairs<T, TResult>(IEnumerable<T> values, Func<T, T, TResult> pairof)
    {
        var pairs = new List<TResult>();
        T previous = default!;
        var first = false;
        foreach (var value in values)
        {
            if (first) pairs.Add(pairof(previous, value));
            previous = value;
            first = true;
        }
        return pairs;
    }
}

internal static class ArrayPairs
{
    public static (T, T) Pair<T>(T a, T b) => (a, b);
}
