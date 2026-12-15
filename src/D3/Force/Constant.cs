// Port of d3-force/src/constant.js
namespace D3Net;

internal static class ForceConstant
{
    /// <summary>JS <c>constant(x)</c>: an accessor that ignores its arguments and returns x.</summary>
    public static Func<T, int, IReadOnlyList<T>, double> Of<T>(double x)
    {
        return (d, i, data) => x;
    }
}
