// Port of d3-scale/src/number.js
namespace D3Net;

internal static class ScaleNumber
{
    // export default function number(x) {
    //   return +x;
    // }
    public static double Number(object? x) => ScaleValue.ToNumber(x);

    /// <summary><c>number</c> for a value that already is a number.</summary>
    public static double Number(double x) => x;
}
