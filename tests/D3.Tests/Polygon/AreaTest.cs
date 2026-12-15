// Port of d3-polygon/test/area-test.js
namespace D3Net.Tests;

public class PolygonAreaTest
{
    // it("polygonArea(polygon) returns the expected value for closed counterclockwise polygons")
    [Fact]
    public void PolygonAreaPolygonReturnsTheExpectedValueForClosedCounterclockwisePolygons()
    {
        Assert.Equal(1, D3.PolygonArea([[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]]));
    }

    // it("polygonArea(polygon) returns the expected value for closed clockwise polygons")
    [Fact]
    public void PolygonAreaPolygonReturnsTheExpectedValueForClosedClockwisePolygons()
    {
        Assert.Equal(-1, D3.PolygonArea([[0, 0], [1, 0], [1, 1], [0, 1], [0, 0]]));
        Assert.Equal(-1.5, D3.PolygonArea([[1, 1], [3, 2], [2, 3], [1, 1]]));
    }

    // it("polygonArea(polygon) returns the expected value for open counterclockwise polygons")
    [Fact]
    public void PolygonAreaPolygonReturnsTheExpectedValueForOpenCounterclockwisePolygons()
    {
        Assert.Equal(1, D3.PolygonArea([[0, 0], [0, 1], [1, 1], [1, 0]]));
    }

    // it("polygonArea(polygon) returns the expected value for open clockwise polygons")
    [Fact]
    public void PolygonAreaPolygonReturnsTheExpectedValueForOpenClockwisePolygons()
    {
        Assert.Equal(-1, D3.PolygonArea([[0, 0], [1, 0], [1, 1], [0, 1]]));
        Assert.Equal(-1.5, D3.PolygonArea([[1, 1], [3, 2], [2, 3]]));
    }

    // it("polygonArea(polygon) returns the expected value for a very large polygon")
    [Fact]
    public void PolygonAreaPolygonReturnsTheExpectedValueForAVeryLargePolygon()
    {
        Assert.Equal(1e16 - 5e7, D3.PolygonArea(PolygonTestData.VeryLargePolygon()));
    }
}
