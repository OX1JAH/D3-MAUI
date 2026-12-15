// Port of d3-array/src/reverse.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns a list containing the values in the given iterable in reverse order (does not modify the input).</summary>
    public static List<T> Reverse<T>(IEnumerable<T> values)
    {
        if (values is null) throw new ArgumentException("values is not iterable");
        var array = values.ToList();
        array.Reverse();
        return array;
    }
}
