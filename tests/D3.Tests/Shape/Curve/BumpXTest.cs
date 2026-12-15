// Port of d3-shape/test/curve/bumpX-test.js
namespace D3Net.Tests;

public class ShapeCurveBumpXTest
{
    // it("line.curve(curveBumpX)(data) generates the expected path")
    [Fact]
    public void line_curve_curveBumpX_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveBumpX);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M0,1C0.500000,1,0.500000,3,1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0.500000,1,0.500000,3,1,3C1.500000,3,1.500000,1,2,1");
    }

    // it("area.curve(curveBumpX)(data) generates the expected path")
    [Fact]
    public void area_curve_curveBumpX_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveBumpX);
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1C0.500000,1,0.500000,3,1,3L1,0C0.500000,0,0.500000,0,0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0.500000,1,0.500000,3,1,3C1.500000,3,1.500000,1,2,1L2,0C1.500000,0,1.500000,0,1,0C0.500000,0,0.500000,0,0,0Z");
    }
}
