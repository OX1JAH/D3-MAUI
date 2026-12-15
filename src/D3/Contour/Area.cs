// Port of d3-contour/src/area.js
namespace D3Net;

internal static class ContourArea
{
    /// <summary>Twice the signed area of the given closed ring (positive for the exterior rings contours produce).</summary>
    public static double Area(List<double[]> ring)
    {
        int i = 0, n = ring.Count;
        double area = ring[n - 1][1] * ring[0][0] - ring[n - 1][0] * ring[0][1];
        while (++i < n) area += ring[i - 1][1] * ring[i][0] - ring[i - 1][0] * ring[i][1];
        return area;
    }
}
