// Port of d3-geo/test/bounds-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoBoundsTest
{
    private static double[][] B(string json) => D3.GeoBounds(GeoJson.Parse(json));

    private static void AssertAllNaN(double[][] b)
    {
        Assert.True(double.IsNaN(b[0][0]));
        Assert.True(double.IsNaN(b[0][1]));
        Assert.True(double.IsNaN(b[1][0]));
        Assert.True(double.IsNaN(b[1][1]));
    }

    // it("bounds: Feature")
    [Fact]
    public void BoundsFeature() =>
        Assert.Equal([[-123, 38], [-122, 39]], B("""{"type": "Feature", "geometry": {"type": "MultiPoint", "coordinates": [[-123, 39], [-122, 38]]}}"""));

    // it("bounds: FeatureCollection")
    [Fact]
    public void BoundsFeatureCollection() =>
        Assert.Equal([[-123, 38], [-122, 39]], B("""
            {"type": "FeatureCollection", "features": [
              {"type": "Feature", "geometry": {"type": "Point", "coordinates": [-123, 39]}},
              {"type": "Feature", "geometry": {"type": "Point", "coordinates": [-122, 38]}}
            ]}
            """));

    // it("bounds: GeometryCollection")
    [Fact]
    public void BoundsGeometryCollection() =>
        Assert.Equal([[-123, 38], [-122, 39]], B("""
            {"type": "GeometryCollection", "geometries": [
              {"type": "Point", "coordinates": [-123, 39]},
              {"type": "Point", "coordinates": [-122, 38]}
            ]}
            """));

    // it("bounds: LineString - simple")
    [Fact]
    public void BoundsLineStringSimple() =>
        Assert.Equal([[-123, 38], [-122, 39]], B("""{"type": "LineString", "coordinates": [[-123, 39], [-122, 38]]}"""));

    // it("bounds: LineString - symmetry")
    [Fact]
    public void BoundsLineStringSymmetry() =>
        Assert.Equal(
            B("""{"type": "LineString", "coordinates": [[-30, -20], [130, 40]]}"""),
            B("""{"type": "LineString", "coordinates": [[130, 40], [-30, -20]]}""")); // [[-30, -20], [130, 40]].reverse()

    // it("bounds: LineString - containing coincident points")
    [Fact]
    public void BoundsLineStringContainingCoincidentPoints() =>
        Assert.Equal([[-123, 38], [-122, 39]], B("""{"type": "LineString", "coordinates": [[-123, 39], [-122, 38], [-122, 38]]}"""));

    // it("bounds: LineString - meridian")
    [Fact]
    public void BoundsLineStringMeridian() =>
        Assert.Equal([[0, 0], [0, 60]], B("""{"type": "LineString", "coordinates": [[0, 0], [0, 1], [0, 60]]}"""));

    // it("bounds: LineString - equator")
    [Fact]
    public void BoundsLineStringEquator() =>
        Assert.Equal([[0, 0], [60, 0]], B("""{"type": "LineString", "coordinates": [[0, 0], [1, 0], [60, 0]]}"""));

    // it("bounds: LineString - containing an inflection point in the Northern hemisphere")
    [Fact]
    public void BoundsLineStringContainingAnInflectionPointInTheNorthernHemisphere() =>
        AssertInDelta(B("""{"type": "LineString", "coordinates": [[-45, 60], [45, 60]]}"""), new[] { new double[] { -45, 60 }, new[] { 45, 67.792345 } }, 1e-6);

    // it("bounds: LineString - containing an inflection point in the Southern hemisphere")
    [Fact]
    public void BoundsLineStringContainingAnInflectionPointInTheSouthernHemisphere() =>
        AssertInDelta(B("""{"type": "LineString", "coordinates": [[-45, -60], [45, -60]]}"""), new[] { new[] { -45, -67.792345 }, new[] { 45.0, -60 } }, 1e-6);

    // it("bounds: MultiLineString")
    [Fact]
    public void BoundsMultiLineString() =>
        Assert.Equal([[-123, 38], [-122, 39]], B("""{"type": "MultiLineString", "coordinates": [[[-123, 39], [-122, 38]]]}"""));

    // it("bounds: MultiPoint - simple")
    [Fact]
    public void BoundsMultiPointSimple() =>
        Assert.Equal([[-123, 38], [-122, 39]], B("""{"type": "MultiPoint", "coordinates": [[-123, 39], [-122, 38]]}"""));

    // it("bounds: MultiPoint - two points near antimeridian")
    [Fact]
    public void BoundsMultiPointTwoPointsNearAntimeridian() =>
        Assert.Equal([[179, 38], [-179, 39]], B("""{"type": "MultiPoint", "coordinates": [[-179, 39], [179, 38]]}"""));

    // it("bounds: MultiPoint - two points near antimeridian, two points near primary meridian")
    [Fact]
    public void BoundsMultiPointTwoPointsNearAntimeridianTwoPointsNearPrimaryMeridian() =>
        Assert.Equal([[-1, 0], [-179, 39]], B("""{"type": "MultiPoint", "coordinates": [[-179, 39], [179, 38], [-1, 0], [1, 0]]}"""));

    // it("bounds: MultiPoint - two points near primary meridian, two points near antimeridian")
    [Fact]
    public void BoundsMultiPointTwoPointsNearPrimaryMeridianTwoPointsNearAntimeridian() =>
        Assert.Equal([[-1, 0], [-179, 39]], B("""{"type": "MultiPoint", "coordinates": [[-1, 0], [1, 0], [-179, 39], [179, 38]]}"""));

    // it("bounds: MultiPoint - four mixed points near primary meridian and antimeridian")
    [Fact]
    public void BoundsMultiPointFourMixedPointsNearPrimaryMeridianAndAntimeridian() =>
        Assert.Equal([[-1, 0], [-179, 39]], B("""{"type": "MultiPoint", "coordinates": [[-1, 0], [-179, 39], [1, 0], [179, 38]]}"""));

    // it("bounds: MultiPoint - three points near antimeridian")
    [Fact]
    public void BoundsMultiPointThreePointsNearAntimeridian() =>
        Assert.Equal([[178, 37], [-179, 39]], B("""{"type": "MultiPoint", "coordinates": [[178, 38], [179, 39], [-179, 37]]}"""));

    // it("bounds: MultiPoint - various points near antimeridian")
    [Fact]
    public void BoundsMultiPointVariousPointsNearAntimeridian() =>
        Assert.Equal([[178, 38], [-178, 39]], B("""{"type": "MultiPoint", "coordinates": [[-179, 39], [-179, 38], [178, 39], [-178, 38]]}"""));

    // it("bounds: MultiPolygon")
    [Fact]
    public void BoundsMultiPolygon() =>
        AssertInDelta(B("""
            {"type": "MultiPolygon", "coordinates": [
              [[[-123, 39], [-122, 39], [-122, 38], [-123, 39]],
              [[10, 20], [20, 20], [20, 10], [10, 10], [10, 20]]]
            ]}
            """), new[] { new[] { -123.0, 10 }, new[] { 20, 39.001067 } }, 1e-6);

    // it("bounds: Point")
    [Fact]
    public void BoundsPoint() =>
        Assert.Equal([[-123, 39], [-123, 39]], B("""{"type": "Point", "coordinates": [-123, 39]}"""));

    // it("bounds: Polygon - simple")
    [Fact]
    public void BoundsPolygonSimple() =>
        AssertInDelta(B("""{"type": "Polygon", "coordinates": [[[-123, 39], [-122, 39], [-122, 38], [-123, 39]]]}"""),
            new[] { new[] { -123.0, 38 }, new[] { -122, 39.001067 } }, 1e-6);

    // it("bounds: Polygon - larger than a hemisphere, small, counter-clockwise")
    [Fact]
    public void BoundsPolygonLargerThanAHemisphereSmallCounterClockwise() =>
        Assert.Equal([[-180, -90], [180, 90]], B("""{"type": "Polygon", "coordinates": [[[0, 0], [10, 0], [10, 10], [0, 10], [0, 0]]]}"""));

    // it("bounds: Polygon - larger than a hemisphere, large lat-lon rectangle")
    [Fact]
    public void BoundsPolygonLargerThanAHemisphereLargeLatLonRectangle() =>
        AssertInDelta(B("""{"type": "Polygon", "coordinates": [[[-170, 80], [0, 80], [170, 80], [170, -80], [0, -80], [-170, -80], [-170, 80]]]}"""),
            new[] { new double[] { -170, -89.119552 }, new[] { 170, 89.119552 } }, 1e-6);

    // it("bounds: Polygon - larger than a hemisphere, South pole")
    [Fact]
    public void BoundsPolygonLargerThanAHemisphereSouthPole() =>
        AssertInDelta(B("""{"type": "Polygon", "coordinates": [[[10, 80], [170, 80], [-170, 80], [-10, 80], [10, 80]]]}"""),
            new[] { new[] { -180.0, -90 }, new[] { 180, 88.246216 } }, 1e-6);

    // it("bounds: Polygon - larger than a hemisphere, excluding both poles")
    [Fact]
    public void BoundsPolygonLargerThanAHemisphereExcludingBothPoles() =>
        AssertInDelta(B("""{"type": "Polygon", "coordinates": [[[10, 80], [170, 80], [-170, 80], [-10, 80], [-10, 0], [-10, -80], [-170, -80], [170, -80], [10, -80], [10, 0], [10, 80]]]}"""),
            new[] { new double[] { 10, -88.246216 }, new[] { -10, 88.246216 } }, 1e-6);

    // it("bounds: Polygon - South pole")
    [Fact]
    public void BoundsPolygonSouthPole() =>
        Assert.Equal([[-180, -90], [180, -80]], B("""{"type": "Polygon", "coordinates": [[[-60, -80], [60, -80], [180, -80], [-60, -80]]]}"""));

    // it("bounds: Polygon - ring")
    [Fact]
    public void BoundsPolygonRing() =>
        AssertInDelta(B("""
            {"type": "Polygon", "coordinates": [
              [[-60, -80], [60, -80], [180, -80], [-60, -80]],
              [[-60, -89], [180, -89], [60, -89], [-60, -89]]
            ]}
            """), new[] { new double[] { -180, -89.499961 }, new[] { 180.0, -80 } }, 1e-6);

    // it("bounds: Sphere")
    [Fact]
    public void BoundsSphere() =>
        Assert.Equal([[-180, -90], [180, 90]], B("""{"type": "Sphere"}"""));

    // it("bounds: NestedCollection")
    [Fact]
    public void BoundsNestedCollection() =>
        Assert.Equal([[-120, 46], [-119, 47]], B("""
            {"type": "FeatureCollection", "features": [
              {"type": "Feature", "geometry": {"type": "GeometryCollection", "geometries": [
                {"type": "Point", "coordinates": [-120, 47]},
                {"type": "Point", "coordinates": [-119, 46]}
              ]}}
            ]}
            """));

    // it("bounds: null geometries - Feature")
    [Fact]
    public void BoundsNullGeometriesFeature() => AssertAllNaN(B("""{"type": "Feature", "geometry": null}"""));

    // it("bounds: null geometries - MultiPoint")
    [Fact]
    public void BoundsNullGeometriesMultiPoint() => AssertAllNaN(B("""{"type": "MultiPoint", "coordinates": []}"""));

    // it("bounds: null geometries - MultiLineString")
    [Fact]
    public void BoundsNullGeometriesMultiLineString() => AssertAllNaN(B("""{"type": "MultiLineString", "coordinates": []}"""));

    // it("bounds: null geometries - MultiPolygon")
    [Fact]
    public void BoundsNullGeometriesMultiPolygon() => AssertAllNaN(B("""{"type": "MultiPolygon", "coordinates": []}"""));
}
