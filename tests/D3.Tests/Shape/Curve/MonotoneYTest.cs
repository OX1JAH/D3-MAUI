// Port of d3-shape/test/curve/monotoneY-test.js
namespace D3Net.Tests;

public class ShapeCurveMonotoneYTest
{
    // it("line.curve(curveMonotoneY)(data) generates the expected path")
    [Fact]
    public void line_curve_curveMonotoneY_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneY);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 1]])), "M1,0Z");
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 1], [1, 3]])), "M1,0L3,1");
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 1], [1, 3], [2, 1]])), "M1,0C2,0.333333,3,0.666667,3,1C3,1.333333,2,1.666667,1,2");
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 1], [1, 3], [2, 1], [3, 3]])), "M1,0C2,0.333333,3,0.666667,3,1C3,1.333333,1,1.666667,1,2C1,2.333333,2,2.666667,3,3");
    }

    // it("line.curve(curveMonotoneY)(data) preserves monotonicity in y")
    [Fact]
    public void line_curve_curveMonotoneY_data_preserves_monotonicity_in_y()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneY);
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 200], [100, 100], [200, 100], [300, 300], [400, 300]])), "M200,0C150,33.333333,100,66.666667,100,100C100,133.333333,100,166.666667,100,200C100,233.333333,300,266.666667,300,300C300,333.333333,300,366.666667,300,400");
    }

    // it("line.curve(curveMonotoneY)(data) handles duplicate x-values")
    [Fact]
    public void line_curve_curveMonotoneY_data_handles_duplicate_x_values()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneY);
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 200], [0, 100], [100, 100], [200, 0]])), "M200,0C200,0,100,0,100,0C100,33.333333,100,66.666667,100,100C100,133.333333,50,166.666667,0,200");
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 200], [100, 100], [100, 0], [200, 0]])), "M200,0C183.333333,33.333333,166.666667,66.666667,100,100C100,100,0,100,0,100C0,133.333333,0,166.666667,0,200");
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 200], [100, 100], [200, 100], [200, 0]])), "M200,0C150,33.333333,100,66.666667,100,100C100,133.333333,100,166.666667,100,200C100,200,0,200,0,200");
    }

    // it("line.curve(curveMonotoneY)(data) handles segments of infinite slope")
    [Fact]
    public void line_curve_curveMonotoneY_data_handles_segments_of_infinite_slope()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneY);
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[0, 200], [100, 150], [100, 50], [200, 0]])), "M200,0C191.666667,33.333333,183.333333,66.666667,150,100C150,100,50,100,50,100C16.666667,133.333333,8.333333,166.666667,0,200");
        ShapeAssert.AssertPathEqual(l.Invoke(ShapeAssert.Reflect([[200, 0], [100, 50], [100, 150], [0, 200]])), "M0,200C8.333333,166.666667,16.666667,133.333333,50,100C50,100,150,100,150,100C183.333333,66.666667,191.666667,33.333333,200,0");
    }

    // it("line.curve(curveMonotoneY)(data) ignores coincident points")
    [Fact]
    public void line_curve_curveMonotoneY_data_ignores_coincident_points()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneY);
        var p = l.Invoke(ShapeAssert.Reflect([[0, 200], [50, 200], [100, 100], [150, 0], [200, 0]]));
        Assert.Equal(p, l.Invoke(ShapeAssert.Reflect([[0, 200], [0, 200], [50, 200], [100, 100], [150, 0], [200, 0]])));
        Assert.Equal(p, l.Invoke(ShapeAssert.Reflect([[0, 200], [50, 200], [50, 200], [100, 100], [150, 0], [200, 0]])));
        Assert.Equal(p, l.Invoke(ShapeAssert.Reflect([[0, 200], [50, 200], [100, 100], [100, 100], [150, 0], [200, 0]])));
        Assert.Equal(p, l.Invoke(ShapeAssert.Reflect([[0, 200], [50, 200], [100, 100], [150, 0], [150, 0], [200, 0]])));
        Assert.Equal(p, l.Invoke(ShapeAssert.Reflect([[0, 200], [50, 200], [100, 100], [150, 0], [200, 0], [200, 0]])));
    }

    // it("area.curve(curveMonotoneY)(data) generates the expected path")
    [Fact]
    public void area_curve_curveMonotoneY_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveMonotoneY);
        Assert.Null(a.Invoke(ShapeAssert.Reflect([])));
        ShapeAssert.AssertPathEqual(a.Invoke(ShapeAssert.Reflect([[0, 1]])), "M1,0L1,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke(ShapeAssert.Reflect([[0, 1], [1, 3]])), "M1,0L3,1L3,0L1,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke(ShapeAssert.Reflect([[0, 1], [1, 3], [2, 1]])), "M1,0C2,0.333333,3,0.666667,3,1C3,1.333333,2,1.666667,1,2L1,0C1,0,3,0,3,0C3,0,1,0,1,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke(ShapeAssert.Reflect([[0, 1], [1, 3], [2, 1], [3, 3]])), "M1,0C2,0.333333,3,0.666667,3,1C3,1.333333,1,1.666667,1,2C1,2.333333,2,2.666667,3,3L3,0C3,0,1,0,1,0C1,0,3,0,3,0C3,0,1,0,1,0Z");
    }
}
