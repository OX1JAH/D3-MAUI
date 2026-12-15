// Port of d3-quadtree/test/extent-test.js
namespace D3Net.Tests;

public class QuadtreeExtentTest
{
    // it("quadtree.extent(extent) extends the extent")
    [Fact]
    public void QuadtreeExtentExtentExtendsTheExtent()
    {
        QuadtreeAsserts.ExtentEqual([[0, 1], [8, 9]], D3.Quadtree().Extent([[0, 1], [2, 6]]).Extent());
    }

    // it("quadtree.extent() can be inferred by quadtree.cover")
    [Fact]
    public void QuadtreeExtentCanBeInferredByQuadtreeCover()
    {
        var q = D3.Quadtree();
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], q.Cover(0, 0).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [8, 8]], q.Cover(2, 4).Extent());
    }

    // it("quadtree.extent() can be inferred by quadtree.add")
    [Fact]
    public void QuadtreeExtentCanBeInferredByQuadtreeAdd()
    {
        var q = D3.Quadtree();
        q.Add([0, 0]);
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], q.Extent());
        q.Add([2, 4]);
        QuadtreeAsserts.ExtentEqual([[0, 0], [8, 8]], q.Extent());
    }

    // it("quadtree.extent(extent) squarifies and centers the specified extent")
    [Fact]
    public void QuadtreeExtentExtentSquarifiesAndCentersTheSpecifiedExtent()
    {
        QuadtreeAsserts.ExtentEqual([[0, 1], [8, 9]], D3.Quadtree().Extent([[0, 1], [2, 6]]).Extent());
    }

    // it("quadtree.extent(extent) ignores invalid extents")
    [Fact]
    public void QuadtreeExtentExtentIgnoresInvalidExtents()
    {
        Assert.Null(D3.Quadtree().Extent([[1, double.NaN], [double.NaN, 0]]).Extent());
        Assert.Null(D3.Quadtree().Extent([[double.NaN, 1], [0, double.NaN]]).Extent());
        Assert.Null(D3.Quadtree().Extent([[double.NaN, double.NaN], [double.NaN, double.NaN]]).Extent());
    }

    // it("quadtree.extent(extent) flips inverted extents")
    [Fact]
    public void QuadtreeExtentExtentFlipsInvertedExtents()
    {
        QuadtreeAsserts.ExtentEqual([[0, 0], [2, 2]], D3.Quadtree().Extent([[1, 1], [0, 0]]).Extent());
    }

    // it("quadtree.extent(extent) tolerates partially-valid extents")
    [Fact]
    public void QuadtreeExtentExtentToleratesPartiallyValidExtents()
    {
        QuadtreeAsserts.ExtentEqual([[1, 1], [2, 2]], D3.Quadtree().Extent([[double.NaN, 0], [1, 1]]).Extent());
        QuadtreeAsserts.ExtentEqual([[1, 1], [2, 2]], D3.Quadtree().Extent([[0, double.NaN], [1, 1]]).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], D3.Quadtree().Extent([[0, 0], [double.NaN, 1]]).Extent());
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], D3.Quadtree().Extent([[0, 0], [1, double.NaN]]).Extent());
    }

    // it("quadtree.extent(extent) allows trivial extents")
    [Fact]
    public void QuadtreeExtentExtentAllowsTrivialExtents()
    {
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], D3.Quadtree().Extent([[0, 0], [0, 0]]).Extent());
        QuadtreeAsserts.ExtentEqual([[1, 1], [2, 2]], D3.Quadtree().Extent([[1, 1], [1, 1]]).Extent());
    }
}
