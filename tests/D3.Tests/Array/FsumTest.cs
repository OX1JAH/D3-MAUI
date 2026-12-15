// Port of d3-array/test/fsum-test.js
namespace D3Net.Tests;

public class FsumTest
{
    private sealed record Box(object? Value);

    private static Box[] Boxes(params object?[] values) => values.Select(v => new Box(v)).ToArray();

    private static object? Unbox(Box box) => box.Value;

    // it("new Adder() returns an Adder")
    [Fact]
    public void NewAdderReturnsAnAdder()
    {
        // JS: typeof new Adder().add === "function" && typeof new Adder().valueOf === "function"
        Func<double, Adder> add = new Adder().Add;
        Func<double> valueOf = new Adder().ValueOf;
        Assert.NotNull(add);
        Assert.NotNull(valueOf);
    }

    // it("+adder can be applied several times")
    [Fact]
    public void AdderCanBeAppliedSeveralTimes()
    {
        var adder = new Adder();
        for (var i = 0; i < 10; ++i) adder.Add(0.1);
        ArrayAssert.StrictEqual(1, +adder);
        ArrayAssert.StrictEqual(1, +adder);
    }

    // it("fsum(array) is an exact sum")
    [Fact]
    public void FsumArrayIsAnExactSum()
    {
        ArrayAssert.StrictEqual(1, D3.Fsum(new[] { .1, .1, .1, .1, .1, .1, .1, .1, .1, .1 }));
        ArrayAssert.StrictEqual(0, D3.Fsum(new[] { .3, .3, .3, .3, .3, .3, .3, .3, .3, .3, -.3, -.3, -.3, -.3, -.3, -.3, -.3, -.3, -.3, -.3 }));
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes("20", "3"), Unbox));
    }

    // it("fsum(array) returns the fsum of the specified numbers")
    [Fact]
    public void FsumArrayReturnsTheFsumOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Fsum(new[] { 1.0 }));
        ArrayAssert.StrictEqual(15, D3.Fsum(new double[] { 5, 1, 2, 3, 4 }));
        ArrayAssert.StrictEqual(23, D3.Fsum(new double[] { 20, 3 }));
        ArrayAssert.StrictEqual(23, D3.Fsum(new double[] { 3, 20 }));
    }

    // it("fsum(array) observes values that can be coerced to numbers")
    [Fact]
    public void FsumArrayObservesValuesThatCanBeCoercedToNumbers()
    {
        ArrayAssert.StrictEqual(23, D3.Fsum(new[] { "20", "3" }));
        ArrayAssert.StrictEqual(23, D3.Fsum(new[] { "3", "20" }));
        ArrayAssert.StrictEqual(23, D3.Fsum(new object?[] { "3", 20.0 }));
        ArrayAssert.StrictEqual(23, D3.Fsum(new object?[] { 20.0, "3" }));
        ArrayAssert.StrictEqual(23, D3.Fsum(new object?[] { 3.0, "20" }));
        ArrayAssert.StrictEqual(23, D3.Fsum(new object?[] { "20", 3.0 }));
    }

    // it("fsum(array) ignores non-numeric values")
    [Fact]
    public void FsumArrayIgnoresNonNumericValues()
    {
        ArrayAssert.StrictEqual(0, D3.Fsum(new[] { "a", "b", "c" }));
        ArrayAssert.StrictEqual(3, D3.Fsum(new object?[] { "a", 1.0, "2" }));
    }

    // it("fsum(array) ignores null, undefined and NaN")
    [Fact]
    public void FsumArrayIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(15, D3.Fsum(new double[] { double.NaN, 1, 2, 3, 4, 5 }));
        ArrayAssert.StrictEqual(15, D3.Fsum(new double[] { 1, 2, 3, 4, 5, double.NaN }));
        ArrayAssert.StrictEqual(18, D3.Fsum(new double?[] { 10, null, 3, null, 5, double.NaN }));
    }

    // it("fsum(array) returns zero if there are no numbers")
    [Fact]
    public void FsumArrayReturnsZeroIfThereAreNoNumbers()
    {
        ArrayAssert.StrictEqual(0, D3.Fsum(System.Array.Empty<double>()));
        ArrayAssert.StrictEqual(0, D3.Fsum(new[] { double.NaN }));
        ArrayAssert.StrictEqual(0, D3.Fsum(new object?[] { null }));
        ArrayAssert.StrictEqual(0, D3.Fsum(new object?[] { null, double.NaN }));
        ArrayAssert.StrictEqual(0, D3.Fsum(new object?[] { null, double.NaN, new object() }));
    }

    // it("fsum(array, f) returns the fsum of the specified numbers")
    [Fact]
    public void FsumArrayFReturnsTheFsumOfTheSpecifiedNumbers()
    {
        ArrayAssert.StrictEqual(1, D3.Fsum(Boxes(1.0), Unbox));
        ArrayAssert.StrictEqual(15, D3.Fsum(Boxes(5.0, 1.0, 2.0, 3.0, 4.0), Unbox));
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes(20.0, 3.0), Unbox));
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes(3.0, 20.0), Unbox));
    }

    // it("fsum(array, f) observes values that can be coerced to numbers")
    [Fact]
    public void FsumArrayFObservesValuesThatCanBeCoercedToNumbers()
    {
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes("20", "3"), Unbox));
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes("3", "20"), Unbox));
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes("3", 20.0), Unbox));
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes(20.0, "3"), Unbox));
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes(3.0, "20"), Unbox));
        ArrayAssert.StrictEqual(23, D3.Fsum(Boxes("20", 3.0), Unbox));
    }

    // it("fsum(array, f) ignores non-numeric values")
    [Fact]
    public void FsumArrayFIgnoresNonNumericValues()
    {
        ArrayAssert.StrictEqual(0, D3.Fsum(Boxes("a", "b", "c"), Unbox));
        ArrayAssert.StrictEqual(3, D3.Fsum(Boxes("a", 1.0, "2"), Unbox));
    }

    // it("fsum(array, f) ignores null, undefined and NaN")
    [Fact]
    public void FsumArrayFIgnoresNullUndefinedAndNaN()
    {
        ArrayAssert.StrictEqual(15, D3.Fsum(Boxes(double.NaN, 1.0, 2.0, 3.0, 4.0, 5.0), Unbox));
        ArrayAssert.StrictEqual(15, D3.Fsum(Boxes(1.0, 2.0, 3.0, 4.0, 5.0, double.NaN), Unbox));
        ArrayAssert.StrictEqual(18, D3.Fsum(Boxes(10.0, null, 3.0, null, 5.0, double.NaN), Unbox));
    }

    // it("fsum(array, f) returns zero if there are no numbers")
    [Fact]
    public void FsumArrayFReturnsZeroIfThereAreNoNumbers()
    {
        ArrayAssert.StrictEqual(0, D3.Fsum(Boxes(), Unbox));
        ArrayAssert.StrictEqual(0, D3.Fsum(Boxes(double.NaN), Unbox));
        ArrayAssert.StrictEqual(0, D3.Fsum(Boxes((object?)null), Unbox));
        ArrayAssert.StrictEqual(0, D3.Fsum(Boxes(null, double.NaN), Unbox));
        ArrayAssert.StrictEqual(0, D3.Fsum(Boxes(null, double.NaN, new object()), Unbox));
    }

    // it("fsum(array, f) passes the accessor d, i, and array")
    [Fact]
    public void FsumArrayFPassesTheAccessorDIAndArray()
    {
        var results = new List<(string, int, IEnumerable<string>)>();
        var array = new[] { "a", "b", "c" };
        D3.Fsum(array, (d, i, a) => { results.Add((d, i, a)); return results.Count; });
        Assert.Equal(new (string, int, IEnumerable<string>)[] { ("a", 0, array), ("b", 1, array), ("c", 2, array) }, results);
    }

    // it("fsum(array, f) uses the undefined context")
    [Fact]
    public void FsumArrayFUsesTheUndefinedContext()
    {
        // C# delegates have no `this` binding: the accessor is called once per element without a context.
        var results = new List<object?>();
        D3.Fsum(new[] { 1.0, 2.0 }, d => { results.Add(null); return d; });
        Assert.Equal(new object?[] { null, null }, results);
    }
}
