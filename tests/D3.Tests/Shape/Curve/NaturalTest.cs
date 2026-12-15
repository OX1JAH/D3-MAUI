// Port of d3-shape/test/curve/natural-test.js
namespace D3Net.Tests;

public class ShapeCurveNaturalTest
{
    // it("line.curve(curveNatural)(data) generates the expected path")
    [Fact]
    public void line_curve_curveNatural_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveNatural);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M0,1L1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0.333333,2,0.666667,3,1,3C1.333333,3,1.666667,2,2,1");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0.333333,2.111111,0.666667,3.222222,1,3C1.333333,2.777778,1.666667,1.222222,2,1C2.333333,0.777778,2.666667,1.888889,3,3");
    }

    // it("area.curve(curveNatural)(data) generates the expected path")
    [Fact]
    public void area_curve_curveNatural_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveNatural);
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1L1,3L1,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0.333333,2,0.666667,3,1,3C1.333333,3,1.666667,2,2,1L2,0C1.666667,0,1.333333,0,1,0C0.666667,0,0.333333,0,0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0.333333,2.111111,0.666667,3.222222,1,3C1.333333,2.777778,1.666667,1.222222,2,1C2.333333,0.777778,2.666667,1.888889,3,3L3,0C2.666667,0,2.333333,0,2,0C1.666667,0,1.333333,0,1,0C0.666667,0,0.333333,0,0,0Z");
    }
}
