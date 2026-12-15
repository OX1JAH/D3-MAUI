// Port of d3-contour/src/noop.js
namespace D3Net;

internal static class ContourNoop
{
    /// <summary>The no-op smoothing function (used when <c>contours.smooth(false)</c>).</summary>
    public static void Noop(List<double[]> ring, ContourValues values, double value)
    {
    }
}
