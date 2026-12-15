// Port of d3-shape/test/curve/cardinal-test.js
namespace D3Net.Tests;

public class ShapeCurveCardinalTest
{
    // it("line.curve(curveCardinal)(data) generates the expected path")
    [Fact]
    public void line_curve_curveCardinal_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveCardinal);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M0,1L1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,2,1,2,1");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3,3,3,3");
    }

    // it("line.curve(curveCardinal) uses a default tension of zero")
    [Fact]
    public void line_curve_curveCardinal_uses_a_default_tension_of_zero()
    {
        var l = D3.Line().Curve(D3.CurveCardinal.Tension(0));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveCardinal).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("line.curve(curveCardinal.tension(tension)) uses the specified tension")
    [Fact]
    public void line_curve_curveCardinal_tension_tension_uses_the_specified_tension()
    {
        ShapeAssert.AssertPathEqual(D3.Line().Curve(D3.CurveCardinal.Tension(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.833333,3,1,3C1.166667,3,1.833333,1,2,1C2.166667,1,3,3,3,3");
    }

    // it("line.curve(curveCardinal.tension(tension)) coerces the specified tension to a number")
    [Fact]
    public void line_curve_curveCardinal_tension_tension_coerces_the_specified_tension_to_a_number()
    {
        var l = D3.Line().Curve(D3.CurveCardinal.Tension(Js.ToNumber("0.5")));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveCardinal.Tension(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("area.curve(curveCardinal)(data) generates the expected path")
    [Fact]
    public void area_curve_curveCardinal_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveCardinal);
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1L1,3L1,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,2,1,2,1L2,0C2,0,1.333333,0,1,0C0.666667,0,0,0,0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3,3,3,3L3,0C3,0,2.333333,0,2,0C1.666667,0,1.333333,0,1,0C0.666667,0,0,0,0,0Z");
    }

    // it("area.curve(curveCardinal) uses a default tension of zero")
    [Fact]
    public void area_curve_curveCardinal_uses_a_default_tension_of_zero()
    {
        var a = D3.Area().Curve(D3.CurveCardinal.Tension(0));
        Assert.Equal(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Area().Curve(D3.CurveCardinal).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("area.curve(curveCardinal.tension(tension)) uses the specified tension")
    [Fact]
    public void area_curve_curveCardinal_tension_tension_uses_the_specified_tension()
    {
        ShapeAssert.AssertPathEqual(D3.Area().Curve(D3.CurveCardinal.Tension(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.833333,3,1,3C1.166667,3,1.833333,1,2,1C2.166667,1,3,3,3,3L3,0C3,0,2.166667,0,2,0C1.833333,0,1.166667,0,1,0C0.833333,0,0,0,0,0Z");
    }

    // it("area.curve(curveCardinal.tension(tension)) coerces the specified tension to a number")
    [Fact]
    public void area_curve_curveCardinal_tension_tension_coerces_the_specified_tension_to_a_number()
    {
        var a = D3.Area().Curve(D3.CurveCardinal.Tension(Js.ToNumber("0.5")));
        Assert.Equal(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Area().Curve(D3.CurveCardinal.Tension(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }
}
