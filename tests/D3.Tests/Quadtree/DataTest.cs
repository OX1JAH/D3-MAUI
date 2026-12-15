// Port of d3-quadtree/test/data-test.js
namespace D3Net.Tests;

public class QuadtreeDataTest
{
    // it("quadtree.data() returns an array of data in the quadtree")
    [Fact]
    public void QuadtreeDataReturnsAnArrayOfDataInTheQuadtree()
    {
        var q = D3.Quadtree();
        QuadtreeAsserts.DataListEqual([], q.Data());
        q.Add([0, 0]).Add([1, 2]);
        QuadtreeAsserts.DataListEqual([[0, 0], [1, 2]], q.Data());
    }

    // it("quadtree.data() correctly handles coincident nodes")
    [Fact]
    public void QuadtreeDataCorrectlyHandlesCoincidentNodes()
    {
        var q = D3.Quadtree();
        q.Add([0, 0]).Add([0, 0]);
        QuadtreeAsserts.DataListEqual([[0, 0], [0, 0]], q.Data());
    }
}
