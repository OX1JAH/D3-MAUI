// Port of d3-format/src/precisionRound.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a suggested decimal precision for format types that round to significant digits given the specified
    /// numeric step and max values. The step represents the minimum absolute difference between values that will be
    /// formatted, and the max represents the largest absolute value that will be formatted.
    /// </summary>
    public static double PrecisionRound(double step, double max)
    {
        step = Math.Abs(step);
        max = Math.Abs(max) - step;
        return Js.Max(0, FormatExponent.Invoke(max) - FormatExponent.Invoke(step)) + 1;
    }
}
