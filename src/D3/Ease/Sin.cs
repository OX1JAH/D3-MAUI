// Port of d3-ease/src/sin.js
namespace D3Net;

/// <summary>Sinusoidal easings (d3-ease/src/sin.js).</summary>
internal static class SinEase
{
    private const double pi = Math.PI,
        halfPi = pi / 2;

    /// <summary>Sinusoidal easing; returns sin(t).</summary>
    public static double SinIn(double t)
    {
        return (+t == 1) ? 1 : 1 - Js.Cos(t * halfPi);
    }

    /// <summary>Reverse sinusoidal easing; equivalent to 1 - sinIn(1 - t).</summary>
    public static double SinOut(double t)
    {
        return Js.Sin(t * halfPi);
    }

    /// <summary>Symmetric sinusoidal easing.</summary>
    public static double SinInOut(double t)
    {
        return (1 - Js.Cos(pi * t)) / 2;
    }
}
