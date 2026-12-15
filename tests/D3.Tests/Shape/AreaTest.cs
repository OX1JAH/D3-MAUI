// Port of d3-shape/test/area-test.js
namespace D3Net.Tests;

public class ShapeAreaTest
{
    // it("area() returns a default area shape")
    [Fact]
    public void area_returns_a_default_area_shape()
    {
        var a = D3.Area();
        Assert.Equal(42, a.X0()([42, 34], 0, []));
        Assert.Null(a.X1());
        Assert.Equal(0, a.Y0()([42, 34], 0, []));
        Assert.Equal(34, a.Y1()!([42, 34], 0, []));
        Assert.True(a.Defined()([42, 34], 0, []));
        Assert.Same(D3.CurveLinear, a.Curve());
        Assert.Null(a.Context());
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,1L2,3L4,5L4,0L2,0L0,0Z");
    }

    // it("area(x, y0, y1) sets x0, y0 and y1")
    [Fact]
    public void area_x_y0_y1_sets_x0_y0_and_y1()
    {
        Func<object?, int, IReadOnlyList<object?>, double> x = (_, _, _) => double.NaN, y = (_, _, _) => double.NaN;
        Assert.Same(x, D3.Area(x).X0());
        Assert.Same(y, D3.Area(x, y).Y0());
        Assert.Same(y, D3.Area(x, (_, _, _) => 0, y).Y1()); // JS area(x, 0, y): C# overloads do not mix functions and constants
        Assert.Equal(3, D3.Area<string>(3, 2, 1).X0()("aa", 0, []));
        Assert.Equal(2, D3.Area<string>(3, 2, 1).Y0()("aa", 0, []));
        Assert.Equal(1, D3.Area<string>(3, 2, 1).Y1()!("aa", 0, []));
    }

    // it("area.x(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void area_x_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Area<string>().X((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("area.x0(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void area_x0_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Area<string>().X0((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("area.x1(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void area_x1_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Area<string>().X1((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("area.y(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void area_y_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Area<string>().Y((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("area.y0(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void area_y0_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Area<string>().Y0((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("area.y1(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void area_y1_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Area<string>().Y1((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("area.defined(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void area_defined_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Area<string>().Defined((d, i, a) => { actual.Add((d, i, a)); return false; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("area.x(x)(data) observes the specified function")
    [Fact]
    public void area_x_x_data_observes_the_specified_function()
    {
        Func<Dictionary<string, double>, int, IReadOnlyList<Dictionary<string, double>>, double> x = (d, _, _) => d["x"];
        var a = D3.Area<Dictionary<string, double>>().X(x);
        Assert.Same(x, a.X());
        Assert.Same(x, a.X0());
        Assert.Null(a.X1());
        ShapeAssert.AssertPathEqual(a.Invoke([new() { ["x"] = 0, ["1"] = 1 }, new() { ["x"] = 2, ["1"] = 3 }, new() { ["x"] = 4, ["1"] = 5 }]), "M0,1L2,3L4,5L4,0L2,0L0,0Z");
    }

    // it("area.x(x)(data) observes the specified constant")
    [Fact]
    public void area_x_x_data_observes_the_specified_constant()
    {
        double x = 0;
        var a = D3.Area<Dictionary<string, double>>().X(x);
        Assert.Equal(0, a.X()(null!, 0, null!));
        Assert.Equal(0, a.X0()(null!, 0, null!));
        Assert.Null(a.X1());
        ShapeAssert.AssertPathEqual(a.Invoke([new() { ["1"] = 1 }, new() { ["1"] = 3 }, new() { ["1"] = 5 }]), "M0,1L0,3L0,5L0,0L0,0L0,0Z");
    }

    // it("area.y(y)(data) observes the specified function")
    [Fact]
    public void area_y_y_data_observes_the_specified_function()
    {
        Func<Dictionary<string, double>, int, IReadOnlyList<Dictionary<string, double>>, double> y = (d, _, _) => d["y"];
        var a = D3.Area<Dictionary<string, double>>().Y(y);
        Assert.Same(y, a.Y());
        Assert.Same(y, a.Y0());
        Assert.Null(a.Y1());
        ShapeAssert.AssertPathEqual(a.Invoke([new() { ["0"] = 0, ["y"] = 1 }, new() { ["0"] = 2, ["y"] = 3 }, new() { ["0"] = 4, ["y"] = 5 }]), "M0,1L2,3L4,5L4,5L2,3L0,1Z");
    }

    // it("area.y(y)(data) observes the specified constant")
    [Fact]
    public void area_y_y_data_observes_the_specified_constant()
    {
        var a = D3.Area<Dictionary<string, double>>().Y(0);
        Assert.Equal(0, a.Y()(null!, 0, null!));
        Assert.Equal(0, a.Y0()(null!, 0, null!));
        Assert.Null(a.Y1());
        ShapeAssert.AssertPathEqual(a.Invoke([new() { ["0"] = 0 }, new() { ["0"] = 2 }, new() { ["0"] = 4 }]), "M0,0L2,0L4,0L4,0L2,0L0,0Z");
    }

    // it("area.curve(curve) sets the curve method")
    [Fact]
    public void area_curve_curve_sets_the_curve_method()
    {
        var a = D3.Area().Curve(D3.CurveCardinal);
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.666667,3,1,3C1.333333,3,1.666667,1,2,1C2.333333,1,3,3,3,3L3,0C3,0,2.333333,0,2,0C1.666667,0,1.333333,0,1,0C0.666667,0,0,0,0,0Z");
    }

