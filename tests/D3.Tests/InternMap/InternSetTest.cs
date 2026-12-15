// Port of internmap/test/InternSet-test.js
namespace D3Net.Tests;

public class InternSetTest
{
    private sealed class Value(object? value) : IValueOf
    {
        private readonly object? _value = value;
        public object? ValueOf() => _value;
    }

    // it("InternSet is an instanceof Set")
    [Fact]
    public void InternSetIsAnInstanceofSet()
    {
        // JS Set ↔ C# IReadOnlyCollection (the closest typed equivalent of "instanceof Set").
        Assert.IsAssignableFrom<IReadOnlyCollection<object?>>(new InternSet());
    }

    // it("InternSet(null) returns an empty set")
    [Fact]
    public void InternSetNullReturnsAnEmptySet()
    {
        Assert.Equal(0, new InternSet((IEnumerable<object?>?)null).Size);
    }

    // it(`InternSet(strings)`)
    [Fact]
    public void InternSetStrings() => BasicTest("a", "b", "c");

    // it(`InternSet(numbers)`)
    [Fact]
    public void InternSetNumbers() => BasicTest(1.0, 2.0, 3.0);

    // it(`InternSet(dates)`)
    [Fact]
    public void InternSetDates() => BasicTest(
        new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        new DateTime(2002, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        new DateTime(2003, 1, 1, 0, 0, 0, DateTimeKind.Utc));

    // it(`InternSet(custom)`)
    [Fact]
    public void InternSetCustom() => BasicTest(new Value(1.0), new Value(2.0), new Value(3.0));

    private static void BasicTest(object a, object b, object c)
    {
        var values = new List<object?> { a, b };
        var set = new InternSet(new object?[] { a, b, b });
        Assert.Equal(values, set.ToList());
        Assert.Equal(values, set.Values().ToList());
        Assert.Equal(values.Select(v => (v, v)), set.Entries().ToList());
        Assert.True(set.Has(a));
        Assert.True(set.Has(b));
        Assert.False(set.Has(c));
        Assert.True(set.Delete(b));
        Assert.False(set.Has(b));
    }

    // it(`InternSet(values) returns the first of heterogeneous types`)
    [Fact]
    public void InternSetValuesReturnsTheFirstOfHeterogeneousTypes()
    {
        object x = 978307200000.0; // Date.UTC(2001, 0, 1)
        object d = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var set1 = new InternSet(new object?[] { x, d });
        Assert.True(set1.Has(x));
        Assert.True(set1.Has(d));
        Assert.Equal(new object?[] { x }, set1.Values().ToList());
        Assert.IsType<double>(set1.Values().First());
        Assert.True(set1.Delete(x));
        Assert.False(set1.Has(x));
        Assert.False(set1.Has(d));
        var set2 = new InternSet(new object?[] { d, x });
        Assert.True(set2.Has(x));
        Assert.True(set2.Has(d));
        Assert.Equal(new object?[] { d }, set2.Values().ToList());
        Assert.IsType<DateTime>(set2.Values().First());
        Assert.True(set2.Delete(d));
        Assert.False(set2.Has(x));
        Assert.False(set2.Has(d));
    }
}
