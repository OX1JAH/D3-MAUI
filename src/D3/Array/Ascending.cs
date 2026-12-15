// Port of d3-array/src/ascending.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns -1 if a is less than b, 1 if a is greater than b, 0 if a is equivalent to b, and NaN if a and b are
    /// not comparable (e.g. NaN). Comparator for natural (ascending) order.
    /// </summary>
    public static double Ascending(double a, double b)
    {
        return a < b ? -1 : a > b ? 1 : a >= b ? 0 : double.NaN;
    }

    /// <summary>
    /// Comparator for natural order with JS semantics: null (undefined) or unorderable values give NaN; strings
    /// compare by UTF-16 code units; mixed values compare as numbers.
    /// </summary>
    public static double Ascending<T>(T a, T b)
    {
        return a is null || b is null ? double.NaN : ArrayJs.Compare(a, b);
    }

    /// <summary>Comparator for natural order on runtime-typed (JS-like) values; see <see cref="Ascending{T}(T, T)"/>.</summary>
    public static double Ascending(object? a, object? b)
    {
        return a is null || b is null ? double.NaN : ArrayJs.Compare(a, b);
    }
}
