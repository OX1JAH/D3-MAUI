// Extra tests (Cleanup 2): Js.ToNumber(object) coerces JsDate, DateTime and DateTimeOffset through Core's JsDate, so
// the three representations of a JS Date give the same epoch-ms number and local wall-clock DateTimes honour
// JsDate.LocalTimeZone (not the machine's zone).
// expected value from node d3@7.9.2 (node -e with TZ=America/Los_Angeles / Asia/Tokyo / Europe/London:
// new Date(y, m, d, ...).getTime()).
namespace D3Net.Tests;

public class CoreExtraDateCoercionTest
{
    private static TimeZoneInfo Zone(string id) => TimeZoneInfo.FindSystemTimeZoneById(id);

    private sealed class Boxed(object? value) : IValueOf
    {
        public object? ValueOf() => value;
    }

    [Fact]
    public void JsDateDateTimeAndDateTimeOffsetCoerceToTheSameNumber()
    {
        var utc = new DateTime(2018, 1, 1, 8, 0, 0, DateTimeKind.Utc);
        Assert.Equal(1514793600000, Js.ToNumber(utc));
        Assert.Equal(1514793600000, Js.ToNumber(new DateTimeOffset(2018, 1, 1, 0, 0, 0, TimeSpan.FromHours(-8))));
        Assert.Equal(1514793600000, Js.ToNumber(new JsDate(1514793600000)));
        Assert.Equal(1514793600000, Js.ToNumber(new JsDate(utc)));
        Assert.True(double.IsNaN(Js.ToNumber(new JsDate(double.NaN)))); // +new Date(NaN)
        // Before Cleanup 2 a JsDate fell through to Number(String(date)) = NaN.
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void UnspecifiedDateTimesAreWallClockTimesInLocalTimeZone()
    {
        using (JsDate.UseLocalTimeZone(Zone("America/Los_Angeles")))
        {
            Assert.Equal(1514793600000, Js.ToNumber(new DateTime(2018, 1, 1)));                // new Date(2018, 0, 1)
            Assert.Equal(1615717800000, Js.ToNumber(new DateTime(2021, 3, 14, 2, 30, 0)));     // DST gap: rolls forward
            Assert.Equal(1636273800000, Js.ToNumber(new DateTime(2021, 11, 7, 1, 30, 0)));     // DST overlap: earlier
            Assert.Equal(1514793600000, Js.ToNumber(new JsDate(2018, 0, 1)));
        }
        using (JsDate.UseLocalTimeZone(Zone("Asia/Tokyo")))
        {
            Assert.Equal(1514732400000, Js.ToNumber(new DateTime(2018, 1, 1)));
            Assert.Equal(1615656600000, Js.ToNumber(new DateTime(2021, 3, 14, 2, 30, 0)));
            Assert.Equal(1514732400000, Js.ToNumber(new JsDate(2018, 0, 1)));
        }
        using (JsDate.UseLocalTimeZone(Zone("Europe/London")))
        {
            Assert.Equal(1514764800000, Js.ToNumber(new DateTime(2018, 1, 1)));
            Assert.Equal(1636248600000, Js.ToNumber(new DateTime(2021, 11, 7, 1, 30, 0)));
        }
    }

    [Fact]
    public void ToNumberAgreesWithJsDateForEveryDateTimeKind()
    {
        foreach (var id in new[] { "America/Los_Angeles", "Asia/Tokyo", "UTC" })
        {
            using var zone = JsDate.UseLocalTimeZone(Zone(id));
            foreach (var kind in new[] { DateTimeKind.Utc, DateTimeKind.Unspecified, DateTimeKind.Local })
            {
                var dt = new DateTime(2021, 11, 7, 1, 30, 15, 123, kind).AddTicks(9999);
                Assert.Equal(JsDate.TimeFromDateTime(dt), Js.ToNumber(dt));
                Assert.Equal(new JsDate(dt).GetTime(), Js.ToNumber(dt));
            }
        }
    }

    [Fact]
    public void ValueOfObjectsCoerceThroughTheirPrimitive()
    {
        Assert.Equal(42, Js.ToNumber(new Boxed(42.0)));
        Assert.Equal(12, Js.ToNumber(new Boxed("12")));
        Assert.Equal(0, Js.ToNumber(new Boxed(null))); // Number(null) = 0
        // valueOf returning an object is not a primitive: JS falls back to toString ("[object Object]" → NaN).
        Assert.True(double.IsNaN(Js.ToNumber(new Boxed(new JsDate(5)))));
    }
}
