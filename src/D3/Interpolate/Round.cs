// Port of d3-interpolate/src/round.js
namespace D3Net;

internal static class InterpolateRoundHelpers
{
    public static Func<double, double> Round(double a, double b)
    {
        return t => Js.Round(a * (1 - t) + b * t);
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two numbers a and b like <see cref="InterpolateNumber(double, double)"/>,
    /// but rounding the result to the nearest integer with JS <c>Math.round</c> (halves toward +∞).
    /// (JS <c>d3.interpolateRound(a, b)</c>.)
    /// </summary>
    public static Func<double, double> InterpolateRound(double a, double b) => InterpolateRoundHelpers.Round(a, b);

    /// <summary>
    /// JS <c>d3.interpolateRound(a, b)</c> with runtime-typed ends coerced like JS unary plus (a C# null is JS
    /// undefined, i.e. NaN).
    /// </summary>
    public static Func<double, double> InterpolateRound(object? a, object? b) =>
        InterpolateRoundHelpers.Round(InterpolateValue.ToNumber(a), InterpolateValue.ToNumber(b));
}
