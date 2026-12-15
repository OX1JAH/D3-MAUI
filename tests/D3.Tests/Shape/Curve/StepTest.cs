// Port of d3-shape/test/curve/step-test.js
namespace D3Net.Tests;

public class ShapeCurveStepTest
{
    // it("line.curve(curveStep)(data) generates the expected path")
    [Fact]
    public void line_curve_curveStep_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveStep);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3]]), "M0,1L1,1L1,3L2,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,1L1,1L1,3L3,3L3,5L4,5");
    }

    // it("area.curve(curveStep)(data) generates the expected path")
    [Fact]
    public void area_curve_curveStep_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveStep);
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [2, 3]]), "M0,1L1,1L1,3L2,3L2,0L1,0L1,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,1L1,1L1,3L3,3L3,5L4,5L4,0L3,0L3,0L1,0L1,0L0,0Z");
    }
}
