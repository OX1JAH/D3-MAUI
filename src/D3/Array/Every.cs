// Port of d3-array/src/every.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns true if the given test function returns true for every value in the given iterable (short-circuits).</summary>
    public static bool Every<T>(IEnumerable<T> values, Func<T, bool> test) => Every(values, ArrayFunctional.Test(test));

    /// <summary>Returns true if test(value, index) returns true for every value in the given iterable.</summary>
    public static bool Every<T>(IEnumerable<T> values, Func<T, int, bool> test) => Every(values, ArrayFunctional.Test(test));

    /// <summary>Returns true if test(value, index, values) returns true for every value in the given iterable.</summary>
    public static bool Every<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, bool> test)
    {
        if (test is null) throw new ArgumentException("test is not a function");
        if (values is null) throw new ArgumentException("values is not iterable");
        var index = -1;
        foreach (var value in values)
        {
            if (!test(value, ++index, values))
            {
                return false;
            }
        }
        return true;
    }
}

/// <summary>Shared helpers for every/some/filter/map.</summary>
internal static class ArrayFunctional
{
    public static Func<T, int, IEnumerable<T>, TResult> Test<T, TResult>(Func<T, TResult> test) =>
        test is null ? null! : (d, _, _) => test(d);

    public static Func<T, int, IEnumerable<T>, TResult> Test<T, TResult>(Func<T, int, TResult> test) =>
        test is null ? null! : (d, i, _) => test(d, i);
}
