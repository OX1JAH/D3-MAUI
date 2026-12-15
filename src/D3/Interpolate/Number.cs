// Port of d3-interpolate/src/number.js
namespace D3Net;

internal static class InterpolateNumberHelpers
{
    public static Func<double, double> Number(double a, double b)
    {
        return t => a * (1 - t) + b * t;
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two numbers a and b: <c>a * (1 - t) + b * t</c>, which gives exactly a at
    /// t = 0 and exactly b at t = 1. (JS <c>d3.interpolateNumber(a, b)</c>.)
    /// </summary>
    public static Func<double, double> InterpolateNumber(double a, double b) => InterpolateNumberHelpers.Number(a, b);

    /// <summary>
    /// JS <c>d3.interpolateNumber(a, b)</c> with runtime-typed ends coerced like JS unary plus (a C# null is JS
    /// undefined, i.e. NaN).
    /// </summary>
    public static Func<double, double> InterpolateNumber(object? a, object? b) =>
        InterpolateNumberHelpers.Number(InterpolateValue.ToNumber(a), InterpolateValue.ToNumber(b));
}
