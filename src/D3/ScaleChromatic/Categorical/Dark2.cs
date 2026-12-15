// Port of d3-scale-chromatic/src/categorical/Dark2.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticDark2
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "1b9e77d95f027570b3e7298a66a61ee6ab02a6761d666666");
}

public static partial class D3
{
    /// <summary>An array of eight categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemeDark2 => ScaleChromaticDark2.Scheme;
}
