// Port of d3-ease/src/bounce.js
namespace D3Net;

/// <summary>Bounce easings (d3-ease/src/bounce.js).</summary>
internal static class BounceEase
{
    private const double b1 = 4.0 / 11,
        b2 = 6.0 / 11,
        b3 = 8.0 / 11,
        b4 = 3.0 / 4,
        b5 = 9.0 / 11,
        b6 = 10.0 / 11,
        b7 = 15.0 / 16,
        b8 = 21.0 / 22,
        b9 = 63.0 / 64,
        b0 = 1 / b1 / b1;

    /// <summary>Bounce easing, like a rubber ball.</summary>
    public static double BounceIn(double t)
    {
        return 1 - BounceOut(1 - t);
    }

    /// <summary>Reverse bounce easing; equivalent to 1 - bounceIn(1 - t).</summary>
    public static double BounceOut(double t)
    {
        return (t = +t) < b1 ? b0 * t * t : t < b3 ? b0 * (t -= b2) * t + b4 : t < b6 ? b0 * (t -= b5) * t + b7 : b0 * (t -= b8) * t + b9;
    }

    /// <summary>Symmetric bounce easing.</summary>
    public static double BounceInOut(double t)
    {
        return ((t *= 2) <= 1 ? 1 - BounceOut(1 - t) : BounceOut(t - 1) + 1) / 2;
    }
}
