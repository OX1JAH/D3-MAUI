// Port of internmap/test/InternMap-test.js
namespace D3Net.Tests;

public class InternMapTest
{
    private sealed class Value(object? value) : IValueOf
    {
        private readonly object? _value = value;
        public object? ValueOf() => _value;
    }

    // it("InternMap is an instanceof Map")
    [Fact]
    public void InternMapIsAnInstanceofMap()
    {
        // JS Map ↔ C# IReadOnlyDictionary (the closest typed equivalent of "instanceof Map").
        Assert.IsAssignableFrom<IReadOnlyDictionary<object?, object?>>(new InternMap());
    }

    // it("InternMap(null) returns an empty set")
    [Fact]
    public void InternMapNullReturnsAnEmptySet()
    {
        Assert.Equal(0, new InternMap((IEnumerable<(object?, object?)>?)null).Size);
    }

    // it(`InternMap(strings)`)
    [Fact]
    public void InternMapStrings() => BasicTest("a", "b", "c");

    // it(`InternMap(numbers)`)
    [Fact]
    public void InternMapNumbers() => BasicTest(1.0, 2.0, 3.0);

    // it(`InternMap(dates)`)
    [Fact]
    public void InternMapDates() => BasicTest(
        new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        new DateTime(2002, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        new DateTime(2003, 1, 1, 0, 0, 0, DateTimeKind.Utc));

    // it(`InternMap(custom)`)
    [Fact]
    public void InternMapCustom() => BasicTest(new Value(1.0), new Value(2.0), new Value(3.0));

    private static void BasicTest(object a, object b, object c)
    {
        var entries = new List<KeyValuePair<object?, object?>> { new(a, 1.0), new(b, 2.0) };
        var map = new InternMap(new (object?, object?)[] { (a, 1.0), (b, 1.0), (b, 2.0) });
        Assert.Equal(entries, map.ToList());
        Assert.Equal(entries.Select(e => e.Key), map.Keys().ToList());
        Assert.Equal(entries.Select(e => e.Value), map.Values().ToList());
        Assert.Equal(entries, map.Entries().ToList());
        Assert.True(map.Has(a));
        Assert.True(map.Has(b));
        Assert.False(map.Has(c));
        Assert.Equal(1.0, map.Get(a));
        Assert.Equal(2.0, map.Get(b));
        Assert.Null(map.Get(c));
        Assert.True(map.Delete(b));
        Assert.False(map.Has(b));
        Assert.Null(map.Get(b));
    }

    // it(`InternMap(entries) returns the first of heterogeneous types`)
    [Fact]
    public void InternMapEntriesReturnsTheFirstOfHeterogeneousTypes()
    {
        object x = 978307200000.0; // Date.UTC(2001, 0, 1)
        object d = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var map1 = new InternMap(new (object?, object?)[] { (x, "number"), (d, "date") });
        Assert.Equal("date", map1.Get(x));
        Assert.Equal("date", map1.Get(d));
        Assert.Equal(new[] { new KeyValuePair<object?, object?>(x, "date") }, map1.Entries().ToList());
        Assert.IsType<double>(map1.Keys().First());
        Assert.True(map1.Delete(x));
        Assert.False(map1.Has(x));
        Assert.False(map1.Has(d));
        var map2 = new InternMap(new (object?, object?)[] { (d, "date"), (x, "number") });
        Assert.Equal("number", map2.Get(x));
        Assert.Equal("number", map2.Get(d));
        Assert.Equal(new[] { new KeyValuePair<object?, object?>(d, "number") }, map2.Entries().ToList());
        Assert.IsType<DateTime>(map2.Keys().First());
        Assert.True(map2.Delete(x));
        Assert.False(map2.Has(x));
        Assert.False(map2.Has(d));
    }
}
