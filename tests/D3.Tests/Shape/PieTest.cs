// Port of d3-shape/test/pie-test.js
namespace D3Net.Tests;

public class ShapePieTest
{
    // JS {valueOf() { return v; }, name}
    private sealed class Valued(double value, string? name = null) : IValueOf
    {
        public string? Name { get; } = name;
        public object? ValueOf() => value;
    }

    // it("pie() returns a default pie shape")
    [Fact]
    public void pie_returns_a_default_pie_shape()
    {
        var p = D3.Pie();
        Assert.Equal(42, p.Value()(42, 0, []));
        Assert.True(p.SortValues()!(1, 2) > 0);
        Assert.True(p.SortValues()!(2, 1) < 0);
        Assert.Equal(0, p.SortValues()!(1, 1));
        Assert.Null(p.Sort());
        Assert.Equal(0, p.StartAngle()([]));
        Assert.Equal(2 * Math.PI, p.EndAngle()([]));
        Assert.Equal(0, p.PadAngle()([]));
    }

    // it("pie(data) returns arcs in input order")
    [Fact]
    public void pie_data_returns_arcs_in_input_order()
    {
        var p = D3.Pie();
        ShapeAssert.PieEqual<double>([
            (1, 1, 2, 5.235987755982988, 6.283185307179585, 0),
            (3, 3, 0, 0.000000000000000, 3.141592653589793, 0),
            (2, 2, 1, 3.141592653589793, 5.235987755982988, 0),
        ], p.Invoke([1, 3, 2]));
    }

    // it("pie(data) accepts an iterable")
    [Fact]
    public void pie_data_accepts_an_iterable()
    {
        var p = D3.Pie();
        static IEnumerable<double> Set() { yield return 1; yield return 3; yield return 2; } // JS new Set([1, 3, 2])
        ShapeAssert.PieEqual<double>([
            (1, 1, 2, 5.235987755982988, 6.283185307179585, 0),
            (3, 3, 0, 0.000000000000000, 3.141592653589793, 0),
            (2, 2, 1, 3.141592653589793, 5.235987755982988, 0),
        ], p.Invoke(Set()));
    }

    // it("pie(data) coerces the specified value to a number")
    [Fact]
    public void pie_data_coerces_the_specified_value_to_a_number()
    {
        var p = D3.Pie<object>();
        var three = new Valued(3);
        ShapeAssert.PieEqual<object>([
            ("1", 1, 2, 5.235987755982988, 6.283185307179585, 0),
            (three, 3, 0, 0.000000000000000, 3.141592653589793, 0),
            ("2", 2, 1, 3.141592653589793, 5.235987755982988, 0),
        ], p.Invoke(["1", three, "2"]));
    }

    // it("pie(data) treats negative values as zero")
    [Fact]
    public void pie_data_treats_negative_values_as_zero()
    {
        var p = D3.Pie();
        ShapeAssert.PieEqual<double>([
            (1, 1, 0, 0.000000000000000, 6.283185307179586, 0),
            (0, 0, 1, 6.283185307179586, 6.283185307179586, 0),
            (-1, -1, 2, 6.283185307179586, 6.283185307179586, 0),
        ], p.Invoke([1, 0, -1]));
    }

    // it("pie(data) treats NaN values as zero")
    // (C# null stands for JS undefined; PieEqual compares numbers with Object.is, so NaN equals NaN.)
    [Fact]
    public void pie_data_treats_NaN_values_as_zero()
    {
        var p = D3.Pie<double?>();
        var actual = p.Invoke([1, double.NaN, null]);
        Assert.True(double.IsNaN(actual[1].Data!.Value));
        Assert.True(double.IsNaN(actual[1].Value));
        Assert.True(double.IsNaN(actual[2].Value));
        ShapeAssert.PieEqual<double?>([
            (1, 1, 0, 0.000000000000000, 6.283185307179586, 0),
            (double.NaN, double.NaN, 1, 6.283185307179586, 6.283185307179586, 0),
            (null, double.NaN, 2, 6.283185307179586, 6.283185307179586, 0),
        ], actual);
    }

    // it("pie(data) puts everything at the startAngle when the sum is zero")
    [Fact]
    public void pie_data_puts_everything_at_the_startAngle_when_the_sum_is_zero()
    {
        var p = D3.Pie();
        ShapeAssert.PieEqual<double>([
            (0, 0, 0, 0, 0, 0),
            (0, 0, 1, 0, 0, 0),
        ], p.Invoke([0, 0]));
        ShapeAssert.PieEqual<double>([
            (0, 0, 0, 1, 1, 0),
            (0, 0, 1, 1, 1, 0),
        ], p.StartAngle(1).Invoke([0, 0]));
    }

