// Port of d3-array/test/fcumsum-test.js
namespace D3Net.Tests;

public class FcumsumTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    private static double Lastc<T>(IEnumerable<T> values)
    {
        var array = D3.Fcumsum(values);
        return array[^1];
    }

    private static double Lastc<T, TValue>(IEnumerable<T> values, Func<T, TValue> valueof)
    {
        var array = D3.Fcumsum(values, valueof);
        return array[^1];
    }

    private static double Lastc<T, TValue>(IEnumerable<T> values, Func<T, int, IEnumerable<T>, TValue> valueof)
    {
        var array = D3.Fcumsum(values, valueof);
        return array[^1];
    }

    // it("fcumsum(array) returns a Float64Array of the expected length")
    [Fact]
    public void FcumsumArrayReturnsAFloat64ArrayOfTheExpectedLength()
    {
        var A = new[] { 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1 };
        var R = D3.Cumsum(A); // sic: the upstream test calls cumsum here
        Assert.IsType<double[]>(R);
        Assert.Equal(A.Length, R.Length);
    }

    // it("fcumsum(array) is an exact cumsum")
    [Fact]
    public void FcumsumArrayIsAnExactCumsum()
    {
        ArrayAssert.StrictEqual(1, Lastc(new[] { 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1 }));
        ArrayAssert.StrictEqual(0, Lastc(new[] { 0.3, 0.3, 0.3, 0.3, 0.3, 0.3, 0.3, 0.3, 0.3, 0.3, -0.3, -0.3, -0.3, -0.3, -0.3, -0.3, -0.3, -0.3, -0.3, -0.3 }));
        ArrayAssert.StrictEqual(23, Lastc(Boxes("20", "3"), Unbox));
    }

    // it("fcumsum(array) returns the fsum of the specified numbers")
    [Fact]
    public void FcumsumArrayReturnsTheFsumOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(1, Lastc(new[] { 1.0 }));
        ArrayAssert.StrictEqual(15, Lastc(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(23, Lastc(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(23, Lastc(new double[] { 3, 20 }));
    }

    // it("fcumsum(array) observes values that can be coerced to numbers")
    [Fact]
    public void FcumsumArrayObservesValuesThatCanBeCoercedToNumbers()
    {
        ArrayAssert.StrictEqual(23, Lastc(new[] { "20", "3" }));
        ArrayAssert.StrictEqual(23, Lastc(new[] { "3", "20" }));
        ArrayAssert.StrictEqual(23, Lastc(new object?[] { "3", 20.0 }));
        ArrayAssert.StrictEqual(23, Lastc(new object?[] { 20.0, "3" }));
        ArrayAssert.StrictEqual(23, Lastc(new object?[] { 3.0, "20" }));
        ArrayAssert.StrictEqual(23, Lastc(new object?[] { "20", 3.0 }));
    }

    // it("fcumsum(array) ignores non-numeric values")
    [Fact]
    public void FcumsumArrayIgnoresNonNumericValues()
    {
        ArrayAssert.StrictEqual(0, Lastc(new[] { "a", "b", "c" }));
        ArrayAssert.StrictEqual(3, Lastc(new object?[] { "a", 1.0, "2" }));
    }

    // it("fcumsum(array) ignores null, undefined and NaN")
    [Fact]
    public void FcumsumArrayIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(15, Lastc(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(15, Lastc(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.StrictEqual(18, Lastc(new double?[] { 10, null, 3, null, 5, double.NaN }));
    }

    // it("fcumsum(array) returns an array of zeros if there are no numbers")
    [Fact]
    public void FcumsumArrayReturnsAnArrayOfZerosIfThereAreNoNumbers()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Fcumsum(System.Array.Empty<double>()));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Fcumsum(new[] { double.NaN }));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Fcumsum(new object?[] { null }));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0 }, D3.Fcumsum(new object?[] { null, double.NaN }));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0, 0 }, D3.Fcumsum(new object?[] { null, double.NaN, new object() }));
    }

    // it("fcumsum(array, f) returns the fsum of the specified numbers")
    [Fact]
    public void FcumsumArrayFReturnsTheFsumOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(1, Lastc(Boxes(1.0), Unbox));
        ArrayAssert.StrictEqual(15, Lastc(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.StrictEqual(23, Lastc(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.StrictEqual(23, Lastc(Boxes(3.0, 20.0), Unbox));
    }

    // it("fcumsum(array, f) observes values that can be coerced to numbers")
    [Fact]
    public void FcumsumArrayFObservesValuesThatCanBeCoercedToNumbers()
    {
        ArrayAssert.StrictEqual(23, Lastc(Boxes("20", "3"), Unbox));
        ArrayAssert.StrictEqual(23, Lastc(Boxes("3", "20"), Unbox));
        ArrayAssert.StrictEqual(23, Lastc(Boxes("3", 20.0), Unbox));
        ArrayAssert.StrictEqual(23, Lastc(Boxes(20.0, "3"), Unbox));
        ArrayAssert.StrictEqual(23, Lastc(Boxes(3.0, "20"), Unbox));
        ArrayAssert.StrictEqual(23, Lastc(Boxes("20", 3.0), Unbox));
    }

    // it("fcumsum(array, f) ignores non-numeric values")
    [Fact]
    public void FcumsumArrayFIgnoresNonNumericValues()
    {
        ArrayAssert.StrictEqual(0, Lastc(Boxes("a", "b", "c"), Unbox));
        ArrayAssert.StrictEqual(3, Lastc(Boxes("a", 1.0, "2"), Unbox));
    }

    // it("fcumsum(array, f) ignores null, undefined and NaN")
    [Fact]
    public void FcumsumArrayFIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(15, Lastc(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.StrictEqual(15, Lastc(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.StrictEqual(18, Lastc(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
    }

    // it("fcumsum(array, f) returns zero if there are no numbers")
    [Fact]
    public void FcumsumArrayFReturnsZeroIfThereAreNoNumbers()
    {
        ArrayAssert.DeepStrictEqual(System.Array.Empty<double>(), D3.Fcumsum(Boxes(), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Fcumsum(Boxes(double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0 }, D3.Fcumsum(Boxes((object?)null), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0 }, D3.Fcumsum(Boxes(null, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 0, 0 }, D3.Fcumsum(Boxes(null, double.NaN, new object()), Unbox));
    }

    // it("fcumsum(array, f) passes the accessor d, i, and array")
    [Fact]
    public void FcumsumArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        Lastc(array, (string d, int i, IEnumerable<string> a) => { results.Add((d, i, a)); return results.Count; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("fcumsum(array, f) uses the undefined context")
    [Fact]
    public void FcumsumArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        Lastc(new[] { 1.0, 2.0 }, (double d) => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
