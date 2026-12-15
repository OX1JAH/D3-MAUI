// Port of d3-scale-chromatic/src/sequential-single/Purples.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticPurples
{
    // export var scheme = new Array(3).concat(…).map(colors);
    internal static readonly IReadOnlyList<IReadOnlyList<string>?> Scheme = ScaleChromaticColors.Scheme(3,
        "efedf5bcbddc756bb1",
        "f2f0f7cbc9e29e9ac86a51a3",
        "f2f0f7cbc9e29e9ac8756bb154278f",
        "f2f0f7dadaebbcbddc9e9ac8756bb154278f",
        "f2f0f7dadaebbcbddc9e9ac8807dba6a51a34a1486",
        "fcfbfdefedf5dadaebbcbddc9e9ac8807dba6a51a34a1486",
        "fcfbfdefedf5dadaebbcbddc9e9ac8807dba6a51a354278f3f007d");

    // export default ramp(scheme);
    internal static readonly Func<double, string> Interpolator = ScaleChromaticRamp.Ramp(Scheme);
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from the “Purples” sequential color scheme represented as an RGB string.</summary>
    public static Func<double, string> InterpolatePurples => ScaleChromaticPurples.Interpolator;

    /// <summary>The “Purples” discrete sequential color scheme of size k in 3–9.
    /// <c>SchemePurples[k]</c> is the sequential scheme of <c>k</c> colors; entries 0–2 are <c>null</c>
    /// (the holes of the JS array <c>new Array(3).concat(…)</c>).</summary>
    public static IReadOnlyList<IReadOnlyList<string>?> SchemePurples => ScaleChromaticPurples.Scheme;
}
