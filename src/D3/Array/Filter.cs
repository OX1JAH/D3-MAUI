// Port of d3-array/src/filter.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns a new list containing the values from the given iterable, in order, for which test returns true.</summary>
    public static List<T> Filter<T>(IEnumerable<T> values, Func<T, bool> test) => Filter(values, ArrayFunctional.Test(test));

    /// <summary>Returns a new list of the values for which test(value, index) returns true.</summary>
    public static List<T> Filter<T>(IEnumerable<T> values, Func<T, int, bool> test) => Filter(values, ArrayFunctional.Test(test));

    /// <summary>Returns a new list of the values for which test(value, index, values) returns true.</summary>
    public static List<T> Filter<T>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, bool> test)
    {
        if (test is null) throw new ArgumentException("test is not a function");
        if (values is null) throw new ArgumentException("values is not iterable");
        var array = new List<T>();
        var index = -1;
        foreach (var value in values)
        {
            if (test(value, ++index, values))
            {
                array.Add(value);
            }
        }
        return array;
    }
}
