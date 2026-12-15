// Port of d3-geo/test/path/centroid-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoPathCentroidTest
{
    private static readonly GeoProjection Equirectangular = D3.GeoEquirectangular()
        .Scale(900 / Math.PI)
        .Precision(0);

    private static double[] TestCentroid(IGeoStreamTransform? projection, string json) =>
        D3.GeoPath()
            .Projection(projection)
            .Centroid(GeoJson.Parse(json));

    // it("geoPath.centroid(…) of a point")
    [Fact]
    public void GeoPathCentroidOfAPoint()
    {
        Assert.Equal([480, 250], TestCentroid(Equirectangular, """{"type": "Point", "coordinates": [0, 0]}"""));
    }

    // it("geoPath.centroid(…) of an empty multipoint")
    [Fact]
    public void GeoPathCentroidOfAnEmptyMultipoint()
    {
        Assert.True(TestCentroid(Equirectangular, """{"type": "MultiPoint", "coordinates": []}""").All(double.IsNaN));
    }

    // it("geoPath.centroid(…) of a singleton multipoint")
    [Fact]
    public void GeoPathCentroidOfASingletonMultipoint()
    {
        Assert.Equal([480, 250], TestCentroid(Equirectangular, """{"type": "MultiPoint", "coordinates": [[0, 0]]}"""));
    }

    // it("geoPath.centroid(…) of a multipoint with two points")
    [Fact]
    public void GeoPathCentroidOfAMultipointWithTwoPoints()
    {
        Assert.Equal([-10, 57.5], TestCentroid(Equirectangular, """{"type": "MultiPoint", "coordinates": [[-122, 37], [-74, 40]]}"""));
    }

    // it("geoPath.centroid(…) of an empty linestring")
    [Fact]
    public void GeoPathCentroidOfAnEmptyLinestring()
    {
        Assert.True(TestCentroid(Equirectangular, """{"type": "LineString", "coordinates": []}""").All(double.IsNaN));
    }

    // it("geoPath.centroid(…) of a linestring with two points")
    [Fact]
    public void GeoPathCentroidOfALinestringWithTwoPoints()
    {
        Assert.Equal([730, 250], TestCentroid(Equirectangular, """{"type": "LineString", "coordinates": [[100, 0], [0, 0]]}"""));
        Assert.Equal([732.5, 250], TestCentroid(Equirectangular, """{"type": "LineString", "coordinates": [[0, 0], [100, 0], [101, 0]]}"""));
    }

    // it("geoPath.centroid(…) of a linestring with two points, one unique")
    [Fact]
    public void GeoPathCentroidOfALinestringWithTwoPointsOneUnique()
    {
        Assert.Equal([-130, 65], TestCentroid(Equirectangular, """{"type": "LineString", "coordinates": [[-122, 37], [-122, 37]]}"""));
        Assert.Equal([110, 50], TestCentroid(Equirectangular, """{"type": "LineString", "coordinates": [[-74, 40], [-74, 40]]}"""));
    }

    // it("geoPath.centroid(…) of a linestring with three points; two unique")
    [Fact]
    public void GeoPathCentroidOfALinestringWithThreePointsTwoUnique()
    {
        Assert.Equal([-10, 57.5], TestCentroid(Equirectangular, """{"type": "LineString", "coordinates": [[-122, 37], [-74, 40], [-74, 40]]}"""));
    }

    // it("geoPath.centroid(…) of a linestring with three points")
    [Fact]
    public void GeoPathCentroidOfALinestringWithThreePoints()
    {
        AssertInDelta(TestCentroid(Equirectangular, """{"type": "LineString", "coordinates": [[-122, 37], [-74, 40], [-100, 0]]}"""), new[] { 17.389135, 103.563545 }, 1e-6);
    }

    // it("geoPath.centroid(…) of a multilinestring")
    [Fact]
    public void GeoPathCentroidOfAMultilinestring()
    {
        Assert.Equal([705, 250], TestCentroid(Equirectangular, """{"type": "MultiLineString", "coordinates": [[[100, 0], [0, 0]], [[-10, 0], [0, 0]]]}"""));
    }

    // it("geoPath.centroid(…) of a single-ring polygon")
    [Fact]
    public void GeoPathCentroidOfASingleRingPolygon()
    {
        Assert.Equal([982.5, 247.5], TestCentroid(Equirectangular, """{"type": "Polygon", "coordinates": [[[100, 0], [100, 1], [101, 1], [101, 0], [100, 0]]]}"""));
    }

    // it("geoPath.centroid(…) of a zero-area polygon")
    [Fact]
    public void GeoPathCentroidOfAZeroAreaPolygon()
    {
        Assert.Equal([490, 250], TestCentroid(Equirectangular, """{"type": "Polygon", "coordinates": [[[1, 0], [2, 0], [3, 0], [1, 0]]]}"""));
    }

    // it("geoPath.centroid(…) of a polygon with two rings, one with zero area")
    [Fact]
    public void GeoPathCentroidOfAPolygonWithTwoRingsOneWithZeroArea()
    {
        Assert.Equal([982.5, 247.5], TestCentroid(Equirectangular, """
            {"type": "Polygon", "coordinates": [
              [[100,   0], [100,   1], [101,   1], [101,   0], [100, 0]],
              [[100.1, 0], [100.2, 0], [100.3, 0], [100.1, 0]
            ]]}
            """));
    }

    // it("geoPath.centroid(…) of a polygon with clockwise exterior and anticlockwise interior")
    [Fact]
    public void GeoPathCentroidOfAPolygonWithClockwiseExteriorAndAnticlockwiseInterior()
    {
        // [[-2, -2], [2, -2], [2, 2], [-2, 2], [-2, -2]].reverse()
        AssertInDelta(TestCentroid(Equirectangular, """
            {"type": "Polygon", "coordinates": [
              [[-2, -2], [-2, 2], [2, 2], [2, -2], [-2, -2]],
              [[ 0, -1], [1, -1], [1, 1], [ 0, 1], [ 0, -1]]
            ]}
            """), new[] { 479.642857, 250 }, 1e-6);
    }

    // it("geoPath.centroid(…) of an empty multipolygon")
    [Fact]
    public void GeoPathCentroidOfAnEmptyMultipolygon()
    {
        Assert.True(TestCentroid(Equirectangular, """{"type": "MultiPolygon", "coordinates": []}""").All(double.IsNaN));
    }

    // it("geoPath.centroid(…) of a singleton multipolygon")
    [Fact]
    public void GeoPathCentroidOfASingletonMultipolygon()
    {
        Assert.Equal([982.5, 247.5], TestCentroid(Equirectangular, """{"type": "MultiPolygon", "coordinates": [[[[100, 0], [100, 1], [101, 1], [101, 0], [100, 0]]]]}"""));
    }

    // it("geoPath.centroid(…) of a multipolygon with two polygons")
    [Fact]
    public void GeoPathCentroidOfAMultipolygonWithTwoPolygons()
    {
        Assert.Equal([732.5, 250], TestCentroid(Equirectangular, """
            {"type": "MultiPolygon", "coordinates": [
              [[[100, 0], [100, 1], [101, 1], [101, 0], [100, 0]]],
              [[[0, 0], [1, 0], [1, -1], [0, -1], [0, 0]]]
            ]}
            """));
    }

    // it("geoPath.centroid(…) of a multipolygon with two polygons, one zero area")
    [Fact]
    public void GeoPathCentroidOfAMultipolygonWithTwoPolygonsOneZeroArea()
    {
        Assert.Equal([982.5, 247.5], TestCentroid(Equirectangular, """
            {"type": "MultiPolygon", "coordinates": [
              [[[100, 0], [100, 1], [101, 1], [101, 0], [100, 0]]],
              [[[0, 0], [1, 0], [2, 0], [0, 0]]]
            ]}
            """));
    }

    // it("geoPath.centroid(…) of a geometry collection with a single point")
    [Fact]
    public void GeoPathCentroidOfAGeometryCollectionWithASinglePoint()
    {
        Assert.Equal([480, 250], TestCentroid(Equirectangular, """{"type": "GeometryCollection", "geometries": [{"type": "Point", "coordinates": [0, 0]}]}"""));
    }

    // it("geoPath.centroid(…) of a geometry collection with a point and a linestring")
    [Fact]
    public void GeoPathCentroidOfAGeometryCollectionWithAPointAndALinestring()
    {
        Assert.Equal([1377.5, 250], TestCentroid(Equirectangular, """
            {"type": "GeometryCollection", "geometries": [
              {"type": "LineString", "coordinates": [[179, 0], [180, 0]]},
              {"type": "Point", "coordinates": [0, 0]}
            ]}
            """));
    }

    // it("geoPath.centroid(…) of a geometry collection with a point, linestring and polygon")
    [Fact]
    public void GeoPathCentroidOfAGeometryCollectionWithAPointLinestringAndPolygon()
    {
        Assert.Equal([-417.5, 247.5], TestCentroid(Equirectangular, """
            {"type": "GeometryCollection", "geometries": [
              {"type": "Polygon", "coordinates": [[[-180, 0], [-180, 1], [-179, 1], [-179, 0], [-180, 0]]]},
              {"type": "LineString", "coordinates": [[179, 0], [180, 0]]},
              {"type": "Point", "coordinates": [0, 0]}
            ]}
            """));
    }

    // it("geoPath.centroid(…) of a feature collection with a point")
    [Fact]
    public void GeoPathCentroidOfAFeatureCollectionWithAPoint()
    {
        Assert.Equal([480, 250], TestCentroid(Equirectangular, """{"type": "FeatureCollection", "features": [{"type": "Feature", "geometry": {"type": "Point", "coordinates": [0, 0]}}]}"""));
    }

    // it("geoPath.centroid(…) of a feature collection with a point and a line string")
    [Fact]
    public void GeoPathCentroidOfAFeatureCollectionWithAPointAndALineString()
    {
        Assert.Equal([1377.5, 250], TestCentroid(Equirectangular, """
            {"type": "FeatureCollection", "features": [
              {"type": "Feature", "geometry": {"type": "LineString", "coordinates": [[179, 0], [180, 0]]}},
              {"type": "Feature", "geometry": {"type": "Point", "coordinates": [0, 0]}}
            ]}
            """));
    }

    // it("geoPath.centroid(…) of a feature collection with a point, line string and polygon")
    [Fact]
    public void GeoPathCentroidOfAFeatureCollectionWithAPointLineStringAndPolygon()
    {
        Assert.Equal([-417.5, 247.5], TestCentroid(Equirectangular, """
            {"type": "FeatureCollection", "features": [
              {"type": "Feature", "geometry": {"type": "Polygon", "coordinates": [[[-180, 0], [-180, 1], [-179, 1], [-179, 0], [-180, 0]]]}},
              {"type": "Feature", "geometry": {"type": "LineString", "coordinates": [[179, 0], [180, 0]]}},
              {"type": "Feature", "geometry": {"type": "Point", "coordinates": [0, 0]}}
            ]}
            """));
    }

    // it("geoPath.centroid(…) of a sphere")
    [Fact]
    public void GeoPathCentroidOfASphere()
    {
        Assert.Equal([480, 250], TestCentroid(Equirectangular, """{"type": "Sphere"}"""));
    }
}
