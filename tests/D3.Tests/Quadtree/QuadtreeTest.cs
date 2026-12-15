// Port of d3-quadtree/test/quadtree-test.js
using static D3Net.Tests.QuadtreeSpec;

namespace D3Net.Tests;

public class QuadtreeTest
{
    // it("quadtree() creates an empty quadtree")
    [Fact]
    public void QuadtreeCreatesAnEmptyQuadtree()
    {
        var q = D3.Quadtree();
        Assert.IsType<Quadtree<double[]>>(q);
        Assert.Same(q, q.Visit((_, _, _, _, _) => throw new Exception()));
        Assert.Equal(0, q.Size());
        Assert.Null(q.Extent());
        Assert.Null(q.Root());
        Assert.Empty(q.Data());
    }

    // it("quadtree(nodes) is equivalent to quadtree().addAll(nodes)")
    [Fact]
    public void QuadtreeNodesIsEquivalentToQuadtreeAddAllNodes()
    {
        var q = D3.Quadtree<double[]>([[0, 0], [1, 1]]);
        Assert.IsType<Quadtree<double[]>>(q);
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(1, 1)), q.Root());
    }

    private sealed record XY(double x, double y);

    // it("quadtree(nodes, x, y) is equivalent to quadtree().x(x).y(y).addAll(nodes)")
    [Fact]
    public void QuadtreeNodesXYIsEquivalentToQuadtreeXXYYAddAllNodes()
    {
        var q = D3.Quadtree([new XY(0, 0), new XY(1, 1)], d => d.x, d => d.y);
        Assert.IsType<Quadtree<XY>>(q);
        QuadtreeAsserts.NodeEqual(N(L(new XY(0, 0)), null, null, L(new XY(1, 1))), q.Root());
    }
}
