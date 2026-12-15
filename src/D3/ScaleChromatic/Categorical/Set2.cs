// Port of d3-scale-chromatic/src/categorical/Set2.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticSet2
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "66c2a5fc8d628da0cbe78ac3a6d854ffd92fe5c494b3b3b3");
}

public static partial class D3
{
    /// <summary>An array of eight categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemeSet2 => ScaleChromaticSet2.Scheme;
}
