// Extra tests for internmap (not in upstream). Expected values from node internmap@2.0.3 (d3@7.9.2).
namespace D3Net.Tests;

public class ExtraInternMapTest
{
    // expected value from node d3@7.9.2: [['b', 2], ['a', 3]]
    [Fact]
    public void DeleteThenSetMovesTheKeyToTheEnd()
    {
        var m = new InternMap<string, double>(new[] { ("a", 1.0), ("b", 2.0) });
        m.Delete("a");
        m.Set("a", 3);
        Assert.Equal(new[] { ("b", 2.0), ("a", 3.0) }, m.Select(e => (e.Key, e.Value)).ToArray());
    }

    // expected value from node d3@7.9.2: [[NaN, 1], [0, 3], [null, 4]] (size 3 without undefined)
    [Fact]
    public void UsesSameValueZeroAndAllowsNull()
    {
        var n = new InternMap(new (object?, object?)[] { (double.NaN, 1.0), (0.0, 2.0), (-0.0, 3.0), (null, 4.0) });
        Assert.Equal(3, n.Size);
        Assert.Equal(new object?[] { double.NaN, 0.0, null }, n.Keys().ToArray());
        Assert.Equal(new object?[] { 1.0, 3.0, 4.0 }, n.Values().ToArray());
        Assert.Equal(4.0, n.Get(null));
        Assert.Equal(1.0, n.Get(double.NaN));
    }

    // expected value from node d3@7.9.2: [['A', 2]], get('a') === 2
    [Fact]
    public void UsesTheSpecifiedKeyFunction()
    {
        var k = new InternMap<string, double>(new[] { ("A", 1.0), ("a", 2.0) }, s => s.ToLowerInvariant());
        Assert.Equal(new[] { ("A", 2.0) }, k.Select(e => (e.Key, e.Value)).ToArray());
        Assert.Equal(2.0, k.Get("a"));
    }

    // expected value from node d3@7.9.2: [3, 1, 2, NaN]
    [Fact]
    public void InternSetIsInsertionOrdered()
    {
        var s = new InternSet<double>(new[] { 3, 1, 3, 2, double.NaN, double.NaN });
        Assert.Equal(new[] { 3, 1, 2, double.NaN }, s.ToArray());
    }

    // expected value from node d3@7.9.2: visited ['a', 'b', 'c'], entries [['a', 9], ['b', 2], ['c', 3]]
    [Fact]
    public void IterationIsLiveLikeAJavaScriptMap()
    {
        var it = new InternMap<string, double>(new[] { ("a", 1.0), ("b", 2.0) });
        var visited = new List<string>();
        foreach (var (key, _) in it)
        {
            visited.Add(key);
            if (key == "a") { it.Set("c", 3); it.Set("a", 9); }
        }
        Assert.Equal(new[] { "a", "b", "c" }, visited);
        Assert.Equal(new[] { ("a", 9.0), ("b", 2.0), ("c", 3.0) }, it.Select(e => (e.Key, e.Value)).ToArray());
    }

    [Fact]
    public void InternsDateTimeByMilliseconds()
    {
        var a1 = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var a2 = new DateTimeOffset(2001, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var m = new InternMap<object, string>();
        m.Set(a1, "x").Set(a2, "y");
        Assert.Equal(1, m.Size);
        Assert.Equal("y", m.Get(978307200000.0));
    }
}
