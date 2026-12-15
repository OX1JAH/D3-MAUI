// Port of d3-geo/test/length-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoLengthTest
{
    private static double L(string json) => D3.GeoLength(GeoJson.Parse(json));

    // it("geoLength(Point) returns zero")
    [Fact]
    public void GeoLengthPointReturnsZero() =>
        AssertInDelta(L("""{"type": "Point", "coordinates": [0, 0]}"""), 0, 1e-6);

    // it("geoLength(MultiPoint) returns zero")
    [Fact]
    public void GeoLengthMultiPointReturnsZero() =>
        AssertInDelta(L("""{"type": "MultiPoint", "coordinates": [[0, 1], [2, 3]]}"""), 0, 1e-6);

    // it("geoLength(LineString) returns the sum of its great-arc segments")
    [Fact]
    public void GeoLengthLineStringReturnsTheSumOfItsGreatArcSegments()
    {
        AssertInDelta(L("""{"type": "LineString", "coordinates": [[-45, 0], [45, 0]]}"""), Math.PI / 2, 1e-6);
        AssertInDelta(L("""{"type": "LineString", "coordinates": [[-45, 0], [-30, 0], [-15, 0], [0, 0]]}"""), Math.PI / 4, 1e-6);
    }

    // it("geoLength(MultiLineString) returns the sum of its great-arc segments")
    [Fact]
    public void GeoLengthMultiLineStringReturnsTheSumOfItsGreatArcSegments() =>
        AssertInDelta(L("""{"type": "MultiLineString", "coordinates": [[[-45, 0], [-30, 0]], [[-15, 0], [0, 0]]]}"""), Math.PI / 6, 1e-6);

    // it("geoLength(Polygon) returns the length of its perimeter")
    [Fact]
    public void GeoLengthPolygonReturnsTheLengthOfItsPerimeter() =>
        AssertInDelta(L("""{"type": "Polygon", "coordinates": [[[0, 0], [3, 0], [3, 3], [0, 3], [0, 0]]]}"""), 0.157008, 1e-6);

    // it("geoLength(Polygon) returns the length of its perimeter, including holes")
    [Fact]
    public void GeoLengthPolygonReturnsTheLengthOfItsPerimeterIncludingHoles() =>
        AssertInDelta(L("""{"type": "Polygon", "coordinates": [[[0, 0], [3, 0], [3, 3], [0, 3], [0, 0]], [[1, 1], [2, 1], [2, 2], [1, 2], [1, 1]]]}"""), 0.209354, 1e-6);

    // it("geoLength(MultiPolygon) returns the summed length of the perimeters")
    [Fact]
    public void GeoLengthMultiPolygonReturnsTheSummedLengthOfThePerimeters()
    {
        AssertInDelta(L("""{"type": "MultiPolygon", "coordinates": [[[[0, 0], [3, 0], [3, 3], [0, 3], [0, 0]]]]}"""), 0.157008, 1e-6);
        AssertInDelta(L("""{"type": "MultiPolygon", "coordinates": [[[[0, 0], [3, 0], [3, 3], [0, 3], [0, 0]]], [[[1, 1], [2, 1], [2, 2], [1, 2], [1, 1]]]]}"""), 0.209354, 1e-6);
    }

    // it("geoLength(FeatureCollection) returns the sum of its features’ lengths")
    [Fact]
    public void GeoLengthFeatureCollectionReturnsTheSumOfItsFeaturesLengths() =>
        AssertInDelta(L("""
            {"type": "FeatureCollection", "features": [
              {"type": "Feature", "geometry": {"type": "LineString", "coordinates": [[-45, 0], [0, 0]]}},
              {"type": "Feature", "geometry": {"type": "LineString", "coordinates": [[0, 0], [45, 0]]}}
            ]}
            """), Math.PI / 2, 1e-6);

    // it("geoLength(GeometryCollection) returns the sum of its geometries’ lengths")
    [Fact]
    public void GeoLengthGeometryCollectionReturnsTheSumOfItsGeometriesLengths() =>
        AssertInDelta(L("""
            {"type": "GeometryCollection", "geometries": [
              {"type": "GeometryCollection", "geometries": [{"type": "LineString", "coordinates": [[-45, 0], [0, 0]]}]},
              {"type": "LineString", "coordinates": [[0, 0], [45, 0]]}
            ]}
            """), Math.PI / 2, 1e-6);
}
