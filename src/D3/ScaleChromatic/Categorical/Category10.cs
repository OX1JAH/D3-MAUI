// Port of d3-scale-chromatic/src/categorical/category10.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticCategory10
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "1f77b4ff7f0e2ca02cd627289467bd8c564be377c27f7f7fbcbd2217becf");
}

public static partial class D3
{
    /// <summary>An array of ten categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemeCategory10 => ScaleChromaticCategory10.Scheme;
}
