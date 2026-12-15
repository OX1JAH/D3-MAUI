// Port of d3-scale-chromatic/src/diverging/RdBu.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticRdBu
{
    // export var scheme = new Array(3).concat(…).map(colors);
    internal static readonly IReadOnlyList<IReadOnlyList<string>?> Scheme = ScaleChromaticColors.Scheme(3,
        "ef8a62f7f7f767a9cf",
        "ca0020f4a58292c5de0571b0",
        "ca0020f4a582f7f7f792c5de0571b0",
        "b2182bef8a62fddbc7d1e5f067a9cf2166ac",
        "b2182bef8a62fddbc7f7f7f7d1e5f067a9cf2166ac",
        "b2182bd6604df4a582fddbc7d1e5f092c5de4393c32166ac",
        "b2182bd6604df4a582fddbc7f7f7f7d1e5f092c5de4393c32166ac",
        "67001fb2182bd6604df4a582fddbc7d1e5f092c5de4393c32166ac053061",
        "67001fb2182bd6604df4a582fddbc7f7f7f7d1e5f092c5de4393c32166ac053061");

    // export default ramp(scheme);
    internal static readonly Func<double, string> Interpolator = ScaleChromaticRamp.Ramp(Scheme);
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from the “RdBu” diverging color scheme represented as an RGB string.</summary>
    public static Func<double, string> InterpolateRdBu => ScaleChromaticRdBu.Interpolator;

    /// <summary>The “RdBu” discrete diverging color scheme of size k in 3–11.
    /// <c>SchemeRdBu[k]</c> is the diverging scheme of <c>k</c> colors; entries 0–2 are <c>null</c>
    /// (the holes of the JS array <c>new Array(3).concat(…)</c>).</summary>
    public static IReadOnlyList<IReadOnlyList<string>?> SchemeRdBu => ScaleChromaticRdBu.Scheme;
}
