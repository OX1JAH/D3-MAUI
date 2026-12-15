// Port of d3-array/test/median-test.js
namespace D3Net.Tests;

public class MedianTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("median(array) returns the median value for numbers")
    [Fact]
    public void MedianArrayReturnsTheMedianValueForNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Median(new[] { 1.0 }));
        ArrayAssert.StrictEqual(2.5, D3.Median(new double[] { 5, 1, 2, 3 }));
        ArrayAssert.StrictEqual(3, D3.Median(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(11.5, D3.Median(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(11.5, D3.Median(new double[] { 3, 20 }));
    }

    // it("median(array) ignores null, undefined and NaN")
    [Fact]
    public void MedianArrayIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(3, D3.Median(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(3, D3.Median(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.StrictEqual(5, D3.Median(new double?[] { 10, null, 3, null, 5, double.NaN }));
    }

    // it("median(array) can handle large numbers without overflowing")
    [Fact]
    public void MedianArrayCanHandleLargeNumbersWithoutOverflowing()
    {
        ArrayAssert.StrictEqual(double.MaxValue, D3.Median(new[] { double.MaxValue, double.MaxValue }));
        ArrayAssert.StrictEqual(-double.MaxValue, D3.Median(new[] { -double.MaxValue, -double.MaxValue }));
    }

    // it("median(array) returns undefined if the array contains no observed values")
    [Fact]
    public void MedianArrayReturnsUndefinedIfTheArrayContainsNoObservedValues()
    {
        ArrayAssert.StrictEqual(null, D3.Median(System.Array.Empty<double>()));
        ArrayAssert.StrictEqual(null, D3.Median(new double?[] { null }));
        ArrayAssert.StrictEqual(null, D3.Median(new object?[] { null })); // [undefined]
        ArrayAssert.StrictEqual(null, D3.Median(new[] { double.NaN }));
        ArrayAssert.StrictEqual(null, D3.Median(new[] { double.NaN, double.NaN }));
    }

    // it("median(array) coerces strings to numbers")
    [Fact]
    public void MedianArrayCoercesStringsToNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Median(new[] { "1" }));
        ArrayAssert.StrictEqual(3, D3.Median(new[] { "5", "1", "2", "3", "4" }));
        ArrayAssert.StrictEqual(11.5, D3.Median(new[] { "20", "3" }));
        ArrayAssert.StrictEqual(11.5, D3.Median(new[] { "3", "20" }));
        ArrayAssert.StrictEqual(3, D3.Median(new[] { "2", "3", "20" }));
        ArrayAssert.StrictEqual(3, D3.Median(new[] { "20", "3", "2" }));
    }

    // it("median(array) coerces values exactly once")
    [Fact]
    public void MedianArrayCoercesValuesExactlyOnce()
    {
        var array = new object?[] { 1.0, new OneTimeNumber(3) };
        ArrayAssert.StrictEqual(2, D3.Median(array));
        ArrayAssert.StrictEqual(1, D3.Median(array));
    }

    // it("median(array, f) returns the median value for numbers")
    [Fact]
    public void MedianArrayFReturnsTheMedianValueForNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Median(Boxes(1.0), Unbox));
        ArrayAssert.StrictEqual(3, D3.Median(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.StrictEqual(11.5, D3.Median(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.StrictEqual(11.5, D3.Median(Boxes(3.0, 20.0), Unbox));
    }

    // it("median(array, f) ignores null, undefined and NaN")
    [Fact]
    public void MedianArrayFIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(3, D3.Median(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.StrictEqual(3, D3.Median(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.StrictEqual(5, D3.Median(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
    }

    // it("median(array, f) can handle large numbers without overflowing")
    [Fact]
    public void MedianArrayFCanHandleLargeNumbersWithoutOverflowing()
    {
        ArrayAssert.StrictEqual(double.MaxValue, D3.Median(Boxes(double.MaxValue, double.MaxValue), Unbox));
        ArrayAssert.StrictEqual(-double.MaxValue, D3.Median(Boxes(-double.MaxValue, -double.MaxValue), Unbox));
    }

    // it("median(array, f) returns undefined if the array contains no observed values")
    [Fact]
    public void MedianArrayFReturnsUndefinedIfTheArrayContainsNoObservedValues()
    {
        ArrayAssert.StrictEqual(null, D3.Median(Boxes(), Unbox));
        ArrayAssert.StrictEqual(null, D3.Median(Boxes((object?)null), Unbox));
        ArrayAssert.StrictEqual(null, D3.Median(Boxes((object?)null), Unbox)); // [undefined]
        ArrayAssert.StrictEqual(null, D3.Median(Boxes(double.NaN), Unbox));
        ArrayAssert.StrictEqual(null, D3.Median(Boxes(double.NaN, double.NaN), Unbox));
    }

    // it("median(array, f) coerces strings to numbers")
    [Fact]
    public void MedianArrayFCoercesStringsToNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Median(Boxes("1"), Unbox));
        ArrayAssert.StrictEqual(3, D3.Median(Boxes("5", "1", "2", "3", "4"), Unbox));
        ArrayAssert.StrictEqual(11.5, D3.Median(Boxes("20", "3"), Unbox));
        ArrayAssert.StrictEqual(11.5, D3.Median(Boxes("3", "20"), Unbox));
        ArrayAssert.StrictEqual(3, D3.Median(Boxes("2", "3", "20"), Unbox));
        ArrayAssert.StrictEqual(3, D3.Median(Boxes("20", "3", "2"), Unbox));
    }

    // it("median(array, f) coerces values exactly once")
    [Fact]
    public void MedianArrayFCoercesValuesExactlyOnce()
    {
        var array = Boxes(1.0, new OneTimeNumber(3));
        ArrayAssert.StrictEqual(2, D3.Median(array, Unbox));
        ArrayAssert.StrictEqual(1, D3.Median(array, Unbox));
    }

    // it("median(array, f) passes the accessor d, i, and array")
    [Fact]
    public void MedianArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Median(array, (d, i, a) => { results.Add((d, i, a)); return results.Count; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("median(array, f) uses the undefined context")
    [Fact]
    public void MedianArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Median(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }

    // it("medianIndex(array) returns the index")
    [Fact]
    public void MedianIndexArrayReturnsTheIndex()
    {
        Assert.Equal(0, D3.MedianIndex(new double[] { 1, 2 }));
        Assert.Equal(1, D3.MedianIndex(new double[] { 1, 2, 3 }));
        Assert.Equal(2, D3.MedianIndex(new double[] { 1, 3, 2 }));
        Assert.Equal(0, D3.MedianIndex(new double[] { 2, 3, 1 }));
        Assert.Equal(0, D3.MedianIndex(new double[] { 1 }));
        Assert.Equal(-1, D3.MedianIndex(System.Array.Empty<double>()));
    }
}
