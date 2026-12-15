// Port of d3-scale-chromatic/src/sequential-multi/rainbow.js
namespace D3Net;

internal static class ScaleChromaticRainbow
{
    // export var warm = interpolateCubehelixLong(cubehelix(-100, 0.75, 0.35), cubehelix(80, 1.50, 0.8));
    internal static readonly Func<double, string> Warm =
        D3.InterpolateCubehelixLong(D3.Cubehelix(-100, 0.75, 0.35), D3.Cubehelix(80, 1.50, 0.8));

    // export var cool = interpolateCubehelixLong(cubehelix(260, 0.75, 0.35), cubehelix(80, 1.50, 0.8));
    internal static readonly Func<double, string> Cool =
        D3.InterpolateCubehelixLong(D3.Cubehelix(260, 0.75, 0.35), D3.Cubehelix(80, 1.50, 0.8));

    // var c = cubehelix();
    // JS reuses one module-level color object. Here each call uses its own (same values: h, s and l are all
    // overwritten and the opacity stays 1), so the interpolator is thread-safe; the difference is unobservable.
    //
    // export default function(t) {
    //   if (t < 0 || t > 1) t -= Math.floor(t);
    //   var ts = Math.abs(t - 0.5);
    //   c.h = 360 * t - 100;
    //   c.s = 1.5 - 1.5 * ts;
    //   c.l = 0.8 - 0.9 * ts;
    //   return c + "";
    // }
    internal static string Rainbow(double t)
    {
        var c = new D3Net.Cubehelix(double.NaN, double.NaN, double.NaN, 1); // cubehelix()
        if (t < 0 || t > 1) t -= Math.Floor(t);
        var ts = Math.Abs(t - 0.5);
        c.H = 360 * t - 100;
        c.S = 1.5 - 1.5 * ts;
        c.L = 0.8 - 0.9 * ts;
        return c + "";
    }

    internal static readonly Func<double, string> Interpolator = Rainbow;
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from d3.interpolateWarm scale from [0.0, 0.5] followed by the d3.interpolateCool scale from [0.5, 1.0], thus implementing the cyclical less-angry rainbow color scheme.</summary>
    public static Func<double, string> InterpolateRainbow => ScaleChromaticRainbow.Interpolator;

    /// <summary>Given a number t in the range [0,1], returns the corresponding color from a 180° rotation of Niccoli’s perceptual rainbow, represented as an RGB string.</summary>
    public static Func<double, string> InterpolateWarm => ScaleChromaticRainbow.Warm;

    /// <summary>Given a number t in the range [0,1], returns the corresponding color from Niccoli’s perceptual rainbow, represented as an RGB string.</summary>
    public static Func<double, string> InterpolateCool => ScaleChromaticRainbow.Cool;
}
