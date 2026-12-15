// Port of d3-time/test/minute-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeMinuteTest
{
    // it("timeMinute.floor(date) returns minutes")
    [Fact]
    public void TimeMinuteFloorDateReturnsMinutes()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59), D3.TimeMinute.Floor(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  1,  0,  0), D3.TimeMinute.Floor(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  1,  0,  0), D3.TimeMinute.Floor(Local(2011,  0,  1,  0,  0, 59)));
        Assert.Equal(Local(2011,  0,  1,  0,  1), D3.TimeMinute.Floor(Local(2011,  0,  1,  0,  1,  0)));
    }

    // it("timeMinute.ceil(date) returns minutes")
    [Fact]
    public void TimeMinuteCeilDateReturnsMinutes()
    {
        Assert.Equal(Local(2011,  0,  1,  0,  0), D3.TimeMinute.Ceil(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  1,  0,  0), D3.TimeMinute.Ceil(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  1,  0,  1), D3.TimeMinute.Ceil(Local(2011,  0,  1,  0,  0, 59)));
        Assert.Equal(Local(2011,  0,  1,  0,  1), D3.TimeMinute.Ceil(Local(2011,  0,  1,  0,  1,  0)));
    }

    // it("timeMinute.offset(date) does not modify the passed-in date")
    [Fact]
    public void TimeMinuteOffsetDateDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeMinute.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeMinute.offset(date) does not round the passed-in-date")
    [Fact]
    public void TimeMinuteOffsetDateDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011,  0,  1,  0,  0, 59, 999), D3.TimeMinute.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2010, 11, 31, 23, 57, 59, 456), D3.TimeMinute.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeMinute.offset(date) allows negative offsets")
    [Fact]
    public void TimeMinuteOffsetDateAllowsNegativeOffsets()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 11), D3.TimeMinute.Offset(Local(2010, 11, 31, 23, 12), -1));
        Assert.Equal(Local(2010, 11, 31, 23, 59), D3.TimeMinute.Offset(Local(2011,  0,  1,  0,  1), -2));
        Assert.Equal(Local(2010, 11, 31, 23, 59), D3.TimeMinute.Offset(Local(2011,  0,  1,  0,  0), -1));
    }

    // it("timeMinute.offset(date) allows positive offsets")
    [Fact]
    public void TimeMinuteOffsetDateAllowsPositiveOffsets()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 12), D3.TimeMinute.Offset(Local(2010, 11, 31, 23, 11), +1));
        Assert.Equal(Local(2011,  0,  1,  0,  1), D3.TimeMinute.Offset(Local(2010, 11, 31, 23, 59), +2));
        Assert.Equal(Local(2011,  0,  1,  0,  0), D3.TimeMinute.Offset(Local(2010, 11, 31, 23, 59), +1));
    }

    // it("timeMinute.offset(date) allows zero offset")
    [Fact]
    public void TimeMinuteOffsetDateAllowsZeroOffset()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeMinute.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeMinute.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeMinute.range(start, stop), returns minutes")
    [Fact]
    public void TimeMinuteRangeStartStopReturnsMinutes()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2010, 11, 31, 23, 59),
            Local(2011, 0, 1, 0, 0),
            Local(2011, 0, 1, 0, 1)
        }, D3.TimeMinute.Range(Local(2010, 11, 31, 23, 59), Local(2011, 0, 1, 0, 2)));
    }

    // it("timeMinute.range(start, stop), has an inclusive lower bound")
    [Fact]
    public void TimeMinuteRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59), D3.TimeMinute.Range(Local(2010, 11, 31, 23, 59), Local(2011, 0, 1, 0, 2))[0]);
    }

    // it("timeMinute.range(start, stop), has an exclusive upper bound")
    [Fact]
    public void TimeMinuteRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Local(2011, 0, 1, 0, 1), D3.TimeMinute.Range(Local(2010, 11, 31, 23, 59), Local(2011, 0, 1, 0, 2))[2]);
    }

    // it("timeMinute.range(start, stop), can skip minutes")
    [Fact]
    public void TimeMinuteRangeStartStopCanSkipMinutes()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 1, 1, 12, 7),
            Local(2011, 1, 1, 12, 22),
            Local(2011, 1, 1, 12, 37),
            Local(2011, 1, 1, 12, 52)
        }, D3.TimeMinute.Range(Local(2011, 1, 1, 12, 7), Local(2011, 1, 1, 13, 7), 15));
    }

    // it("timeMinute.range(start, stop), observes start of daylight savings time")
    [Fact]
    public void TimeMinuteRangeStartStopObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 2, 13, 9, 59),
            Utc(2011, 2, 13, 10, 0),
            Utc(2011, 2, 13, 10, 1)
        }, D3.TimeMinute.Range(Utc(2011, 2, 13, 9, 59), Utc(2011, 2, 13, 10, 2)));
    }

    // it("timeMinute.range(start, stop), observes end of daylight savings time")
    [Fact]
    public void TimeMinuteRangeStartStopObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 10, 6, 8, 59),
            Utc(2011, 10, 6, 9, 0),
            Utc(2011, 10, 6, 9, 1)
        }, D3.TimeMinute.Range(Utc(2011, 10, 6, 8, 59), Utc(2011, 10, 6, 9, 2)));
    }

    // it("timeMinute.every(step) returns every stepth minute, starting with the first minute of the hour")
    [Fact]
    public void TimeMinuteEveryStepReturnsEveryStepthMinuteStartingWithTheFirstMinuteOfTheHour()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 30, 13, 0),
            Local(2008, 11, 30, 13, 15),
            Local(2008, 11, 30, 13, 30),
            Local(2008, 11, 30, 13, 45)
        }, D3.TimeMinute.Every(15)!.Range(Local(2008, 11, 30, 12, 47), Local(2008, 11, 30, 13, 57)));
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 30, 13, 0),
            Local(2008, 11, 30, 13, 30)
        }, D3.TimeMinute.Every(30)!.Range(Local(2008, 11, 30, 12, 47), Local(2008, 11, 30, 13, 57)));
    }

    // it("timeMinute.range(start, stop) returns every minute crossing the daylight savings boundary")
    [Fact]
    public void TimeMinuteRangeStartStopReturnsEveryMinuteCrossingTheDaylightSavingsBoundary()
    {
        Assert.Equal(new DateTime[]
        {
            Ms(1478422680000),
            Ms(1478422740000),
            Ms(1478422800000),
            Ms(1478422860000)
        }, D3.TimeMinute.Range(Ms(1478422800000 - 2 * 6e4), Ms(1478422800000 + 2 * 6e4)));
    }
}
