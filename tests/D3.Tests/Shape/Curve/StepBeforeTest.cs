// Port of d3-shape/test/curve/stepBefore-test.js
namespace D3Net.Tests;

public class ShapeCurveStepBeforeTest
{
    // it("line.curve(curveStepBefore)(data) generates the expected path")
    [Fact]
    public void line_curve_curveStepBefore_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveStepBefore);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3]]), "M0,1L0,3L2,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,1L0,3L2,3L2,5L4,5");
    }

    // it("area.curve(curveStepBefore)(data) generates the expected path")
    [Fact]
    public void area_curve_curveStepBefore_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveStepBefore);
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [2, 3]]), "M0,1L0,3L2,3L2,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,1L0,3L2,3L2,5L4,5L4,0L2,0L2,0L0,0L0,0Z");
    }
}
