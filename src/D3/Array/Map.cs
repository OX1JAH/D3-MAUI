// Port of d3-array/src/map.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns a new list containing the mapped values from the given iterable, in order.</summary>
    public static List<TResult> Map<T, TResult>(IEnumerable<T> values, Func<T, TResult> mapper) => Map(values, ArrayFunctional.Test(mapper));

    /// <summary>Returns a new list containing mapper(value, index) for each value of the given iterable.</summary>
    public static List<TResult> Map<T, TResult>(IEnumerable<T> values, Func<T, int, TResult> mapper) => Map(values, ArrayFunctional.Test(mapper));

    /// <summary>Returns a new list containing mapper(value, index, values) for each value of the given iterable.</summary>
    public static List<TResult> Map<T, TResult>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TResult> mapper)
    {
        if (values is null) throw new ArgumentException("values is not iterable");
        if (mapper is null) throw new ArgumentException("mapper is not a function");
        var index = 0;
        return values.Select(value => mapper(value, index++, values)).ToList();
    }
}
