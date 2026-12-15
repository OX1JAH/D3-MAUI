// Port of d3-polygon/test/centroid-test.js
namespace D3Net.Tests;

public class PolygonCentroidTest
{
    // it("polygonCentroid(points) returns the expected value for closed counterclockwise polygons")
    [Fact]
    public void PolygonCentroidPointsReturnsTheExpectedValueForClosedCounterclockwisePolygons()
    {
        Assert.Equal([0.5, 0.5], D3.PolygonCentroid([[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]]));
    }

    // it("polygonCentroid(points) returns the expected value for closed clockwise polygons")
    [Fact]
    public void PolygonCentroidPointsReturnsTheExpectedValueForClosedClockwisePolygons()
    {
        Assert.Equal([0.5, 0.5], D3.PolygonCentroid([[0, 0], [1, 0], [1, 1], [0, 1], [0, 0]]));
        Assert.Equal([2, 2], D3.PolygonCentroid([[1, 1], [3, 2], [2, 3], [1, 1]]));
    }

    // it("polygonCentroid(points) returns the expected value for open counterclockwise polygons")
    [Fact]
    public void PolygonCentroidPointsReturnsTheExpectedValueForOpenCounterclockwisePolygons()
    {
        Assert.Equal([0.5, 0.5], D3.PolygonCentroid([[0, 0], [0, 1], [1, 1], [1, 0]]));
    }

    // it("polygonCentroid(points) returns the expected value for open counterclockwise polygons")
    // (upstream repeats this description; the cases are clockwise. Suffix _2 keeps the C# name unique.)
    [Fact]
    public void PolygonCentroidPointsReturnsTheExpectedValueForOpenCounterclockwisePolygons_2()
    {
        Assert.Equal([0.5, 0.5], D3.PolygonCentroid([[0, 0], [1, 0], [1, 1], [0, 1]]));
        Assert.Equal([2, 2], D3.PolygonCentroid([[1, 1], [3, 2], [2, 3]]));
    }

    // it("polygonCentroid(polygon) returns the expected value for a very large polygon")
    [Fact]
    public void PolygonCentroidPolygonReturnsTheExpectedValueForAVeryLargePolygon()
    {
        Assert.Equal([49999999.75000187, 49999999.75001216], D3.PolygonCentroid(PolygonTestData.VeryLargePolygon()));
    }
}
