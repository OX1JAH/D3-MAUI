// Port of d3-time/test/week-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeWeekTest
{
    // it("timeWeek.floor(date) returns sundays")
    [Fact]
    public void TimeWeekFloorDateReturnsSundays()
    {
        Assert.Equal(Local(2010, 11, 26), D3.TimeWeek.Floor(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2010, 11, 26), D3.TimeWeek.Floor(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2010, 11, 26), D3.TimeWeek.Floor(Local(2011,  0,  1,  0,  0,  1)));
        Assert.Equal(Local(2010, 11, 26), D3.TimeWeek.Floor(Local(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeWeek.Floor(Local(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeWeek.Floor(Local(2011,  0,  2,  0,  0,  1)));
    }

    // it("timeWeek.floor(date) observes the start of daylight savings time")
    [Fact]
    public void TimeWeekFloorDateObservesTheStartOfDaylightSavingsTime()
    {
        Assert.Equal(Local(2011,  2, 13), D3.TimeWeek.Floor(Local(2011,  2, 13,  1)));
    }

    // it("timeWeek.floor(date) observes the end of the daylight savings time")
    [Fact]
    public void TimeWeekFloorDateObservesTheEndOfTheDaylightSavingsTime()
    {
        Assert.Equal(Local(2011, 10,  6), D3.TimeWeek.Floor(Local(2011, 10,  6,  1)));
    }

    // it("timeWeek.floor(date) correctly handles years in the first century")
    [Fact]
    public void TimeWeekFloorDateCorrectlyHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Local(9, 10,  1), D3.TimeWeek.Floor(Local(9, 10,  6,  7)));
    }

    // it("timeWeek.ceil(date) returns sundays")
    [Fact]
    public void TimeWeekCeilDateReturnsSundays()
    {
        Assert.Equal(Local(2011,  0,  2), D3.TimeWeek.Ceil(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeWeek.Ceil(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeWeek.Ceil(Local(2011,  0,  1,  0,  0,  1)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeWeek.Ceil(Local(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeWeek.Ceil(Local(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  9), D3.TimeWeek.Ceil(Local(2011,  0,  2,  0,  0,  1)));
    }

    // it("timeWeek.ceil(date) observes the start of daylight savings time")
    [Fact]
    public void TimeWeekCeilDateObservesTheStartOfDaylightSavingsTime()
    {
        Assert.Equal(Local(2011,  2, 20), D3.TimeWeek.Ceil(Local(2011,  2, 13,  1)));
    }

    // it("timeWeek.ceil(date) observes the end of the daylight savings time")
    [Fact]
    public void TimeWeekCeilDateObservesTheEndOfTheDaylightSavingsTime()
    {
        Assert.Equal(Local(2011, 10, 13), D3.TimeWeek.Ceil(Local(2011, 10,  6,  1)));
    }

    // it("timeWeek.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void TimeWeekOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeWeek.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeWeek.offset(date, step) does not round the passed-in-date")
    [Fact]
    public void TimeWeekOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011,  0,  7, 23, 59, 59, 999), D3.TimeWeek.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2010, 11, 17, 23, 59, 59, 456), D3.TimeWeek.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeWeek.offset(date, step) allows negative offsets")
    [Fact]
    public void TimeWeekOffsetDateStepAllowsNegativeOffsets()
    {
        Assert.Equal(Local(2010, 10, 24), D3.TimeWeek.Offset(Local(2010, 11,  1), -1));
        Assert.Equal(Local(2010, 11, 18), D3.TimeWeek.Offset(Local(2011,  0,  1), -2));
        Assert.Equal(Local(2010, 11, 25), D3.TimeWeek.Offset(Local(2011,  0,  1), -1));
    }

    // it("timeWeek.offset(date, step) allows positive offsets")
    [Fact]
    public void TimeWeekOffsetDateStepAllowsPositiveOffsets()
    {
        Assert.Equal(Local(2010, 11,  1), D3.TimeWeek.Offset(Local(2010, 10, 24), +1));
        Assert.Equal(Local(2011,  0,  1), D3.TimeWeek.Offset(Local(2010, 11, 18), +2));
        Assert.Equal(Local(2011,  0,  1), D3.TimeWeek.Offset(Local(2010, 11, 25), +1));
    }

    // it("timeWeek.offset(date, step) allows zero offset")
    [Fact]
    public void TimeWeekOffsetDateStepAllowsZeroOffset()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeWeek.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeWeek.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeWeek.range(start, stop) returns sundays")
    [Fact]
    public void TimeWeekRangeStartStopReturnsSundays()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2010, 11, 26),
            Local(2011, 0, 2),
            Local(2011, 0, 9)
        }, D3.TimeWeek.Range(Local(2010, 11, 21), Local(2011, 0, 12)));
    }

    // it("timeWeek.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void TimeWeekRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Local(2010, 11, 26), D3.TimeWeek.Range(Local(2010, 11, 21), Local(2011, 0, 12))[0]);
    }

    // it("timeWeek.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void TimeWeekRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Local(2011, 0, 9), D3.TimeWeek.Range(Local(2010, 11, 21), Local(2011, 0, 12))[2]);
    }

    // it("timeWeek.range(start, stop) can skip weeks")
    [Fact]
    public void TimeWeekRangeStartStopCanSkipWeeks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 2),
            Local(2011, 0, 30),
            Local(2011, 1, 27),
            Local(2011, 2, 27)
        }, D3.TimeWeek.Range(Local(2011, 0, 1), Local(2011, 3, 1), 4));
    }

    // it("timeWeek.range(start, stop) observes start of daylight savings time")
    [Fact]
    public void TimeWeekRangeStartStopObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 2, 6),
            Local(2011, 2, 13),
            Local(2011, 2, 20),
            Local(2011, 2, 27)
        }, D3.TimeWeek.Range(Local(2011, 2, 1), Local(2011, 2, 28)));
    }

    // it("timeWeek.range(start, stop) observes end of daylight savings time")
    [Fact]
    public void TimeWeekRangeStartStopObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 10, 6),
            Local(2011, 10, 13),
            Local(2011, 10, 20),
            Local(2011, 10, 27)
        }, D3.TimeWeek.Range(Local(2011, 10, 1), Local(2011, 10, 30)));
    }

    // it("timeWeek is an alias for timeSunday")
    [Fact]
    public void TimeWeekIsAnAliasForTimeSunday()
    {
        Assert.Equal(D3.TimeSunday, D3.TimeWeek);
    }

    // it("timeWeek.every(step) returns every stepth Sunday, starting with the first Sunday of the month")
    [Fact]
    public void TimeWeekEveryStepReturnsEveryStepthSundayStartingWithTheFirstSundayOfTheMonth()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 7),
            Local(2008, 11, 21),
            Local(2009, 0, 4),
            Local(2009, 0, 18),
            Local(2009, 1, 1)
        }, D3.TimeWeek.Every(2)!.Range(Local(2008, 11, 3), Local(2009, 1, 5)));
    }
}
