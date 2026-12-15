// Port of d3-array/test/sort-test.js
namespace D3Net.Tests;

public class SortTest
{
    private sealed record Point(double X, double Y);

    private static IEnumerable<double> Generate(params double[] values)
    {
        foreach (var value in values) yield return value;
    }

    // JS `d && -d`
    private static object? AndNegate(object? d)
    {
        var truthy = d switch
        {
            null => false,
            double x => x != 0 && !double.IsNaN(x),
            string s => s.Length > 0,
            _ => true
        };
        return truthy ? -ArrayJs.ToNumber(d) : d;
    }

    // it("sort(values) returns a sorted copy")
    [Fact]
    public void SortValuesReturnsASortedCopy()
    {
        var input = new double[] { 1, 3, 2, 5, 4 };
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3, 4, 5 }, D3.Sort(input));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 3, 2, 5, 4 }, input); // does not mutate
    }

    // it("sort(values) defaults to ascending, not lexicographic")
    [Fact]
    public void SortValuesDefaultsToAscendingNotLexicographic()
    {
        var input = new object?[] { 1.0, "10", 2.0 };
        ArrayAssert.DeepStrictEqual(new object?[] { 1.0, 2.0, "10" }, D3.Sort(input));
    }

    // Per ECMAScript specification §23.1.3.27.1, undefined values are not passed to
    // the comparator; they are always put at the end of the sorted array.
    // https://262.ecma-international.org/12.0/#sec-sortcompare
    // it("sort(values) puts non-orderable values last, followed by undefined")
    [Fact]
    public void SortValuesPutsNonOrderableValuesLastFollowedByUndefined()
    {
        // JS: [undefined, 1, null, 0, NaN, "10", date, 2] → [0, 1, 2, "10", null, NaN, date, undefined].
        // C# null is JS undefined (there is no separate null), so the JS null element is left out here;
        // expected value from node d3@7.9.2 for the adapted input.
        var date = ValueOfObject.NaN(); // new Date(NaN)
        var input = new object?[] { null, 1.0, 0.0, double.NaN, "10", date, 2.0 };
        ArrayAssert.DeepStrictEqual(new object?[] { 0.0, 1.0, 2.0, "10", double.NaN, date, null }, D3.Sort(input));
    }

    // it("sort(values, comparator) puts non-orderable values last, followed by undefined")
    [Fact]
    public void SortValuesComparatorPutsNonOrderableValuesLastFollowedByUndefined()
    {
        // Adapted like the previous test (no separate JS null); expected values from node d3@7.9.2.
        var date = ValueOfObject.NaN();
        var input = new object?[] { null, 1.0, 0.0, double.NaN, "10", date, 2.0 };
        ArrayAssert.DeepStrictEqual(new object?[] { 0.0, 1.0, 2.0, "10", double.NaN, date, null }, D3.Sort(input, D3.Ascending));
        ArrayAssert.DeepStrictEqual(new object?[] { "10", 2.0, 1.0, 0.0, double.NaN, date, null }, D3.Sort(input, D3.Descending));
    }

    // However we don't implement this spec when using an accessor
    // it("sort(values, accessor) puts non-orderable values last")
    [Fact]
    public void SortValuesAccessorPutsNonOrderableValuesLast()
    {
        // JS input [undefined, 1, null, 0, NaN, "10", date, 2]; C# null stands for both undefined and null.
        var date = ValueOfObject.NaN();
        var input = new object?[] { null, 1.0, null, 0.0, double.NaN, "10", date, 2.0 };
        ArrayAssert.DeepStrictEqual(new object?[] { 0.0, 1.0, 2.0, "10", null, null, double.NaN, date }, D3.Sort(input, d => d));
        ArrayAssert.DeepStrictEqual(new object?[] { "10", 2.0, 1.0, 0.0, null, null, double.NaN, date }, D3.Sort(input, AndNegate));
    }

    // it("sort(values, accessor) uses the specified accessor in natural order")
    [Fact]
    public void SortValuesAccessorUsesTheSpecifiedAccessorInNaturalOrder()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3, 4, 5 }, D3.Sort(new double[] { 1, 3, 2, 5, 4 }, d => d));
        ArrayAssert.DeepStrictEqual(new double[] { 5, 4, 3, 2, 1 }, D3.Sort(new double[] { 1, 3, 2, 5, 4 }, d => -d));
    }

    // it("sort(values, ...accessors) accepts multiple accessors")
    [Fact]
    public void SortValuesAccessorsAcceptsMultipleAccessors()
    {
        ArrayAssert.DeepStrictEqual(
            new[] { (1.0, 0.0), (1.0, 1.0), (2.0, 0.0), (2.0, 1.0), (3.0, 0.0) },
            D3.Sort(new[] { (1.0, 0.0), (2.0, 1.0), (2.0, 0.0), (1.0, 1.0), (3.0, 0.0) }, d => d.Item1, d => d.Item2));
        ArrayAssert.DeepStrictEqual(
            new[] { new Point(1, 0), new Point(1, 1), new Point(2, 0), new Point(2, 1), new Point(3, 0) },
            D3.Sort(new[] { new Point(1, 0), new Point(2, 1), new Point(2, 0), new Point(1, 1), new Point(3, 0) }, d => d.X, d => d.Y));
    }

    // it("sort(values, comparator) uses the specified comparator")
    [Fact]
    public void SortValuesComparatorUsesTheSpecifiedComparator()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 5, 4, 3, 2, 1 }, D3.Sort(new double[] { 1, 3, 2, 5, 4 }, D3.Descending));
    }

    // it("sort(values) returns an array")
    [Fact]
    public void SortValuesReturnsAnArray()
    {
        Assert.IsType<List<byte>>(D3.Sort(new byte[] { 1, 2 })); // Uint8Array.of(1, 2)
    }

    // it("sort(values) accepts an iterable")
    [Fact]
    public void SortValuesAcceptsAnIterable()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3 }, D3.Sort(new InternSet<double>(new double[] { 1, 3, 2, 1, 2 })));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3, 4, 5 }, D3.Sort(Generate(1, 3, 2, 5, 4)));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3, 4, 5 }, D3.Sort(new byte[] { 1, 3, 2, 5, 4 }));
    }

    // it("sort(values) enforces that values is iterable")
    [Fact]
    public void SortValuesEnforcesThatValuesIsIterable()
    {
        // JS sort({}) → TypeError /is not iterable/; the closest C# equivalent of a non-iterable is null.
        var e = Assert.ThrowsAny<ArgumentException>(() => D3.Sort((IEnumerable<object?>)null!));
        Assert.Matches("is not iterable", e.Message);
    }

    // it("sort(values, comparator) enforces that comparator is a function")
    [Fact]
    public void SortValuesComparatorEnforcesThatComparatorIsAFunction()
    {
        // JS sort([], {}) and sort([], null) → TypeError /is not a function/; in C# both are a null comparator.
        var e = Assert.ThrowsAny<ArgumentException>(() => D3.Sort(System.Array.Empty<object?>(), (Func<object?, object?, double>)null!));
        Assert.Matches("is not a function", e.Message);
    }

    // it("sort(values) does not skip sparse elements")
    [Fact]
    public void SortValuesDoesNotSkipSparseElements()
    {
        // JS [, 1, 2,, ] (holes are undefined) → C# nulls.
        ArrayAssert.DeepStrictEqual(new double?[] { 1, 2, null, null }, D3.Sort(new double?[] { null, 1, 2, null }));
    }
}
