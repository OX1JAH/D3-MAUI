// Port of d3-array/test/maxIndex-test.js
namespace D3Net.Tests;

public class MaxIndexTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("maxIndex(array) returns the index of the greatest numeric value for numbers")
    [Fact]
    public void MaxIndexArrayReturnsTheIndexOfTheGreatestNumericValueForNumbers()
    {
        Assert.Equal(0, D3.MaxIndex(new[] { 1.0 }));
        Assert.Equal(0, D3.MaxIndex(new double[] { 5, 1, 2, 3, 4 }));
        Assert.Equal(0, D3.MaxIndex(new double[] { 20, 3 }));
        Assert.Equal(1, D3.MaxIndex(new double[] { 3, 20 }));
    }

    // it("maxIndex(array) returns the greatest lexicographic value for strings")
    [Fact]
    public void MaxIndexArrayReturnsTheGreatestLexicographicValueForStrings()
    {
        Assert.Equal(0, D3.MaxIndex(new[] { "c", "a", "b" }));
        Assert.Equal(1, D3.MaxIndex(new[] { "20", "3" }));
        Assert.Equal(0, D3.MaxIndex(new[] { "3", "20" }));
    }

    // it("maxIndex(array) ignores null, undefined and NaN")
    [Fact]
    public void MaxIndexArrayIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        Assert.Equal(5, D3.MaxIndex(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        Assert.Equal(5, D3.MaxIndex(new object?[] { o, 1.0, 2.0, 3.0, 4.0, 5.0 }));
        Assert.Equal(4, D3.MaxIndex(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        Assert.Equal(4, D3.MaxIndex(new object?[] { 1.0, 2.0, 3.0, 4.0, 5.0, o }));
        Assert.Equal(0, D3.MaxIndex(new double?[] { 10, null, 3, null, 5, double.NaN }));
        Assert.Equal(0, D3.MaxIndex(new double?[] { -1, null, -3, null, -5, double.NaN }));
    }

    // it("maxIndex(array) compares heterogenous types as numbers")
    [Fact]
    public void MaxIndexArrayComparesHeterogenousTypesAsNumbers()
    {
        Assert.Equal(0, D3.MaxIndex(new object?[] { 20.0, "3" }));
        Assert.Equal(0, D3.MaxIndex(new object?[] { "20", 3.0 }));
        Assert.Equal(1, D3.MaxIndex(new object?[] { 3.0, "20" }));
        Assert.Equal(1, D3.MaxIndex(new object?[] { "3", 20.0 }));
    }

    // it("maxIndex(array) returns -1 if the array contains no numbers")
    [Fact]
    public void MaxIndexArrayReturnsMinus1IfTheArrayContainsNoNumbers()
    {
        Assert.Equal(-1, D3.MaxIndex(System.Array.Empty<double>()));
        Assert.Equal(-1, D3.MaxIndex(new double?[] { null }));
        Assert.Equal(-1, D3.MaxIndex(new object?[] { null }));
        Assert.Equal(-1, D3.MaxIndex(new[] { double.NaN }));
        Assert.Equal(-1, D3.MaxIndex(new[] { double.NaN, double.NaN }));
    }

    // it("maxIndex(array, f) returns the greatest numeric value for numbers")
    [Fact]
    public void MaxIndexArrayFReturnsTheGreatestNumericValueForNumbers()
    {
        Assert.Equal(0, D3.MaxIndex(Boxes(1.0), Unbox));
        Assert.Equal(0, D3.MaxIndex(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        Assert.Equal(0, D3.MaxIndex(Boxes(20.0, 3.0), Unbox));
        Assert.Equal(1, D3.MaxIndex(Boxes(3.0, 20.0), Unbox));
    }

    // it("maxIndex(array, f) returns the greatest lexicographic value for strings")
    [Fact]
    public void MaxIndexArrayFReturnsTheGreatestLexicographicValueForStrings()
    {
        Assert.Equal(0, D3.MaxIndex(Boxes("c", "a", "b"), Unbox));
        Assert.Equal(1, D3.MaxIndex(Boxes("20", "3"), Unbox));
        Assert.Equal(0, D3.MaxIndex(Boxes("3", "20"), Unbox));
    }

    // it("maxIndex(array, f) ignores null, undefined and NaN")
    [Fact]
    public void MaxIndexArrayFIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        Assert.Equal(5, D3.MaxIndex(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        Assert.Equal(5, D3.MaxIndex(Boxes(o, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        Assert.Equal(4, D3.MaxIndex(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        Assert.Equal(4, D3.MaxIndex(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, o), Unbox));
        Assert.Equal(0, D3.MaxIndex(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
        Assert.Equal(0, D3.MaxIndex(Boxes(-1.0, null, -3.0, null, -5.0, double.NaN), Unbox));
    }

    // it("maxIndex(array, f) compares heterogenous types as numbers")
    [Fact]
    public void MaxIndexArrayFComparesHeterogenousTypesAsNumbers()
    {
        Assert.Equal(0, D3.MaxIndex(Boxes(20.0, "3"), Unbox));
        Assert.Equal(0, D3.MaxIndex(Boxes("20", 3.0), Unbox));
        Assert.Equal(1, D3.MaxIndex(Boxes(3.0, "20"), Unbox));
        Assert.Equal(1, D3.MaxIndex(Boxes("3", 20.0), Unbox));
    }

    // it("maxIndex(array, f) returns -1 if the array contains no observed values")
    [Fact]
    public void MaxIndexArrayFReturnsMinus1IfTheArrayContainsNoObservedValues()
    {
        Assert.Equal(-1, D3.MaxIndex(Boxes(), Unbox));
        Assert.Equal(-1, D3.MaxIndex(Boxes((object?)null), Unbox));
        Assert.Equal(-1, D3.MaxIndex(Boxes((object?)null), Unbox)); // [undefined] is the same as [null] in C#.
        Assert.Equal(-1, D3.MaxIndex(Boxes(double.NaN), Unbox));
        Assert.Equal(-1, D3.MaxIndex(Boxes(double.NaN, double.NaN), Unbox));
    }

    // it("maxIndex(array, f) passes the accessor d, i, and array")
    [Fact]
    public void MaxIndexArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.MaxIndex(array, (d, i, a) => { results.Add((d, i, a)); return (double?)null; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("maxIndex(array, f) uses the undefined context")
    [Fact]
    public void MaxIndexArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.MaxIndex(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
