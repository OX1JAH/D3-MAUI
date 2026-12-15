// Port of d3-scale-chromatic/src/sequential-multi/sinebow.js
namespace D3Net;

internal static class ScaleChromaticSinebow
{
    // var c = rgb(),
    //     pi_1_3 = Math.PI / 3,
    //     pi_2_3 = Math.PI * 2 / 3;
    // JS reuses one module-level color object. Here each call uses its own (same values: r, g and b are all
    // overwritten and the opacity stays 1), so the interpolator is thread-safe; the difference is unobservable.
    private const double pi_1_3 = Math.PI / 3, pi_2_3 = Math.PI * 2 / 3;

    // export default function(t) {
    //   var x;
    //   t = (0.5 - t) * Math.PI;
    //   c.r = 255 * (x = Math.sin(t)) * x;
    //   c.g = 255 * (x = Math.sin(t + pi_1_3)) * x;
    //   c.b = 255 * (x = Math.sin(t + pi_2_3)) * x;
    //   return c + "";
    // }
    internal static string Sinebow(double t)
    {
        var c = new D3Net.Rgb(double.NaN, double.NaN, double.NaN, 1); // rgb()
        double x;
        t = (0.5 - t) * Math.PI;
        c.R = 255 * (x = Js.Sin(t)) * x;
        c.G = 255 * (x = Js.Sin(t + pi_1_3)) * x;
        c.B = 255 * (x = Js.Sin(t + pi_2_3)) * x;
        return c + "";
    }

    internal static readonly Func<double, string> Interpolator = Sinebow;
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from the “sinebow” color scheme by Jim Bumgardner and Charlie Loyd.</summary>
    public static Func<double, string> InterpolateSinebow => ScaleChromaticSinebow.Interpolator;
}