    // it("pie(data) restricts |endAngle - startAngle| to τ")
    [Fact]
    public void pie_data_restricts_abs_endAngle_startAngle_abs_to_tau()
    {
        var p = D3.Pie();
        ShapeAssert.PieEqual<double>([
            (1, 1, 1, 4.1887902047863905, 6.2831853071795860, 0),
            (2, 2, 0, 0.0000000000000000, 4.1887902047863905, 0),
        ], p.StartAngle(0).EndAngle(7).Invoke([1, 2]));
        ShapeAssert.PieEqual<double>([
            (1, 1, 1, 2.8112097952136095, 0.7168146928204142, 0),
            (2, 2, 0, 7.0000000000000000, 2.8112097952136095, 0),
        ], p.StartAngle(7).EndAngle(0).Invoke([1, 2]));
        ShapeAssert.PieEqual<double>([
            (1, 1, 1, 5.1887902047863905, 7.2831853071795860, 0),
            (2, 2, 0, 1.0000000000000000, 5.1887902047863905, 0),
        ], p.StartAngle(1).EndAngle(8).Invoke([1, 2]));
        ShapeAssert.PieEqual<double>([
            (1, 1, 1, 3.8112097952136095, 1.7168146928204142, 0),
            (2, 2, 0, 8.0000000000000000, 3.8112097952136095, 0),
        ], p.StartAngle(8).EndAngle(1).Invoke([1, 2]));
    }

    // it("pie.value(value)(data) observes the specified value function")
    [Fact]
    public void pie_value_value_data_observes_the_specified_value_function()
    {
        ShapeAssert.PieEqual<object?>([
            (null, 0, 2, 6.2831853071795860, 6.2831853071795860, 0),
            (null, 1, 1, 4.1887902047863905, 6.2831853071795860, 0),
            (null, 2, 0, 0.0000000000000000, 4.1887902047863905, 0),
        ], D3.Pie<object?>().Value((d, i) => i).Invoke(new object?[3]));
    }

    // it("pie.value(f)(data) passes d, i and data to the specified function f")
    [Fact]
    public void pie_value_f_data_passes_d_i_and_data_to_the_specified_function_f()
    {
        string[] data = ["a", "b"];
        var actual = new List<(string, int, IReadOnlyList<string>)>();
        D3.Pie<string>().Value((d, i, a) => { actual.Add((d, i, a)); return double.NaN; }).Invoke(data);
        Assert.Equal([("a", 0, (IReadOnlyList<string>)data), ("b", 1, data)], actual);
    }

