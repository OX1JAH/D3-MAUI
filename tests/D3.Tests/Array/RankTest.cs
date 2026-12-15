// Port of d3-array/test/rank-test.js
namespace D3Net.Tests;

public class RankTest
{
    private sealed record Item(double? X);

    // JS `x || y` for comparator results.
    private static double Or(double x, double y) => x != 0 && !double.IsNaN(x) ? x : y;

    // it("rank(numbers) returns the rank of numbers")
    [Fact]
    public void RankNumbersReturnsTheRankOfNumbers()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 2, 1, 0 }, D3.Rank(new double[] { 1000, 10, 0 }));
        ArrayAssert.DeepStrictEqual(new double[] { 2, 1, 2, 0, 5, 2 }, D3.Rank(new[] { 1.2, 1.1, 1.2, 1.0, 1.5, 1.2 }));
    }

    // it("rank(strings) returns the rank of letters")
    [Fact]
    public void RankStringsReturnsTheRankOfLetters()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 4, 3, 6, 5, 2, 1, 0 }, D3.Rank("EDGFCBA".Select(c => c.ToString()).ToArray())); // [..."EDGFCBA"]
        ArrayAssert.DeepStrictEqual(new double[] { 4, 3, 6, 5, 2, 1, 0 }, D3.Rank("EDGFCBA"));
    }

    // it("rank(dates) returns the rank of Dates")
    [Fact]
    public void RankDatesReturnsTheRankOfDates()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 1, 0, 3 }, D3.Rank(new[]
        {
            new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(1999, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        }));
    }

    // it("rank(iterator) accepts an iterator")
    [Fact]
    public void RankIteratorAcceptsAnIterator()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 0 }, D3.Rank(new InternSet<string>(new[] { "B", "C", "A" })));
    }

    // it("rank(undefineds) ranks undefined as NaN")
    [Fact]
    public void RankUndefinedsRanksUndefinedAsNaN()
    {
        ArrayAssert.DeepStrictEqual(new[] { 2, 1, double.NaN, 0, double.NaN, 3 }, D3.Rank(new double?[] { 1.2, 1.1, null, 1.0, null, 1.5 }));
        // JS [, null, , 1.2, 1.1, undefined, 1.0, NaN, 1.5] (holes, null and undefined are all C# null)
        ArrayAssert.DeepStrictEqual(new[] { double.NaN, double.NaN, double.NaN, 2, 1, double.NaN, 0, double.NaN, 3 },
            D3.Rank(new double?[] { null, null, null, 1.2, 1.1, null, 1.0, double.NaN, 1.5 }));
    }

    // it("rank(values, valueof) accepts an accessor")
    [Fact]
    public void RankValuesValueofAcceptsAnAccessor()
    {
        ArrayAssert.DeepStrictEqual(new[] { 2, 0, 1, 3, double.NaN },
            D3.Rank(new[] { new Item(3), new Item(1), new Item(2), new Item(4), new Item(null) }, d => d.X));
    }

    // it("rank(values, compare) accepts a comparator")
    [Fact]
    public void RankValuesCompareAcceptsAComparator()
    {
        var items = new[] { new Item(3), new Item(1), new Item(2), new Item(4), new Item(null) };
        ArrayAssert.DeepStrictEqual(new[] { 2, 0, 1, 3, double.NaN },
            D3.Rank(items, (a, b) => (a.X ?? double.NaN) - (b.X ?? double.NaN)));
        ArrayAssert.DeepStrictEqual(new[] { 1, 3, 2, 0, double.NaN },
            D3.Rank(items, (a, b) => (b.X ?? double.NaN) - (a.X ?? double.NaN)));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 3, 2, 4 },
            D3.Rank(new[] { "aa", "ba", "bc", "bb", "ca" }, (a, b) => Or(D3.Ascending(a[0], b[0]), D3.Ascending(a[1], b[1]))));
        ArrayAssert.DeepStrictEqual(new[] { 3, double.NaN, 2, 1, 0 },
            D3.Rank(new[] { "A", null, "B", "C", "D" }, D3.Descending));
    }

    // it("rank(values) computes the ties as expected")
    [Fact]
    public void RankValuesComputesTheTiesAsExpected()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 1, 1, 4 }, D3.Rank(new[] { "a", "b", "b", "b", "c" }));
        ArrayAssert.DeepStrictEqual(new double[] { 0, 1, 1, 1, 1, 5 }, D3.Rank(new[] { "a", "b", "b", "b", "b", "c" }));
    }

    // it("rank(values) handles NaNs as expected")
    [Fact]
    public void RankValuesHandlesNaNsAsExpected()
    {
        ArrayAssert.DeepStrictEqual(new[] { 0, 1, 1, 1, 4, double.NaN }, D3.Rank(new[] { "a", "b", "b", "b", "c", null }));
        ArrayAssert.DeepStrictEqual(new[] { 0, 1, 1, 1, 1, 5, double.NaN }, D3.Rank(new[] { "a", "b", "b", "b", "b", "c", null }));
    }
}
