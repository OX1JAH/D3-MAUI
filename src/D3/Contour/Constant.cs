// Port of d3-contour/src/constant.js
namespace D3Net;

internal static class ContourConstant
{
    /// <summary>Returns a function of one argument that always returns x.</summary>
    public static Func<TArg, T> Constant<TArg, T>(T x) => _ => x;
}
