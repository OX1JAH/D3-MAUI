// Port of d3-time/test/utcWeek-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcWeekTest
{
    // it("utcWeek.floor(date) returns sundays")
    [Fact]
    public void UtcWeekFloorDateReturnsSundays()
    {
        Assert.Equal(Utc(2010, 11, 26), D3.UtcWeek.Floor(Utc(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2010, 11, 26), D3.UtcWeek.Floor(Utc(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2010, 11, 26), D3.UtcWeek.Floor(Utc(2011,  0,  1,  0,  0,  1)));
        Assert.Equal(Utc(2010, 11, 26), D3.UtcWeek.Floor(Utc(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcWeek.Floor(Utc(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcWeek.Floor(Utc(2011,  0,  2,  0,  0,  1)));
    }

    // it("utcWeek.floor(date) observes the start of daylight savings time")
    [Fact]
    public void UtcWeekFloorDateObservesTheStartOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011,  2, 13), D3.UtcWeek.Floor(Utc(2011,  2, 13,  1)));
    }

    // it("utcWeek.floor(date) observes the end of the daylight savings time")
    [Fact]
    public void UtcWeekFloorDateObservesTheEndOfTheDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011, 10,  6), D3.UtcWeek.Floor(Utc(2011, 10,  6,  1)));
    }

    // it("utcWeek.floor(date) correctly handles years in the first century")
    [Fact]
    public void UtcWeekFloorDateCorrectlyHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Utc(9, 10,  1), D3.UtcWeek.Floor(Utc(9, 10,  6,  7)));
    }

    // it("utcWeek.ceil(date) returns sundays")
    [Fact]
    public void UtcWeekCeilDateReturnsSundays()
    {
        Assert.Equal(Utc(2011,  0,  2), D3.UtcWeek.Ceil(Utc(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcWeek.Ceil(Utc(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcWeek.Ceil(Utc(2011,  0,  1,  0,  0,  1)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcWeek.Ceil(Utc(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcWeek.Ceil(Utc(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  9), D3.UtcWeek.Ceil(Utc(2011,  0,  2,  0,  0,  1)));
    }

    // it("utcWeek.ceil(date) does not observe the start of daylight savings time")
    [Fact]
    public void UtcWeekCeilDateDoesNotObserveTheStartOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011,  2, 20), D3.UtcWeek.Ceil(Utc(2011,  2, 13,  1)));
    }

    // it("utcWeek.ceil(date) does not observe the end of the daylight savings time")
    [Fact]
    public void UtcWeekCeilDateDoesNotObserveTheEndOfTheDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011, 10, 13), D3.UtcWeek.Ceil(Utc(2011, 10,  6,  1)));
    }

    // it("utcWeek.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void UtcWeekOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcWeek.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcWeek.offset(date, step) does not round the passed-in-date")
    [Fact]
    public void UtcWeekOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011,  0,  7, 23, 59, 59, 999), D3.UtcWeek.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2010, 11, 17, 23, 59, 59, 456), D3.UtcWeek.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcWeek.offset(date, step) allows negative offsets")
    [Fact]
    public void UtcWeekOffsetDateStepAllowsNegativeOffsets()
    {
        Assert.Equal(Utc(2010, 10, 24), D3.UtcWeek.Offset(Utc(2010, 11,  1), -1));
        Assert.Equal(Utc(2010, 11, 18), D3.UtcWeek.Offset(Utc(2011,  0,  1), -2));
        Assert.Equal(Utc(2010, 11, 25), D3.UtcWeek.Offset(Utc(2011,  0,  1), -1));
    }

    // it("utcWeek.offset(date, step) allows positive offsets")
    [Fact]
    public void UtcWeekOffsetDateStepAllowsPositiveOffsets()
    {
        Assert.Equal(Utc(2010, 11,  1), D3.UtcWeek.Offset(Utc(2010, 10, 24), +1));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcWeek.Offset(Utc(2010, 11, 18), +2));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcWeek.Offset(Utc(2010, 11, 25), +1));
    }

    // it("utcWeek.offset(date, step) allows zero offset")
    [Fact]
    public void UtcWeekOffsetDateStepAllowsZeroOffset()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UtcWeek.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UtcWeek.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("utcWeek.range(start, stop) returns sundays")
    [Fact]
    public void UtcWeekRangeStartStopReturnsSundays()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2010, 11, 26),
            Utc(2011, 0, 2),
            Utc(2011, 0, 9)
        }, D3.UtcWeek.Range(Utc(2010, 11, 21), Utc(2011, 0, 12)));
    }

    // it("utcWeek.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void UtcWeekRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Utc(2010, 11, 26), D3.UtcWeek.Range(Utc(2010, 11, 21), Utc(2011, 0, 12))[0]);
    }

    // it("utcWeek.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void UtcWeekRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Utc(2011, 0, 9), D3.UtcWeek.Range(Utc(2010, 11, 21), Utc(2011, 0, 12))[2]);
    }

    // it("utcWeek.range(start, stop) can skip weeks")
    [Fact]
    public void UtcWeekRangeStartStopCanSkipWeeks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 2),
            Utc(2011, 0, 30),
            Utc(2011, 1, 27),
            Utc(2011, 2, 27)
        }, D3.UtcWeek.Range(Utc(2011, 0, 1), Utc(2011, 3, 1), 4));
    }

    // it("utcWeek.range(start, stop) does not observe start of daylight savings time")
    [Fact]
    public void UtcWeekRangeStartStopDoesNotObserveStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 2, 6),
            Utc(2011, 2, 13),
            Utc(2011, 2, 20),
            Utc(2011, 2, 27)
        }, D3.UtcWeek.Range(Utc(2011, 2, 1), Utc(2011, 2, 28)));
    }

    // it("utcWeek.range(start, stop) does not observe end of daylight savings time")
    [Fact]
    public void UtcWeekRangeStartStopDoesNotObserveEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 10, 6),
            Utc(2011, 10, 13),
            Utc(2011, 10, 20),
            Utc(2011, 10, 27)
        }, D3.UtcWeek.Range(Utc(2011, 10, 1), Utc(2011, 10, 30)));
    }

    // it("utcWeek is an alias for utcSunday")
    [Fact]
    public void UtcWeekIsAnAliasForUtcSunday()
    {
        Assert.Equal(D3.UtcSunday, D3.UtcWeek);
    }

    // it("utcWeek.every(step) returns every stepth Sunday, starting with the first Sunday of the month")
    [Fact]
    public void UtcWeekEveryStepReturnsEveryStepthSundayStartingWithTheFirstSundayOfTheMonth()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 7),
            Utc(2008, 11, 21),
            Utc(2009, 0, 4),
            Utc(2009, 0, 18),
            Utc(2009, 1, 1)
        }, D3.UtcWeek.Every(2)!.Range(Utc(2008, 11, 3), Utc(2009, 1, 5)));
    }
}
