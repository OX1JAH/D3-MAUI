// Port of d3-array/src/reduce.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the reduced value of the given iterable using reducer(accumulated, value) with the first value as the
    /// initial value; default (JS undefined) if the iterable is empty.
    /// </summary>
    public static T? Reduce<T>(IEnumerable<T> values, Func<T, T, T> reducer) =>
        Reduce(values, reducer is null ? null! : (Func<T, T, int, IEnumerable<T>, T>)((p, v, _, _) => reducer(p, v)));

    /// <summary>
    /// Returns the reduced value of the given iterable using reducer(accumulated, value, index, values) with the first
    /// value as the initial value; default (JS undefined) if the iterable is empty.
    /// </summary>
    public static T? Reduce<T>(IEnumerable<T> values, Func<T, T, int, IEnumerable<T>, T> reducer)
    {
        if (reducer is null) throw new ArgumentException("reducer is not a function");
        if (values is null) throw new ArgumentException("values is not iterable");
        using var iterator = values.GetEnumerator();
        var index = -1;
        if (!iterator.MoveNext()) return default;
        var value = iterator.Current;
        ++index;
        while (iterator.MoveNext())
        {
            value = reducer(value, iterator.Current, ++index, values);
        }
        return value;
    }

    /// <summary>Returns the reduced value of the given iterable using reducer(accumulated, value) starting from the given initial value.</summary>
    public static TAccumulate Reduce<T, TAccumulate>(IEnumerable<T> values, Func<TAccumulate, T, TAccumulate> reducer, TAccumulate value) =>
        Reduce(values, reducer is null ? null! : (Func<TAccumulate, T, int, IEnumerable<T>, TAccumulate>)((p, v, _, _) => reducer(p, v)), value);

    /// <summary>Returns the reduced value of the given iterable using reducer(accumulated, value, index, values) starting from the given initial value.</summary>
    public static TAccumulate Reduce<T, TAccumulate>(IEnumerable<T> values, Func<TAccumulate, T, int, IEnumerable<T>, TAccumulate> reducer, TAccumulate value)
    {
        if (reducer is null) throw new ArgumentException("reducer is not a function");
        if (values is null) throw new ArgumentException("values is not iterable");
        var index = -1;
        foreach (var next in values)
        {
            value = reducer(value, next, ++index, values);
        }
        return value;
    }
}
