// Port of d3-geo/src/distance.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the great-arc distance in radians between the two points a and b. Each point must be specified as a
    /// two-element array [longitude, latitude] in degrees. This is the spherical equivalent of the length of a
    /// two-point line string.
    /// </summary>
    public static double GeoDistance(double[] a, double[] b)
    {
        // JS reuses a module-level {type: "LineString", coordinates: [a, b]} object; here it is per call.
        var @object = new GeoLineString(new List<double[]> { a, b });
        return GeoLength(@object);
    }
}
