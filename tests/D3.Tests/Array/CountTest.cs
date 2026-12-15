// Port of d3-array/test/count-test.js
namespace D3Net.Tests;

public class CountTest
{
    private static IEnumerable<T> Generate<T>(params T[] values)
    {
        foreach (var value in values) yield return value;
    }

    private sealed record V(double? v);

    private sealed record Person(string n, double? age);

    // it("count() accepts an iterable")
    [Fact]
    public void CountAcceptsAnIterable()
    {
        Assert.Equal(2, D3.Count(new double[] { 1, 2 }));
        Assert.Equal(2, D3.Count(new InternSet<double>(new double[] { 1, 2 })));
        Assert.Equal(2, D3.Count(Generate(1.0, 2.0)));
    }

    // it("count() ignores NaN, null")
    [Fact]
    public void CountIgnoresNaNNull()
    {
        Assert.Equal(2, D3.Count(new double?[] { double.NaN, null, 0, 1 }));
    }

    // it("count() coerces to a number")
    [Fact]
    public void CountCoercesToANumber()
    {
        Assert.Equal(2, D3.Count(new[] { "1", " 2", "Fred" }));
    }

    // it("count() accepts an accessor")
    [Fact]
    public void CountAcceptsAnAccessor()
    {
        // {} has no v: undefined → null.
        Assert.Equal(2, D3.Count(new[] { new V(double.NaN), new V(null), new V(0), new V(1) }, d => d.v));
        Assert.Equal(1, D3.Count(new[] { new Person("Alice", double.NaN), new Person("Bob", 18), new Person("Other", null) }, d => d.age));
    }
}
