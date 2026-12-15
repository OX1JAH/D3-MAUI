// Port of d3-shape/src/constant.js
namespace D3Net;

/// <summary>Internal helpers of d3-shape/src/constant.js: functions that always return the same value.</summary>
internal static class ShapeConstant
{
    // export default function(x) { return function constant() { return x; }; }
    internal static Func<T, int, IReadOnlyList<T>, TResult> Of<T, TResult>(TResult x) => (_, _, _) => x;

    internal static Func<T, int, TResult> Of2<T, TResult>(TResult x) => (_, _) => x;
}
