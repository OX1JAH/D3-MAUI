// Port of d3-shape/test/curve/basisClosed-test.js
namespace D3Net.Tests;

public class ShapeCurveBasisClosedTest
{
    // it("line.curve(curveBasisClosed)(data) generates the expected path")
    [Fact]
    public void line_curve_curveBasisClosed_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveBasisClosed);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 0]]), "M0,0Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 0], [0, 10]]), "M0,6.666667L0,3.333333Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 0], [0, 10], [10, 10]]), "M1.666667,8.333333C3.333333,10,6.666667,10,6.666667,8.333333C6.666667,6.666667,3.333333,3.333333,1.666667,3.333333C0,3.333333,0,6.666667,1.666667,8.333333");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 0], [0, 10], [10, 10], [10, 0]]), "M1.666667,8.333333C3.333333,10,6.666667,10,8.333333,8.333333C10,6.666667,10,3.333333,8.333333,1.666667C6.666667,0,3.333333,0,1.666667,1.666667C0,3.333333,0,6.666667,1.666667,8.333333");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 0], [0, 10], [10, 10], [10, 0], [0, 0]]), "M1.666667,8.333333C3.333333,10,6.666667,10,8.333333,8.333333C10,6.666667,10,3.333333,8.333333,1.666667C6.666667,0,3.333333,0,1.666667,0C0,0,0,0,0,1.666667C0,3.333333,0,6.666667,1.666667,8.333333");
    }
}
