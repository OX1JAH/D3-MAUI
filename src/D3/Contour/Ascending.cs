// Port of d3-contour/src/ascending.js
namespace D3Net;

internal static class ContourAscending
{
    /// <summary>The numeric comparator <c>(a, b) => a - b</c>.</summary>
    public static double Ascending(double a, double b)
    {
        return a - b;
    }
}
