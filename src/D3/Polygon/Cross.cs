// Port of d3-polygon/src/cross.js
namespace D3Net;

/// <summary>Internal cross product helper of d3-polygon (d3-polygon/src/cross.js).</summary>
internal static class PolygonCross
{
    /// <summary>
    /// Returns the 2D cross product of AB and AC vectors, i.e., the z-component of
    /// the 3D cross product in a quadrant I Cartesian coordinate system (+x is
    /// right, +y is up). Returns a positive value if ABC is counter-clockwise,
    /// negative if clockwise, and zero if the points are collinear.
    /// </summary>
    public static double Cross(double[] a, double[] b, double[] c)
    {
        return (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);
    }
}
