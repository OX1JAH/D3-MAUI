// Port of d3-geo/test/centroid-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoCentroidTest
{
    private static double[] C(string json) => D3.GeoCentroid(GeoJson.Parse(json));

    private static double[] V(params double[] v) => v;

    private static bool AllNaN(double[] a) => a.All(double.IsNaN);

    private static GeoPolygon RingAtMinus60() =>
        new(new List<List<double[]>> { D3.Range(-180, 180 + 1.0 / 2, 1).Select(x => new[] { x, -60 }).ToList() });

    // it("the centroid of a point is itself")
    [Fact]
    public void TheCentroidOfAPointIsItself()
    {
        AssertInDelta(C("""{"type": "Point", "coordinates": [0, 0]}"""), V(0, 0), 1e-6);
        AssertInDelta(C("""{"type": "Point", "coordinates": [1, 1]}"""), V(1, 1), 1e-6);
        AssertInDelta(C("""{"type": "Point", "coordinates": [2, 3]}"""), V(2, 3), 1e-6);
        AssertInDelta(C("""{"type": "Point", "coordinates": [-4, -5]}"""), V(-4, -5), 1e-6);
    }

    // it("the centroid of a set of points is the (spherical) average of its constituent members")
    [Fact]
    public void TheCentroidOfASetOfPointsIsTheSphericalAverageOfItsConstituentMembers()
    {
        AssertInDelta(C("""{"type": "GeometryCollection", "geometries": [{"type": "Point", "coordinates": [0, 0]}, {"type": "Point", "coordinates": [1, 2]}]}"""), V(0.499847, 1.000038), 1e-6);
        AssertInDelta(C("""{"type": "MultiPoint", "coordinates": [[0, 0], [1, 2]]}"""), V(0.499847, 1.000038), 1e-6);
        AssertInDelta(C("""{"type": "MultiPoint", "coordinates": [[179, 0], [-179, 0]]}"""), V(180, 0), 1e-6);
    }

    // it("the centroid of a set of points and their antipodes is ambiguous")
    [Fact]
    public void TheCentroidOfASetOfPointsAndTheirAntipodesIsAmbiguous()
    {
        Assert.True(AllNaN(C("""{"type": "MultiPoint", "coordinates": [[0, 0], [180, 0]]}""")));
        Assert.True(AllNaN(C("""{"type": "MultiPoint", "coordinates": [[0, 0], [90, 0], [180, 0], [-90, 0]]}""")));
        Assert.True(AllNaN(C("""{"type": "MultiPoint", "coordinates": [[0, 0], [0, 90], [180, 0], [0, -90]]}""")));
    }

    // it("the centroid of the empty set of points is ambiguous")
    [Fact]
    public void TheCentroidOfTheEmptySetOfPointsIsAmbiguous() =>
        Assert.True(AllNaN(C("""{"type": "MultiPoint", "coordinates": []}""")));

    // it("the centroid of a line string is the (spherical) average of its constituent great arc segments")
    [Fact]
    public void TheCentroidOfALineStringIsTheSphericalAverageOfItsConstituentGreatArcSegments()
    {
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[0, 0], [1, 0]]}"""), V(0.5, 0), 1e-6);
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[0, 0], [0, 90]]}"""), V(0, 45), 1e-6);
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[0, 0], [0, 45], [0, 90]]}"""), V(0, 45), 1e-6);
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[-1, -1], [1, 1]]}"""), V(0, 0), 1e-6);
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[-60, -1], [60, 1]]}"""), V(0, 0), 1e-6);
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[179, -1], [-179, 1]]}"""), V(180, 0), 1e-6);
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[-179, 0], [0, 0], [179, 0]]}"""), V(0, 0), 1e-6);
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[-180, -90], [0, 0], [0, 90]]}"""), V(0, 0), 1e-6);
    }

    // it("the centroid of a great arc from a point to its antipode is ambiguous")
    [Fact]
    public void TheCentroidOfAGreatArcFromAPointToItsAntipodeIsAmbiguous()
    {
        Assert.True(AllNaN(C("""{"type": "LineString", "coordinates": [[180, 0], [0, 0]]}""")));
        Assert.True(AllNaN(C("""{"type": "MultiLineString", "coordinates": [[[0, -90], [0, 90]]]}""")));
    }

    // it("the centroid of a set of line strings is the (spherical) average of its constituent great arc segments")
    [Fact]
    public void TheCentroidOfASetOfLineStringsIsTheSphericalAverageOfItsConstituentGreatArcSegments() =>
        AssertInDelta(C("""{"type": "MultiLineString", "coordinates": [[[0, 0], [0, 2]]]}"""), V(0, 1), 1e-6);

    // it("a line of zero length is treated as points")
    [Fact]
    public void ALineOfZeroLengthIsTreatedAsPoints()
    {
        AssertInDelta(C("""{"type": "LineString", "coordinates": [[1, 1], [1, 1]]}"""), V(1, 1), 1e-6);
        AssertInDelta(C("""{"type": "GeometryCollection", "geometries": [{"type": "Point", "coordinates": [0, 0]}, {"type": "LineString", "coordinates": [[1, 2], [1, 2]]}]}"""), V(0.666534, 1.333408), 1e-6);
    }

    // it("an empty polygon with non-zero extent is treated as a line")
    [Fact]
    public void AnEmptyPolygonWithNonZeroExtentIsTreatedAsALine()
    {
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[1, 1], [2, 1], [3, 1], [2, 1], [1, 1]]]}"""), V(2, 1.000076), 1e-6);
        AssertInDelta(C("""{"type": "GeometryCollection", "geometries": [{"type": "Point", "coordinates": [0, 0]}, {"type": "Polygon", "coordinates": [[[1, 2], [1, 2], [1, 2], [1, 2]]]}]}"""), V(0.799907, 1.600077), 1e-6);
    }

    // it("an empty polygon with zero extent is treated as a point")
    [Fact]
    public void AnEmptyPolygonWithZeroExtentIsTreatedAsAPoint()
    {
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[1, 1], [1, 1], [1, 1], [1, 1]]]}"""), V(1, 1), 1e-6);
        AssertInDelta(C("""{"type": "GeometryCollection", "geometries": [{"type": "Point", "coordinates": [0, 0]}, {"type": "Polygon", "coordinates": [[[1, 2], [1, 2], [1, 2], [1, 2]]]}]}"""), V(0.799907, 1.600077), 1e-6);
    }

    // it("the centroid of the equator is ambiguous")
    [Fact]
    public void TheCentroidOfTheEquatorIsAmbiguous() =>
        Assert.True(AllNaN(C("""{"type": "LineString", "coordinates": [[0, 0], [120, 0], [-120, 0], [0, 0]]}""")));

    // it("the centroid of a polygon is the (spherical) average of its surface")
    [Fact]
    public void TheCentroidOfAPolygonIsTheSphericalAverageOfItsSurface()
    {
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[0, -90], [0, 0], [0, 90], [1, 0], [0, -90]]]}"""), V(0.5, 0), 1e-6);
        AssertInDelta(D3.GeoCentroid(RingAtMinus60())[1], -90, 1e-6);
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[0, -10], [0, 10], [10, 10], [10, -10], [0, -10]]]}"""), V(5, 0), 1e-6);
    }

    // it("the centroid of a set of polygons is the (spherical) average of its surface")
    [Fact]
    public void TheCentroidOfASetOfPolygonsIsTheSphericalAverageOfItsSurface()
    {
        var circle = D3.GeoCircle();
        AssertInDelta(D3.GeoCentroid(new GeoMultiPolygon(new List<List<List<double[]>>>
        {
            circle.Radius(45).Center([90, 0]).Invoke().Coordinates,
            circle.Radius(60).Center([-90, 0]).Invoke().Coordinates
        })), V(-90, 0), 1e-6);
    }

    // it("the centroid of a lune is the (spherical) average of its surface")
    [Fact]
    public void TheCentroidOfALuneIsTheSphericalAverageOfItsSurface() =>
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[0, -90], [0, 0], [0, 90], [1, 0], [0, -90]]]}"""), V(0.5, 0), 1e-6);

    // it("the centroid of a small circle is its center: 5°")
    [Fact]
    public void TheCentroidOfASmallCircleIsItsCenter5() =>
        AssertInDelta(D3.GeoCentroid(D3.GeoCircle().Radius(5).Center([30, 45]).Invoke()), V(30, 45), 1e-6);

    // it("the centroid of a small circle is its center: 135°")
    [Fact]
    public void TheCentroidOfASmallCircleIsItsCenter135() =>
        AssertInDelta(D3.GeoCentroid(D3.GeoCircle().Radius(135).Center([30, 45]).Invoke()), V(30, 45), 1e-6);

    // it("the centroid of a small circle is its center: South Pole")
    [Fact]
    public void TheCentroidOfASmallCircleIsItsCenterSouthPole() =>
        Assert.Equal(-90, D3.GeoCentroid(RingAtMinus60())[1]);

    // it("the centroid of a small circle is its center: equator")
    [Fact]
    public void TheCentroidOfASmallCircleIsItsCenterEquator() =>
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[0, -10], [0, 10], [10, 10], [10, -10], [0, -10]]]}"""), V(5, 0), 1e-6);

    // it("the centroid of a small circle is its center: equator with coincident points")
    [Fact]
    public void TheCentroidOfASmallCircleIsItsCenterEquatorWithCoincidentPoints() =>
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[0, -10], [0, 10], [0, 10], [10, 10], [10, -10], [0, -10]]]}"""), V(5, 0), 1e-6);

    // it("the centroid of a small circle is its center: other")
    [Fact]
    public void TheCentroidOfASmallCircleIsItsCenterOther() =>
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[-180, 0], [-180, 10], [-179, 10], [-179, 0], [-180, 0]]]}"""), V(-179.5, 4.987448), 1e-6);

    private static void ConcentricRings()
    {
        var circle = D3.GeoCircle().Center([0, 45]);
        var coordinates = circle.Radius(60).Invoke().Coordinates;
        var inner = circle.Radius(45).Invoke().Coordinates[0];
        inner.Reverse();
        coordinates.Add(inner);
        AssertInDelta(D3.GeoCentroid(new GeoPolygon(coordinates)), V(0, 45), 1e-6);
    }

    // it("the centroid of a small circle is its center: concentric rings")
    [Fact]
    public void TheCentroidOfASmallCircleIsItsCenterConcentricRings() => ConcentricRings();

    // it("the centroid of a spherical square on the equator")
    [Fact]
    public void TheCentroidOfASphericalSquareOnTheEquator() =>
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[0, -10], [0, 10], [10, 10], [10, -10], [0, -10]]]}"""), V(5, 0), 1e-6);

    // it("the centroid of a spherical square touching the antimeridian")
    [Fact]
    public void TheCentroidOfASphericalSquareTouchingTheAntimeridian() =>
        AssertInDelta(C("""{"type": "Polygon", "coordinates": [[[-180, 0], [-180, 10], [-179, 10], [-179, 0], [-180, 0]]]}"""), V(-179.5, 4.987448), 1e-6);

    // it("concentric rings")
    [Fact]
    public void ConcentricRingsTest() => ConcentricRings();

    // it("the centroid of a sphere is ambiguous")
    [Fact]
    public void TheCentroidOfASphereIsAmbiguous() => Assert.True(AllNaN(C("""{"type": "Sphere"}""")));

    // it("the centroid of a feature is the centroid of its constituent geometry")
    [Fact]
    public void TheCentroidOfAFeatureIsTheCentroidOfItsConstituentGeometry()
    {
        AssertInDelta(C("""{"type": "Feature", "geometry": {"type": "LineString", "coordinates": [[1, 1], [1, 1]]}}"""), V(1, 1), 1e-6);
        AssertInDelta(C("""{"type": "Feature", "geometry": {"type": "Point", "coordinates": [1, 1]}}"""), V(1, 1), 1e-6);
        AssertInDelta(C("""{"type": "Feature", "geometry": {"type": "Polygon", "coordinates": [[[0, -90], [0, 0], [0, 90], [1, 0], [0, -90]]]}}"""), V(0.5, 0), 1e-6);
    }

    // it("the centroid of a feature collection is the centroid of its constituent geometry")
    [Fact]
    public void TheCentroidOfAFeatureCollectionIsTheCentroidOfItsConstituentGeometry() =>
        AssertInDelta(C("""
            {"type": "FeatureCollection", "features": [
              {"type": "Feature", "geometry": {"type": "LineString", "coordinates": [[179, 0], [180, 0]]}},
              {"type": "Feature", "geometry": {"type": "Point", "coordinates": [0, 0]}}
            ]}
            """), V(179.5, 0), 1e-6);

    // it("the centroid of a non-empty line string and a point only considers the line string")
    [Fact]
    public void TheCentroidOfANonEmptyLineStringAndAPointOnlyConsidersTheLineString() =>
        AssertInDelta(C("""
            {"type": "GeometryCollection", "geometries": [
              {"type": "LineString", "coordinates": [[179, 0], [180, 0]]},
              {"type": "Point", "coordinates": [0, 0]}
            ]}
            """), V(179.5, 0), 1e-6);

    // it("the centroid of a non-empty polygon, a non-empty line string and a point only considers the polygon")
    [Fact]
    public void TheCentroidOfANonEmptyPolygonANonEmptyLineStringAndAPointOnlyConsidersThePolygon()
    {
        AssertInDelta(C("""
            {"type": "GeometryCollection", "geometries": [
              {"type": "Polygon", "coordinates": [[[-180, 0], [-180, 1], [-179, 1], [-179, 0], [-180, 0]]]},
              {"type": "LineString", "coordinates": [[179, 0], [180, 0]]},
              {"type": "Point", "coordinates": [0, 0]}
            ]}
            """), V(-179.5, 0.500006), 1e-6);
        AssertInDelta(C("""
            {"type": "GeometryCollection", "geometries": [
              {"type": "Point", "coordinates": [0, 0]},
              {"type": "LineString", "coordinates": [[179, 0], [180, 0]]},
              {"type": "Polygon", "coordinates": [[[-180, 0], [-180, 1], [-179, 1], [-179, 0], [-180, 0]]]}
            ]}
            """), V(-179.5, 0.500006), 1e-6);
    }

    // it("the centroid of the sphere and a point is the point")
    [Fact]
    public void TheCentroidOfTheSphereAndAPointIsThePoint()
    {
        Assert.Equal(V(0, 0), C("""{"type": "GeometryCollection", "geometries": [{"type": "Sphere"}, {"type": "Point", "coordinates": [0, 0]}]}"""));
        Assert.Equal(V(0, 0), C("""{"type": "GeometryCollection", "geometries": [{"type": "Point", "coordinates": [0, 0]}, {"type": "Sphere"}]}"""));
    }

    // it("the centroid of a detailed feature is correct")
    [Fact]
    public void TheCentroidOfADetailedFeatureIsCorrect() =>
        AssertInDelta(D3.GeoCentroid(GeoTestData.Ny()), V(-73.93079, 40.69447), 1e-5);
}
