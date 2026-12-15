// Port of d3-shape/test/line-test.js
namespace D3Net.Tests;

public class ShapeLineTest
{
    // it("line() returns a default line shape")
    [Fact]
    public void line_returns_a_default_line_shape()
    {
        var l = D3.Line();
        Assert.Equal(42, l.X()([42, 34], 0, []));
        Assert.Equal(34, l.Y()([42, 34], 0, []));
        Assert.True(l.Defined()([42, 34], 0, []));
        Assert.Same(D3.CurveLinear, l.Curve());
        Assert.Null(l.Context());
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3], [4, 5]]), "M0,1L2,3L4,5");
    }

    // it("line(x, y) sets x and y")
    [Fact]
    public void line_x_y_sets_x_and_y()
    {
        Func<object?, int, IReadOnlyList<object?>, double> x = (_, _, _) => double.NaN, y = (_, _, _) => double.NaN;
        Assert.Same(x, D3.Line(x).X());
        Assert.Same(y, D3.Line(x, y).Y());
        Assert.Equal(3, D3.Line<string>(3, 2).X()("aa", 0, []));
        Assert.Equal(2, D3.Line<string>(3, 2).Y()("aa", 0, []));
    }

    // it("line.x(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void line_x_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Line<string>().X((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("line.y(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void line_y_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Line<string>().Y((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("line.defined(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void line_defined_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Line<string>().Defined((d, i, a) => { actual.Add((d, i, a)); return false; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("line.x(x)(data) observes the specified function")
    // JS data {x: 0, 1: 1}: a dictionary whose "1" entry is read by the default y accessor.
    [Fact]
    public void line_x_x_data_observes_the_specified_function()
    {
        var l = D3.Line<Dictionary<string, double>>().X(d => d["x"]);
        ShapeAssert.AssertPathEqual(l.Invoke([new() { ["x"] = 0, ["1"] = 1 }, new() { ["x"] = 2, ["1"] = 3 }, new() { ["x"] = 4, ["1"] = 5 }]), "M0,1L2,3L4,5");
    }

    // it("line.x(x)(data) observes the specified constant")
    [Fact]
    public void line_x_x_data_observes_the_specified_constant()
    {
        var l = D3.Line<Dictionary<string, double>>().X(0);
        ShapeAssert.AssertPathEqual(l.Invoke([new() { ["1"] = 1 }, new() { ["1"] = 3 }, new() { ["1"] = 5 }]), "M0,1L0,3L0,5");
    }

    // it("line.y(y)(data) observes the specified function")
    [Fact]
    public void line_y_y_data_observes_the_specified_function()
    {
        var l = D3.Line<Dictionary<string, double>>().Y(d => d["y"]);
        ShapeAssert.AssertPathEqual(l.Invoke([new() { ["0"] = 0, ["y"] = 1 }, new() { ["0"] = 2, ["y"] = 3 }, new() { ["0"] = 4, ["y"] = 5 }]), "M0,1L2,3L4,5");
    }

    // it("line.y(y)(data) observes the specified constant")
    [Fact]
    public void line_y_y_data_observes_the_specified_constant()
    {
        var l = D3.Line<Dictionary<string, double>>().Y(0);
        ShapeAssert.AssertPathEqual(l.Invoke([new() { ["0"] = 0 }, new() { ["0"] = 2 }, new() { ["0"] = 4 }]), "M0,0L2,0L4,0");
    }

    // it("line.curve(curve) sets the curve method")
    [Fact]
    public void line_curve_curve_sets_the_curve_method()
    {
        var l = D3.Line().Curve(D3.CurveLinearClosed);
        Assert.Null(l.Invoke([]));
        ShapeAssert.AssertPathEqual(l.Invoke([[0, 1], [2, 3]]), "M0,1L2,3Z");
    }

    // it("line.digits(digits) sets the maximum fractional digits")
    [Fact]
    public void line_digits_digits_sets_the_maximum_fractional_digits()
    {
        double[][] points = [[0, Math.PI], [Math.E, 4]];
        var l = D3.Line();
        Assert.Equal(3, l.Digits());
        Assert.Equal("M0,3.142L2.718,4", l.Invoke(points));
        Assert.Same(l, l.Digits(6));
        Assert.Equal(6, l.Digits());
        Assert.Equal("M0,3.141593L2.718282,4", l.Invoke(points));
        Assert.Equal("M0,3.142L2.718,4", D3.Line().Invoke(points));
        Assert.Same(l, l.Digits(null));
        Assert.Null(l.Digits());
        Assert.Equal("M0,3.141592653589793L2.718281828459045,4", l.Invoke(points));
        Assert.Equal("M0,3.142L2.718,4", D3.Line().Invoke(points));
        Assert.Same(l, l.Digits(3));
        Assert.Equal(3, l.Digits());
        Assert.Equal("M0,3.142L2.718,4", l.Invoke(points));
    }
}
