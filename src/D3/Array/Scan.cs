// Port of d3-array/src/scan.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Deprecated; use <see cref="LeastIndex{T}(IEnumerable{T})"/>. Returns null (JS undefined) instead of -1.</summary>
    public static int? Scan<T>(IEnumerable<T> values)
    {
        var index = LeastIndex(values);
        return index < 0 ? null : index;
    }

    /// <summary>Deprecated; use <see cref="LeastIndex{T}(IEnumerable{T}, Func{T,T,double})"/>. Returns null (JS undefined) instead of -1.</summary>
    public static int? Scan<T>(IEnumerable<T> values, Func<T, T, double> compare)
    {
        var index = LeastIndex(values, compare);
        return index < 0 ? null : index;
    }
}
