// Port of d3-shape/test/curve/bumpY-test.js
namespace D3Net.Tests;

public class ShapeCurveBumpYTest
{
    // it("line.curve(curveBumpY)(data) generates the expected path")
    [Fact]
    public void line_curve_curveBumpY_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveBumpY);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M0,1C0,2,1,2,1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,2,1,2,1,3C1,2,2,2,2,1");
    }

    // it("area.curve(curveBumpY)(data) generates the expected path")
    [Fact]
    public void area_curve_curveBumpY_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveBumpY);
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1C0,2,1,2,1,3L1,0C1,0,0,0,0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,2,1,2,1,3C1,2,2,2,2,1L2,0C2,0,1,0,1,0C1,0,0,0,0,0Z");
    }
}
