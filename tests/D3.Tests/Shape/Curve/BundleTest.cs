// Port of d3-shape/test/curve/bundle-test.js
namespace D3Net.Tests;

public class ShapeCurveBundleTest
{
    // it("line.curve(curveBundle) uses a default beta of 0.85")
    [Fact]
    public void line_curve_curveBundle_uses_a_default_beta_of_0_85()
    {
        var l = D3.Line().Curve(D3.CurveBundle.Beta(0.85));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveBundle).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }

    // it("line.curve(curveBundle.beta(beta)) uses the specified beta")
    [Fact]
    public void line_curve_curveBundle_beta_beta_uses_the_specified_beta()
    {
        ShapeAssert.AssertPathEqual(D3.Line().Curve(D3.CurveBundle.Beta(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1L0.166667,1.222222C0.333333,1.444444,0.666667,1.888889,1,2C1.333333,2.111111,1.666667,1.888889,2,2C2.333333,2.111111,2.666667,2.555556,2.833333,2.777778L3,3");
    }

    // it("line.curve(curveBundle.beta(beta)) coerces the specified beta to a number")
    [Fact]
    public void line_curve_curveBundle_beta_beta_coerces_the_specified_beta_to_a_number()
    {
        var l = D3.Line().Curve(D3.CurveBundle.Beta(Js.ToNumber("0.5")));
        Assert.Equal(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), D3.Line().Curve(D3.CurveBundle.Beta(0.5)).Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]));
    }
}
