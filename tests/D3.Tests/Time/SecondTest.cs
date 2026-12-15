// Port of d3-time/test/second-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeSecondTest
{
    // it("timeSecond.floor(date) returns seconds")
    [Fact]
    public void TimeSecondFloorDateReturnsSeconds()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59), D3.TimeSecond.Floor(Local(2010, 11, 31, 23, 59, 59, 999)));
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0), D3.TimeSecond.Floor(Local(2011,  0,  1,  0,  0,  0,   0)));
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0), D3.TimeSecond.Floor(Local(2011,  0,  1,  0,  0,  0,   1)));
    }

    // it("timeSecond.round(date) returns seconds")
    [Fact]
    public void TimeSecondRoundDateReturnsSeconds()
    {
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0), D3.TimeSecond.Round(Local(2010, 11, 31, 23, 59, 59, 999)));
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0), D3.TimeSecond.Round(Local(2011,  0,  1,  0,  0,  0, 499)));
        Assert.Equal(Local(2011,  0,  1,  0,  0,  1), D3.TimeSecond.Round(Local(2011,  0,  1,  0,  0,  0, 500)));
    }

    // it("timeSecond.ceil(date) returns seconds")
    [Fact]
    public void TimeSecondCeilDateReturnsSeconds()
    {
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0), D3.TimeSecond.Ceil(Local(2010, 11, 31, 23, 59, 59, 999)));
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0), D3.TimeSecond.Ceil(Local(2011,  0,  1,  0,  0,  0,   0)));
        Assert.Equal(Local(2011,  0,  1,  0,  0,  1), D3.TimeSecond.Ceil(Local(2011,  0,  1,  0,  0,  0,   1)));
    }

    // it("timeSecond.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void TimeSecondOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeSecond.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeSecond.offset(date, step) does not round the passed-in-date")
    [Fact]
    public void TimeSecondOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0, 999), D3.TimeSecond.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 57, 456), D3.TimeSecond.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeSecond.offset(date, step) allows negative offsets")
    [Fact]
    public void TimeSecondOffsetDateStepAllowsNegativeOffsets()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58), D3.TimeSecond.Offset(Local(2010, 11, 31, 23, 59, 59), -1));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58), D3.TimeSecond.Offset(Local(2011,  0,  1,  0,  0,  0), -2));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59), D3.TimeSecond.Offset(Local(2011,  0,  1,  0,  0,  0), -1));
    }

    // it("timeSecond.offset(date, step) allows positive offsets")
    [Fact]
    public void TimeSecondOffsetDateStepAllowsPositiveOffsets()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59), D3.TimeSecond.Offset(Local(2010, 11, 31, 23, 59, 58), +1));
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0), D3.TimeSecond.Offset(Local(2010, 11, 31, 23, 59, 58), +2));
        Assert.Equal(Local(2011,  0,  1,  0,  0,  0), D3.TimeSecond.Offset(Local(2010, 11, 31, 23, 59, 59), +1));
    }

    // it("timeSecond.offset(date, step) allows zero offset")
    [Fact]
    public void TimeSecondOffsetDateStepAllowsZeroOffset()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeSecond.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeSecond.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeSecond.range(start, stop) returns seconds")
    [Fact]
    public void TimeSecondRangeStartStopReturnsSeconds()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2010, 11, 31, 23, 59, 59),
            Local(2011, 0, 1, 0, 0, 0),
            Local(2011, 0, 1, 0, 0, 1)
        }, D3.TimeSecond.Range(Local(2010, 11, 31, 23, 59, 59), Local(2011, 0, 1, 0, 0, 2)));
    }

    // it("timeSecond.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void TimeSecondRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59), D3.TimeSecond.Range(Local(2010, 11, 31, 23, 59, 59), Local(2011, 0, 1, 0, 0, 2))[0]);
    }

    // it("timeSecond.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void TimeSecondRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Local(2011, 0, 1, 0, 0, 1), D3.TimeSecond.Range(Local(2010, 11, 31, 23, 59, 59), Local(2011, 0, 1, 0, 0, 2))[2]);
    }

    // it("timeSecond.range(start, stop, step) can skip seconds")
    [Fact]
    public void TimeSecondRangeStartStopStepCanSkipSeconds()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 1, 1, 12, 0, 7),
            Local(2011, 1, 1, 12, 0, 22),
            Local(2011, 1, 1, 12, 0, 37),
            Local(2011, 1, 1, 12, 0, 52)
        }, D3.TimeSecond.Range(Local(2011, 1, 1, 12, 0, 7), Local(2011, 1, 1, 12, 1, 7), 15));
    }

    // it("timeSecond.range(start, stop) observes start of daylight savings time")
    [Fact]
    public void TimeSecondRangeStartStopObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 2, 13, 9, 59, 59),
            Utc(2011, 2, 13, 10, 0, 0),
            Utc(2011, 2, 13, 10, 0, 1)
        }, D3.TimeSecond.Range(Utc(2011, 2, 13, 9, 59, 59), Utc(2011, 2, 13, 10, 0, 2)));
    }

    // it("timeSecond.range(start, stop) observes end of daylight savings time")
    [Fact]
    public void TimeSecondRangeStartStopObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 10, 6, 8, 59, 59),
            Utc(2011, 10, 6, 9, 0, 0),
            Utc(2011, 10, 6, 9, 0, 1)
        }, D3.TimeSecond.Range(Utc(2011, 10, 6, 8, 59, 59), Utc(2011, 10, 6, 9, 0, 2)));
    }

    // it("timeSecond.every(step) returns every stepth second, starting with the first second of the minute")
    [Fact]
    public void TimeSecondEveryStepReturnsEveryStepthSecondStartingWithTheFirstSecondOfTheMinute()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 30, 12, 37, 0),
            Local(2008, 11, 30, 12, 37, 15),
            Local(2008, 11, 30, 12, 37, 30),
            Local(2008, 11, 30, 12, 37, 45)
        }, D3.TimeSecond.Every(15)!.Range(Local(2008, 11, 30, 12, 36, 47), Local(2008, 11, 30, 12, 37, 57)));
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 30, 12, 37, 0),
            Local(2008, 11, 30, 12, 37, 30)
        }, D3.TimeSecond.Every(30)!.Range(Local(2008, 11, 30, 12, 36, 47), Local(2008, 11, 30, 12, 37, 57)));
    }

    // it("timeSecond.range(start, stop) returns every second crossing the daylight savings boundary")
    [Fact]
    public void TimeSecondRangeStartStopReturnsEverySecondCrossingTheDaylightSavingsBoundary()
    {
        Assert.Equal(new DateTime[]
        {
            Ms(1478422798000),
            Ms(1478422799000),
            Ms(1478422800000),
            Ms(1478422801000)
        }, D3.TimeSecond.Range(Ms(1478422800000 - 2 * 1e3), Ms(1478422800000 + 2 * 1e3)));
    }
}
