// Port of d3-shape/test/lineRadial-test.js
namespace D3Net.Tests;

public class ShapeLineRadialTest
{
    // it("lineRadial() returns a default radial line shape")
    [Fact]
    public void lineRadial_returns_a_default_radial_line_shape()
    {
        var l = D3.LineRadial();
        Assert.Equal(42, l.Angle()([42, 34], 0, []));
        Assert.Equal(34, l.Radius()([42, 34], 0, []));
        Assert.True(l.Defined()([42, 34], 0, []));
        Assert.Same(D3.CurveLinear, l.Curve());
        Assert.Null(l.Context());
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,-1L2.727892,1.248441L-3.784012,3.268218");
    }
}
