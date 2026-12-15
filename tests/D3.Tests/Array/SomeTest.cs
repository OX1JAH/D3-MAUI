// Port of d3-array/test/some-test.js
namespace D3Net.Tests;

public class SomeTest
{
    private static IEnumerable<double> Generate(params double[] values)
    {
        foreach (var v in values) yield return v;
    }

    // it("some(values, test) returns true if any test passes")
    [Fact]
    public void SomeValuesTestReturnsTrueIfAnyTestPasses()
    {
        Assert.True(D3.Some(new[] { 1, 2, 3, 2, 1 }, x => (x & 1) != 0));
        Assert.False(D3.Some(new[] { 1, 2, 3, 2, 1 }, x => x > 3));
    }

    // it("some(values, test) returns false if values is empty")
    [Fact]
    public void SomeValuesTestReturnsFalseIfValuesIsEmpty()
    {
        Assert.False(D3.Some(System.Array.Empty<double>(), _ => true));
    }

    // it("some(values, test) accepts an iterable")
    [Fact]
    public void SomeValuesTestAcceptsAnIterable()
    {
        Assert.True(D3.Some(new InternSet<double>(new double[] { 1, 2, 3, 2, 1 }), x => x >= 3));
        Assert.True(D3.Some(Generate(1, 2, 3, 2, 1), x => x >= 3));
        Assert.True(D3.Some(new byte[] { 1, 2, 3, 2, 1 }, x => x >= 3));
    }

    // it("some(values, test) enforces that test is a function")
    [Fact]
    public void SomeValuesTestEnforcesThatTestIsAFunction()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Some(System.Array.Empty<double>(), (Func<double, bool>)null!));
    }

    // it("some(values, test) enforces that values is iterable")
    [Fact]
    public void SomeValuesTestEnforcesThatValuesIsIterable()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Some((IEnumerable<object>)null!, _ => true));
    }

    // it("some(values, test) passes test (value, index, values)")
    [Fact]
    public void SomeValuesTestPassesTestValueIndexValues()
    {
        var calls = new List<(object?, double, int, IEnumerable<double>)>();
        var values = new InternSet<double>(new double[] { 5, 4, 3, 2, 1 });
        D3.Some(values, (d, i, v) => { calls.Add((null, d, i, v)); return false; });
        Assert.Equal(new (object?, double, int, IEnumerable<double>)[]
        {
            (null, 5, 0, values),
            (null, 4, 1, values),
            (null, 3, 2, values),
            (null, 2, 3, values),
            (null, 1, 4, values)
        }, calls);
    }

    // it("some(values, test) short-circuts when test returns truthy")
    [Fact]
    public void SomeValuesTestShortCircutsWhenTestReturnsTruthy()
    {
        var calls = 0;
        Assert.True(D3.Some(new[] { 1.0, 2, 3 }, x => { ++calls; return x >= 2; }));
        Assert.Equal(2, calls);
        Assert.True(D3.Some(new[] { 1.0, 2, 3 }, x => { ++calls; return x - 1 != 0; }));
        Assert.Equal(4, calls);
    }

    // it("some(values, test) does not skip sparse elements")
    [Fact]
    public void SomeValuesTestDoesNotSkipSparseElements()
    {
        Assert.True(D3.Some(new double?[] { null, 1, 2, null }, x => x == null));
    }
}
