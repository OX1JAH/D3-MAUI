// Port of d3-quadtree/test/y-test.js
using static D3Net.Tests.QuadtreeSpec;

namespace D3Net.Tests;

public class QuadtreeYTest
{
    // JS objects {0: a, y: b} are QuadtreeObj.WithY(a, b) (see _Shared/QuadtreeTestObjects.cs).

    // it("quadtree.y(y) sets the y-accessor used by quadtree.add")
    [Fact]
    public void QuadtreeYYSetsTheYAccessorUsedByQuadtreeAdd()
    {
        var q = D3.Quadtree<QuadtreeObj>().Y(y).Add(QuadtreeObj.WithY(1, 2));
        QuadtreeAsserts.ExtentEqual([[1, 2], [2, 3]], q.Extent());
        QuadtreeAsserts.NodeEqual(L(QuadtreeObj.WithY(1, 2)), q.Root());
    }

    // it("quadtree.y(y) sets the y-accessor used by quadtree.addAll")
    [Fact]
    public void QuadtreeYYSetsTheYAccessorUsedByQuadtreeAddAll()
    {
        var q = D3.Quadtree<QuadtreeObj>().Y(y).AddAll([QuadtreeObj.WithY(1, 2)]);
        QuadtreeAsserts.ExtentEqual([[1, 2], [2, 3]], q.Extent());
        QuadtreeAsserts.NodeEqual(L(QuadtreeObj.WithY(1, 2)), q.Root());
    }

    // it("quadtree.y(y) sets the y-accessor used by quadtree.remove")
    [Fact]
    public void QuadtreeYYSetsTheYAccessorUsedByQuadtreeRemove()
    {
        var p0 = QuadtreeObj.WithY(0, 1);
        var p1 = QuadtreeObj.WithY(1, 2);
        var q = D3.Quadtree<QuadtreeObj>().Y(y);
        QuadtreeAsserts.NodeEqual(L(QuadtreeObj.WithY(0, 1)), q.Add(p0).Root());
        QuadtreeAsserts.NodeEqual(N(L(QuadtreeObj.WithY(0, 1)), null, null, L(QuadtreeObj.WithY(1, 2))), q.Add(p1).Root());
        QuadtreeAsserts.NodeEqual(L(QuadtreeObj.WithY(0, 1)), q.Remove(p1).Root());
        Assert.Null(q.Remove(p0).Root());
    }

    private static double y(QuadtreeObj d)
    {
        return d.y;
    }
}
