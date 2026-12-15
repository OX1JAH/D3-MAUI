// Port of d3-scale-chromatic/src/rampClosed.js
// Note: no file of d3-scale-chromatic 3.1.1 imports rampClosed.js and index.js does not export it; it is ported for
// completeness (internal).
namespace D3Net;

internal static class ScaleChromaticRampClosed
{
    // export default function(range) {
    //   var s = scaleSequential(interpolateRgbBasisClosed(colors(range))).clamp(true);
    //   delete s.clamp;
    //   return s;
    // }
    // C# cannot delete a method from an object: the returned scale still has Clamp(). Callers must not change it
    // (JS: s.clamp is undefined, so calling it would throw).
    internal static ScaleSequential<string> RampClosed(string range)
    {
        var s = D3.ScaleSequential(D3.InterpolateRgbBasisClosed(ScaleChromaticColors.Colors(range))).Clamp(true);
        return s;
    }
}
