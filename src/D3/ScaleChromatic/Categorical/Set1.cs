// Port of d3-scale-chromatic/src/categorical/Set1.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticSet1
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "e41a1c377eb84daf4a984ea3ff7f00ffff33a65628f781bf999999");
}

public static partial class D3
{
    /// <summary>An array of nine categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemeSet1 => ScaleChromaticSet1.Scheme;
}
