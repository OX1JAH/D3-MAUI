// Port of d3-polygon/test/hull-test.js
namespace D3Net.Tests;

public class PolygonHullTest
{
    // it("polygonHull(points) returns null if points has fewer than three elements")
    [Fact]
    public void PolygonHullPointsReturnsNullIfPointsHasFewerThanThreeElements()
    {
        Assert.Null(D3.PolygonHull([]));
        Assert.Null(D3.PolygonHull([[0, 1]]));
        Assert.Null(D3.PolygonHull([[0, 1], [1, 0]]));
    }

    // it("polygonHull(points) returns the convex hull of the specified points")
    [Fact]
    public void PolygonHullPointsReturnsTheConvexHullOfTheSpecifiedPoints()
    {
        Assert.Equal([[760, 300], [200, 200], [500, 500]], D3.PolygonHull([[200, 200], [760, 300], [500, 500]])!);
        Assert.Equal([[760, 300], [200, 200], [500, 500]], D3.PolygonHull([[200, 200], [760, 300], [500, 500], [400, 400]])!);
    }

    // it("polygonHull(points) handles points with duplicate ordinates")
    [Fact]
    public void PolygonHullPointsHandlesPointsWithDuplicateOrdinates()
    {
        Assert.Equal([[10, 10], [10, -10], [-10, -10], [-10, 10]], D3.PolygonHull([[-10, -10], [10, 10], [10, -10], [-10, 10]])!);
    }

    // it("polygonHull(points) handles overlapping upper and lower hulls")
    [Fact]
    public void PolygonHullPointsHandlesOverlappingUpperAndLowerHulls()
    {
        Assert.Equal([[10, 0], [0, -10], [-10, 0], [0, 10]], D3.PolygonHull([[0, -10], [0, 10], [0, 0], [10, 0], [-10, 0]])!);
    }

    // Cases below taken from http://uva.onlinejudge.org/external/6/681.html
    // it("polygonHull(points) handles various non-trivial hulls")
    [Fact]
    public void PolygonHullPointsHandlesVariousNonTrivialHulls()
    {
        Assert.Equal([[250, 140], [60, 20], [50, 60], [79, 140], [180, 170]], D3.PolygonHull([[60, 20], [250, 140], [180, 170], [79, 140], [50, 60], [60, 20]])!);
        Assert.Equal([[250, 140], [60, 20], [50, 60], [79, 140], [180, 170]], D3.PolygonHull([[50, 60], [60, 20], [70, 45], [100, 70], [125, 90], [200, 113], [250, 140], [180, 170], [105, 140], [79, 140], [60, 85], [50, 60]])!);
        Assert.Equal([[300, 200], [250, 50], [60, 20], [30, 30], [47, 76], [76, 150], [130, 240]], D3.PolygonHull([[30, 30], [50, 60], [60, 20], [70, 45], [86, 39], [112, 60], [200, 113], [250, 50], [300, 200], [130, 240], [76, 150], [47, 76], [36, 40], [33, 35], [30, 30]])!);
    }
}
