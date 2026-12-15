// Port of d3-shape/test/curve/cardinalClosed-test.js
namespace D3Net.Tests;

public class ShapeCurveCardinalClosedTest
{
    // it("line.curve(curveCardinalClosed)(data) generates the expected path")
    [Fact]
    public void line_curve_curveCardinalClosed_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveCardinalClosed);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M1,3L0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M1,3C1.333333,3,2.166667,1.333333,2,1C1.833333,0.666667,0.166667,0.666667,0,1C-0.166667,1.333333,0.666667,3,1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3.333333,3,3,3C2.666667,3,0.333333,1,0,1C-0.333333,1,0.666667,3,1,3");
    }

    // it("line.curve(curveCardinalClosed) uses a default tension of zero")
    [Fact]
    public void line_curve_curveCardinalClosed_uses_a_default_tension_of_zero()
    {
        var l = D3.Line().Curve(D3.CurveCardinalClosed.Tension(0));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveCardinalClosed).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("line.curve(curveCardinalClosed.tension(tension)) uses the specified tension")
    [Fact]
    public void line_curve_curveCardinalClosed_tension_tension_uses_the_specified_tension()
    {
        ShapeAssert.AssertPathEqual(D3.Line().Curve(D3.CurveCardinalClosed.Tension(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M1,3C1.166667,3,1.833333,1,2,1C2.166667,1,3.166667,3,3,3C2.833333,3,0.166667,1,0,1C-0.166667,1,0.833333,3,1,3");
    }

    // it("line.curve(curveCardinalClosed.tension(tension)) coerces the specified tension to a number")
    [Fact]
    public void line_curve_curveCardinalClosed_tension_tension_coerces_the_specified_tension_to_a_number()
    {
        var l = D3.Line().Curve(D3.CurveCardinalClosed.Tension(Js.ToNumber("0.5")));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveCardinalClosed.Tension(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("area.curve(curveCardinalClosed)(data) generates the expected path")
    [Fact]
    public void area_curve_curveCardinalClosed_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveCardinalClosed);
        Assert.Null(a.Invoke([]));
        Assert.Equal("M0,1ZM0,0Z", a.Invoke([[0, 1]]));
        Assert.Equal("M1,3L0,1ZM0,0L1,0Z", a.Invoke([[0, 1], [1, 3]]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M1,3C1.333333,3,2.166667,1.333333,2,1C1.833333,0.666667,0.166667,0.666667,0,1C-0.166667,1.333333,0.666667,3,1,3M1,0C0.666667,0,-0.166667,0,0,0C0.166667,0,1.833333,0,2,0C2.166667,0,1.333333,0,1,0");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3.333333,3,3,3C2.666667,3,0.333333,1,0,1C-0.333333,1,0.666667,3,1,3M2,0C1.666667,0,1.333333,0,1,0C0.666667,0,-0.333333,0,0,0C0.333333,0,2.666667,0,3,0C3.333333,0,2.333333,0,2,0");
    }

    // it("area.curve(curveCardinalClosed) uses a default tension of zero")
    [Fact]
    public void area_curve_curveCardinalClosed_uses_a_default_tension_of_zero()
    {
        var a = D3.Area().Curve(D3.CurveCardinalClosed.Tension(0));
        Assert.Equal(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Area().Curve(D3.CurveCardinalClosed).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("area.curve(curveCardinalClosed.tension(tension)) uses the specified tension")
    [Fact]
    public void area_curve_curveCardinalClosed_tension_tension_uses_the_specified_tension()
    {
        ShapeAssert.AssertPathEqual(D3.Area().Curve(D3.CurveCardinalClosed.Tension(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M1,3C1.166667,3,1.833333,1,2,1C2.166667,1,3.166667,3,3,3C2.833333,3,0.166667,1,0,1C-0.166667,1,0.833333,3,1,3M2,0C1.833333,0,1.166667,0,1,0C0.833333,0,-0.166667,0,0,0C0.166667,0,2.833333,0,3,0C3.166667,0,2.166667,0,2,0");
    }

    // it("area.curve(curveCardinalClosed.tension(tension)) coerces the specified tension to a number")
    [Fact]
    public void area_curve_curveCardinalClosed_tension_tension_coerces_the_specified_tension_to_a_number()
    {
        var a = D3.Area().Curve(D3.CurveCardinalClosed.Tension(Js.ToNumber("0.5")));
        Assert.Equal(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Area().Curve(D3.CurveCardinalClosed.Tension(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }
}
