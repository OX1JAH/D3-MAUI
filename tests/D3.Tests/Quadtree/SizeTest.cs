// Port of d3-quadtree/test/size-test.js
namespace D3Net.Tests;

public class QuadtreeSizeTest
{
    // it("quadtree.size() returns the number of points in the quadtree")
    [Fact]
    public void QuadtreeSizeReturnsTheNumberOfPointsInTheQuadtree()
    {
        var q = D3.Quadtree();
        Assert.Equal(0, q.Size());
        q.Add([0, 0]).Add([1, 2]);
        Assert.Equal(2, q.Size());
    }

    // it("quadtree.size() correctly counts coincident nodes")
    [Fact]
    public void QuadtreeSizeCorrectlyCountsCoincidentNodes()
    {
        var q = D3.Quadtree();
        q.Add([0, 0]).Add([0, 0]);
        Assert.Equal(2, q.Size());
    }
}
