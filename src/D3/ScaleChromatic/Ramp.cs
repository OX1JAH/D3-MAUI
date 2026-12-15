// Port of d3-scale-chromatic/src/ramp.js
namespace D3Net;

internal static class ScaleChromaticRamp
{
    // export default scheme => interpolateRgbBasis(scheme[scheme.length - 1]);
    internal static Func<double, string> Ramp(IReadOnlyList<IReadOnlyList<string>?> scheme) =>
        D3.InterpolateRgbBasis(scheme[scheme.Count - 1]!);
}
