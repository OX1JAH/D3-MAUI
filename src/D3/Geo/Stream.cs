// Port of d3-geo/src/stream.js
namespace D3Net;

internal static class GeoStreamImpl
{
    private static double At(double[] c, int i) => i < c.Length ? c[i] : double.NaN;

    private static void StreamGeometry(GeoGeometry? geometry, IGeoStream stream)
    {
        switch (geometry)
        {
            case GeoSphere:
                stream.Sphere();
                break;
            case GeoPoint point:
            {
                var o = point.Coordinates;
                stream.Point(At(o, 0), At(o, 1), At(o, 2));
                break;
            }
            case GeoMultiPoint multiPoint:
            {
                var coordinates = multiPoint.Coordinates;
                int i = -1, n = coordinates.Count;
                while (++i < n)
                {
                    var o = coordinates[i];
                    stream.Point(At(o, 0), At(o, 1), At(o, 2));
                }
                break;
            }
            case GeoLineString lineString:
                StreamLine(lineString.Coordinates, stream, 0);
                break;
            case GeoMultiLineString multiLineString:
            {
                var coordinates = multiLineString.Coordinates;
                int i = -1, n = coordinates.Count;
                while (++i < n) StreamLine(coordinates[i], stream, 0);
                break;
            }
            case GeoPolygon polygon:
                StreamPolygon(polygon.Coordinates, stream);
                break;
            case GeoMultiPolygon multiPolygon:
            {
                var coordinates = multiPolygon.Coordinates;
                int i = -1, n = coordinates.Count;
                while (++i < n) StreamPolygon(coordinates[i], stream);
                break;
            }
            case GeoGeometryCollection collection:
            {
                var geometries = collection.Geometries;
                int i = -1, n = geometries.Count;
                while (++i < n) StreamGeometry(geometries[i], stream);
                break;
            }
        }
    }

    private static void StreamLine(List<double[]> coordinates, IGeoStream stream, int closed)
    {
        int i = -1, n = coordinates.Count - closed;
        stream.LineStart();
        while (++i < n)
        {
            var coordinate = coordinates[i];
            stream.Point(At(coordinate, 0), At(coordinate, 1), At(coordinate, 2));
        }
        stream.LineEnd();
    }

    private static void StreamPolygon(List<List<double[]>> coordinates, IGeoStream stream)
    {
        int i = -1, n = coordinates.Count;
        stream.PolygonStart();
        while (++i < n) StreamLine(coordinates[i], stream, 1);
        stream.PolygonEnd();
    }

    internal static void Stream(GeoObject? @object, IGeoStream stream)
    {
        switch (@object)
        {
            case GeoFeature feature:
                StreamGeometry(feature.Geometry, stream);
                break;
            case GeoFeatureCollection collection:
            {
                var features = collection.Features;
                int i = -1, n = features.Count;
                while (++i < n) StreamGeometry(features[i].Geometry, stream);
                break;
            }
            default:
                StreamGeometry(@object as GeoGeometry, stream);
                break;
        }
    }
}

public static partial class D3
{
    /// <summary>
    /// Streams the specified GeoJSON object to the specified projection stream. While both features and geometry
    /// objects are supported as input, the stream interface only describes the geometry, and thus additional feature
    /// properties are not visible to streams. Null geometries and objects of unknown type are ignored.
    /// </summary>
    public static void GeoStream(GeoObject? @object, IGeoStream stream) => GeoStreamImpl.Stream(@object, stream);
}
