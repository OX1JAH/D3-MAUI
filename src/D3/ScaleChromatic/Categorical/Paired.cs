// Port of d3-scale-chromatic/src/categorical/Paired.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticPaired
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "a6cee31f78b4b2df8a33a02cfb9a99e31a1cfdbf6fff7f00cab2d66a3d9affff99b15928");
}

public static partial class D3
{
    /// <summary>An array of twelve categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemePaired => ScaleChromaticPaired.Scheme;
}
