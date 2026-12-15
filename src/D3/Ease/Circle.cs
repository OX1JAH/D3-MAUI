// Port of d3-ease/src/circle.js
namespace D3Net;

/// <summary>Circular easings (d3-ease/src/circle.js).</summary>
internal static class CircleEase
{
    /// <summary>Circular easing.</summary>
    public static double CircleIn(double t)
    {
        return 1 - Math.Sqrt(1 - t * t);
    }

    /// <summary>Reverse circular easing; equivalent to 1 - circleIn(1 - t).</summary>
    public static double CircleOut(double t)
    {
        return Math.Sqrt(1 - --t * t);
    }

    /// <summary>Symmetric circular easing.</summary>
    public static double CircleInOut(double t)
    {
        return ((t *= 2) <= 1 ? 1 - Math.Sqrt(1 - t * t) : Math.Sqrt(1 - (t -= 2) * t) + 1) / 2;
    }
}