    // it("pie().startAngle(f)(…) propagates the context and arguments to the specified function f")
    // JS passes `this` and all arguments; the C# angle accessors receive the data given to Invoke.
    [Fact]
    public void pie_startAngle_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        double[] expected = [42];
        IEnumerable<double>? actual = null;
        D3.Pie().StartAngle(d => { actual = d; return double.NaN; }).Invoke(expected);
        Assert.Same(expected, actual);
    }

    // it("pie().startAngle(θ)(data) observes the specified start angle")
    [Fact]
    public void pie_startAngle_theta_data_observes_the_specified_start_angle()
    {
        ShapeAssert.PieEqual<double>([
            (1, 1, 2, 5.759586531581287, 6.283185307179586, 0),
            (2, 2, 1, 4.712388980384690, 5.759586531581287, 0),
            (3, 3, 0, 3.141592653589793, 4.712388980384690, 0),
        ], D3.Pie().StartAngle(Math.PI).Invoke([1, 2, 3]));
    }

    // it("pie().endAngle(θ)(data) observes the specified end angle")
    [Fact]
    public void pie_endAngle_theta_data_observes_the_specified_end_angle()
    {
        ShapeAssert.PieEqual<double>([
            (1, 1, 2, 2.6179938779914940, 3.1415926535897927, 0),
            (2, 2, 1, 1.5707963267948966, 2.6179938779914940, 0),
            (3, 3, 0, 0.0000000000000000, 1.5707963267948966, 0),
        ], D3.Pie().EndAngle(Math.PI).Invoke([1, 2, 3]));
    }

    // it("pie().padAngle(δ)(data) observes the specified pad angle")
    [Fact]
    public void pie_padAngle_delta_data_observes_the_specified_pad_angle()
    {
        ShapeAssert.PieEqual<double>([
            (1, 1, 2, 5.1859877559829880, 6.2831853071795850, 0.1),
            (2, 2, 1, 3.0915926535897933, 5.1859877559829880, 0.1),
            (3, 3, 0, 0.0000000000000000, 3.0915926535897933, 0.1),
        ], D3.Pie().PadAngle(0.1).Invoke([1, 2, 3]));
    }

    // it("pie().endAngle(f)(…) propagates the context and arguments to the specified function f")
    [Fact]
    public void pie_endAngle_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        double[] expected = [42];
        IEnumerable<double>? actual = null;
        D3.Pie().EndAngle(d => { actual = d; return double.NaN; }).Invoke(expected);
        Assert.Same(expected, actual);
    }

    // it("pie().padAngle(f)(…) propagates the context and arguments to the specified function f")
    [Fact]
    public void pie_padAngle_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        double[] expected = [42];
        IEnumerable<double>? actual = null;
        D3.Pie().PadAngle(d => { actual = d; return double.NaN; }).Invoke(expected);
        Assert.Same(expected, actual);
    }

    // it("pie().startAngle(θ₀).endAngle(θ₁).padAngle(δ)(data) restricts the pad angle to |θ₁ - θ₀| / data.length")
    [Fact]
    public void pie_startAngle_theta0_endAngle_theta1_padAngle_delta_data_restricts_the_pad_angle_to_abs_theta1_theta0_abs_data_length()
    {
        ShapeAssert.PieEqual<double>([
            (1, 1, 2, 2.0943951023931953, 3.1415926535897930, 1.0471975511965976),
            (2, 2, 1, 1.0471975511965976, 2.0943951023931953, 1.0471975511965976),
            (3, 3, 0, 0.0000000000000000, 1.0471975511965976, 1.0471975511965976),
        ], D3.Pie().StartAngle(0).EndAngle(Math.PI).PadAngle(double.PositiveInfinity).Invoke([1, 2, 3]));
        ShapeAssert.PieEqual<double>([
            (1, 1, 2, -2.0943951023931953, -3.1415926535897930, 1.0471975511965976),
            (2, 2, 1, -1.0471975511965976, -2.0943951023931953, 1.0471975511965976),
            (3, 3, 0, 0.0000000000000000, -1.0471975511965976, 1.0471975511965976),
        ], D3.Pie().StartAngle(0).EndAngle(-Math.PI).PadAngle(double.PositiveInfinity).Invoke([1, 2, 3]));
    }

    // it("pie.sortValues(f) sorts arcs by value per the specified comparator function f")
    [Fact]
    public void pie_sortValues_f_sorts_arcs_by_value_per_the_specified_comparator_function_f()
    {
        var p = D3.Pie();
        ShapeAssert.PieEqual<double>([
            (1, 1, 0, 0.0000000000000000, 1.0471975511965976, 0),
            (3, 3, 2, 3.1415926535897930, 6.2831853071795860, 0),
            (2, 2, 1, 1.0471975511965976, 3.1415926535897930, 0),
        ], p.SortValues((a, b) => a - b).Invoke([1, 3, 2]));
        ShapeAssert.PieEqual<double>([
            (1, 1, 2, 5.2359877559829880, 6.2831853071795850, 0),
            (3, 3, 0, 0.0000000000000000, 3.1415926535897930, 0),
            (2, 2, 1, 3.1415926535897930, 5.2359877559829880, 0),
        ], p.SortValues((a, b) => b - a).Invoke([1, 3, 2]));
        Assert.Null(p.Sort());
    }

    // it("pie.sort(f) sorts arcs by data per the specified comparator function f")
    [Fact]
    public void pie_sort_f_sorts_arcs_by_data_per_the_specified_comparator_function_f()
    {
        var a = new Valued(1, "a");
        var b = new Valued(2, "b");
        var c = new Valued(3, "c");
        var p = D3.Pie<Valued>();
        ShapeAssert.PieEqual<Valued>([
            (a, 1, 0, 0.0000000000000000, 1.0471975511965976, 0),
            (c, 3, 2, 3.1415926535897930, 6.2831853071795860, 0),
            (b, 2, 1, 1.0471975511965976, 3.1415926535897930, 0),
        ], p.Sort((a, b) => Js.StringCompare(a.Name!, b.Name!)).Invoke([a, c, b]));
        ShapeAssert.PieEqual<Valued>([
            (a, 1, 2, 5.2359877559829880, 6.2831853071795850, 0),
            (c, 3, 0, 0.0000000000000000, 3.1415926535897930, 0),
            (b, 2, 1, 3.1415926535897930, 5.2359877559829880, 0),
        ], p.Sort((a, b) => Js.StringCompare(b.Name!, a.Name!)).Invoke([a, c, b]));
        Assert.Null(p.SortValues());
    }
}
