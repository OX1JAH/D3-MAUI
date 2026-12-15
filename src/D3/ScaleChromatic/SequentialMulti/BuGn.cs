// Port of d3-scale-chromatic/src/sequential-multi/BuGn.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticBuGn
{
    // export var scheme = new Array(3).concat(…).map(colors);
    internal static readonly IReadOnlyList<IReadOnlyList<string>?> Scheme = ScaleChromaticColors.Scheme(3,
        "e5f5f999d8c92ca25f",
        "edf8fbb2e2e266c2a4238b45",
        "edf8fbb2e2e266c2a42ca25f006d2c",
        "edf8fbccece699d8c966c2a42ca25f006d2c",
        "edf8fbccece699d8c966c2a441ae76238b45005824",
        "f7fcfde5f5f9ccece699d8c966c2a441ae76238b45005824",
        "f7fcfde5f5f9ccece699d8c966c2a441ae76238b45006d2c00441b");

    // export default ramp(scheme);
    internal static readonly Func<double, string> Interpolator = ScaleChromaticRamp.Ramp(Scheme);
}

public static partial class D3
{
    /// <summary>Given a number t in the range [0,1], returns the corresponding color from the “BuGn” sequential color scheme represented as an RGB string.</summary>
    public static Func<double, string> InterpolateBuGn => ScaleChromaticBuGn.Interpolator;

    /// <summary>The “BuGn” discrete sequential color scheme of size k in 3–9.
    /// <c>SchemeBuGn[k]</c> is the sequential scheme of <c>k</c> colors; entries 0–2 are <c>null</c>
    /// (the holes of the JS array <c>new Array(3).concat(…)</c>).</summary>
    public static IReadOnlyList<IReadOnlyList<string>?> SchemeBuGn => ScaleChromaticBuGn.Scheme;
}
