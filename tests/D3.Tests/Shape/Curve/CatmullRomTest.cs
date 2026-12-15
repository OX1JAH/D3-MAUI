// Port of d3-shape/test/curve/catmullRom-test.js
namespace D3Net.Tests;

public class ShapeCurveCatmullRomTest
{
    // it("line.curve(curveCatmullRom)(data) generates the expected path")
    [Fact]
    public void line_curve_curveCatmullRom_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRom);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M0,1L1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,2,1,2,1");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3,3,3,3");
    }

    // it("line.curve(curveCatmullRom.alpha(1))(data) generates the expected path")
    [Fact]
    public void line_curve_curveCatmullRom_alpha_1_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRom.Alpha(1));
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M0,1L1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,2,1,2,1");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3,3,3,3");
    }

    // it("line.curve(curveCatmullRom) uses a default alpha of 0.5 (centripetal)")
    [Fact]
    public void line_curve_curveCatmullRom_uses_a_default_alpha_of_0_5_centripetal()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRom.Alpha(0.5));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveCatmullRom).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("line.curve(curveCatmullRom.alpha(alpha)) coerces the specified alpha to a number")
    [Fact]
    public void line_curve_curveCatmullRom_alpha_alpha_coerces_the_specified_alpha_to_a_number()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRom.Alpha(Js.ToNumber("0.5")));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveCatmullRom.Alpha(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("area.curve(curveCatmullRom.alpha(0))(data) generates the expected path")
    [Fact]
    public void area_curve_curveCatmullRom_alpha_0_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveCatmullRom.Alpha(0));
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1L1,3L1,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,2,1,2,1L2,0C2,0,1.333333,0,1,0C0.666667,0,0,0,0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3,3,3,3L3,0C3,0,2.333333,0,2,0C1.666667,0,1.333333,0,1,0C0.666667,0,0,0,0,0Z");
    }

    // it("area.curve(curveCatmullRom) uses a default alpha of 0.5 (centripetal)")
    [Fact]
    public void area_curve_curveCatmullRom_uses_a_default_alpha_of_0_5_centripetal()
    {
        var a = D3.Area().Curve(D3.CurveCatmullRom.Alpha(0.5));
        Assert.Equal(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Area().Curve(D3.CurveCatmullRom).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("area.curve(curveCatmullRom.alpha(alpha)) coerces the specified alpha to a number")
    [Fact]
    public void area_curve_curveCatmullRom_alpha_alpha_coerces_the_specified_alpha_to_a_number()
    {
        var a = D3.Area().Curve(D3.CurveCatmullRom.Alpha(Js.ToNumber("0.5")));
        Assert.Equal(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Area().Curve(D3.CurveCatmullRom.Alpha(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }
}
