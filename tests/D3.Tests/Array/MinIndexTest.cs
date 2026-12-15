// Port of d3-array/test/minIndex-test.js
namespace D3Net.Tests;

public class MinIndexTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("minIndex(array) returns the index of the least numeric value for numbers")
    [Fact]
    public void MinIndexArrayReturnsTheIndexOfTheLeastNumericValueForNumbers()
    {
        Assert.Equal(0, D3.MinIndex(new[] { 1.0 }));
        Assert.Equal(1, D3.MinIndex(new double[] { 5, 1, 2, 3, 4 }));
        Assert.Equal(1, D3.MinIndex(new double[] { 20, 3 }));
        Assert.Equal(0, D3.MinIndex(new double[] { 3, 20 }));
    }

    // it("minIndex(array) returns the index of the least lexicographic value for strings")
    [Fact]
    public void MinIndexArrayReturnsTheIndexOfTheLeastLexicographicValueForStrings()
    {
        Assert.Equal(1, D3.MinIndex(new[] { "c", "a", "b" }));
        Assert.Equal(0, D3.MinIndex(new[] { "20", "3" }));
        Assert.Equal(1, D3.MinIndex(new[] { "3", "20" }));
    }

    // it("minIndex(array) ignores null, undefined and NaN")
    [Fact]
    public void MinIndexArrayIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        Assert.Equal(1, D3.MinIndex(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        Assert.Equal(1, D3.MinIndex(new object?[] { o, 1.0, 2.0, 3.0, 4.0, 5.0 }));
        Assert.Equal(0, D3.MinIndex(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        Assert.Equal(0, D3.MinIndex(new object?[] { 1.0, 2.0, 3.0, 4.0, 5.0, o }));
        Assert.Equal(2, D3.MinIndex(new double?[] { 10, null, 3, null, 5, double.NaN }));
        Assert.Equal(4, D3.MinIndex(new double?[] { -1, null, -3, null, -5, double.NaN }));
    }

    // it("minIndex(array) compares heterogenous types as numbers")
    [Fact]
    public void MinIndexArrayComparesHeterogenousTypesAsNumbers()
    {
        Assert.Equal(1, D3.MinIndex(new object?[] { 20.0, "3" }));
        Assert.Equal(1, D3.MinIndex(new object?[] { "20", 3.0 }));
        Assert.Equal(0, D3.MinIndex(new object?[] { 3.0, "20" }));
        Assert.Equal(0, D3.MinIndex(new object?[] { "3", 20.0 }));
    }

    // it("minIndex(array) returns -1 if the array contains no numbers")
    [Fact]
    public void MinIndexArrayReturnsMinus1IfTheArrayContainsNoNumbers()
    {
        Assert.Equal(-1, D3.MinIndex(System.Array.Empty<double>()));
        Assert.Equal(-1, D3.MinIndex(new double?[] { null }));
        Assert.Equal(-1, D3.MinIndex(new object?[] { null }));
        Assert.Equal(-1, D3.MinIndex(new[] { double.NaN }));
        Assert.Equal(-1, D3.MinIndex(new[] { double.NaN, double.NaN }));
    }

    // it("minIndex(array, f) returns the index of the least numeric value for numbers")
    [Fact]
    public void MinIndexArrayFReturnsTheIndexOfTheLeastNumericValueForNumbers()
    {
        Assert.Equal(0, D3.MinIndex(Boxes(1.0), Unbox));
        Assert.Equal(1, D3.MinIndex(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        Assert.Equal(1, D3.MinIndex(Boxes(20.0, 3.0), Unbox));
        Assert.Equal(0, D3.MinIndex(Boxes(3.0, 20.0), Unbox));
    }

    // it("minIndex(array, f) returns the index of the least lexicographic value for strings")
    [Fact]
    public void MinIndexArrayFReturnsTheIndexOfTheLeastLexicographicValueForStrings()
    {
        Assert.Equal(1, D3.MinIndex(Boxes("c", "a", "b"), Unbox));
        Assert.Equal(0, D3.MinIndex(Boxes("20", "3"), Unbox));
        Assert.Equal(1, D3.MinIndex(Boxes("3", "20"), Unbox));
    }

    // it("minIndex(array, f) ignores null, undefined and NaN")
    [Fact]
    public void MinIndexArrayFIgnoresNullUndefinedAndNaN()
    {
        var o = ValueOfObject.NaN();
        Assert.Equal(1, D3.MinIndex(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        Assert.Equal(1, D3.MinIndex(Boxes(o, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        Assert.Equal(0, D3.MinIndex(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        Assert.Equal(0, D3.MinIndex(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, o), Unbox));
        Assert.Equal(2, D3.MinIndex(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
        Assert.Equal(4, D3.MinIndex(Boxes(-1.0, null, -3.0, null, -5.0, double.NaN), Unbox));
    }

    // it("minIndex(array, f) compares heterogenous types as numbers")
    [Fact]
    public void MinIndexArrayFComparesHeterogenousTypesAsNumbers()
    {
        Assert.Equal(1, D3.MinIndex(Boxes(20.0, "3"), Unbox));
        Assert.Equal(1, D3.MinIndex(Boxes("20", 3.0), Unbox));
        Assert.Equal(0, D3.MinIndex(Boxes(3.0, "20"), Unbox));
        Assert.Equal(0, D3.MinIndex(Boxes("3", 20.0), Unbox));
    }

    // it("minIndex(array, f) returns -1 if the array contains no observed values")
    [Fact]
    public void MinIndexArrayFReturnsMinus1IfTheArrayContainsNoObservedValues()
    {
        Assert.Equal(-1, D3.MinIndex(Boxes(), Unbox));
        Assert.Equal(-1, D3.MinIndex(Boxes((object?)null), Unbox));
        Assert.Equal(-1, D3.MinIndex(Boxes((object?)null), Unbox)); // [undefined] is the same as [null] in C#.
        Assert.Equal(-1, D3.MinIndex(Boxes(double.NaN), Unbox));
        Assert.Equal(-1, D3.MinIndex(Boxes(double.NaN, double.NaN), Unbox));
    }

    // it("minIndex(array, f) passes the accessor d, i, and array")
    [Fact]
    public void MinIndexArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.MinIndex(array, (d, i, a) => { results.Add((d, i, a)); return (double?)null; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("minIndex(array, f) uses the undefined context")
    [Fact]
    public void MinIndexArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.MinIndex(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
