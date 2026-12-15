// Port of d3-shape/test/curve/catmullRomClosed-test.js
namespace D3Net.Tests;

public class ShapeCurveCatmullRomClosedTest
{
    // it("line.curve(curveCatmullRomClosed)(data) generates the expected path")
    [Fact]
    public void line_curve_curveCatmullRomClosed_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRomClosed);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M1,3L0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M1,3C1.333333,3,2.200267,1.324038,2,1C1.810600,0.693544,0.189400,0.693544,0,1C-0.200267,1.324038,0.666667,3,1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3.160469,2.858341,3,3C2.796233,3.179882,0.203767,0.820118,0,1C-0.160469,1.141659,0.666667,3,1,3");
    }

    // it("line.curve(curveCatmullRomClosed.alpha(0))(data) generates the expected path")
    [Fact]
    public void line_curve_curveCatmullRomClosed_alpha_0_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRomClosed.Alpha(0));
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M1,3L0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M1,3C1.333333,3,2.166667,1.333333,2,1C1.833333,0.666667,0.166667,0.666667,0,1C-0.166667,1.333333,0.666667,3,1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3.333333,3,3,3C2.666667,3,0.333333,1,0,1C-0.333333,1,0.666667,3,1,3");
    }

    // it("line.curve(curveCatmullRomClosed.alpha(1))(data) generates the expected path")
    [Fact]
    public void line_curve_curveCatmullRomClosed_alpha_1_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRomClosed.Alpha(1));
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M1,3L0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M1,3C1.333333,3,2.236068,1.314757,2,1C1.788854,0.718473,0.211146,0.718473,0,1C-0.236068,1.314757,0.666667,3,1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3.031652,2.746782,3,3C2.948962,3.408301,0.051038,0.591699,0,1C-0.031652,1.253218,0.666667,3,1,3");
    }

    // it("line.curve(curveCatmullRomClosed) uses a default alpha of 0.5 (centripetal)")
    [Fact]
    public void line_curve_curveCatmullRomClosed_uses_a_default_alpha_of_0_5_centripetal()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRomClosed.Alpha(0.5));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveCatmullRomClosed).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("line.curve(curveCatmullRomClosed.alpha(alpha)) coerces the specified alpha to a number")
    [Fact]
    public void line_curve_curveCatmullRomClosed_alpha_alpha_coerces_the_specified_alpha_to_a_number()
    {
        var l = D3.Line().Curve(D3.CurveCatmullRomClosed.Alpha(Js.ToNumber("0.5")));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveCatmullRomClosed.Alpha(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("area.curve(curveCatmullRomClosed.alpha(alpha)) coerces the specified alpha to a number")
    [Fact]
    public void area_curve_curveCatmullRomClosed_alpha_alpha_coerces_the_specified_alpha_to_a_number()
    {
        var a = D3.Area().Curve(D3.CurveCatmullRomClosed.Alpha(Js.ToNumber("0.5")));
        Assert.Equal(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Area().Curve(D3.CurveCatmullRomClosed.Alpha(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }
}
