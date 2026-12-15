// Port of d3-scale-chromatic/src/diverging/PRGn.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticPRGn
{
    // export var scheme = new Array(3).concat(…).map(colors);
    internal static readonly IReadOnlyList<IReadOnlyList<string>?> Scheme = ScaleChromaticColors.Scheme(3,
        "af8dc3f7f7f77fbf7b",
        "7b3294c2a5cfa6dba0008837",
        "7b3294c2a5cff7f7f7a6dba0008837",
        "762a83af8dc3e7d4e8d9f0d37fbf7b1b7837",
        "762a83af8dc3e7d4e8f7f7f7d9f0d37fbf7b1b7837",
        "762a839970abc2a5cfe7d4e8d9f0d3a6dba05aae611b7837",
        "762a839970abc2a5cfe7d4e8f7f7f7d9f0d3a6dba05aae611b7837",
        "40004b762a839970abc2a5cfe7d4e8d9f0d3a6dba05aae611b783700441b",
        "40004b762a839970abc2a5cfe7d4e8f7f7f7d9f0d3a6dba05aae611b783700441b");

    // export default ramp(scheme);
    internal static readonly Func<double, string> Interpolator = ScaleChromaticRamp.Ramp(Scheme);
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from the “PRGn” diverging color scheme represented as an RGB string.</summary>
    public static Func<double, string> InterpolatePRGn => ScaleChromaticPRGn.Interpolator;

    /// <summary>The “PRGn” discrete diverging color scheme of size k in 3–11.
    /// <c>SchemePRGn[k]</c> is the diverging scheme of <c>k</c> colors; entries 0–2 are <c>null</c>
    /// (the holes of the JS array <c>new Array(3).concat(…)</c>).</summary>
    public static IReadOnlyList<IReadOnlyList<string>?> SchemePRGn => ScaleChromaticPRGn.Scheme;
}
