// Port of d3-scale-chromatic/src/categorical/Pastel1.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticPastel1
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "fbb4aeb3cde3ccebc5decbe4fed9a6ffffcce5d8bdfddaecf2f2f2");
}

public static partial class D3
{
    /// <summary>An array of nine categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemePastel1 => ScaleChromaticPastel1.Scheme;
}
