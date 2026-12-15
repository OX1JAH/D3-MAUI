// Extra tests (not in upstream): DST transitions, year boundaries, weeks, every, count, ticks, the full JS date range,
// and the DateTime/JsDate conventions of the C# port. Local time is America/Los_Angeles (see TimeTestDate).
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class ExtraTimeTest
{
    private static DateTime Iso(string s) => DateTime.Parse(s, System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal);

    // expected value from node d3@7.9.2
    [Fact]
    public void LocalWallClockTimeInADaylightSavingGapRollsForward()
    {
        Assert.Equal(1300012200000, new JsDate(2011, 2, 13, 2, 30).GetTime()); // 02:30 does not exist → 03:30 PDT
        Assert.Equal(Ms(1300012200000), Local(2011, 2, 13, 2, 30));
        Assert.Equal(Ms(1300012200000), JsDate.DateTimeFromTime(JsDate.TimeFromDateTime(new DateTime(2011, 3, 13, 2, 30, 0, DateTimeKind.Unspecified))));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void AmbiguousLocalWallClockTimeResolvesToTheEarlierInstant()
    {
        Assert.Equal(1320568200000, new JsDate(2011, 10, 6, 1, 30).GetTime()); // 01:30 PDT, not 01:30 PST
        Assert.Equal(1320568200000, JsDate.TimeFromDateTime(new DateTime(2011, 11, 6, 1, 30, 0, DateTimeKind.Unspecified)));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void TimeDayOffsetIntoADaylightSavingGapOrOverlapFollowsJs()
    {
        Assert.Equal(1300012200000, D3.TimeDay.Offset(new JsDate(2011, 2, 12, 2, 30), 1).GetTime());
        Assert.Equal(1320568200000, D3.TimeDay.Offset(new JsDate(2011, 10, 5, 1, 30), 1).GetTime());
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void TimeDayAndTimeHourCountObserveDaylightSaving()
    {
        Assert.Equal(2, D3.TimeDay.Count(Local(2011, 2, 12), Local(2011, 2, 14)));
        Assert.Equal(23, D3.TimeHour.Count(Local(2011, 2, 13), Local(2011, 2, 14)));
        Assert.Equal(25, D3.TimeHour.Count(Local(2011, 10, 6), Local(2011, 10, 7)));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void TimeHourEvery2AcrossTheEndOfDaylightSaving()
    {
        Assert.Equal(new[] { Ms(1320562800000), Ms(1320573600000), Ms(1320580800000), Ms(1320588000000) },
            D3.TimeHour.Every(2)!.Range(Local(2011, 10, 6), Local(2011, 10, 6, 8)));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void MonthAndYearOffsetsOverflowLikeJsDates()
    {
        Assert.Equal(Iso("2011-03-03T08:00:00.000Z"), D3.TimeMonth.Offset(Local(2011, 0, 31), 1));
        Assert.Equal(Iso("2013-03-01T08:00:00.000Z"), D3.TimeYear.Offset(Local(2012, 1, 29), 1));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void WeeksAcrossYearBoundaries()
    {
        Assert.Equal(Ms(1293350400000), D3.TimeWeek.Floor(Local(2011, 0, 1)));
        Assert.Equal(Ms(1324886400000), D3.TimeMonday.Floor(Local(2012, 0, 1)));
        Assert.Equal(3, D3.TimeMonday.Count(Local(2011, 11, 25), Local(2012, 0, 9)));
        Assert.Equal(3, D3.UtcSunday.Count(Utc(2010, 11, 31), Utc(2011, 0, 16)));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void UnixDayEveryCountsFromTheEpochWhileUtcDayEveryRestartsEachMonth()
    {
        Assert.Equal(new[] { Iso("2020-01-29T00:00:00Z"), Iso("2020-02-03T00:00:00Z"), Iso("2020-02-08T00:00:00Z") },
            D3.UnixDay.Every(5)!.Range(Utc(2020, 0, 28), Utc(2020, 1, 10)));
        Assert.Equal(new[] { Iso("2020-01-31T00:00:00Z"), Iso("2020-02-01T00:00:00Z"), Iso("2020-02-06T00:00:00Z") },
            D3.UtcDay.Every(5)!.Range(Utc(2020, 0, 28), Utc(2020, 1, 10)));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void FilterAndRoundFollowJs()
    {
        Assert.Equal(new double[] { 1293868800000, 1294732800000, 1295596800000, 1296460800000, 1296547200000, 1297411200000, 1298275200000 },
            D3.TimeDay.Filter((JsDate d) => d.GetDate() % 10 == 1).Range(new JsDate(2011, 0, 1), new JsDate(2011, 2, 1)).Select(d => d.GetTime()));
        // the DateTime overload of Filter receives Kind == Utc instants
        var utcFirsts = D3.UtcDay.Filter((DateTime d) => d.Kind == DateTimeKind.Utc && d.Day == 1).Range(Utc(2011, 0, 1), Utc(2011, 3, 1));
        Assert.Equal(new[] { Utc(2011, 0, 1), Utc(2011, 1, 1), Utc(2011, 2, 1) }, utcFirsts);
        Assert.Equal(Ms(1293915600000), D3.TimeHour.Round(Local(2011, 0, 1, 12, 30))); // a tie rounds up
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void TickIntervalsFollowD3()
    {
        Assert.Equal(new double[] { 1293868800000, 1293869100000, 1293869400000, 1293869700000, 1293870000000, 1293870300000, 1293870600000,
                1293870900000, 1293871200000, 1293871500000, 1293871800000, 1293872100000 },
            D3.TimeTickInterval(Local(2011, 0, 1), Local(2011, 0, 1, 1), 10)!.Range(Local(2011, 0, 1), Local(2011, 0, 1, 1)).Select(JsDate.TimeFromDateTime));
        Assert.Equal(new double[] { 0, 5 }, D3.TimeTickInterval(0, 10, 3)!.Range(0, 10).Select(d => d.GetTime()));
        Assert.Equal(new[] { Iso("1900-01-01T00:00:00Z"), Iso("1950-01-01T00:00:00Z"), Iso("2000-01-01T00:00:00Z"), Iso("2050-01-01T00:00:00Z") },
            D3.UtcTickInterval(Utc(1900, 0, 1), Utc(2100, 0, 1), 5)!.Range(Utc(1900, 0, 1), Utc(2100, 0, 1)));
        Assert.Null(D3.TimeTickInterval(new JsDate(double.NaN), new JsDate(0), 10));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void JsDateOverloadsCoverTheWholeJsRangeBeyondDateTime()
    {
        string[] expected = [.. Enumerable.Range(1, 27).Select(k => "+" + (k * 10000).ToString("D6", System.Globalization.CultureInfo.InvariantCulture) + "-01-01T00:00:00.000Z")];
        Assert.Equal(expected, D3.UtcYear.Every(10000)!.Range(new JsDate(0), double.PositiveInfinity).Select(d => d.ToISOString()));
        Assert.Equal(2, D3.UtcYear.Every(100000)!.Range(new JsDate(0), double.PositiveInfinity).Count);
        Assert.Equal(new[] { "9990-01-01T00:00:00.000Z", "+010000-01-01T00:00:00.000Z", "+010010-01-01T00:00:00.000Z", "+010020-01-01T00:00:00.000Z", "+010030-01-01T00:00:00.000Z" },
            D3.UtcTicks(UtcJs(9990, 0, 1), UtcJs(10030, 0, 1), 4).Select(d => d.ToISOString()));
        Assert.Equal(new[] { "+010000-01-01T00:00:00.000Z", "-000001-01-01T00:00:00.000Z", "-271821-04-20T00:00:00.000Z" },
            new[] { new JsDate(JsDate.UTC(10000, 0, 1)), new JsDate(JsDate.UTC(-1, 0, 1)), new JsDate(-8.64e15) }.Select(d => d.ToISOString()));
    }

    [Fact]
    public void DateTimeOverloadsThrowWhenTheResultIsNotRepresentable()
    {
        var max = new DateTime(9999, 12, 31, 12, 0, 0, DateTimeKind.Utc);
        Assert.Throws<ArgumentOutOfRangeException>(() => D3.UtcYear.Offset(max, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => D3.UtcYear.Ceil(max));
        Assert.Equal("+010000-01-01T00:00:00.000Z", D3.UtcYear.Ceil(new JsDate(max)).ToISOString());
        // offset by NaN is an Invalid Date in JS
        Assert.Throws<ArgumentOutOfRangeException>(() => D3.TimeDay.Offset(Local(2011, 0, 1), double.NaN));
        Assert.False(D3.TimeDay.Offset(LocalJs(2011, 0, 1), double.NaN).IsValid);
        Assert.Null(new JsDate(double.NaN).ToDateTimeOrNull());
        Assert.Equal("Invalid Date", new JsDate(double.NaN).ToString());
        var e = Assert.Throws<ArgumentOutOfRangeException>(() => new JsDate(double.NaN).ToISOString());
        Assert.Equal("Invalid time value", e.Message);
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void FractionalNumbersAndStepsAreCoercedLikeJs()
    {
        Assert.Equal(0, D3.TimeDay.Count(Local(2011, 0, 1), Local(2011, 0, 1, 23, 59)));
        Assert.Equal(10, D3.TimeMillisecond.Count(0, 10.9));
        Assert.Equal(Ms(1293955200000), D3.TimeDay.Offset(Local(2011, 0, 1), 1.9));
        Assert.Equal(Ms(1293696000000), D3.TimeDay.Offset(Local(2011, 0, 1), -1.1));
        Assert.Equal(1000, D3.TimeSecond.Ceil(0.5).GetTime());
        Assert.Equal(0, D3.TimeSecond.Ceil(-0.5).GetTime());
        Assert.Equal(1, D3.TimeMillisecond.Ceil(0.5).GetTime());
        Assert.Equal(-31507200000, D3.TimeYear.Floor(0).GetTime());
        Assert.Equal(0, D3.UtcYear.Floor(0).GetTime());
        Assert.Equal("1970-01-01T08:00:00.000Z", D3.TimeYear.Ceil(-1).ToISOString());
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void SetFullYearRevivesAnInvalidDateAsJsDoes()
    {
        var d = new JsDate(double.NaN);
        Assert.Equal(1293868800000, d.SetFullYear(2011));
        Assert.Equal(1338537600000, d.SetUTCFullYear(2012, 5));
        var invalid = new JsDate(double.NaN);
        Assert.True(double.IsNaN(invalid.SetHours(0)));
        Assert.True(double.IsNaN(invalid.SetDate(1)));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void JsDatesInternByTheirTimeValue()
    {
        Assert.Equal(2, new InternSet<object?>([new JsDate(0), new JsDate(0), new JsDate(1)]).Size);
    }

    [Fact]
    public void IntervalsDoNotModifyTheirJsDateArgument()
    {
        var d = LocalJs(2010, 11, 31, 23, 59, 59, 999);
        var t = d.GetTime();
        D3.TimeDay.Floor(d);
        D3.TimeDay.Ceil(d);
        D3.TimeDay.Round(d);
        D3.TimeDay.Offset(d, 1);
        D3.TimeDay.Range(d, d.GetTime() + 1e9);
        D3.TimeDay.Count(d, d);
        Assert.Equal(t, d.GetTime());
    }

    [Fact]
    public void DateTimeResultsAreUtcInstantsAndInputsOfEveryKindAreAccepted()
    {
        var floor = D3.TimeDay.Floor(Local(2011, 0, 1, 12));
        Assert.Equal(DateTimeKind.Utc, floor.Kind);
        Assert.Equal(Local(2011, 0, 1), floor);
        Assert.All(D3.TimeHour.Range(Local(2011, 10, 6), Local(2011, 10, 6, 3)), d => Assert.Equal(DateTimeKind.Utc, d.Kind));
        // the second 01:00 (PST) of 2011-11-06 survives as a distinct instant
        Assert.Equal(4, D3.TimeHour.Range(Local(2011, 10, 6), Local(2011, 10, 6, 3)).Distinct().Count());
        // Unspecified: local wall-clock fields in JsDate.LocalTimeZone, like new Date(y, m, d, h)
        Assert.Equal(Local(2011, 0, 1), D3.TimeDay.Floor(new DateTime(2011, 1, 1, 12, 0, 0, DateTimeKind.Unspecified)));
        // Local: the same for an unambiguous time (via .NET when LocalTimeZone is the system zone, else as fields)
        Assert.Equal(Local(2011, 0, 1), D3.TimeDay.Floor(new DateTime(2011, 1, 1, 12, 0, 0, DateTimeKind.Local)));
        // Utc: the instant itself
        Assert.Equal(Local(2010, 11, 31), D3.TimeDay.Floor(new DateTime(2011, 1, 1, 7, 0, 0, DateTimeKind.Utc)));
        Assert.Equal(Utc(2011, 0, 1), D3.UtcDay.Floor(new DateTime(2011, 1, 1, 7, 0, 0, DateTimeKind.Utc)));
        // DateTimeOffset, sub-millisecond ticks truncated toward zero
        Assert.Equal(1293840000123, new JsDate(new DateTimeOffset(2011, 1, 1, 0, 0, 0, 123, TimeSpan.Zero).AddTicks(9999)).GetTime());
        Assert.Equal(-1, JsDate.TimeFromDateTime(DateTime.UnixEpoch.AddTicks(-10001)));
    }

    [Fact]
    public void UseLocalTimeZoneIsScopedAndRestored()
    {
        var outer = JsDate.LocalTimeZone;
        var tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");
        using (JsDate.UseLocalTimeZone(tokyo))
        {
            Assert.Same(tokyo, JsDate.LocalTimeZone);
            Assert.Equal(-540, new JsDate(0).GetTimezoneOffset());
            Assert.Equal(-32400000, D3.TimeDay.Floor(0).GetTime()); // 1970-01-01T00:00+09:00
        }
        Assert.Same(outer, JsDate.LocalTimeZone);
        Assert.Equal(480, new JsDate(0).GetTimezoneOffset());
    }

    [Fact]
    public void EveryReturnsTheSameIntervalForOneAndCountableIntervalsForMilliseconds()
    {
        Assert.Same(D3.TimeMillisecond, D3.TimeMillisecond.Every(1));
        var ms5 = Assert.IsType<CountableTimeInterval>(D3.TimeMillisecond.Every(5));
        Assert.Equal(2, ms5.Count(0, 12));
        Assert.IsNotType<CountableTimeInterval>(ms5.Every(2)); // the generic every: a filtered interval without count
        Assert.Null(D3.TimeYear.Every(double.PositiveInfinity));
        Assert.Same(D3.TimeWeek, D3.TimeSunday);
        Assert.Same(D3.UtcWeek, D3.UtcSunday);
        Assert.Same(D3.TimeSecond, D3.UtcSecond);
        Assert.Same(D3.TimeMillisecond, D3.UtcMillisecond);
    }

    // expected value from node d3@7.9.2 (V8), with the documented deviation.
    [Fact]
    public void LmtOffsetsAreRoundedToWholeMinutesByDotNet()
    {
        // Los Angeles used Local Mean Time (-7:52:58) before 1883-11-18 12:00 local. V8 (ICU) uses the exact offset;
        // .NET's TimeZoneInfo rounds every offset to whole minutes (-7:53). Known deviation, see Time.md §5:
        // V8: new Date(1800, 0, 1) = -5364634022000; getTimezoneOffset() = 472; 1800-01-01T08:00Z is 00:07:02 local.
        Assert.Equal(-5364634022000 + 2000, new JsDate(1800, 0, 1).GetTime());
        Assert.Equal(473, new JsDate(-5364633600000).GetTimezoneOffset());
        Assert.Equal(0, new JsDate(-5364633600000).GetSeconds());
        Assert.Equal(7, new JsDate(-5364633600000).GetMinutes());
        // After the switch to standard time (whole-minute offsets) everything matches V8 exactly.
        Assert.Equal(-2717596800000, new JsDate(1883, 10, 19).GetTime());
        Assert.Equal(-2717638200000, new JsDate(1883, 10, 18, 12, 30).GetTime());
    }
}
