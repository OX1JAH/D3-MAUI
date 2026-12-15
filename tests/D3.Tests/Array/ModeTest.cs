// Port of d3-array/test/mode-test.js
namespace D3Net.Tests;

public class ModeTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("mode(array) returns the most frequent value for numbers")
    [Fact]
    public void ModeArrayReturnsTheMostFrequentValueForNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Mode(new[] { 1.0 }));
        ArrayAssert.StrictEqual(1, D3.Mode(new double[] { 5, 1, 1, 3, 4 }));
    }

    // it("mode(array) returns the most frequent value for strings")
    [Fact]
    public void ModeArrayReturnsTheMostFrequentValueForStrings()
    {
        Assert.Equal("1", D3.Mode(new[] { "1" }));
        Assert.Equal("1", D3.Mode(new[] { "5", "1", "1", "3", "4" }));
    }

    // it("mode(array) returns the most frequent value for heterogenous types")
    [Fact]
    public void ModeArrayReturnsTheMostFrequentValueForHeterogenousTypes()
    {
        ArrayAssert.DeepStrictEqual("1", D3.Mode(new object?[] { "1" }));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(new object?[] { "5", "1", "1", 2.0, 2.0, "2", 1.0, 1.0, 1.0, "3", "4" }));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(new object?[] { "5", 2.0, 2.0, "2", "2", 1.0, 1.0, 1.0, "3", "4" }));
    }

    // it("mode(array) returns the first of the most frequent values")
    [Fact]
    public void ModeArrayReturnsTheFirstOfTheMostFrequentValues()
    {
        Assert.Equal("1", D3.Mode(new[] { "5", "1", "1", "2", "2", "3", "4" }));
    }

    // it("mode(array) ignores null, undefined and NaN")
    [Fact]
    public void ModeArrayIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        ArrayAssert.StrictEqual(1, D3.Mode(new double[] { double.NaN, 1, 1, 3, 4, 5 }));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(new object?[] { o, 1.0, null, null, 1.0, null }));
        ArrayAssert.StrictEqual(1, D3.Mode(new double[] { 1, double.NaN, double.NaN, 1, 5, double.NaN }));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(new object?[] { 1.0, o, o, 1.0, 5.0, o }));
        ArrayAssert.StrictEqual(1, D3.Mode(new double?[] { 1, null, null, 1, 5, null }));
    }

    // it("mode(array) returns undefined if the array contains no comparable values")
    [Fact]
    public void ModeArrayReturnsUndefinedIfTheArrayContainsNoComparableValues()
    {
        Assert.Null(D3.Mode(System.Array.Empty<double>()));
        Assert.Null(D3.Mode(new double?[] { null }));
        Assert.Null(D3.Mode(new object?[] { null })); // [undefined]
        Assert.Null(D3.Mode(new[] { double.NaN }));
        Assert.Null(D3.Mode(new[] { double.NaN, double.NaN }));
    }

    // it("mode(array, f) returns the most frequent value for numbers")
    [Fact]
    public void ModeArrayFReturnsTheMostFrequentValueForNumbers()
    {
        ArrayAssert.DeepStrictEqual(1, D3.Mode(Boxes(1.0), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(Boxes(5.0, 1.0, 1.0, 3.0, 4.0), Unbox));
    }

    // it("mode(array, f) returns the most frequent value for strings")
    [Fact]
    public void ModeArrayFReturnsTheMostFrequentValueForStrings()
    {
        ArrayAssert.DeepStrictEqual("1", D3.Mode(Boxes("1"), Unbox));
        ArrayAssert.DeepStrictEqual("1", D3.Mode(Boxes("5", "1", "1", "3", "4"), Unbox));
    }

    // it("mode(array, f) returns the most frequent value for heterogenous types")
    [Fact]
    public void ModeArrayFReturnsTheMostFrequentValueForHeterogenousTypes()
    {
        ArrayAssert.DeepStrictEqual("1", D3.Mode(Boxes("1"), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(Boxes("5", "1", "1", 2.0, 2.0, "2", 1.0, 1.0, 1.0, "3", "4"), Unbox));
    }

    // it("mode(array, f) returns the first of the most frequent values")
    [Fact]
    public void ModeArrayFReturnsTheFirstOfTheMostFrequentValues()
    {
        ArrayAssert.DeepStrictEqual("1", D3.Mode(Boxes("5", "1", "1", "2", "2", "3", "4"), Unbox));
    }

    // it("mode(array, f) ignores null, undefined and NaN")
    [Fact]
    public void ModeArrayFIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        ArrayAssert.DeepStrictEqual(1, D3.Mode(Boxes(double.NaN, 1.0, 1.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(Boxes(o, 1.0, null, null, 1.0, null), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(Boxes(1.0, double.NaN, double.NaN, 1.0, 5.0, double.NaN), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(Boxes(1.0, o, o, 1.0, 5.0, o), Unbox));
        ArrayAssert.DeepStrictEqual(1, D3.Mode(Boxes(1.0, null, null, 1.0, 5.0, null), Unbox));
    }

    // it("mode(array, f) returns undefined if the array contains no comparable values")
    [Fact]
    public void ModeArrayFReturnsUndefinedIfTheArrayContainsNoComparableValues()
    {
        Assert.Null(D3.Mode(Boxes(), Unbox));
        Assert.Null(D3.Mode(Boxes((object?)null), Unbox));
        Assert.Null(D3.Mode(Boxes((object?)null), Unbox)); // [undefined]
        Assert.Null(D3.Mode(Boxes(double.NaN), Unbox));
        Assert.Null(D3.Mode(Boxes(double.NaN, double.NaN), Unbox));
    }

    // it("mode(array, f) passes the accessor d, i, and array")
    [Fact]
    public void ModeArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Mode(array, (d, i, a) => { results.Add((d, i, a)); return (double?)results.Count; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("mode(array, f) uses the undefined context")
    [Fact]
    public void ModeArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Mode(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
