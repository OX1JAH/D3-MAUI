// Port of d3-scale-chromatic/src/sequential-multi/RdPu.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticRdPu
{
    // export var scheme = new Array(3).concat(…).map(colors);
    internal static readonly IReadOnlyList<IReadOnlyList<string>?> Scheme = ScaleChromaticColors.Scheme(3,
        "fde0ddfa9fb5c51b8a",
        "feebe2fbb4b9f768a1ae017e",
        "feebe2fbb4b9f768a1c51b8a7a0177",
        "feebe2fcc5c0fa9fb5f768a1c51b8a7a0177",
        "feebe2fcc5c0fa9fb5f768a1dd3497ae017e7a0177",
        "fff7f3fde0ddfcc5c0fa9fb5f768a1dd3497ae017e7a0177",
        "fff7f3fde0ddfcc5c0fa9fb5f768a1dd3497ae017e7a017749006a");

    // export default ramp(scheme);
    internal static readonly Func<double, string> Interpolator = ScaleChromaticRamp.Ramp(Scheme);
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from the “RdPu” sequential color scheme represented as an RGB string.</summary>
    public static Func<double, string> InterpolateRdPu => ScaleChromaticRdPu.Interpolator;

    /// <summary>The “RdPu” discrete sequential color scheme of size k in 3–9.
    /// <c>SchemeRdPu[k]</c> is the sequential scheme of <c>k</c> colors; entries 0–2 are <c>null</c>
    /// (the holes of the JS array <c>new Array(3).concat(…)</c>).</summary>
    public static IReadOnlyList<IReadOnlyList<string>?> SchemeRdPu => ScaleChromaticRdPu.Scheme;
}
