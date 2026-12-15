// Port of d3-array/test/mean-test.js
namespace D3Net.Tests;

public class MeanTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("mean(array) returns the mean value for numbers")
    [Fact]
    public void MeanArrayReturnsTheMeanValueForNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Mean(new[] { 1.0 }));
        ArrayAssert.StrictEqual(3, D3.Mean(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(11.5, D3.Mean(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(11.5, D3.Mean(new double[] { 3, 20 }));
    }

    // it("mean(array) ignores null, undefined and NaN")
    [Fact]
    public void MeanArrayIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(3, D3.Mean(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(3, D3.Mean(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.StrictEqual(6, D3.Mean(new double?[] { 10, null, 3, null, 5, double.NaN }));
    }

    // it("mean(array) returns undefined if the array contains no observed values")
    [Fact]
    public void MeanArrayReturnsUndefinedIfTheArrayContainsNoObservedValues()
    {
        ArrayAssert.StrictEqual(null, D3.Mean(System.Array.Empty<double>()));
        ArrayAssert.StrictEqual(null, D3.Mean(new double?[] { null }));
        ArrayAssert.StrictEqual(null, D3.Mean(new object?[] { null })); // [undefined]
        ArrayAssert.StrictEqual(null, D3.Mean(new[] { double.NaN }));
        ArrayAssert.StrictEqual(null, D3.Mean(new[] { double.NaN, double.NaN }));
    }

    // it("mean(array) coerces values to numbers")
    [Fact]
    public void MeanArrayCoercesValuesToNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Mean(new[] { "1" }));
        ArrayAssert.StrictEqual(3, D3.Mean(new[] { "5", "1", "2", "3", "4" }));
        ArrayAssert.StrictEqual(11.5, D3.Mean(new[] { "20", "3" }));
        ArrayAssert.StrictEqual(11.5, D3.Mean(new[] { "3", "20" }));
    }

    // it("mean(array) coerces values exactly once")
    [Fact]
    public void MeanArrayCoercesValuesExactlyOnce()
    {
        var numbers = new object?[] { 1.0, new OneTimeNumber(3) };
        ArrayAssert.StrictEqual(2, D3.Mean(numbers));
        ArrayAssert.StrictEqual(1, D3.Mean(numbers));
    }

    // it("mean(array, f) returns the mean value for numbers")
    [Fact]
    public void MeanArrayFReturnsTheMeanValueForNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Mean(Boxes(1.0), Unbox));
        ArrayAssert.StrictEqual(3, D3.Mean(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.StrictEqual(11.5, D3.Mean(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.StrictEqual(11.5, D3.Mean(Boxes(3.0, 20.0), Unbox));
    }

    // it("mean(array, f) ignores null, undefined and NaN")
    [Fact]
    public void MeanArrayFIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(3, D3.Mean(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.StrictEqual(3, D3.Mean(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.StrictEqual(6, D3.Mean(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
    }

    // it("mean(array, f) returns undefined if the array contains no observed values")
    [Fact]
    public void MeanArrayFReturnsUndefinedIfTheArrayContainsNoObservedValues()
    {
        ArrayAssert.StrictEqual(null, D3.Mean(Boxes(), Unbox));
        ArrayAssert.StrictEqual(null, D3.Mean(Boxes((object?)null), Unbox));
        ArrayAssert.StrictEqual(null, D3.Mean(Boxes((object?)null), Unbox)); // [undefined]
        ArrayAssert.StrictEqual(null, D3.Mean(Boxes(double.NaN), Unbox));
        ArrayAssert.StrictEqual(null, D3.Mean(Boxes(double.NaN, double.NaN), Unbox));
    }

    // it("mean(array, f) coerces values to numbers")
    [Fact]
    public void MeanArrayFCoercesValuesToNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Mean(Boxes("1"), Unbox));
        ArrayAssert.StrictEqual(3, D3.Mean(Boxes("5", "1", "2", "3", "4"), Unbox));
        ArrayAssert.StrictEqual(11.5, D3.Mean(Boxes("20", "3"), Unbox));
        ArrayAssert.StrictEqual(11.5, D3.Mean(Boxes("3", "20"), Unbox));
    }

    // it("mean(array, f) coerces values exactly once")
    [Fact]
    public void MeanArrayFCoercesValuesExactlyOnce()
    {
        var numbers = Boxes(1.0, new OneTimeNumber(3));
        ArrayAssert.StrictEqual(2, D3.Mean(numbers, Unbox));
        ArrayAssert.StrictEqual(1, D3.Mean(numbers, Unbox));
    }

    // it("mean(array, f) passes the accessor d, i, and array")
    [Fact]
    public void MeanArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var strings = new[] { "a", "b", "c" };
        D3.Mean(strings, (d, i, a) => { results.Add((d, i, a)); return results.Count; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, strings), ("b", 1, strings), ("c", 2, strings) }, results);
    }

    // it("mean(array, f) uses the undefined context")
    [Fact]
    public void MeanArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Mean(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
