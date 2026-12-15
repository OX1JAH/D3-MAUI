// Port of d3-geo/src/contains.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoContainsImpl
{
    private static bool ContainsGeometry(GeoGeometry? geometry, double[] point)
    {
        switch (geometry)
        {
            case GeoSphere:
                return true;
            case GeoPoint o:
                return ContainsPoint(o.Coordinates, point);
            case GeoMultiPoint o:
            {
                var coordinates = o.Coordinates;
                int i = -1, n = coordinates.Count;
                while (++i < n) if (ContainsPoint(coordinates[i], point)) return true;
                return false;
            }
            case GeoLineString o:
                return ContainsLine(o.Coordinates, point);
            case GeoMultiLineString o:
            {
                var coordinates = o.Coordinates;
                int i = -1, n = coordinates.Count;
                while (++i < n) if (ContainsLine(coordinates[i], point)) return true;
                return false;
            }
            case GeoPolygon o:
                return ContainsPolygon(o.Coordinates, point);
            case GeoMultiPolygon o:
            {
                var coordinates = o.Coordinates;
                int i = -1, n = coordinates.Count;
                while (++i < n) if (ContainsPolygon(coordinates[i], point)) return true;
                return false;
            }
            case GeoGeometryCollection o:
            {
                var geometries = o.Geometries;
                int i = -1, n = geometries.Count;
                while (++i < n) if (ContainsGeometry(geometries[i], point)) return true;
                return false;
            }
            default:
                return false;
        }
    }

    private static bool ContainsPoint(double[] coordinates, double[] point) => D3.GeoDistance(coordinates, point) == 0;

    private static bool ContainsLine(List<double[]> coordinates, double[] point)
    {
        double ao = double.NaN, bo, ab;
        for (int i = 0, n = coordinates.Count; i < n; i++)
        {
            bo = D3.GeoDistance(coordinates[i], point);
            if (bo == 0) return true;
            if (i > 0)
            {
                ab = D3.GeoDistance(coordinates[i], coordinates[i - 1]);
                if (
                    ab > 0 &&
                    ao <= ab &&
                    bo <= ab &&
                    (ao + bo - ab) * (1 - Js.Pow((ao - bo) / ab, 2)) < Epsilon2 * ab
                )
                    return true;
            }
            ao = bo;
        }
        return false;
    }

    private static bool ContainsPolygon(List<List<double[]>> coordinates, double[] point) =>
        GeoPolygonContains.Contains(coordinates.Select(RingRadians).ToList(), PointRadians(point)) != 0;

    private static List<double[]> RingRadians(List<double[]> ring)
    {
        var r = ring.Select(PointRadians).ToList();
        if (r.Count > 0) r.RemoveAt(r.Count - 1);
        return r;
    }

    private static double[] PointRadians(double[] point) => [point[0] * Radians, point[1] * Radians];

    internal static bool Contains(GeoObject? @object, double[] point)
    {
        switch (@object)
        {
            case GeoFeature feature:
                return ContainsGeometry(feature.Geometry, point);
            case GeoFeatureCollection collection:
            {
                var features = collection.Features;
                int i = -1, n = features.Count;
                while (++i < n) if (ContainsGeometry(features[i].Geometry, point)) return true;
                return false;
            }
            default:
                return ContainsGeometry(@object as GeoGeometry, point);
        }
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns true if and only if the specified GeoJSON object contains the specified point, or false if the object
    /// does not contain the point. The point must be specified as a two-element array [longitude, latitude] in degrees.
    /// For Point and MultiPoint geometries, an exact test is used; for a Sphere, true is always returned; for other
    /// geometries, an epsilon threshold is applied.
    /// </summary>
    public static bool GeoContains(GeoObject? @object, double[] point) => GeoContainsImpl.Contains(@object, point);
}
