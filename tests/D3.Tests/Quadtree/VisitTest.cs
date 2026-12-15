// Port of d3-quadtree/test/visit-test.js
namespace D3Net.Tests;

public class QuadtreeVisitTest
{
    // it("quadtree.visit(callback) visits each node in a quadtree")
    [Fact]
    public void QuadtreeVisitCallbackVisitsEachNodeInAQuadtree()
    {
        var results = new List<double[]>();
        var q = D3.Quadtree().AddAll([[0, 0], [1, 0], [0, 1], [1, 1]]);
        Assert.Same(q, q.Visit((node, x0, y0, x1, y1) => { results.Add([x0, y0, x1, y1]); }));
        Assert.Equal([
            [0, 0, 2, 2],
            [0, 0, 1, 1],
            [1, 0, 2, 1],
            [0, 1, 1, 2],
            [1, 1, 2, 2]
        ], results);
    }

    // it("quadtree.visit(callback) applies pre-order traversal")
    [Fact]
    public void QuadtreeVisitCallbackAppliesPreOrderTraversal()
    {
        var results = new List<double[]>();
        var q = D3.Quadtree().Extent([[0, 0], [960, 960]]).AddAll([[100, 100], [200, 200], [300, 300]]);
        Assert.Same(q, q.Visit((node, x0, y0, x1, y1) => { results.Add([x0, y0, x1, y1]); }));
        Assert.Equal([
            [  0,   0, 1024, 1024],
            [  0,   0, 512, 512],
            [  0,   0, 256, 256],
            [  0,   0, 128, 128],
            [128, 128, 256, 256],
            [256, 256, 512, 512]
        ], results);
    }

    // it("quadtree.visit(callback) does not recurse if the callback returns truthy")
    [Fact]
    public void QuadtreeVisitCallbackDoesNotRecurseIfTheCallbackReturnsTruthy()
    {
        var results = new List<double[]>();
        var q = D3.Quadtree().Extent([[0, 0], [960, 960]]).AddAll([[100, 100], [700, 700], [800, 800]]);
        Assert.Same(q, q.Visit((node, x0, y0, x1, y1) => { results.Add([x0, y0, x1, y1]); return x0 > 0; }));
        Assert.Equal([
            [  0,   0, 1024, 1024],
            [  0,   0, 512, 512],
            [512, 512, 1024, 1024]
        ], results);
    }

    // it("quadtree.visit(callback) on an empty quadtree with no bounds does nothing")
    [Fact]
    public void QuadtreeVisitCallbackOnAnEmptyQuadtreeWithNoBoundsDoesNothing()
    {
        var results = new List<double[]>();
        var q = D3.Quadtree();
        Assert.Same(q, q.Visit((node, x0, y0, x1, y1) => { results.Add([x0, y0, x1, y1]); }));
        Assert.Empty(results);
    }

    // it("quadtree.visit(callback) on an empty quadtree with bounds does nothing")
    [Fact]
    public void QuadtreeVisitCallbackOnAnEmptyQuadtreeWithBoundsDoesNothing()
    {
        var results = new List<double[]>();
        var q = D3.Quadtree().Extent([[0, 0], [960, 960]]);
        Assert.Same(q, q.Visit((node, x0, y0, x1, y1) => { results.Add([x0, y0, x1, y1]); }));
        Assert.Empty(results);
    }
}
