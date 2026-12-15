// Port of d3-format/src/precisionPrefix.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a suggested decimal precision for use with <see cref="FormatPrefix(string, double)"/> given the specified
    /// numeric step and reference value. The step represents the minimum absolute difference between values that will
    /// be formatted, and value determines which SI prefix will be used.
    /// </summary>
    public static double PrecisionPrefix(double step, double value)
    {
        return Js.Max(0, Js.Max(-8, Js.Min(8, Math.Floor(FormatExponent.Invoke(value) / 3))) * 3 - FormatExponent.Invoke(Math.Abs(step)));
    }
}
