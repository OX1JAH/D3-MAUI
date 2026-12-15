// Port of d3-scale-chromatic/src/categorical/Tableau10.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticTableau10
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "4e79a7f28e2ce1575976b7b259a14fedc949af7aa1ff9da79c755fbab0ab");
}

public static partial class D3
{
    /// <summary>An array of ten categorical colors authored by Tableau as part of Tableau 10 represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemeTableau10 => ScaleChromaticTableau10.Scheme;
}
