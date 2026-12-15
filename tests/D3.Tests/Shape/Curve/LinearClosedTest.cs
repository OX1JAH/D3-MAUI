// Port of d3-shape/test/curve/linearClosed-test.js
namespace D3Net.Tests;

public class ShapeCurveLinearClosedTest
{
    // it("line.curve(curveLinearClosed)(data) generates the expected path")
    [Fact]
    public void line_curve_curveLinearClosed_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveLinearClosed);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3]]), "M0,1L2,3Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,1L2,3L4,5Z");
    }
}
