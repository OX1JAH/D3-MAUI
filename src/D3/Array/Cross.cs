// Port of d3-array/src/cross.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the Cartesian product of the given iterables, as a list of arrays (one element from each input, in
    /// order). With no iterables, or if any is empty, returns an empty list.
    /// </summary>
    public static List<T[]> Cross<T>(params IEnumerable<T>[] values)
    {
        return ArrayCross.Cross(values.Select(ArrayCross.Arrayify).ToArray());
    }

    /// <summary>Returns the Cartesian product a × b as a list of tuples.</summary>
    public static List<(A, B)> Cross<A, B>(IEnumerable<A> a, IEnumerable<B> b) => Cross(a, b, (x, y) => (x, y));

    /// <summary>Returns the Cartesian product a × b, invoking reducer(x, y) for each pair.</summary>
    public static List<R> Cross<A, B, R>(IEnumerable<A> a, IEnumerable<B> b, Func<A, B, R> reducer)
    {
        var values = new object?[][] { ArrayCross.Arrayify(a).Cast<object?>().ToArray(), ArrayCross.Arrayify(b).Cast<object?>().ToArray() };
        return ArrayCross.Cross(values).Select(p => reducer((A)p[0]!, (B)p[1]!)).ToList();
    }

    /// <summary>Returns the Cartesian product a × b × c as a list of tuples.</summary>
    public static List<(A, B, C)> Cross<A, B, C>(IEnumerable<A> a, IEnumerable<B> b, IEnumerable<C> c) => Cross(a, b, c, (x, y, z) => (x, y, z));

    /// <summary>Returns the Cartesian product a × b × c, invoking reducer(x, y, z) for each triple.</summary>
    public static List<R> Cross<A, B, C, R>(IEnumerable<A> a, IEnumerable<B> b, IEnumerable<C> c, Func<A, B, C, R> reducer)
    {
        var values = new object?[][]
        {
            ArrayCross.Arrayify(a).Cast<object?>().ToArray(),
            ArrayCross.Arrayify(b).Cast<object?>().ToArray(),
            ArrayCross.Arrayify(c).Cast<object?>().ToArray()
        };
        return ArrayCross.Cross(values).Select(p => reducer((A)p[0]!, (B)p[1]!, (C)p[2]!)).ToList();
    }

    /// <summary>Returns the Cartesian product of the given iterables, invoking reducer(tuple) for each combination.</summary>
    public static List<R> Cross<T, R>(Func<T[], R> reducer, params IEnumerable<T>[] values)
    {
        return Cross(values).Select(reducer).ToList();
    }
}

internal static class ArrayCross
{
    private static int Length<T>(IReadOnlyList<T> array) => array.Count;

    private static bool Empty(int length) => !(length > 0);

    public static IReadOnlyList<T> Arrayify<T>(IEnumerable<T> values) => values as IReadOnlyList<T> ?? values.ToArray();

    public static List<T[]> Cross<T>(IReadOnlyList<T>[] values)
    {
        var lengths = values.Select(Length).ToArray();
        var j = values.Length - 1;
        var index = new int[j + 1];
        var product = new List<T[]>();
        if (j < 0 || lengths.Any(Empty)) return product;
        while (true)
        {
            var tuple = new T[j + 1];
            for (var k = 0; k <= j; ++k) tuple[k] = values[k][index[k]];
            product.Add(tuple);
            var i = j;
            while (++index[i] == lengths[i])
            {
                if (i == 0) return product;
                index[i--] = 0;
            }
        }
    }
}
