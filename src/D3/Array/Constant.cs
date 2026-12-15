// Port of d3-array/src/constant.js
namespace D3Net;

internal static class ArrayConstant
{
    /// <summary>Returns a function that always returns x.</summary>
    public static Func<T> Constant<T>(T x) => () => x;
}
