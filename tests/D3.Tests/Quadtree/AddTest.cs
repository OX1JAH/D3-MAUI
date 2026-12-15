// Port of d3-quadtree/test/add-test.js
using static D3Net.Tests.QuadtreeSpec;

namespace D3Net.Tests;

public class QuadtreeAddTest
{
    // it("quadtree.add(datum) creates a new point and adds it to the quadtree")
    [Fact]
    public void QuadtreeAddDatumCreatesANewPointAndAddsItToTheQuadtree()
    {
        var q = D3.Quadtree();
        QuadtreeAsserts.NodeEqual(L(0, 0), q.Add([0.0, 0.0]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(0.9, 0.9)), q.Add([0.9, 0.9]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(0.9, 0), null, L(0.9, 0.9)), q.Add([0.9, 0.0]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(0.9, 0), L(0, 0.9), L(0.9, 0.9)), q.Add([0.0, 0.9]).Root());
        QuadtreeAsserts.NodeEqual(N(N(L(0, 0), null, null, L(0.4, 0.4)), L(0.9, 0), L(0, 0.9), L(0.9, 0.9)), q.Add([0.4, 0.4]).Root());
    }

    // it("quadtree.add(datum) handles points being on the perimeter of the quadtree bounds")
    [Fact]
    public void QuadtreeAddDatumHandlesPointsBeingOnThePerimeterOfTheQuadtreeBounds()
    {
        var q = D3.Quadtree().Extent([[0, 0], [1, 1]]);
        QuadtreeAsserts.NodeEqual(L(0, 0), q.Add([0, 0]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(1, 1)), q.Add([1, 1]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(1, 0), null, L(1, 1)), q.Add([1, 0]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(1, 0), L(0, 1), L(1, 1)), q.Add([0, 1]).Root());
    }

    // it("quadtree.add(datum) handles points being to the top of the quadtree bounds")
    [Fact]
    public void QuadtreeAddDatumHandlesPointsBeingToTheTopOfTheQuadtreeBounds()
    {
        var q = D3.Quadtree().Extent([[0, 0], [2, 2]]);
        QuadtreeAsserts.ExtentEqual([[0, -4], [8, 4]], q.Add([1, -1]).Extent());
    }

    // it("quadtree.add(datum) handles points being to the right of the quadtree bounds")
    [Fact]
    public void QuadtreeAddDatumHandlesPointsBeingToTheRightOfTheQuadtreeBounds()
    {
        var q = D3.Quadtree().Extent([[0, 0], [2, 2]]);
        QuadtreeAsserts.ExtentEqual([[0, 0], [4, 4]], q.Add([3, 1]).Extent());
    }

    // it("quadtree.add(datum) handles points being to the bottom of the quadtree bounds")
    [Fact]
    public void QuadtreeAddDatumHandlesPointsBeingToTheBottomOfTheQuadtreeBounds()
    {
        var q = D3.Quadtree().Extent([[0, 0], [2, 2]]);
        QuadtreeAsserts.ExtentEqual([[0, 0], [4, 4]], q.Add([1, 3]).Extent());
    }

    // it("quadtree.add(datum) handles points being to the left of the quadtree bounds")
    [Fact]
    public void QuadtreeAddDatumHandlesPointsBeingToTheLeftOfTheQuadtreeBounds()
    {
        var q = D3.Quadtree().Extent([[0, 0], [2, 2]]);
        QuadtreeAsserts.ExtentEqual([[-4, 0], [4, 8]], q.Add([-1, 1]).Extent());
    }

    // it("quadtree.add(datum) handles coincident points by creating a linked list")
    [Fact]
    public void QuadtreeAddDatumHandlesCoincidentPointsByCreatingALinkedList()
    {
        var q = D3.Quadtree().Extent([[0, 0], [1, 1]]);
        QuadtreeAsserts.NodeEqual(L(0, 0), q.Add([0, 0]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(1, 0), null, null), q.Add([1, 0]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(1, 0), L(0, 1), null), q.Add([0, 1]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(1, 0), L(0, 1, L(0, 1)), null), q.Add([0, 1]).Root());
    }

    // it("quadtree.add(datum) implicitly defines trivial bounds for the first point")
    [Fact]
    public void QuadtreeAddDatumImplicitlyDefinesTrivialBoundsForTheFirstPoint()
    {
        var q = D3.Quadtree().Add([1, 2]);
        QuadtreeAsserts.ExtentEqual([[1, 2], [2, 3]], q.Extent());
        QuadtreeAsserts.NodeEqual(L(1, 2), q.Root());
    }
}
