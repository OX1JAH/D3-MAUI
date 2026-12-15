// Port of d3-scale-chromatic/src/sequential-multi/cividis.js
namespace D3Net;

internal static class ScaleChromaticCividis
{
    // export default function(t) { … }
    internal static string Cividis(double t)
    {
        t = Js.Max(0, Js.Min(1, t));
        return "rgb("
            + Js.NumberToString(Js.Max(0, Js.Min(255, Js.Round(-4.54 - t * (35.34 - t * (2381.73 - t * (6402.7 - t * (7024.72 - t * 2710.57)))))))) + ", "
            + Js.NumberToString(Js.Max(0, Js.Min(255, Js.Round(32.49 + t * (170.73 + t * (52.82 - t * (131.46 - t * (176.58 - t * 67.37)))))))) + ", "
            + Js.NumberToString(Js.Max(0, Js.Min(255, Js.Round(81.24 + t * (442.36 - t * (2482.43 - t * (6167.24 - t * (6614.94 - t * 2475.67))))))))
            + ")";
    }

    internal static readonly Func<double, string> Interpolator = Cividis;
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from the “cividis” color vision deficiency-optimized color scheme designed by Nuñez, Anderton, and Renslow, represented as an RGB string.</summary>
    public static Func<double, string> InterpolateCividis => ScaleChromaticCividis.Interpolator;
}
