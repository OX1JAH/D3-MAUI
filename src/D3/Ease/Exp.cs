// Port of d3-ease/src/exp.js
namespace D3Net;

/// <summary>Exponential easings (d3-ease/src/exp.js).</summary>
internal static class ExpEase
{
    /// <summary>Exponential easing; raises 2 to the exponent 10 * (t - 1).</summary>
    public static double ExpIn(double t)
    {
        return EaseMath.Tpmt(1 - +t);
    }

    /// <summary>Reverse exponential easing; equivalent to 1 - expIn(1 - t).</summary>
    public static double ExpOut(double t)
    {
        return 1 - EaseMath.Tpmt(t);
    }

    /// <summary>Symmetric exponential easing.</summary>
    public static double ExpInOut(double t)
    {
        return ((t *= 2) <= 1 ? EaseMath.Tpmt(1 - t) : 2 - EaseMath.Tpmt(t - 1)) / 2;
    }
}
