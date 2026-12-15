// Port of d3-quadtree/test/copy-test.js
using static D3Net.Tests.QuadtreeSpec;

namespace D3Net.Tests;

public class QuadtreeCopyTest
{
    // it("quadtree.copy() returns a copy of this quadtree")
    [Fact]
    public void QuadtreeCopyReturnsACopyOfThisQuadtree()
    {
        var q0 = D3.Quadtree().AddAll([[0, 0], [1, 0], [0, 1], [1, 1]]);
        QuadtreeAsserts.TreeEqual(q0, q0.Copy());
    }

    // it("quadtree.copy() isolates changes to the extent")
    [Fact]
    public void QuadtreeCopyIsolatesChangesToTheExtent()
    {
        var q0 = D3.Quadtree().Extent([[0, 0], [1, 1]]);
        var q1 = q0.Copy();
        q0.Add([2, 2]);
        QuadtreeAsserts.ExtentEqual([[0, 0], [2, 2]], q1.Extent());
        q1.Add([-1, -1]);
        QuadtreeAsserts.ExtentEqual([[0, 0], [4, 4]], q0.Extent());
    }

    // it("quadtree.copy() isolates changes to the root when a leaf")
    [Fact]
    public void QuadtreeCopyIsolatesChangesToTheRootWhenALeaf()
    {
        var q0 = D3.Quadtree().Extent([[0, 0], [1, 1]]);
        var q1 = q0.Copy();
        double[] p0 = [2, 2];
        q0.Add(p0);
        Assert.Null(q1.Root());
        var q2 = q0.Copy();
        QuadtreeAsserts.NodeEqual(L(2, 2), q0.Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q2.Root());
        Assert.Same(q0, q0.Remove(p0));
        Assert.Null(q0.Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q2.Root());
    }

    // it("quadtree.copy() isolates changes to the root when not a leaf")
    [Fact]
    public void QuadtreeCopyIsolatesChangesToTheRootWhenNotALeaf()
    {
        double[] p0 = [1, 1];
        double[] p1 = [2, 2];
        double[] p2 = [3, 3];
        var q0 = D3.Quadtree().Extent([[0, 0], [4, 4]]).AddAll([p0, p1]);
        var q1 = q0.Copy();
        q0.Add(p2);
        QuadtreeAsserts.ExtentEqual([[0, 0], [8, 8]], q0.Extent());
        QuadtreeAsserts.NodeEqual(N(N(L(1, 1), null, null, N(L(2, 2), null, null, L(3, 3))), null, null, null), q0.Root());
        QuadtreeAsserts.ExtentEqual([[0, 0], [8, 8]], q1.Extent());
        QuadtreeAsserts.NodeEqual(N(N(L(1, 1), null, null, L(2, 2)), null, null, null), q1.Root());
        var q3 = q0.Copy();
        q0.Remove(p2);
        QuadtreeAsserts.ExtentEqual([[0, 0], [8, 8]], q3.Extent());
        QuadtreeAsserts.NodeEqual(N(N(L(1, 1), null, null, N(L(2, 2), null, null, L(3, 3))), null, null, null), q3.Root());
    }
}
