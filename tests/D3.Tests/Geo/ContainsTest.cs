// Port of d3-geo/test/contains-test.js
namespace D3Net.Tests;

public class GeoContainsTest
{
    private static GeoObject J(string json) => GeoJson.Parse(json)!;

    // it("a sphere contains any point")
    [Fact]
    public void ASphereContainsAnyPoint() => Assert.True(D3.GeoContains(J("""{"type": "Sphere"}"""), [0, 0]));

    // it("a point contains itself (and not some other point)")
    [Fact]
    public void APointContainsItselfAndNotSomeOtherPoint()
    {
        Assert.True(D3.GeoContains(J("""{"type": "Point", "coordinates": [0, 0]}"""), [0, 0]));
        Assert.True(D3.GeoContains(J("""{"type": "Point", "coordinates": [1, 2]}"""), [1, 2]));
        Assert.False(D3.GeoContains(J("""{"type": "Point", "coordinates": [0, 0]}"""), [0, 1]));
        Assert.False(D3.GeoContains(J("""{"type": "Point", "coordinates": [1, 1]}"""), [1, 0]));
    }

    // it("a MultiPoint contains any of its points")
    [Fact]
    public void AMultiPointContainsAnyOfItsPoints()
    {
        Assert.True(D3.GeoContains(J("""{"type": "MultiPoint", "coordinates": [[0, 0], [1,2]]}"""), [0, 0]));
        Assert.True(D3.GeoContains(J("""{"type": "MultiPoint", "coordinates": [[0, 0], [1,2]]}"""), [1, 2]));
        Assert.False(D3.GeoContains(J("""{"type": "MultiPoint", "coordinates": [[0, 0], [1,2]]}"""), [1, 3]));
    }

    // it("a LineString contains any point on the Great Circle path")
    [Fact]
    public void ALineStringContainsAnyPointOnTheGreatCirclePath()
    {
        var line = J("""{"type": "LineString", "coordinates": [[0, 0], [1,2]]}""");
        Assert.True(D3.GeoContains(line, [0, 0]));
        Assert.True(D3.GeoContains(line, [1, 2]));
        Assert.True(D3.GeoContains(line, D3.GeoInterpolate([0, 0], [1, 2]).Invoke(0.3)));
        Assert.False(D3.GeoContains(line, D3.GeoInterpolate([0, 0], [1, 2]).Invoke(1.3)));
        Assert.False(D3.GeoContains(line, D3.GeoInterpolate([0, 0], [1, 2]).Invoke(-0.3)));
    }

    // it("a LineString with 2+ points contains those points")
    [Fact]
    public void ALineStringWith2PlusPointsContainsThosePoints()
    {
        double[][] points = [[0, 0], [1, 2], [3, 4], [5, 6]];
        var feature = new GeoLineString(points);
        foreach (var point in points) Assert.True(D3.GeoContains(feature, point));
    }

    // it("a LineString contains epsilon-distant points")
    [Fact]
    public void ALineStringContainsEpsilonDistantPoints()
    {
        const double epsilon = 1e-6;
        double[][] line = [[0, 0], [0, 10], [10, 10], [10, 0]];
        double[][] points = [[0, 5], [epsilon * 1, 5], [0, epsilon], [epsilon * 1, epsilon]];
        foreach (var point in points) Assert.True(D3.GeoContains(new GeoLineString(line), point));
    }

    // it("a LineString does not contain 10*epsilon-distant points")
    [Fact]
    public void ALineStringDoesNotContain10EpsilonDistantPoints()
    {
        const double epsilon = 1e-6;
        double[][] line = [[0, 0], [0, 10], [10, 10], [10, 0]];
        double[][] points = [[epsilon * 10, 5], [epsilon * 10, epsilon]];
        foreach (var point in points) Assert.False(D3.GeoContains(new GeoLineString(line), point));
    }

