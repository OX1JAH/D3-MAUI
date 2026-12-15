// Extra tests (Cleanup 2): JsDate, DateTime and DateTimeOffset are all JS Dates for d3-array. They coerce through Core's
// JsDate to the same epoch-ms value, so they compare and intern with each other, and local wall-clock DateTimes
// (Kind == Unspecified, the C# spelling of new Date(y, m, d, ...)) are read in JsDate.LocalTimeZone.
// expected value from node d3@7.9.2 (cd d3-main && TZ=<zone> node -e "import('d3-array').then(...)").
namespace D3Net.Tests;

public class ArrayExtraDateTest
{
    private static TimeZoneInfo Zone(string id) => TimeZoneInfo.FindSystemTimeZoneById(id);
    private static DateTime Utc(int y, int m, int d, int h = 0) => new(y, m, d, h, 0, 0, DateTimeKind.Utc);

    // expected value from node d3@7.9.2: d3.ascending(new Date(2018, 0, 1), new Date(Date.UTC(2018, 0, 1, 8)))
    [Theory]
    [InlineData("America/Los_Angeles", 0)]
    [InlineData("Asia/Tokyo", -1)]
    [InlineData("Europe/London", -1)]
    public void AscendingComparesLocalDatesInLocalTimeZone(string zone, double expected)
    {
        using var _ = JsDate.UseLocalTimeZone(Zone(zone));
        Assert.Equal(expected, D3.Ascending(new DateTime(2018, 1, 1), Utc(2018, 1, 1, 8)));
        Assert.Equal(expected, D3.Ascending(new JsDate(2018, 0, 1), Utc(2018, 1, 1, 8)));
        Assert.Equal(expected, D3.Ascending((object)new JsDate(2018, 0, 1), new JsDate(Utc(2018, 1, 1, 8))));
        // (object) cast: without it C# picks Ascending<DateTimeOffset> and converts the DateTime with .NET's implicit
        // DateTime → DateTimeOffset conversion, which reads Unspecified as the *system* zone before D3 sees it.
        Assert.Equal(expected, D3.Ascending((object)new DateTime(2018, 1, 1), new DateTimeOffset(Utc(2018, 1, 1, 8))));
        Assert.Equal(-expected + 0.0, D3.Descending(new JsDate(2018, 0, 1), Utc(2018, 1, 1, 8)));
    }

    // expected value from node d3@7.9.2:
    // d3.extent([new Date(2018, 0, 1, 12), new Date(Date.UTC(2018, 0, 1, 15)), new Date(2017, 11, 31, 23)])
    [Theory]
    [InlineData("America/Los_Angeles", 1514790000000, 1514836800000)]
    [InlineData("Asia/Tokyo", 1514728800000, 1514818800000)]
    [InlineData("Europe/London", 1514761200000, 1514818800000)]
    public void ExtentMinMaxOfMixedDateRepresentations(string zone, double min, double max)
    {
        using var _ = JsDate.UseLocalTimeZone(Zone(zone));
        var values = new object?[] { new JsDate(2018, 0, 1, 12), Utc(2018, 1, 1, 15), new DateTime(2017, 12, 31, 23, 0, 0) };
        var extent = D3.Extent(values);
        Assert.Equal(min, Js.ToNumber(extent[0]));
        Assert.Equal(max, Js.ToNumber(extent[1]));
        Assert.Equal(min, Js.ToNumber(D3.Min(values)));
        Assert.Equal(max, Js.ToNumber(D3.Max(values)));
        // JsDate values keep their identity: the result is the input object.
        var dates = new object?[] { new JsDate(2018, 0, 1, 12), new JsDate(Utc(2018, 1, 1, 15)), new JsDate(2017, 11, 31, 23) };
        Assert.Same(dates.MinBy(Js.ToNumber), D3.Min(dates));
        Assert.Same(dates.MaxBy(Js.ToNumber), D3.Max(dates));
    }

    // expected value from node d3@7.9.2:
    // d3.bisectLeft([new Date(2018, 0, 1), new Date(2018, 0, 2), new Date(2018, 0, 3)], new Date(Date.UTC(2018, 0, 2, 8)))
    [Theory]
    [InlineData("America/Los_Angeles", 1)]
    [InlineData("Asia/Tokyo", 2)]
    [InlineData("Europe/London", 2)]
    public void BisectLeftOverJsDatesWithADateTimeNeedle(string zone, int expected)
    {
        using var _ = JsDate.UseLocalTimeZone(Zone(zone));
        var a = new object?[] { new JsDate(2018, 0, 1), new JsDate(2018, 0, 2), new JsDate(2018, 0, 3) };
        Assert.Equal(expected, D3.BisectLeft(a, Utc(2018, 1, 2, 8)));
        var b = new object?[] { new DateTime(2018, 1, 1), new DateTime(2018, 1, 2), new DateTime(2018, 1, 3) };
        Assert.Equal(expected, D3.BisectLeft(b, new JsDate(Utc(2018, 1, 2, 8))));
    }

    // expected value from node d3@7.9.2:
    // new d3.InternSet([new Date(2018, 0, 1), new Date(Date.UTC(2018, 0, 1, 8)), new Date(Date.UTC(2018, 0, 1))]).size
    [Theory]
    [InlineData("America/Los_Angeles", 2)]
    [InlineData("Asia/Tokyo", 3)]
    [InlineData("Europe/London", 2)]
    public void UnionInternsDatesByInstantInLocalTimeZone(string zone, int expected)
    {
        using var _ = JsDate.UseLocalTimeZone(Zone(zone));
        Assert.Equal(expected, D3.Union(new object?[] { new DateTime(2018, 1, 1), Utc(2018, 1, 1, 8), Utc(2018, 1, 1) }).Size);
        Assert.Equal(expected, D3.Union(new object?[] { new JsDate(2018, 0, 1), new JsDate(Utc(2018, 1, 1, 8)), new DateTimeOffset(Utc(2018, 1, 1)) }).Size);
    }

    [Fact]
    public void GroupMergesJsDateAndDateTimeKeysForTheSameInstant()
    {
        var data = new (object Key, int Value)[] { (new JsDate(Utc(2001, 1, 1)), 1), (Utc(2001, 1, 1), 2), (new DateTimeOffset(Utc(2001, 1, 1)), 3), (Utc(2002, 1, 1), 4) };
        var groups = D3.Group(data, d => d.Key);
        Assert.Equal(2, groups.Size);
        var first = groups.First();
        Assert.IsType<JsDate>(first.Key); // the first key seen is kept, as in JS
        Assert.Equal(new[] { 1, 2, 3 }, first.Value.Select(d => d.Value));
    }
}
