// Port of d3-scale-chromatic/src/sequential-multi/turbo.js
namespace D3Net;

internal static class ScaleChromaticTurbo
{
    // export default function(t) { … }
    internal static string Turbo(double t)
    {
        t = Js.Max(0, Js.Min(1, t));
        return "rgb("
            + Js.NumberToString(Js.Max(0, Js.Min(255, Js.Round(34.61 + t * (1172.33 - t * (10793.56 - t * (33300.12 - t * (38394.49 - t * 14825.05)))))))) + ", "
            + Js.NumberToString(Js.Max(0, Js.Min(255, Js.Round(23.31 + t * (557.33 + t * (1225.33 - t * (3574.96 - t * (1073.77 + t * 707.56)))))))) + ", "
            + Js.NumberToString(Js.Max(0, Js.Min(255, Js.Round(27.2 + t * (3211.1 - t * (15327.97 - t * (27814 - t * (22569.18 - t * 6838.66))))))))
            + ")";
    }

    internal static readonly Func<double, string> Interpolator = Turbo;
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from the “turbo” color scheme by Anton Mikhailov.</summary>
    public static Func<double, string> InterpolateTurbo => ScaleChromaticTurbo.Interpolator;
}
