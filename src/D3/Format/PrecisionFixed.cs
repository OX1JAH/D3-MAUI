// Port of d3-format/src/precisionFixed.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a suggested decimal precision for fixed point notation given the specified numeric step value. The step
    /// represents the minimum absolute difference between values that will be formatted. (This assumes that the values
    /// to be formatted are also multiples of step.) For example, given the numbers 1, 1.5, and 2, the step should be
    /// 0.5 and the suggested precision is 1. Returns NaN for a step of 0 (as in JS).
    /// </summary>
    public static double PrecisionFixed(double step)
    {
        return Js.Max(0, -FormatExponent.Invoke(Math.Abs(step)));
    }
}
