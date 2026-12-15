// Port of d3-interpolate/src/constant.js
namespace D3Net;

/// <summary>constant.js: <c>x => () => x</c>, an interpolator that ignores t.</summary>
internal static class InterpolateConstant
{
    public static Func<double, T> Constant<T>(T x) => _ => x;
}
