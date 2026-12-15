// Port of d3-quadtree/test/addAll-test.js
using static D3Net.Tests.QuadtreeSpec;

namespace D3Net.Tests;

public class QuadtreeAddAllTest
{
    // it("quadtree.addAll(data) creates new points and adds them to the quadtree")
    [Fact]
    public void QuadtreeAddAllDataCreatesNewPointsAndAddsThemToTheQuadtree()
    {
        var q = D3.Quadtree();
        QuadtreeAsserts.NodeEqual(L(0, 0), q.Add([0.0, 0.0]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(0.9, 0.9)), q.Add([0.9, 0.9]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(0.9, 0), null, L(0.9, 0.9)), q.Add([0.9, 0.0]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), L(0.9, 0), L(0, 0.9), L(0.9, 0.9)), q.Add([0.0, 0.9]).Root());
        QuadtreeAsserts.NodeEqual(N(N(L(0, 0), null, null, L(0.4, 0.4)), L(0.9, 0), L(0, 0.9), L(0.9, 0.9)), q.Add([0.4, 0.4]).Root());
    }

    // it("quadtree.addAll(data) ignores points with NaN coordinates")
    [Fact]
    public void QuadtreeAddAllDataIgnoresPointsWithNaNCoordinates()
    {
        var q = D3.Quadtree();
        Assert.Null(q.AddAll([[double.NaN, 0], [0, double.NaN]]).Root());
        Assert.Null(q.Extent());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(0.9, 0.9)), q.AddAll([[0, 0], [0.9, 0.9]]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(0.9, 0.9)), q.AddAll([[double.NaN, 0], [0, double.NaN]]).Root());
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], q.Extent());
    }

    // it("quadtree.addAll(data) ignores invalid coordinates mixed with valid points")
    [Fact]
    public void QuadtreeAddAllDataIgnoresInvalidCoordinatesMixedWithValidPoints()
    {
        double[] a = [0, 0], b = [1, 1];
        var q = D3.Quadtree().AddAll([a, [double.NaN, 1], b, [1, double.NaN]]);
        Assert.Equal(2, q.Size());
        QuadtreeAsserts.DataListEqual([a, b], q.Data());
    }

    // it("quadtree.addAll(data) ignores invalid points before valid points")
    [Fact]
    public void QuadtreeAddAllDataIgnoresInvalidPointsBeforeValidPoints()
    {
        double[] a = [0, 0];
        var q = D3.Quadtree().AddAll([[double.NaN, 2], a]);
        QuadtreeAsserts.NodeEqual(L(a), q.Root());
        QuadtreeAsserts.ExtentEqual([[0, 0], [1, 1]], q.Extent());
    }

    // it("quadtree.addAll(iterable) ignores invalid points mixed with valid points")
    [Fact]
    public void QuadtreeAddAllIterableIgnoresInvalidPointsMixedWithValidPoints()
    {
        double[] a = [0, 0];
        var q = D3.Quadtree().AddAll(new HashSet<double[]> { a, new[] { double.NaN, double.NaN } }.AsEnumerable());
        QuadtreeAsserts.DataListEqual([a], q.Data());
    }

    // it("quadtree.addAll(data) ignores mixed invalid points when extending a tree")
    [Fact]
    public void QuadtreeAddAllDataIgnoresMixedInvalidPointsWhenExtendingATree()
    {
        double[] a = [0, 0], b = [1, 1];
        var q = D3.Quadtree().Add(a);
        Assert.Same(q, q.AddAll([b, [2, double.NaN]]));
        QuadtreeAsserts.DataListEqual([a, b], q.Data());
        QuadtreeAsserts.ExtentEqual([[0, 0], [2, 2]], q.Extent());
    }

    // it("quadtree.addAll(data) does not evaluate y for an invalid x")
    [Fact]
    public void QuadtreeAddAllDataDoesNotEvaluateYForAnInvalidX()
    {
        double[] a = [0, 0], b = [double.NaN, 1];
        var yCalls = 0;
        var q = D3.Quadtree().Y(d =>
        {
            Assert.NotSame(b, d);
            ++yCalls;
            return d[1];
        }).AddAll([a, b]);
        QuadtreeAsserts.DataListEqual([a], q.Data());
        Assert.Equal(1, yCalls);
    }

    // it("quadtree.addAll(data) preserves coerced zero and coincident points")
    [Fact]
    public void QuadtreeAddAllDataPreservesCoercedZeroAndCoincidentPoints()
    {
        // JS: a = [null, "0"] (coerced by + to [0, 0]). C# has no null/string coordinates in double[]; the closest
        // typed equivalent is the coerced point [0, 0], still exercising coincidence of +0 and -0.
        double[] a = [0, 0], b = [-0.0, -0.0];
        var q = D3.Quadtree().AddAll([a, b]);
        Assert.Equal(2, q.Size());
        var data = q.Data();
        Assert.Same(b, data[0]);
        Assert.Same(a, data[1]);
    }

    // it("quadtree.addAll(data) correctly handles the empty array")
    [Fact]
    public void QuadtreeAddAllDataCorrectlyHandlesTheEmptyArray()
    {
        var q = D3.Quadtree();
        Assert.Null(q.AddAll([]).Root());
        Assert.Null(q.Extent());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(1, 1)), q.AddAll([[0, 0], [1, 1]]).Root());
        QuadtreeAsserts.NodeEqual(N(L(0, 0), null, null, L(1, 1)), q.AddAll([]).Root());
        QuadtreeAsserts.ExtentEqual([[0, 0], [2, 2]], q.Extent());
    }

    // it("quadtree.addAll(data) computes the extent of the data before adding")
    [Fact]
    public void QuadtreeAddAllDataComputesTheExtentOfTheDataBeforeAdding()
    {
        var q = D3.Quadtree().AddAll([[0.4, 0.4], [0, 0], [0.9, 0.9]]);
        QuadtreeAsserts.NodeEqual(N(N(L(0, 0), null, null, L(0.4, 0.4)), null, null, L(0.9, 0.9)), q.Root());
    }

    // it("quadtree.addAll(iterable) adds points from an iterable")
    [Fact]
    public void QuadtreeAddAllIterableAddsPointsFromAnIterable()
    {
        var q = D3.Quadtree().AddAll(new HashSet<double[]> { new[] { 0.4, 0.4 }, new[] { 0.0, 0 }, new[] { 0.9, 0.9 } }.AsEnumerable());
        QuadtreeAsserts.NodeEqual(N(N(L(0, 0), null, null, L(0.4, 0.4)), null, null, L(0.9, 0.9)), q.Root());
    }

    // it("quadtree(iterable) adds points from an iterable")
    [Fact]
    public void QuadtreeIterableAddsPointsFromAnIterable()
    {
        var q = D3.Quadtree(new HashSet<double[]> { new[] { 0.4, 0.4 }, new[] { 0.0, 0 }, new[] { 0.9, 0.9 } }.AsEnumerable());
        QuadtreeAsserts.NodeEqual(N(N(L(0, 0), null, null, L(0.4, 0.4)), null, null, L(0.9, 0.9)), q.Root());
    }
}
