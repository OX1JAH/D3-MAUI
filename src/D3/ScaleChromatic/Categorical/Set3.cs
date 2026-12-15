// Port of d3-scale-chromatic/src/categorical/Set3.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticSet3
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "8dd3c7ffffb3bebadafb807280b1d3fdb462b3de69fccde5d9d9d9bc80bdccebc5ffed6f");
}

public static partial class D3
{
    /// <summary>An array of twelve categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemeSet3 => ScaleChromaticSet3.Scheme;
}
