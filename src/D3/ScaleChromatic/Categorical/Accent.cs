// Port of d3-scale-chromatic/src/categorical/Accent.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticAccent
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "7fc97fbeaed4fdc086ffff99386cb0f0027fbf5b17666666");
}

public static partial class D3
{
    /// <summary>An array of eight categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemeAccent => ScaleChromaticAccent.Scheme;
}
