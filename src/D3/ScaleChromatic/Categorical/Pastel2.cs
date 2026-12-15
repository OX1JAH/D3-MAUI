// Port of d3-scale-chromatic/src/categorical/Pastel2.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticPastel2
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "b3e2cdfdcdaccbd5e8f4cae4e6f5c9fff2aef1e2cccccccc");
}

public static partial class D3
{
    /// <summary>An array of eight categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemePastel2 => ScaleChromaticPastel2.Scheme;
}
