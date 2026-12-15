// Port of d3-chord/src/constant.js
namespace D3Net;

/// <summary>d3-chord's <c>constant(x)</c>: a function that ignores its arguments and returns <c>x</c>.</summary>
internal static class ChordConstant
{
    /// <summary>JS <c>constant(x)</c> for accessors of the form <c>(d, i) =&gt; x</c>.</summary>
    public static Func<T, int, double> Of<T>(double x) => (_, _) => x;
}
