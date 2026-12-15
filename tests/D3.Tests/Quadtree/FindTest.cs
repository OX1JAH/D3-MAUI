// Port of d3-quadtree/test/find-test.js
namespace D3Net.Tests;

public class QuadtreeFindTest
{
    // it("quadtree.find(x, y) returns the closest point to the given [x, y]")
    [Fact]
    public void QuadtreeFindXYReturnsTheClosestPointToTheGivenXY()
    {
        const int dx = 17;
        const int dy = 17;
        var q = D3.Quadtree();
        for (int i = 0, n = dx * dy; i < n; ++i) { q.Add([i % dx, i / dx]); }
        Assert.Equal([0, 0], q.Find(0.1, 0.1)!);
        Assert.Equal([7, 7], q.Find(7.1, 7.1)!);
        Assert.Equal([0, 16], q.Find(0.1, 15.9)!);
        Assert.Equal([16, 16], q.Find(15.9, 15.9)!);
    }

    // it("quadtree.find(x, y, radius) returns the closest point within the search radius to the given [x, y]")
    [Fact]
    public void QuadtreeFindXYRadiusReturnsTheClosestPointWithinTheSearchRadiusToTheGivenXY()
    {
        var q = D3.Quadtree<double[]>([[0, 0], [100, 0], [0, 100], [100, 100]]);
        Assert.Equal([0, 0], q.Find(20, 20, double.PositiveInfinity)!);
        Assert.Equal([0, 0], q.Find(20, 20, 20 * Math.Sqrt(2) + 1e-6)!);
        Assert.Null(q.Find(20, 20, 20 * Math.Sqrt(2) - 1e-6));
        Assert.Equal([0, 0], q.Find(0, 20, 20 + 1e-6)!);
        Assert.Null(q.Find(0, 20, 20 - 1e-6));
        Assert.Equal([0, 0], q.Find(20, 0, 20 + 1e-6)!);
        Assert.Null(q.Find(20, 0, 20 - 1e-6));
    }

    // it("quadtree.find(x, y, null) treats the given radius as Infinity")
    [Fact]
    public void QuadtreeFindXYNullTreatsTheGivenRadiusAsInfinity()
    {
        var q = D3.Quadtree<double[]>([[0, 0], [100, 0], [0, 100], [100, 100]]);
        Assert.Equal([0, 0], q.Find(20, 20, null)!);
        // JS undefined: the omitted optional argument.
        Assert.Equal([0, 0], q.Find(20, 20)!);
    }
}
