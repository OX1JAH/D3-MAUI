// Port of d3-time/test/hour-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeHourTest
{
    // it("timeHour.floor(date) returns hours")
    [Fact]
    public void TimeHourFloorDateReturnsHours()
    {
        Assert.Equal(Local(2010, 11, 31, 23), D3.TimeHour.Floor(Local(2010, 11, 31, 23, 59)));
        Assert.Equal(Local(2011,  0,  1,  0), D3.TimeHour.Floor(Local(2011,  0,  1,  0,  0)));
        Assert.Equal(Local(2011,  0,  1,  0), D3.TimeHour.Floor(Local(2011,  0,  1,  0,  1)));
    }

    // it("timeHour.floor(date) observes start of daylight savings time")
    [Fact]
    public void TimeHourFloorDateObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011,  2, 13,  8), D3.TimeHour.Floor(Utc(2011,  2, 13,  8, 59)));
        Assert.Equal(Utc(2011,  2, 13,  9), D3.TimeHour.Floor(Utc(2011,  2, 13,  9,  0)));
        Assert.Equal(Utc(2011,  2, 13,  9), D3.TimeHour.Floor(Utc(2011,  2, 13,  9,  1)));
        Assert.Equal(Utc(2011,  2, 13,  9), D3.TimeHour.Floor(Utc(2011,  2, 13,  9, 59)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.TimeHour.Floor(Utc(2011,  2, 13, 10,  0)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.TimeHour.Floor(Utc(2011,  2, 13, 10,  1)));
    }

    // it("timeHour.floor(date) observes end of daylight savings time")
    [Fact]
    public void TimeHourFloorDateObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011, 10,  6,  7), D3.TimeHour.Floor(Utc(2011, 10,  6,  7, 59)));
        Assert.Equal(Utc(2011, 10,  6,  8), D3.TimeHour.Floor(Utc(2011, 10,  6,  8,  0)));
        Assert.Equal(Utc(2011, 10,  6,  8), D3.TimeHour.Floor(Utc(2011, 10,  6,  8,  1)));
        Assert.Equal(Utc(2011, 10,  6,  8), D3.TimeHour.Floor(Utc(2011, 10,  6,  8, 59)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.TimeHour.Floor(Utc(2011, 10,  6,  9,  0)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.TimeHour.Floor(Utc(2011, 10,  6,  9,  1)));
    }

    // it("timeHour.ceil(date) returns hours")
    [Fact]
    public void TimeHourCeilDateReturnsHours()
    {
        Assert.Equal(Local(2011,  0,  1,  0), D3.TimeHour.Ceil(Local(2010, 11, 31, 23, 59)));
        Assert.Equal(Local(2011,  0,  1,  0), D3.TimeHour.Ceil(Local(2011,  0,  1,  0,  0)));
        Assert.Equal(Local(2011,  0,  1,  1), D3.TimeHour.Ceil(Local(2011,  0,  1,  0,  1)));
    }

    // it("timeHour.ceil(date) observes start of daylight savings time")
    [Fact]
    public void TimeHourCeilDateObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011,  2, 13,  9), D3.TimeHour.Ceil(Utc(2011,  2, 13,  8, 59)));
        Assert.Equal(Utc(2011,  2, 13,  9), D3.TimeHour.Ceil(Utc(2011,  2, 13,  9,  0)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.TimeHour.Ceil(Utc(2011,  2, 13,  9,  1)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.TimeHour.Ceil(Utc(2011,  2, 13,  9, 59)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.TimeHour.Ceil(Utc(2011,  2, 13, 10,  0)));
        Assert.Equal(Utc(2011,  2, 13, 11), D3.TimeHour.Ceil(Utc(2011,  2, 13, 10,  1)));
    }

    // it("timeHour.ceil(date) observes end of daylight savings time")
    [Fact]
    public void TimeHourCeilDateObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011, 10,  6,  8), D3.TimeHour.Ceil(Utc(2011, 10,  6,  7, 59)));
        Assert.Equal(Utc(2011, 10,  6,  8), D3.TimeHour.Ceil(Utc(2011, 10,  6,  8,  0)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.TimeHour.Ceil(Utc(2011, 10,  6,  8,  1)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.TimeHour.Ceil(Utc(2011, 10,  6,  8, 59)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.TimeHour.Ceil(Utc(2011, 10,  6,  9,  0)));
        Assert.Equal(Utc(2011, 10,  6, 10), D3.TimeHour.Ceil(Utc(2011, 10,  6,  9,  1)));
    }

    // it("timeHour.offset(date) does not modify the passed-in date")
    [Fact]
    public void TimeHourOffsetDateDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeHour.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeHour.offset(date) does not round the passed-in-date")
    [Fact]
    public void TimeHourOffsetDateDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011,  0,  1,  0, 59, 59, 999), D3.TimeHour.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2010, 11, 31, 21, 59, 59, 456), D3.TimeHour.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeHour.offset(date) allows negative offsets")
    [Fact]
    public void TimeHourOffsetDateAllowsNegativeOffsets()
    {
        Assert.Equal(Local(2010, 11, 31, 11), D3.TimeHour.Offset(Local(2010, 11, 31, 12), -1));
        Assert.Equal(Local(2010, 11, 31, 23), D3.TimeHour.Offset(Local(2011,  0,  1,  1), -2));
        Assert.Equal(Local(2010, 11, 31, 23), D3.TimeHour.Offset(Local(2011,  0,  1,  0), -1));
    }

    // it("timeHour.offset(date) allows positive offsets")
    [Fact]
    public void TimeHourOffsetDateAllowsPositiveOffsets()
    {
        Assert.Equal(Local(2010, 11, 31, 12), D3.TimeHour.Offset(Local(2010, 11, 31, 11), +1));
        Assert.Equal(Local(2011,  0,  1,  1), D3.TimeHour.Offset(Local(2010, 11, 31, 23), +2));
        Assert.Equal(Local(2011,  0,  1,  0), D3.TimeHour.Offset(Local(2010, 11, 31, 23), +1));
    }

    // it("timeHour.offset(date) allows zero offset")
    [Fact]
    public void TimeHourOffsetDateAllowsZeroOffset()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeHour.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeHour.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeHour.range(start, stop) returns hours")
    [Fact]
    public void TimeHourRangeStartStopReturnsHours()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2010, 11, 31, 13),
            Local(2010, 11, 31, 14),
            Local(2010, 11, 31, 15)
        }, D3.TimeHour.Range(Local(2010, 11, 31, 12, 30), Local(2010, 11, 31, 15, 30)));
    }

    // it("timeHour.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void TimeHourRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Local(2010, 11, 31, 23), D3.TimeHour.Range(Local(2010, 11, 31, 23), Local(2011, 0, 1, 2))[0]);
    }

    // it("timeHour.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void TimeHourRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Local(2011, 0, 1, 1), D3.TimeHour.Range(Local(2010, 11, 31, 23), Local(2011, 0, 1, 2))[2]);
    }

    // it("timeHour.range(start, stop) can skip hours")
    [Fact]
    public void TimeHourRangeStartStopCanSkipHours()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 1, 1, 1),
            Local(2011, 1, 1, 4),
            Local(2011, 1, 1, 7),
            Local(2011, 1, 1, 10)
        }, D3.TimeHour.Range(Local(2011, 1, 1, 1), Local(2011, 1, 1, 13), 3));
    }

    // it("timeHour.range(start, stop) observes start of daylight savings time")
    [Fact]
    public void TimeHourRangeStartStopObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 2, 13, 9),
            Utc(2011, 2, 13, 10),
            Utc(2011, 2, 13, 11)
        }, D3.TimeHour.Range(Local(2011, 2, 13, 1), Local(2011, 2, 13, 5)));
    }

    // it("timeHour.range(start, stop) observes end of daylight savings time")
    [Fact]
    public void TimeHourRangeStartStopObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 10, 6, 7),
            Utc(2011, 10, 6, 8),
            Utc(2011, 10, 6, 9)
        }, D3.TimeHour.Range(Local(2011, 10, 6, 0), Local(2011, 10, 6, 2)));
    }

    // it("timeHour.every(step) returns every stepth hour, starting with the first hour of the day")
    [Fact]
    public void TimeHourEveryStepReturnsEveryStepthHourStartingWithTheFirstHourOfTheDay()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 30, 16),
            Local(2008, 11, 30, 20),
            Local(2008, 11, 31, 0),
            Local(2008, 11, 31, 4),
            Local(2008, 11, 31, 8),
            Local(2008, 11, 31, 12)
        }, D3.TimeHour.Every(4)!.Range(Local(2008, 11, 30, 12, 47), Local(2008, 11, 31, 13, 57)));
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 31, 0),
            Local(2008, 11, 31, 12)
        }, D3.TimeHour.Every(12)!.Range(Local(2008, 11, 30, 12, 47), Local(2008, 11, 31, 13, 57)));
    }

    // it("timeHour.range(start, stop) returns every hour crossing the daylight savings boundary")
    [Fact]
    public void TimeHourRangeStartStopReturnsEveryHourCrossingTheDaylightSavingsBoundary()
    {
        Assert.Equal(new DateTime[]
        {
            Ms(1478415600000),
            Ms(1478419200000),
            Ms(1478422800000),
            Ms(1478426400000)
        }, D3.TimeHour.Range(Ms(1478422800000 - 2 * 36e5), Ms(1478422800000 + 2 * 36e5)));
    }
}
