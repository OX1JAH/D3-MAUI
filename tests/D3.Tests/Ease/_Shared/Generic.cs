// Port of d3-ease/test/generic.js
namespace D3Net.Tests;

/// <summary>Generic easing combinators used by the d3-ease tests to derive Out / InOut variants from an In easing.</summary>
public static class EaseGeneric
{
    /// <summary>t => 1 - easeIn(1 - t).</summary>
    public static Func<double, double> Out(Func<double, double> easeIn)
    {
        return t => 1 - easeIn(1 - t);
    }

    /// <summary>t => (t &lt; 0.5 ? easeIn(t * 2) : (2 - easeIn((1 - t) * 2))) / 2.</summary>
    public static Func<double, double> InOut(Func<double, double> easeIn)
    {
        return t => (t < 0.5 ? easeIn(t * 2) : (2 - easeIn((1 - t) * 2))) / 2;
    }
}

/// <summary>
/// Typed stand-in for a JS <c>{valueOf() { return x; }}</c> object: converts implicitly to double at the call site,
/// the closest C# equivalent of JS's ToNumber coercion of objects.
/// </summary>
public readonly struct EaseValueOf(double value)
{
    /// <summary>The wrapped value.</summary>
    public double Value { get; } = value;

    /// <summary>JS valueOf coercion.</summary>
    public static implicit operator double(EaseValueOf v) => v.Value;
}

/// <summary>Helpers for the d3-ease coercion tests.</summary>
public static class EaseTestHelpers
{
    /// <summary>JS ToNumber of a string (unary +), via Core's <c>Js.ToNumber</c>.</summary>
    public static double Num(string s) => Js.ToNumber(s);
}
