// Port of d3-shape/test/curve/monotoneX-test.js
namespace D3Net.Tests;

public class ShapeCurveMonotoneXTest
{
    // it("line.curve(curveMonotoneX)(data) generates the expected path")
    [Fact]
    public void line_curve_curveMonotoneX_data_generates_the_expected_path()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneX);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1]]), "M0,1Z");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3]]), "M0,1L1,3");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0.333333,2,0.666667,3,1,3C1.333333,3,1.666667,2,2,1");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0.333333,2,0.666667,3,1,3C1.333333,3,1.666667,1,2,1C2.333333,1,2.666667,2,3,3");
    }

    // it("line.curve(curveMonotoneX)(data) preserves monotonicity in y")
    [Fact]
    public void line_curve_curveMonotoneX_data_preserves_monotonicity_in_y()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneX);
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 200], [100, 100], [200, 100], [300, 300], [400, 300]]), "M0,200C33.333333,150,66.666667,100,100,100C133.333333,100,166.666667,100,200,100C233.333333,100,266.666667,300,300,300C333.333333,300,366.666667,300,400,300");
    }

    // it("line.curve(curveMonotoneX)(data) handles duplicate x-values")
    [Fact]
    public void line_curve_curveMonotoneX_data_handles_duplicate_x_values()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneX);
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 200], [0, 100], [100, 100], [200, 0]]), "M0,200C0,200,0,100,0,100C33.333333,100,66.666667,100,100,100C133.333333,100,166.666667,50,200,0");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 200], [100, 100], [100, 0], [200, 0]]), "M0,200C33.333333,183.333333,66.666667,166.666667,100,100C100,100,100,0,100,0C133.333333,0,166.666667,0,200,0");
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 200], [100, 100], [200, 100], [200, 0]]), "M0,200C33.333333,150,66.666667,100,100,100C133.333333,100,166.666667,100,200,100C200,100,200,0,200,0");
    }

    // it("line.curve(curveMonotoneX)(data) handles segments of infinite slope")
    [Fact]
    public void line_curve_curveMonotoneX_data_handles_segments_of_infinite_slope()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneX);
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 200], [100, 150], [100, 50], [200, 0]]), "M0,200C33.333333,191.666667,66.666667,183.333333,100,150C100,150,100,50,100,50C133.333333,16.666667,166.666667,8.333333,200,0");
        ShapeAssert.AssertPathEqual(l.Invoke([[200, 0], [100, 50], [100, 150], [0, 200]]), "M200,0C166.666667,8.333333,133.333333,16.666667,100,50C100,50,100,150,100,150C66.666667,183.333333,33.333333,191.666667,0,200");
    }

    // it("line.curve(curveMonotoneX)(data) ignores coincident points")
    [Fact]
    public void line_curve_curveMonotoneX_data_ignores_coincident_points()
    {
        var l = D3.Line().Curve(D3.CurveMonotoneX);
        var p = l.Invoke([[0, 200], [50, 200], [100, 100], [150, 0], [200, 0]]);
        Assert.Equal(p, l.Invoke([[0, 200], [0, 200], [50, 200], [100, 100], [150, 0], [200, 0]]));
        Assert.Equal(p, l.Invoke([[0, 200], [50, 200], [50, 200], [100, 100], [150, 0], [200, 0]]));
        Assert.Equal(p, l.Invoke([[0, 200], [50, 200], [100, 100], [100, 100], [150, 0], [200, 0]]));
        Assert.Equal(p, l.Invoke([[0, 200], [50, 200], [100, 100], [150, 0], [150, 0], [200, 0]]));
        Assert.Equal(p, l.Invoke([[0, 200], [50, 200], [100, 100], [150, 0], [200, 0], [200, 0]]));
    }

    // it("area.curve(curveMonotoneX)(data) generates the expected path")
    [Fact]
    public void area_curve_curveMonotoneX_data_generates_the_expected_path()
    {
        var a = D3.Area().Curve(D3.CurveMonotoneX);
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1L1,3L1,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0.333333,2,0.666667,3,1,3C1.333333,3,1.666667,2,2,1L2,0C1.666667,0,1.333333,0,1,0C0.666667,0,0.333333,0,0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0.333333,2,0.666667,3,1,3C1.333333,3,1.666667,1,2,1C2.333333,1,2.666667,2,3,3L3,0C2.666667,0,2.333333,0,2,0C1.666667,0,1.333333,0,1,0C0.666667,0,0.333333,0,0,0Z");
    }
}
