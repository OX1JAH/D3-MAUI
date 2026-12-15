// Port of d3-polygon/test/length-test.js
namespace D3Net.Tests;

public class PolygonLengthTest
{
    // it("polygonLength(polygon) returns the expected value for closed counterclockwise polygons")
    [Fact]
    public void PolygonLengthPolygonReturnsTheExpectedValueForClosedCounterclockwisePolygons()
    {
        Assert.Equal(4, D3.PolygonLength([[0, 0], [0, 1], [1, 1], [1, 0], [0, 0]]));
    }

    // it("polygonLength(polygon) returns the expected value for closed clockwise polygons")
    [Fact]
    public void PolygonLengthPolygonReturnsTheExpectedValueForClosedClockwisePolygons()
    {
        Assert.Equal(4, D3.PolygonLength([[0, 0], [1, 0], [1, 1], [0, 1], [0, 0]]));
        Assert.Equal(Math.Sqrt(20) + Math.Sqrt(2), D3.PolygonLength([[1, 1], [3, 2], [2, 3], [1, 1]]));
    }

    // it("polygonLength(polygon) returns the expected value for open counterclockwise polygons")
    [Fact]
    public void PolygonLengthPolygonReturnsTheExpectedValueForOpenCounterclockwisePolygons()
    {
        Assert.Equal(4, D3.PolygonLength([[0, 0], [0, 1], [1, 1], [1, 0]]));
    }

    // it("polygonLength(polygon) returns the expected value for open clockwise polygons")
    [Fact]
    public void PolygonLengthPolygonReturnsTheExpectedValueForOpenClockwisePolygons()
    {
        Assert.Equal(4, D3.PolygonLength([[0, 0], [1, 0], [1, 1], [0, 1]]));
        Assert.Equal(Math.Sqrt(20) + Math.Sqrt(2), D3.PolygonLength([[1, 1], [3, 2], [2, 3]]));
    }
}
