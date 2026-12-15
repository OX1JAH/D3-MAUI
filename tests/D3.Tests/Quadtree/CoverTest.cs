// Port of d3-quadtree/test/cover-test.js
using static D3Net.Tests.QuadtreeSpec;

namespace D3Net.Tests;

public class QuadtreeCoverTest
{
    // it("quadtree.cover(x, y) sets a trivial extent if the extent was undefined")
    [Fact]
    public void QuadtreeCoverXYSetsATrivialExtentIfTheExtentWasUndefined()
    {
        QuadtreeAsserts.ExtentEqual([[1, 2], [2, 3]], D3.Quadtree().Cover(1, 2).Extent());
    }

    // it("quadtree.cover(x, y) sets a non-trivial squarified and centered extent if the extent was trivial")
    [Fact]
    public void QuadtreeCoverXYSetsANonTrivialSquarifiedAndCenteredExtentIfTheExtentWasTrivial()
    {
        QuadtreeAsserts.ExtentEqual([[0, 0], [4, 4]], D3.Quadtree().Cover(0, 0).Cover(1, 2).Extent());
    }

    // it("quadtree.cover(x, y) ignores invalid points")
    [Fact]
    public void QuadtreeCoverXYIgnoresInvalidPoints()
    {
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], D3.Quadtree().Cover(0, 0).Cover(double.NaN, 2).Extent());
    }

    // it("quadtree.cover(x, y) repeatedly doubles the existing extent if the extent was non-trivial")
    [Fact]
    public void QuadtreeCoverXYRepeatedlyDoublesTheExistingExtentIfTheExtentWasNonTrivial()
    {
        QuadtreeAsserts.ExtentEqual([[-4, -4], [4, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(-1, -1).Extent());
        QuadtreeAsserts.ExtentEqual([[0, -4], [8, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(1, -1).Extent());
        QuadtreeAsserts.ExtentEqual([[0, -4], [8, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(3, -1).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [4, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(3, 1).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [4, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(3, 3).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [4, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(1, 3).Extent());
        QuadtreeAsserts.ExtentEqual([[-4, 0], [4, 8]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(-1, 3).Extent());
        QuadtreeAsserts.ExtentEqual([[-4, 0], [4, 8]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(-1, 1).Extent());
        QuadtreeAsserts.ExtentEqual([[-4, -4], [4, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(-3, -3).Extent());
        QuadtreeAsserts.ExtentEqual([[0, -4], [8, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(3, -3).Extent());
        QuadtreeAsserts.ExtentEqual([[0, -4], [8, 4]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(5, -3).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [8, 8]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(5, 3).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [8, 8]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(5, 5).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [8, 8]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(3, 5).Extent());
        QuadtreeAsserts.ExtentEqual([[-4, 0], [4, 8]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(-3, 5).Extent());
        QuadtreeAsserts.ExtentEqual([[-4, 0], [4, 8]], D3.Quadtree().Cover(0, 0).Cover(2, 2).Cover(-3, 3).Extent());
    }

    // it("quadtree.cover(x, y) repeatedly wraps the root node if it has children")
    [Fact]
    public void QuadtreeCoverXYRepeatedlyWrapsTheRootNodeIfItHasChildren()
    {
        var q = D3.Quadtree().Add([0, 0]).Add([2, 2]);
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(2, 2)), q.Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(2, 2)), q.Copy().Cover(3, 3).Root());
        QuadtreeAsserts.NodeEqual(N(null, N(L(0, 0), null, null, L(2, 2)), null, null), q.Copy().Cover(-1, 3).Root());
        QuadtreeAsserts.NodeEqual(N(null, null, N(L(0, 0), null, null, L(2, 2)), null), q.Copy().Cover(3, -1).Root());
        QuadtreeAsserts.NodeEqual(N(null, null, null, N(L(0, 0), null, null, L(2, 2))), q.Copy().Cover(-1, -1).Root());
        QuadtreeAsserts.NodeEqual(N(N(L(0, 0), null, null, L(2, 2)), null, null, null), q.Copy().Cover(5, 5).Root());
        QuadtreeAsserts.NodeEqual(N(null, N(L(0, 0), null, null, L(2, 2)), null, null), q.Copy().Cover(-3, 5).Root());
        QuadtreeAsserts.NodeEqual(N(null, null, N(L(0, 0), null, null, L(2, 2)), null), q.Copy().Cover(5, -3).Root());
        QuadtreeAsserts.NodeEqual(N(null, null, null, N(L(0, 0), null, null, L(2, 2))), q.Copy().Cover(-3, -3).Root());
    }

    // it("quadtree.cover(x, y) does not wrap the root node if it is a leaf")
    [Fact]
    public void QuadtreeCoverXYDoesNotWrapTheRootNodeIfItIsALeaf()
    {
        var q = D3.Quadtree().Cover(0, 0).Add([2, 2]);
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Copy().Cover(3, 3).Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Copy().Cover(-1, 3).Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Copy().Cover(3, -1).Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Copy().Cover(-1, -1).Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Copy().Cover(5, 5).Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Copy().Cover(-3, 5).Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Copy().Cover(5, -3).Root());
        QuadtreeAsserts.NodeEqual(L(2, 2), q.Copy().Cover(-3, -3).Root());
    }

    // it("quadtree.cover(x, y) does not wrap the root node if it is undefined")
    [Fact]
    public void QuadtreeCoverXYDoesNotWrapTheRootNodeIfItIsUndefined()
    {
        var q = D3.Quadtree().Cover(0, 0).Cover(2, 2);
        Assert.Null(q.Root());
        Assert.Null(q.Copy().Cover(3, 3).Root());
        Assert.Null(q.Copy().Cover(-1, 3).Root());
        Assert.Null(q.Copy().Cover(3, -1).Root());
        Assert.Null(q.Copy().Cover(-1, -1).Root());
        Assert.Null(q.Copy().Cover(5, 5).Root());
        Assert.Null(q.Copy().Cover(-3, 5).Root());
        Assert.Null(q.Copy().Cover(5, -3).Root());
        Assert.Null(q.Copy().Cover(-3, -3).Root());
    }

    // it("quadtree.cover() does not crash on huge values")
    [Fact]
    public void QuadtreeCoverDoesNotCrashOnHugeValues()
    {
        D3.Quadtree<double[]>([[1e23, 0]]);
    }
}
