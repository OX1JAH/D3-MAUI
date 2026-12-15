// Port of d3-shape/test/curve/basis-test.js
namespace D3Net.Tests;

public class ShapeCurveBasisTest
{
    // it("line.curve(curveBasis)(data) generates the expected path")
    [Fact]
    public void line_curve_curveBasis_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveBasis);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M0,1L1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1L0.166667,1.333333C0.333333,1.666667,0.666667,2.333333,1,2.333333C1.333333,2.333333,1.666667,1.666667,1.833333,1.333333L2,1");
    }

    // it("area.curve(curveBasis)(data) generates the expected path")
    [Fact]
    public void area_curve_curveBasis_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveBasis);
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1L1,3L1,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1L0.166667,1.333333C0.333333,1.666667,0.666667,2.333333,1,2.333333C1.333333,2.333333,1.666667,1.666667,1.833333,1.333333L2,1L2,0L1.833333,0C1.666667,0,1.333333,0,1,0C0.666667,0,0.333333,0,0.166667,0L0,0Z");
    }
}