    // it("a MultiLineString contains any point on one of its components")
    [Fact]
    public void AMultiLineStringContainsAnyPointOnOneOfItsComponents()
    {
        Assert.True(D3.GeoContains(J("""{"type": "MultiLineString", "coordinates": [[[0, 0], [1,2]], [[2, 3], [4,5]]]}"""), [2, 3]));
        Assert.False(D3.GeoContains(J("""{"type": "MultiLineString", "coordinates": [[[0, 0], [1,2]], [[2, 3], [4,5]]]}"""), [5, 6]));
    }

    // it("a Polygon contains a point")
    [Fact]
    public void APolygonContainsAPoint()
    {
        var polygon = D3.GeoCircle().Radius(60).Invoke();
        Assert.True(D3.GeoContains(polygon, [1, 1]));
        Assert.False(D3.GeoContains(polygon, [-180, 0]));
    }

    // it("a Polygon with a hole doesn't contain a point")
    [Fact]
    public void APolygonWithAHoleDoesntContainAPoint()
    {
        var outer = D3.GeoCircle().Radius(60).Invoke().Coordinates[0];
        var inner = D3.GeoCircle().Radius(3).Invoke().Coordinates[0];
        var polygon = new GeoPolygon(new List<List<double[]>> { outer, inner });
        Assert.False(D3.GeoContains(polygon, [1, 1]));
        Assert.True(D3.GeoContains(polygon, [5, 0]));
        Assert.False(D3.GeoContains(polygon, [65, 0]));
    }

    // it("a MultiPolygon contains a point")
    [Fact]
    public void AMultiPolygonContainsAPoint()
    {
        var p1 = D3.GeoCircle().Radius(6).Invoke().Coordinates;
        var p2 = D3.GeoCircle().Radius(6).Center([90, 0]).Invoke().Coordinates;
        var polygon = new GeoMultiPolygon(new List<List<List<double[]>>> { p1, p2 });
        Assert.True(D3.GeoContains(polygon, [1, 0]));
        Assert.True(D3.GeoContains(polygon, [90, 1]));
        Assert.False(D3.GeoContains(polygon, [90, 45]));
    }

    // it("a GeometryCollection contains a point")
    [Fact]
    public void AGeometryCollectionContainsAPoint()
    {
        var collection = J("""
            {"type": "GeometryCollection", "geometries": [
              {"type": "GeometryCollection", "geometries": [{"type": "LineString", "coordinates": [[-45, 0], [0, 0]]}]},
              {"type": "LineString", "coordinates": [[0, 0], [45, 0]]}
            ]}
            """);
        Assert.True(D3.GeoContains(collection, [-45, 0]));
        Assert.True(D3.GeoContains(collection, [45, 0]));
        Assert.False(D3.GeoContains(collection, [12, 25]));
    }

    // it("a Feature contains a point")
    [Fact]
    public void AFeatureContainsAPoint()
    {
        var feature = J("""{"type": "Feature", "geometry": {"type": "LineString", "coordinates": [[0, 0], [45, 0]]}}""");
        Assert.True(D3.GeoContains(feature, [45, 0]));
        Assert.False(D3.GeoContains(feature, [12, 25]));
    }

    // it("a FeatureCollection contains a point")
    [Fact]
    public void AFeatureCollectionContainsAPoint()
    {
        var feature1 = new GeoFeature(new GeoLineString(new[] { new double[] { 0, 0 }, [45, 0] }));
        var feature2 = new GeoFeature(new GeoLineString(new[] { new double[] { -45, 0 }, [0, 0] }));
        var featureCollection = new GeoFeatureCollection(new List<GeoFeature> { feature1, feature2 });
        Assert.True(D3.GeoContains(featureCollection, [45, 0]));
        Assert.True(D3.GeoContains(featureCollection, [-45, 0]));
        Assert.False(D3.GeoContains(featureCollection, [12, 25]));
    }

    // it("null contains nothing")
    [Fact]
    public void NullContainsNothing() => Assert.False(D3.GeoContains(null, [0, 0]));
}
