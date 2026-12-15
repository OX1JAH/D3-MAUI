// Port of d3-quadtree/test/x-test.js
using static D3Net.Tests.QuadtreeSpec;

namespace D3Net.Tests;

public class QuadtreeXTest
{
    // JS objects {x: a, 1: b} are QuadtreeObj.WithX(a, b) (see _Shared/QuadtreeTestObjects.cs).

    // it("quadtree.x(x) sets the x-accessor used by quadtree.add")
    [Fact]
    public void QuadtreeXXSetsTheXAccessorUsedByQuadtreeAdd()
    {
        var q = D3.Quadtree<QuadtreeObj>().X(x).Add(QuadtreeObj.WithX(1, 2));
        QuadtreeAsserts.ExtentEqual([[1, 2], [2, 3]], q.Extent());
        QuadtreeAsserts.NodeEqual(L(QuadtreeObj.WithX(1, 2)), q.Root());
    }

    // it("quadtree.x(x) sets the x-accessor used by quadtree.addAll")
    [Fact]
    public void QuadtreeXXSetsTheXAccessorUsedByQuadtreeAddAll()
    {
        var q = D3.Quadtree<QuadtreeObj>().X(x).AddAll([QuadtreeObj.WithX(1, 2)]);
        QuadtreeAsserts.ExtentEqual([[1, 2], [2, 3]], q.Extent());
        QuadtreeAsserts.NodeEqual(L(QuadtreeObj.WithX(1, 2)), q.Root());
    }

    // it("quadtree.x(x) sets the x-accessor used by quadtree.remove")
    [Fact]
    public void QuadtreeXXSetsTheXAccessorUsedByQuadtreeRemove()
    {
        var p0 = QuadtreeObj.WithX(0, 1);
        var p1 = QuadtreeObj.WithX(1, 2);
        var q = D3.Quadtree<QuadtreeObj>().X(x);
        QuadtreeAsserts.NodeEqual(L(QuadtreeObj.WithX(0, 1)), q.Add(p0).Root());
        QuadtreeAsserts.NodeEqual(N(L(QuadtreeObj.WithX(0, 1)), null, null, L(QuadtreeObj.WithX(1, 2))), q.Add(p1).Root());
        QuadtreeAsserts.NodeEqual(L(QuadtreeObj.WithX(0, 1)), q.Remove(p1).Root());
        Assert.Null(q.Remove(p0).Root());
    }

    private static double x(QuadtreeObj d)
    {
        return d.x;
    }
}
