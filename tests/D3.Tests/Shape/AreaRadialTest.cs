// Port of d3-shape/test/areaRadial-test.js
namespace D3Net.Tests;

public class ShapeAreaRadialTest
{
    // it("areaRadial() returns a default radial area shape")
    [Fact]
    public void areaRadial_returns_a_default_radial_area_shape()
    {
        var a = D3.AreaRadial();
        Assert.Equal(42, a.StartAngle()([42, 34], 0, []));
        Assert.Null(a.EndAngle());
        Assert.Equal(0, a.InnerRadius()([42, 34], 0, []));
        Assert.Equal(34, a.OuterRadius()!([42, 34], 0, []));
        Assert.True(a.Defined()([42, 34], 0, []));
        Assert.Same(D3.CurveLinear, a.Curve());
        Assert.Null(a.Context());
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,-1L2.727892,1.248441L-3.784012,3.268218L0,0L0,0L0,0Z");
    }

    // it("areaRadial.lineStartAngle() returns a line derived from the area")
    [Fact]
    public void areaRadial_lineStartAngle_returns_a_line_derived_from_the_area()
    {
        Func<object?, int, IReadOnlyList<object?>, bool> defined = (_, _, _) => true;
        var curve = D3.CurveCardinal;
        var context = new ShapeDummyContext();
        Func<object?, int, IReadOnlyList<object?>, double> startAngle = (_, _, _) => 0, endAngle = (_, _, _) => 0, radius = (_, _, _) => 0;
        var a = D3.AreaRadial<object?>().Defined(defined).Curve(curve).Context(context).Radius(radius).StartAngle(startAngle).EndAngle(endAngle);
        var l = a.LineStartAngle();
        Assert.Same(defined, l.Defined());
        Assert.Same(curve, l.Curve());
        Assert.Same(context, l.Context());
        Assert.Same(startAngle, l.Angle());
        Assert.Same(radius, l.Radius());
    }

    // it("areaRadial.lineEndAngle() returns a line derived from the area")
    [Fact]
    public void areaRadial_lineEndAngle_returns_a_line_derived_from_the_area()
    {
        Func<object?, int, IReadOnlyList<object?>, bool> defined = (_, _, _) => true;
        var curve = D3.CurveCardinal;
        var context = new ShapeDummyContext();
        Func<object?, int, IReadOnlyList<object?>, double> startAngle = (_, _, _) => 0, endAngle = (_, _, _) => 0, radius = (_, _, _) => 0;
        var a = D3.AreaRadial<object?>().Defined(defined).Curve(curve).Context(context).Radius(radius).StartAngle(startAngle).EndAngle(endAngle);
        var l = a.LineEndAngle();
        Assert.Same(defined, l.Defined());
        Assert.Same(curve, l.Curve());
        Assert.Same(context, l.Context());
        Assert.Same(endAngle, l.Angle());
        Assert.Same(radius, l.Radius());
    }

    // it("areaRadial.lineInnerRadius() returns a line derived from the area")
    [Fact]
    public void areaRadial_lineInnerRadius_returns_a_line_derived_from_the_area()
    {
        Func<object?, int, IReadOnlyList<object?>, bool> defined = (_, _, _) => true;
        var curve = D3.CurveCardinal;
        var context = new ShapeDummyContext();
        Func<object?, int, IReadOnlyList<object?>, double> angle = (_, _, _) => 0, innerRadius = (_, _, _) => 0, outerRadius = (_, _, _) => 0;
        var a = D3.AreaRadial<object?>().Defined(defined).Curve(curve).Context(context).Angle(angle).InnerRadius(innerRadius).OuterRadius(outerRadius);
        var l = a.LineInnerRadius();
        Assert.Same(defined, l.Defined());
        Assert.Same(curve, l.Curve());
        Assert.Same(context, l.Context());
        Assert.Same(angle, l.Angle());
        Assert.Same(innerRadius, l.Radius());
    }

    // it("areaRadial.lineOuterRadius() returns a line derived from the area")
    [Fact]
    public void areaRadial_lineOuterRadius_returns_a_line_derived_from_the_area()
    {
        Func<object?, int, IReadOnlyList<object?>, bool> defined = (_, _, _) => true;
        var curve = D3.CurveCardinal;
        var context = new ShapeDummyContext();
        Func<object?, int, IReadOnlyList<object?>, double> angle = (_, _, _) => 0, innerRadius = (_, _, _) => 0, outerRadius = (_, _, _) => 0;
        var a = D3.AreaRadial<object?>().Defined(defined).Curve(curve).Context(context).Angle(angle).InnerRadius(innerRadius).OuterRadius(outerRadius);
        var l = a.LineOuterRadius();
        Assert.Same(defined, l.Defined());
        Assert.Same(curve, l.Curve());
        Assert.Same(context, l.Context());
        Assert.Same(angle, l.Angle());
        Assert.Same(outerRadius, l.Radius());
    }
}
