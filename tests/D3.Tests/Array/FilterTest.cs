// Port of d3-array/test/filter-test.js
namespace D3Net.Tests;

public class FilterTest
{
    private static IEnumerable<int> Generate(params int[] values)
    {
        foreach (var v in values) yield return v;
    }

    // it("filter(values, test) returns the values that pass the test")
    [Fact]
    public void FilterValuesTestReturnsTheValuesThatPassTheTest()
    {
        ArrayAssert.DeepStrictEqual(new[] { 1, 3, 1 }, D3.Filter(new[] { 1, 2, 3, 2, 1 }, x => (x & 1) != 0));
    }

    // it("filter(values, test) accepts an iterable")
    [Fact]
    public void FilterValuesTestAcceptsAnIterable()
    {
        ArrayAssert.DeepStrictEqual(new[] { 1, 3 }, D3.Filter(new InternSet<int>(new[] { 1, 2, 3, 2, 1 }), x => (x & 1) != 0));
        ArrayAssert.DeepStrictEqual(new[] { 1, 3, 1 }, D3.Filter(Generate(1, 2, 3, 2, 1), x => (x & 1) != 0));
    }

    // it("filter(values, test) accepts a typed array")
    [Fact]
    public void FilterValuesTestAcceptsATypedArray()
    {
        ArrayAssert.DeepStrictEqual(new[] { 1, 3, 1 }, D3.Filter(new byte[] { 1, 2, 3, 2, 1 }, x => (x & 1) != 0));
    }

    // it("filter(values, test) enforces that test is a function")
    [Fact]
    public void FilterValuesTestEnforcesThatTestIsAFunction()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Filter(System.Array.Empty<double>(), (Func<double, bool>)null!));
    }

    // it("filter(values, test) enforces that values is iterable")
    [Fact]
    public void FilterValuesTestEnforcesThatValuesIsIterable()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Filter((IEnumerable<object>)null!, _ => true));
    }

    // it("filter(values, test) passes test (value, index, values)")
    [Fact]
    public void FilterValuesTestPassesTestValueIndexValues()
    {
        var calls = new List<(object?, double, int, IEnumerable<double>)>();
        var values = new InternSet<double>(new double[] { 5, 4, 3, 2, 1 });
        D3.Filter(values, (d, i, v) => { calls.Add((null, d, i, v)); return false; });
        Assert.Equal(new (object?, double, int, IEnumerable<double>)[]
        {
            (null, 5, 0, values),
            (null, 4, 1, values),
            (null, 3, 2, values),
            (null, 2, 3, values),
            (null, 1, 4, values)
        }, calls);
    }

    // it("filter(values, test) does not skip sparse elements")
    [Fact]
    public void FilterValuesTestDoesNotSkipSparseElements()
    {
        ArrayAssert.DeepStrictEqual(new double?[] { null, 1, 2, null }, D3.Filter(new double?[] { null, 1, 2, null }, _ => true));
    }
}
