// Port of d3-geo/src/constant.js
namespace D3Net;

/// <summary><c>constant(x)</c>: returns a function that always returns x.</summary>
internal static class GeoConstant
{
    internal static Func<object?[], T> Constant<T>(T x) => _ => x;
}
