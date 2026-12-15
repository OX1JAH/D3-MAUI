// Port of d3-array/src/some.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns true if the given test function returns true for any value in the given iterable (short-circuits).</summary>
    public static bool Some<T>(IEnumerable<T> values, Func<T, bool> test) => Some(values, ArrayFunctional.Test(test));

    /// <summary>Returns true if test(value, index) returns true for any value in the given iterable.</summary>
    public static bool Some<T>(IEnumerable<T> values, Func<T, int, bool> test) => Some(values, ArrayFunctional.Test(test));

    /// <summary>Returns true if test(value, index, values) returns true for any value in the given iterable.</summary>
    public static bool Some<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, bool> test)
    {
        if (test is null) throw new ArgumentException("test is not a function");
        if (values is null) throw new ArgumentException("values is not iterable");
        var index = -1;
        foreach (var value in values)
        {
            if (test(value, ++index, values))
            {
                return true;
            }
        }
        return false;
    }
}
