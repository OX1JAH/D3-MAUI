// Port of d3-quadtree/test/remove-test.js
using static D3Net.Tests.QuadtreeSpec;

namespace D3Net.Tests;

public class QuadtreeRemoveTest
{
    // it("quadtree.remove(datum) removes a point and returns the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumRemovesAPointAndReturnsTheQuadtree()
    {
        double[] p0 = [1, 1];
        var q = D3.Quadtree().Add(p0);
        QuadtreeAsserts.NodeEqual(L(p0), q.Root());
        Assert.Same(q, q.Remove(p0));
        Assert.Null(q.Root());
    }

    // it("quadtree.remove(datum) removes the only point in the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumRemovesTheOnlyPointInTheQuadtree()
    {
        double[] p0 = [1, 1];
        var q = D3.Quadtree().Add(p0);
        Assert.Same(q, q.Remove(p0));
        QuadtreeAsserts.ExtentEqual([[1, 1], [2, 2]], q.Extent());
        Assert.Null(q.Root());
        Assert.Equal([1, 1], p0);
    }

    // it("quadtree.remove(datum) removes a first coincident point at the root in the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumRemovesAFirstCoincidentPointAtTheRootInTheQuadtree()
    {
        double[] p0 = [1, 1];
        double[] p1 = [1, 1];
        var q = D3.Quadtree().AddAll([p0, p1]);
        Assert.Same(q, q.Remove(p0));
        QuadtreeAsserts.ExtentEqual([[1, 1], [2, 2]], q.Extent());
        Assert.Same(p1, q.Root()!.Data);
        Assert.Equal([1, 1], p0);
        Assert.Equal([1, 1], p1);
    }

    // it("quadtree.remove(datum) removes another coincident point at the root in the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumRemovesAnotherCoincidentPointAtTheRootInTheQuadtree()
    {
        double[] p0 = [1, 1];
        double[] p1 = [1, 1];
        var q = D3.Quadtree().AddAll([p0, p1]);
        Assert.Same(q, q.Remove(p1));
        QuadtreeAsserts.ExtentEqual([[1, 1], [2, 2]], q.Extent());
        Assert.Same(p0, q.Root()!.Data);
        Assert.Equal([1, 1], p0);
        Assert.Equal([1, 1], p1);
    }

    // it("quadtree.remove(datum) removes a non-root point in the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumRemovesANonRootPointInTheQuadtree()
    {
        double[] p0 = [0, 0];
        double[] p1 = [1, 1];
        var q = D3.Quadtree().AddAll([p0, p1]);
        Assert.Same(q, q.Remove(p0));
        QuadtreeAsserts.ExtentEqual([[0, 0], [2, 2]], q.Extent());
        Assert.Same(p1, q.Root()!.Data);
        Assert.Equal([0, 0], p0);
        Assert.Equal([1, 1], p1);
    }

    // it("quadtree.remove(datum) removes another non-root point in the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumRemovesAnotherNonRootPointInTheQuadtree()
    {
        double[] p0 = [0, 0];
        double[] p1 = [1, 1];
        var q = D3.Quadtree().AddAll([p0, p1]);
        Assert.Same(q, q.Remove(p1));
        QuadtreeAsserts.ExtentEqual([[0, 0], [2, 2]], q.Extent());
        Assert.Same(p0, q.Root()!.Data);
        Assert.Equal([0, 0], p0);
        Assert.Equal([1, 1], p1);
    }

    // it("quadtree.remove(datum) ignores a point not in the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumIgnoresAPointNotInTheQuadtree()
    {
        double[] p0 = [0, 0];
        double[] p1 = [1, 1];
        var q0 = D3.Quadtree().Add(p0);
        var q1 = D3.Quadtree().Add(p1);
        Assert.Same(q0, q0.Remove(p1));
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], q0.Extent());
        Assert.Same(p0, q0.Root()!.Data);
        Assert.Same(p1, q1.Root()!.Data);
    }

    // it("quadtree.remove(datum) ignores a coincident point not in the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumIgnoresACoincidentPointNotInTheQuadtree()
    {
        double[] p0 = [0, 0];
        double[] p1 = [0, 0];
        var q0 = D3.Quadtree().Add(p0);
        var q1 = D3.Quadtree().Add(p1);
        Assert.Same(q0, q0.Remove(p1));
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], q0.Extent());
        Assert.Same(p0, q0.Root()!.Data);
        Assert.Same(p1, q1.Root()!.Data);
    }

    // it("quadtree.remove(datum) removes another point in the quadtree")
    [Fact]
    public void QuadtreeRemoveDatumRemovesAnotherPointInTheQuadtree()
    {
        var q = D3.Quadtree().Extent([[0, 0], [959, 959]]);
        q.AddAll([[630, 438], [715, 464], [523, 519], [646, 318], [434, 620], [570, 489], [520, 345], [459, 443], [346, 405], [529, 444]]);
        Assert.Same(q, q.Remove(q.Find(546, 440)!));
        QuadtreeAsserts.ExtentEqual([[0, 0], [1024, 1024]], q.Extent());
        QuadtreeAsserts.NodeEqual(
            N(
                N(
                    null,
                    null,
                    null,
                    N(
                        null,
                        null,
                        L(346, 405),
                        L(459, 443)
                    )
                ),
                N(
                    null,
                    null,
                    N(
                        L(520, 345),
                        L(646, 318),
                        N(
                            null,
                            L(630, 438),
                            L(570, 489), null
                        ),
                        L(715, 464)
                    ), null
                ),
                L(434, 620),
                L(523, 519)
            ), q.Root());
    }
}