    // it("area.curve(curveCardinal.tension(tension)) sets the cardinal spline tension")
    [Fact]
    public void area_curve_curveCardinal_tension_tension_sets_the_cardinal_spline_tension()
    {
        var a = D3.Area().Curve(D3.CurveCardinal.Tension(0.1));
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1L1,3L1,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,1,0.700000,3,1,3C1.300000,3,2,1,2,1L2,0C2,0,1.300000,0,1,0C0.700000,0,0,0,0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.700000,3,1,3C1.300000,3,1.700000,1,2,1C2.300000,1,3,3,3,3L3,0C3,0,2.300000,0,2,0C1.700000,0,1.300000,0,1,0C0.700000,0,0,0,0,0Z");
    }

    // it("area.curve(curveCardinal.tension(tension)) coerces the specified tension to a number")
    [Fact]
    public void area_curve_curveCardinal_tension_tension_coerces_the_specified_tension_to_a_number()
    {
        var a = D3.Area().Curve(D3.CurveCardinal.Tension(Js.ToNumber("0.1")));
        Assert.Null(a.Invoke([]));
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1]]), "M0,1L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3]]), "M0,1L1,3L1,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1]]), "M0,1C0,1,0.700000,3,1,3C1.300000,3,2,1,2,1L2,0C2,0,1.300000,0,1,0C0.700000,0,0,0,0,0Z");
        ShapeAssert.AssertPathEqual(a.Invoke([[0, 1], [1, 3], [2, 1], [3, 3]]), "M0,1C0,1,0.700000,3,1,3C1.300000,3,1.700000,1,2,1C2.300000,1,3,3,3,3L3,0C3,0,2.300000,0,2,0C1.700000,0,1.300000,0,1,0C0.700000,0,0,0,0,0Z");
    }

    // it("area.lineX0() returns a line derived from the area")
    [Fact]
    public void area_lineX0_returns_a_line_derived_from_the_area()
    {
        Func<object?, int, IReadOnlyList<object?>, bool> defined = (_, _, _) => true;
        var curve = D3.CurveCardinal;
        var context = new ShapeDummyContext();
        Func<object?, int, IReadOnlyList<object?>, double> x0 = (_, _, _) => 0, x1 = (_, _, _) => 0, y = (_, _, _) => 0;
        var a = D3.Area<object?>().Defined(defined).Curve(curve).Context(context).Y(y).X0(x0).X1(x1);
        var l = a.LineX0();
        Assert.Same(defined, l.Defined());
        Assert.Same(curve, l.Curve());
        Assert.Same(context, l.Context());
        Assert.Same(x0, l.X());
        Assert.Same(y, l.Y());
    }

    // it("area.lineX1() returns a line derived from the area")
    [Fact]
    public void area_lineX1_returns_a_line_derived_from_the_area()
    {
        Func<object?, int, IReadOnlyList<object?>, bool> defined = (_, _, _) => true;
        var curve = D3.CurveCardinal;
        var context = new ShapeDummyContext();
        Func<object?, int, IReadOnlyList<object?>, double> x0 = (_, _, _) => 0, x1 = (_, _, _) => 0, y = (_, _, _) => 0;
        var a = D3.Area<object?>().Defined(defined).Curve(curve).Context(context).Y(y).X0(x0).X1(x1);
        var l = a.LineX1();
        Assert.Same(defined, l.Defined());
        Assert.Same(curve, l.Curve());
        Assert.Same(context, l.Context());
        Assert.Same(x1, l.X());
        Assert.Same(y, l.Y());
    }

    // it("area.lineY0() returns a line derived from the area")
    [Fact]
    public void area_lineY0_returns_a_line_derived_from_the_area()
    {
        Func<object?, int, IReadOnlyList<object?>, bool> defined = (_, _, _) => true;
        var curve = D3.CurveCardinal;
        var context = new ShapeDummyContext();
        Func<object?, int, IReadOnlyList<object?>, double> x = (_, _, _) => 0, y0 = (_, _, _) => 0, y1 = (_, _, _) => 0;
        var a = D3.Area<object?>().Defined(defined).Curve(curve).Context(context).X(x).Y0(y0).Y1(y1);
        var l = a.LineY0();
        Assert.Same(defined, l.Defined());
        Assert.Same(curve, l.Curve());
        Assert.Same(context, l.Context());
        Assert.Same(x, l.X());
        Assert.Same(y0, l.Y());
    }

    // it("area.lineY1() returns a line derived from the area")
    [Fact]
    public void area_lineY1_returns_a_line_derived_from_the_area()
    {
        Func<object?, int, IReadOnlyList<object?>, bool> defined = (_, _, _) => true;
        var curve = D3.CurveCardinal;
        var context = new ShapeDummyContext();
        Func<object?, int, IReadOnlyList<object?>, double> x = (_, _, _) => 0, y0 = (_, _, _) => 0, y1 = (_, _, _) => 0;
        var a = D3.Area<object?>().Defined(defined).Curve(curve).Context(context).X(x).Y0(y0).Y1(y1);
        var l = a.LineY1();
        Assert.Same(defined, l.Defined());
        Assert.Same(curve, l.Curve());
        Assert.Same(context, l.Context());
        Assert.Same(x, l.X());
        Assert.Same(y1, l.Y());
    }
}
