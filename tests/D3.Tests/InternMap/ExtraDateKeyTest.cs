// Extra tests (Cleanup 2): InternMap/InternSet intern JsDate, DateTime and DateTimeOffset keys by their JS time value,
// computed by Core's JsDate, so keys for the same instant are one key (like two JS Dates with equal getTime()), and
// local wall-clock DateTimes (Kind == Unspecified) are read in JsDate.LocalTimeZone.
// expected value from node d3@7.9.2 (TZ=<zone> node: new d3.InternSet([new Date(2018, 0, 1),
// new Date(Date.UTC(2018, 0, 1, 8)), new Date(Date.UTC(2018, 0, 1))]).size).
namespace D3Net.Tests;

public class InternMapExtraDateKeyTest
{
    private static TimeZoneInfo Zone(string id) => TimeZoneInfo.FindSystemTimeZoneById(id);
    private static DateTime Utc(int y, int m, int d, int h = 0) => new(y, m, d, h, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void JsDateAndDateTimeKeysForTheSameInstantAreOneKey()
    {
        var first = new JsDate(Utc(2001, 1, 1));
        var map = new InternMap<object, string>();
        map.Set(first, "a");
        map.Set(Utc(2001, 1, 1), "b");
        map.Set(new DateTimeOffset(2001, 1, 1, 9, 0, 0, TimeSpan.FromHours(9)), "c");
        map.Set(new JsDate(978307200000), "d");
        Assert.Equal(1, map.Size);
        Assert.Same(first, map.Keys().Single()); // the first key is kept
        Assert.Equal("d", map.Get(Utc(2001, 1, 1)));
        Assert.True(map.Has(new JsDate(978307200000)));
        Assert.Equal(978307200000.0, InternMapKey.KeyOf(first));
        Assert.Equal(978307200000.0, InternMapKey.KeyOf(Utc(2001, 1, 1)));
        Assert.True(map.Delete(new DateTimeOffset(Utc(2001, 1, 1))));
        Assert.Equal(0, map.Size);
    }

    [Fact]
    public void InvalidJsDatesInternTogether()
    {
        // new InternSet([new Date(NaN), new Date(NaN)]).size === 1 (NaN keys are SameValueZero-equal)
        Assert.Equal(1, new InternSet<JsDate>([new JsDate(double.NaN), new JsDate(double.NaN)]).Size);
    }

    // expected value from node d3@7.9.2
    [Theory]
    [InlineData("America/Los_Angeles", 2)]
    [InlineData("Asia/Tokyo", 3)]
    [InlineData("Europe/London", 2)]
    public void LocalDateTimeKeysAreReadInLocalTimeZone(string zone, int expected)
    {
        using var _ = JsDate.UseLocalTimeZone(Zone(zone));
        Assert.Equal(expected, new InternSet<object>([new DateTime(2018, 1, 1), Utc(2018, 1, 1, 8), Utc(2018, 1, 1)]).Size);
        Assert.Equal(expected, new InternSet<object>([new JsDate(2018, 0, 1), Utc(2018, 1, 1, 8), new JsDate(Utc(2018, 1, 1))]).Size);
        Assert.Equal(expected, new InternSet<DateTime>([new DateTime(2018, 1, 1), Utc(2018, 1, 1, 8), Utc(2018, 1, 1)]).Size);
    }
}
