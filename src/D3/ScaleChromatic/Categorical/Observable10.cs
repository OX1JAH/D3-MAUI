// Port of d3-scale-chromatic/src/categorical/observable10.js
// The color data is copied from the JS source by .work/ScaleChromatic/gen-src.mjs (not retyped).
namespace D3Net;

internal static class ScaleChromaticObservable10
{
    // export default colors("…");
    internal static readonly IReadOnlyList<string> Scheme = ScaleChromaticColors.Colors(
        "4269d0efb118ff725c6cc5b03ca951ff8ab7a463f297bbf59c6b4e9498a0");
}

public static partial class D3
{
    /// <summary>An array of ten categorical colors represented as RGB hexadecimal strings.</summary>
    public static IReadOnlyList<string> SchemeObservable10 => ScaleChromaticObservable10.Scheme;
}
