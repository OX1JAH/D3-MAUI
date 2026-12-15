// Port of d3-shape/test/stack-test.js
namespace D3Net.Tests;

public class ShapeStackTest
{
    // JS series(series, data, key, index) + assert.deepStrictEqual
    private static void SeriesEqual<T, TKey>(IReadOnlyList<(double[][] points, IReadOnlyList<T> data, TKey key, int index)> expected, List<Series<T, TKey>> actual) where T : class
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int s = 0; s < expected.Count; ++s)
        {
            var (points, data, key, index) = expected[s];
            Assert.Equal(key, actual[s].Key);
            Assert.Equal(index, actual[s].Index);
            Assert.Equal(points.Length, actual[s].Count);
            for (int i = 0; i < points.Length; ++i)
            {
                Assert.Equal(points[i], new[] { actual[s][i][0], actual[s][i][1] });
                Assert.Same(data[i], actual[s][i].Data);
            }
        }
    }

    // JS roundSeries(series)
    private static double[][] RoundSeries(IEnumerable<SeriesPoint> series) =>
        series.Select(point => point.Select(ShapeAssert.Round6).ToArray()).ToArray();

    private static double[][] RoundSeries(double[][] series) =>
        series.Select(point => point.Select(ShapeAssert.Round6).ToArray()).ToArray();

    // it("stack() has the expected defaults")
    [Fact]
    public void stack_has_the_expected_defaults()
    {
        var s = D3.Stack();
        Assert.Empty(s.Keys()([], []));
        Assert.Equal(42, s.Value()(new Dictionary<string, double> { ["foo"] = 42 }, "foo", 0, []));
        Assert.Same(D3.StackOrderNone, s.Order());
        Assert.Same(D3.StackOffsetNone, s.Offset());
    }

    // it("stack(data) computes the stacked series for the given data")
    [Fact]
    public void stack_data_computes_the_stacked_series_for_the_given_data()
    {
        var s = D3.Stack<double[], int>().Keys([0, 1, 2, 3]);
        double[][] data = [[1, 3, 5, 1], [2, 4, 2, 3], [1, 2, 4, 2]];
        SeriesEqual([
            ([[0, 1], [0, 2], [0, 1]], data, 0, 0),
            ([[1, 4], [2, 6], [1, 3]], data, 1, 1),
            ([[4, 9], [6, 8], [3, 7]], data, 2, 2),
            ([[9, 10], [8, 11], [7, 9]], data, 3, 3),
        ], s.Invoke(data));
    }

    // it("stack.keys(array) sets the array of constant keys")
    [Fact]
    public void stack_keys_array_sets_the_array_of_constant_keys()
    {
        var s = D3.Stack().Keys(["0.0", "2.0", "4.0"]);
        Assert.Equal(["0.0", "2.0", "4.0"], s.Keys()([], []));
    }

    // it("stack.keys(function) sets the key accessor function")
    [Fact]
    public void stack_keys_function_sets_the_key_accessor_function()
    {
        var s = D3.Stack().Keys(_ => Js.Split("abc", ""));
        Assert.Equal(["a", "b", "c"], s.Keys()([], []));
    }

    // it("stack(data, arguments…) passes the key accessor any additional arguments")
    [Fact]
    public void stack_data_arguments_etc_passes_the_key_accessor_any_additional_arguments()
    {
        object? A = null;
        object? B = null;
        // JS Object.keys(data[0]) of an array: its indexes as strings
        var s = D3.Stack<double[], string>().Keys((data, args) => { A = args[0]; B = args[1]; return data[0].Select((_, i) => Js.NumberToString(i)); });
        double[][] data = [[1, 3, 5, 1], [2, 4, 2, 3], [1, 2, 4, 2]];
        SeriesEqual([
            ([[0, 1], [0, 2], [0, 1]], data, "0", 0),
            ([[1, 4], [2, 6], [1, 3]], data, "1", 1),
            ([[4, 9], [6, 8], [3, 7]], data, "2", 2),
            ([[9, 10], [8, 11], [7, 9]], data, "3", 3),
        ], s.Invoke(data, "foo", "bar"));
        Assert.Equal("foo", A);
        Assert.Equal("bar", B);
    }

    // it("stack.value(number) sets the constant value")
    [Fact]
    public void stack_value_number_sets_the_constant_value()
    {
        var s = D3.Stack().Value(Js.ToNumber("42.0")); // JS value("42.0") coerces with +
        Assert.Equal(42, s.Value()(null!, null!, 0, null!));
    }

    // it("stack.value(function) sets the value accessor function")
    [Fact]
    public void stack_value_function_sets_the_value_accessor_function()
    {
        Func<IReadOnlyDictionary<string, double>, string, int, IReadOnlyList<IReadOnlyDictionary<string, double>>, double> v = (_, _, _, _) => 42;
        var s = D3.Stack().Value(v);
        Assert.Same(v, s.Value());
    }

    // it("stack(data) passes the value accessor datum, key, index and data")
    [Fact]
    public void stack_data_passes_the_value_accessor_datum_key_index_and_data()
    {
        (IReadOnlyDictionary<string, double> datum, string key, int index, IReadOnlyList<IReadOnlyDictionary<string, double>> data)? actual = null;
        var s = D3.Stack().Keys(["foo"]).Value((d, k, i, data) => { actual = (d, k, i, data); return 2; });
        IReadOnlyDictionary<string, double>[] data = [new Dictionary<string, double> { ["foo"] = 1 }];
        SeriesEqual([([[0, 2]], data, "foo", 0)], s.Invoke(data));
        Assert.Same(data[0], actual!.Value.datum);
        Assert.Equal("foo", actual.Value.key);
        Assert.Equal(0, actual.Value.index);
        Assert.Same(data, actual.Value.data);
    }

    // it("stack(data) coerces the return value of the value accessor to a number")
    // JS returns "2.0" and stack coerces it with +; the C# accessor returns a number, so the coercion is explicit.
    [Fact]
    public void stack_data_coerces_the_return_value_of_the_value_accessor_to_a_number()
    {
        var s = D3.Stack().Keys(["foo"]).Value((_, _) => Js.ToNumber("2.0"));
        IReadOnlyDictionary<string, double>[] data = [new Dictionary<string, double> { ["foo"] = 1 }];
        SeriesEqual([([[0, 2]], data, "foo", 0)], s.Invoke(data));
    }

    // it("stack.order(null) is equivalent to stack.order(stackOrderNone)")
    [Fact]
    public void stack_order_null_is_equivalent_to_stack_order_stackOrderNone()
    {
        var s = D3.Stack().Order(null);
        Assert.Same(D3.StackOrderNone, s.Order());
        Assert.IsType<StackOrder>(s.Order());
    }

    // it("stack.order(function) sets the order function")
    [Fact]
    public void stack_order_function_sets_the_order_function()
    {
        var s = D3.Stack<double[], int>().Keys([0, 1, 2, 3]).Order(D3.StackOrderReverse);
        double[][] data = [[1, 3, 5, 1], [2, 4, 2, 3], [1, 2, 4, 2]];
        Assert.Same(D3.StackOrderReverse, s.Order());
        SeriesEqual([
            ([[9, 10], [9, 11], [8, 9]], data, 0, 3),
            ([[6, 9], [5, 9], [6, 8]], data, 1, 2),
            ([[1, 6], [3, 5], [2, 6]], data, 2, 1),
            ([[0, 1], [0, 3], [0, 2]], data, 3, 0),
        ], s.Invoke(data));
    }

    // it("stack.offset(null) is equivalent to stack.offset(stackOffsetNone)")
    [Fact]
    public void stack_offset_null_is_equivalent_to_stack_offset_stackOffsetNone()
    {
        var s = D3.Stack().Offset(null);
        Assert.Same(D3.StackOffsetNone, s.Offset());
        Assert.IsType<StackOffset>(s.Offset());
    }

    // it("stack.offset(function) sets the offset function")
    [Fact]
    public void stack_offset_function_sets_the_offset_function()
    {
        var s = D3.Stack<double[], int>().Keys([0, 1, 2, 3]).Offset(D3.StackOffsetExpand);
        double[][] data = [[1, 3, 5, 1], [2, 4, 2, 3], [1, 2, 4, 2]];
        Assert.Same(D3.StackOffsetExpand, s.Offset());
        double[][][] expected = [
            [[0 / 10.0, 1 / 10.0], [0 / 11.0, 2 / 11.0], [0 / 9.0, 1 / 9.0]],
            [[1 / 10.0, 4 / 10.0], [2 / 11.0, 6 / 11.0], [1 / 9.0, 3 / 9.0]],
            [[4 / 10.0, 9 / 10.0], [6 / 11.0, 8 / 11.0], [3 / 9.0, 7 / 9.0]],
            [[9 / 10.0, 10 / 10.0], [8 / 11.0, 11 / 11.0], [7 / 9.0, 9 / 9.0]],
        ];
        ShapeAssert.DeepEqual(expected.Select(RoundSeries).ToArray(), s.Invoke(data).Select(RoundSeries).ToArray());
    }
}
