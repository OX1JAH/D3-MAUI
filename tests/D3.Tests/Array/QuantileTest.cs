// Port of d3-array/test/quantile-test.js
namespace D3Net.Tests;

public class QuantileTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    private static double Utc(int year, int month, int day, int hour = 0) =>
        (new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Utc) - DateTime.UnixEpoch).TotalMilliseconds;

    // it("quantileSorted(array, p) requires sorted numeric input, quantile doesn't")
    [Fact]
    public void QuantileSortedArrayPRequiresSortedNumericInputQuantileDoesnT()
    {
        ArrayAssert.StrictEqual(1, D3.QuantileSorted(new double[] { 1, 2, 3, 4 }, 0));
        ArrayAssert.StrictEqual(4, D3.QuantileSorted(new double[] { 1, 2, 3, 4 }, 1));
        ArrayAssert.StrictEqual(4, D3.QuantileSorted(new double[] { 4, 3, 2, 1 }, 0));
        ArrayAssert.StrictEqual(1, D3.QuantileSorted(new double[] { 4, 3, 2, 1 }, 1));
        ArrayAssert.StrictEqual(1, D3.Quantile(new double[] { 1, 2, 3, 4 }, 0));
        ArrayAssert.StrictEqual(4, D3.Quantile(new double[] { 1, 2, 3, 4 }, 1));
        ArrayAssert.StrictEqual(1, D3.Quantile(new double[] { 4, 3, 2, 1 }, 0));
        ArrayAssert.StrictEqual(4, D3.Quantile(new double[] { 4, 3, 2, 1 }, 1));
    }

    // it("quantile() accepts an iterable")
    [Fact]
    public void QuantileAcceptsAnIterable()
    {
        ArrayAssert.StrictEqual(4, D3.Quantile(new InternSet<double>(new double[] { 1, 2, 3, 4 }), 1));
    }

    // it("quantile(array, p) uses the R-7 method")
    [Fact]
    public void QuantileArrayPUsesTheR7Method()
    {
        var even = new double[] { 3, 6, 7, 8, 8, 10, 13, 15, 16, 20 };
        ArrayAssert.StrictEqual(3, D3.Quantile(even, 0));
        ArrayAssert.StrictEqual(7.25, D3.Quantile(even, 0.25));
        ArrayAssert.StrictEqual(9, D3.Quantile(even, 0.5));
        ArrayAssert.StrictEqual(14.5, D3.Quantile(even, 0.75));
        ArrayAssert.StrictEqual(20, D3.Quantile(even, 1));
        var odd = new double[] { 3, 6, 7, 8, 8, 9, 10, 13, 15, 16, 20 };
        ArrayAssert.StrictEqual(3, D3.Quantile(odd, 0));
        ArrayAssert.StrictEqual(7.5, D3.Quantile(odd, 0.25));
        ArrayAssert.StrictEqual(9, D3.Quantile(odd, 0.5));
        ArrayAssert.StrictEqual(14, D3.Quantile(odd, 0.75));
        ArrayAssert.StrictEqual(20, D3.Quantile(odd, 1));
    }

    // it("quantile(array, p) coerces values to numbers")
    [Fact]
    public void QuantileArrayPCoercesValuesToNumbers()
    {
        var strings = new[] { "1", "2", "3", "4" };
        ArrayAssert.StrictEqual(2, D3.Quantile(strings, 1.0 / 3));
        ArrayAssert.StrictEqual(2.5, D3.Quantile(strings, 1.0 / 2));
        ArrayAssert.StrictEqual(3, D3.Quantile(strings, 2.0 / 3));
        var dates = new[] { new DateTime(2011, 1, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2012, 1, 1, 0, 0, 0, DateTimeKind.Utc) };
        ArrayAssert.StrictEqual(Utc(2011, 1, 1), D3.Quantile(dates, 0));
        ArrayAssert.StrictEqual(Utc(2011, 7, 2, 12), D3.Quantile(dates, 1.0 / 2));
        ArrayAssert.StrictEqual(Utc(2012, 1, 1), D3.Quantile(dates, 1));
    }

    // it("quantile(array, p) returns an exact value for integer p-values")
    [Fact]
    public void QuantileArrayPReturnsAnExactValueForIntegerPValues()
    {
        var data = new double[] { 1, 2, 3, 4 };
        ArrayAssert.StrictEqual(2, D3.Quantile(data, 1.0 / 3));
        ArrayAssert.StrictEqual(3, D3.Quantile(data, 2.0 / 3));
    }

    // it("quantile(array, p) returns the expected value for integer or fractional p")
    [Fact]
    public void QuantileArrayPReturnsTheExpectedValueForIntegerOrFractionalP()
    {
        var data = new double[] { 3, 1, 2, 4, 0 };
        ArrayAssert.StrictEqual(0, D3.Quantile(data, 0.0 / 4));
        ArrayAssert.StrictEqual(0.1, D3.Quantile(data, 0.1 / 4));
        ArrayAssert.StrictEqual(1, D3.Quantile(data, 1.0 / 4));
        ArrayAssert.StrictEqual(1.5, D3.Quantile(data, 1.5 / 4));
        ArrayAssert.StrictEqual(2, D3.Quantile(data, 2.0 / 4));
        ArrayAssert.StrictEqual(2.5, D3.Quantile(data, 2.5 / 4));
        ArrayAssert.StrictEqual(3, D3.Quantile(data, 3.0 / 4));
        ArrayAssert.StrictEqual(3.2, D3.Quantile(data, 3.2 / 4));
        ArrayAssert.StrictEqual(4, D3.Quantile(data, 4.0 / 4));
    }

    // it("quantile(array, p) returns the first value for p = 0")
    [Fact]
    public void QuantileArrayPReturnsTheFirstValueForP0()
    {
        var data = new double[] { 1, 2, 3, 4 };
        ArrayAssert.StrictEqual(1, D3.Quantile(data, 0));
    }

    // it("quantile(array, p) returns the last value for p = 1")
    [Fact]
    public void QuantileArrayPReturnsTheLastValueForP1()
    {
        var data = new double[] { 1, 2, 3, 4 };
        ArrayAssert.StrictEqual(4, D3.Quantile(data, 1));
    }

    // it("quantile(array, p) returns undefined if p is not a number")
    [Fact]
    public void QuantileArrayPReturnsUndefinedIfPIsNotANumber()
    {
        // p is a double in C#: undefined and "no" coerce to NaN, null coerces to 0 (+null is 0).
        ArrayAssert.StrictEqual(null, D3.Quantile(new double[] { 1, 2, 3 }, double.NaN)); // quantile([1, 2, 3])
        ArrayAssert.StrictEqual(null, D3.Quantile(new double[] { 1, 2, 3 }, Js.ToNumber("no")));
        ArrayAssert.StrictEqual(null, D3.Quantile(new double[] { 1, 2, 3 }, double.NaN));
        ArrayAssert.StrictEqual(1, D3.Quantile(new double[] { 1, 2, 3 }, Js.ToNumber((object?)null))); // +null is 0
    }

    // it("quantile(array, p, f) observes the specified accessor")
    [Fact]
    public void QuantileArrayPFObservesTheSpecifiedAccessor()
    {
        ArrayAssert.StrictEqual(2.5, D3.Quantile(Boxes(1.0, 2.0, 3.0, 4.0), 0.5, Unbox));
        ArrayAssert.StrictEqual(1, D3.Quantile(Boxes(1.0, 2.0, 3.0, 4.0), 0, Unbox));
        ArrayAssert.StrictEqual(4, D3.Quantile(Boxes(1.0, 2.0, 3.0, 4.0), 1, Unbox));
        ArrayAssert.StrictEqual(2, D3.Quantile(Boxes(2.0), 0, Unbox));
        ArrayAssert.StrictEqual(2, D3.Quantile(Boxes(2.0), 0.5, Unbox));
        ArrayAssert.StrictEqual(2, D3.Quantile(Boxes(2.0), 1, Unbox));
        ArrayAssert.StrictEqual(null, D3.Quantile(Boxes(), 0, Unbox));
        ArrayAssert.StrictEqual(null, D3.Quantile(Boxes(), 0.5, Unbox));
        ArrayAssert.StrictEqual(null, D3.Quantile(Boxes(), 1, Unbox));
    }

    // it("quantileIndex(array, p) returns the index")
    [Fact]
    public void QuantileIndexArrayPReturnsTheIndex()
    {
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1, 2 }, 0.2));
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1, 2, 3 }, 0.2));
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1, 3, 2 }, 0.2));
        Assert.Equal(2, D3.QuantileIndex(new double[] { 2, 3, 1 }, 0.2));
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1 }, 0.2));
        Assert.Equal(-1, D3.QuantileIndex(System.Array.Empty<double>(), 0.2));
    }

    // it("quantileIndex(array, 0) returns the minimum index")
    [Fact]
    public void QuantileIndexArray0ReturnsTheMinimumIndex()
    {
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1, 2 }, 0));
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1, 2, 3 }, 0));
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1, 3, 2 }, 0));
        Assert.Equal(2, D3.QuantileIndex(new double[] { 2, 3, 1 }, 0));
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1 }, 0));
        Assert.Equal(-1, D3.QuantileIndex(System.Array.Empty<double>(), 0));
    }

    // it("quantileIndex(array, 1) returns the maximum index")
    [Fact]
    public void QuantileIndexArray1ReturnsTheMaximumIndex()
    {
        Assert.Equal(1, D3.QuantileIndex(new double[] { 1, 2 }, 1));
        Assert.Equal(2, D3.QuantileIndex(new double[] { 1, 2, 3 }, 1));
        Assert.Equal(1, D3.QuantileIndex(new double[] { 1, 3, 2 }, 1));
        Assert.Equal(1, D3.QuantileIndex(new double[] { 2, 3, 1 }, 1));
        Assert.Equal(0, D3.QuantileIndex(new double[] { 1 }, 1));
        Assert.Equal(-1, D3.QuantileIndex(System.Array.Empty<double>(), 1));
    }

    // it("quantileIndex(array, 0.5) handles undefined values")
    [Fact]
    public void QuantileIndexArray05HandlesUndefinedValues()
    {
        Assert.Equal(4, D3.QuantileIndex(new double?[] { 1, 1, 1, null, 2, 3, 3, 3 }, 0.5));
        Assert.Equal(4, D3.QuantileIndex(new double?[] { 1, 1, 1, null, 2, 3, 3, 3 }, 0.5, (double? d) => d));
    }

    // it("quantileIndex(array, 0.5) returns the first of equivalent values")
    [Fact]
    public void QuantileIndexArray05ReturnsTheFirstOfEquivalentValues()
    {
        Assert.Equal(4, D3.QuantileIndex(new double[] { 1, 1, 1, 2, 2, 3, 3, 3 }, 0.5));
    }
}
