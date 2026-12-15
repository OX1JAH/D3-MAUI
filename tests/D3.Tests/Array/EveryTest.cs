// Port of d3-array/test/every-test.js
namespace D3Net.Tests;

public class EveryTest
{
    private static IEnumerable<double> Generate(params double[] values)
    {
        foreach (var v in values) yield return v;
    }

    // it("every(values, test) returns true if all tests pass")
    [Fact]
    public void EveryValuesTestReturnsTrueIfAllTestsPass()
    {
        Assert.False(D3.Every(new[] { 1, 2, 3, 2, 1 }, x => (x & 1) != 0));
        Assert.True(D3.Every(new[] { 1, 2, 3, 2, 1 }, x => x >= 1));
    }

    // it("every(values, test) returns true if values is empty")
    [Fact]
    public void EveryValuesTestReturnsTrueIfValuesIsEmpty()
    {
        Assert.True(D3.Every(System.Array.Empty<double>(), _ => false));
    }

    // it("every(values, test) accepts an iterable")
    [Fact]
    public void EveryValuesTestAcceptsAnIterable()
    {
        Assert.True(D3.Every(new InternSet<double>(new double[] { 1, 2, 3, 2, 1 }), x => x >= 1));
        Assert.True(D3.Every(Generate(1, 2, 3, 2, 1), x => x >= 1));
        Assert.True(D3.Every(new byte[] { 1, 2, 3, 2, 1 }, x => x >= 1));
    }

    // it("every(values, test) enforces that test is a function")
    [Fact]
    public void EveryValuesTestEnforcesThatTestIsAFunction()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Every(System.Array.Empty<double>(), (Func<double, bool>)null!));
    }

    // it("every(values, test) enforces that values is iterable")
    [Fact]
    public void EveryValuesTestEnforcesThatValuesIsIterable()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Every((IEnumerable<object>)null!, _ => true));
    }

    // it("every(values, test) passes test (value, index, values)")
    [Fact]
    public void EveryValuesTestPassesTestValueIndexValues()
    {
        var calls = new List<(object?, double, int, IEnumerable<double>)>();
        var values = new InternSet<double>(new double[] { 5, 4, 3, 2, 1 });
        D3.Every(values, (d, i, v) => { calls.Add((null, d, i, v)); return true; });
        Assert.Equal(new (object?, double, int, IEnumerable<double>)[]
        {
            (null, 5, 0, values),
            (null, 4, 1, values),
            (null, 3, 2, values),
            (null, 2, 3, values),
            (null, 1, 4, values)
        }, calls);
    }

    // it("every(values, test) short-circuts when test returns falsey")
    [Fact]
    public void EveryValuesTestShortCircutsWhenTestReturnsFalsey()
    {
        var calls = 0;
        Assert.False(D3.Every(new[] { 1.0, 2, 3 }, x => { ++calls; return x < 2; }));
        Assert.Equal(2, calls);
        Assert.False(D3.Every(new[] { 1.0, 2, 3 }, x => { ++calls; return x - 2 != 0; }));
        Assert.Equal(4, calls);
    }

    // it("every(values, test) does not skip sparse elements")
    [Fact]
    public void EveryValuesTestDoesNotSkipSparseElements()
    {
        // [, 1, 2,, ] → holes are undefined (C# null)
        Assert.True(D3.Every(new double?[] { null, 1, 2, null }, x => x == null || x >= 1));
        Assert.False(D3.Every(new double?[] { null, 1, 2, null }, x => x >= 1));
    }
}
