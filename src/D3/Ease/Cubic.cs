// Port of d3-ease/src/cubic.js
namespace D3Net;

/// <summary>Cubic easings (d3-ease/src/cubic.js).</summary>
internal static class CubicEase
{
    /// <summary>Cubic easing; equivalent to polyIn.exponent(3).</summary>
    public static double CubicIn(double t)
    {
        return t * t * t;
    }

    /// <summary>Reverse cubic easing; equivalent to 1 - cubicIn(1 - t).</summary>
    public static double CubicOut(double t)
    {
        return --t * t * t + 1;
    }

    /// <summary>Symmetric cubic easing.</summary>
    public static double CubicInOut(double t)
    {
        return ((t *= 2) <= 1 ? t * t * t : (t -= 2) * t * t + 2) / 2;
    }
}
