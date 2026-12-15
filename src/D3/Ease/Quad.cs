// Port of d3-ease/src/quad.js
namespace D3Net;

/// <summary>Quadratic easings (d3-ease/src/quad.js).</summary>
internal static class QuadEase
{
    /// <summary>Quadratic easing; equivalent to polyIn.exponent(2).</summary>
    public static double QuadIn(double t)
    {
        return t * t;
    }

    /// <summary>Reverse quadratic easing; equivalent to 1 - quadIn(1 - t).</summary>
    public static double QuadOut(double t)
    {
        return t * (2 - t);
    }

    /// <summary>Symmetric quadratic easing.</summary>
    public static double QuadInOut(double t)
    {
        return ((t *= 2) <= 1 ? t * t : --t * (2 - t) + 1) / 2;
    }
}
