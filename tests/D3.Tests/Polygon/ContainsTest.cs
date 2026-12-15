// Port of d3-polygon/test/contains-test.js
namespace D3Net.Tests;

public class PolygonContainsTest
{
    // it("polygonContains(polygon, point) returns the expected value for closed counterclockwise polygons")
    [Fact]
    public void PolygonContainsPolygonPointReturnsTheExpectedValueForClosedCounterclockwisePolygons()
    {
        Assert.True(D3.PolygonContains([[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]], [0.5, 0.5]));
        Assert.False(D3.PolygonContains([[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]], [1.5, 0.5]));
        Assert.False(D3.PolygonContains([[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]], [-0.5, 0.5]));
        Assert.False(D3.PolygonContains([[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]], [0.5, 1.5]));
        Assert.False(D3.PolygonContains([[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]], [0.5, -0.5]));
    }

    // it("polygonContains(polygon, point) returns the expected value for closed clockwise polygons")
    [Fact]
    public void PolygonContainsPolygonPointReturnsTheExpectedValueForClosedClockwisePolygons()
    {
        Assert.True(D3.PolygonContains([[0, 0], [1, 0], [1, 1], [0, 1], [0, 0]], [0.5, 0.5]));
        Assert.True(D3.PolygonContains([[1, 1], [3, 2], [2, 3], [1, 1]], [1.5, 1.5]));
    }

    // it("polygonContains(polygon, point) returns the expected value for open counterclockwise polygons")
    [Fact]
    public void PolygonContainsPolygonPointReturnsTheExpectedValueForOpenCounterclockwisePolygons()
    {
        Assert.True(D3.PolygonContains([[0, 0], [0, 1], [1, 1], [1, 0]], [0.5, 0.5]));
    }

    // it("polygonContains(polygon, point) returns the expected value for open clockwise polygons")
    [Fact]
    public void PolygonContainsPolygonPointReturnsTheExpectedValueForOpenClockwisePolygons()
    {
        Assert.True(D3.PolygonContains([[0, 0], [1, 0], [1, 1], [0, 1]], [0.5, 0.5]));
        Assert.True(D3.PolygonContains([[1, 1], [3, 2], [2, 3]], [1.5, 1.5]));
    }
}
