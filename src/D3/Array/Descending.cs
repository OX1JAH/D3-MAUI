// Port of d3-array/src/descending.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns -1 if a is greater than b, 1 if a is less than b, 0 if a is equivalent to b, and NaN if they are not
    /// comparable. Comparator for reverse natural (descending) order.
    /// </summary>
    public static double Descending(double a, double b)
    {
        return b < a ? -1
            : b > a ? 1
            : b >= a ? 0
            : double.NaN;
    }

    /// <summary>Comparator for descending order with JS semantics (see <see cref="Ascending{T}(T, T)"/>).</summary>
    public static double Descending<T>(T a, T b)
    {
        return a is null || b is null ? double.NaN : ArrayJs.Compare(b, a);
    }

    /// <summary>Comparator for descending order on runtime-typed (JS-like) values.</summary>
    public static double Descending(object? a, object? b)
    {
        return a is null || b is null ? double.NaN : ArrayJs.Compare(b, a);
    }
}
