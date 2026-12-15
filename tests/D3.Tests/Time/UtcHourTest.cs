// Port of d3-time/test/utcHour-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcHourTest
{
    // it("utcHour.floor(date) returns hours")
    [Fact]
    public void UtcHourFloorDateReturnsHours()
    {
        Assert.Equal(Utc(2010, 11, 31, 23), D3.UtcHour.Floor(Utc(2010, 11, 31, 23, 59)));
        Assert.Equal(Utc(2011,  0,  1,  0), D3.UtcHour.Floor(Utc(2011,  0,  1,  0,  0)));
        Assert.Equal(Utc(2011,  0,  1,  0), D3.UtcHour.Floor(Utc(2011,  0,  1,  0,  1)));
    }

    // it("utcHour.floor(date) observes start of daylight savings time")
    [Fact]
    public void UtcHourFloorDateObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011,  2, 13,  8), D3.UtcHour.Floor(Utc(2011,  2, 13,  8, 59)));
        Assert.Equal(Utc(2011,  2, 13,  9), D3.UtcHour.Floor(Utc(2011,  2, 13,  9,  0)));
        Assert.Equal(Utc(2011,  2, 13,  9), D3.UtcHour.Floor(Utc(2011,  2, 13,  9,  1)));
        Assert.Equal(Utc(2011,  2, 13,  9), D3.UtcHour.Floor(Utc(2011,  2, 13,  9, 59)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.UtcHour.Floor(Utc(2011,  2, 13, 10,  0)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.UtcHour.Floor(Utc(2011,  2, 13, 10,  1)));
    }

    // it("utcHour.floor(date) observes end of daylight savings time")
    [Fact]
    public void UtcHourFloorDateObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011, 10,  6,  7), D3.UtcHour.Floor(Utc(2011, 10,  6,  7, 59)));
        Assert.Equal(Utc(2011, 10,  6,  8), D3.UtcHour.Floor(Utc(2011, 10,  6,  8,  0)));
        Assert.Equal(Utc(2011, 10,  6,  8), D3.UtcHour.Floor(Utc(2011, 10,  6,  8,  1)));
        Assert.Equal(Utc(2011, 10,  6,  8), D3.UtcHour.Floor(Utc(2011, 10,  6,  8, 59)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.UtcHour.Floor(Utc(2011, 10,  6,  9,  0)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.UtcHour.Floor(Utc(2011, 10,  6,  9,  1)));
    }

    // it("utcHour.ceil(date) returns hours")
    [Fact]
    public void UtcHourCeilDateReturnsHours()
    {
        Assert.Equal(Utc(2011,  0,  1,  0), D3.UtcHour.Ceil(Utc(2010, 11, 31, 23, 59)));
        Assert.Equal(Utc(2011,  0,  1,  0), D3.UtcHour.Ceil(Utc(2011,  0,  1,  0,  0)));
        Assert.Equal(Utc(2011,  0,  1,  1), D3.UtcHour.Ceil(Utc(2011,  0,  1,  0,  1)));
    }

    // it("utcHour.ceil(date) observes start of daylight savings time")
    [Fact]
    public void UtcHourCeilDateObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011,  2, 13,  9), D3.UtcHour.Ceil(Utc(2011,  2, 13,  8, 59)));
        Assert.Equal(Utc(2011,  2, 13,  9), D3.UtcHour.Ceil(Utc(2011,  2, 13,  9,  0)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.UtcHour.Ceil(Utc(2011,  2, 13,  9,  1)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.UtcHour.Ceil(Utc(2011,  2, 13,  9, 59)));
        Assert.Equal(Utc(2011,  2, 13, 10), D3.UtcHour.Ceil(Utc(2011,  2, 13, 10,  0)));
        Assert.Equal(Utc(2011,  2, 13, 11), D3.UtcHour.Ceil(Utc(2011,  2, 13, 10,  1)));
    }

    // it("utcHour.ceil(date) observes end of daylight savings time")
    [Fact]
    public void UtcHourCeilDateObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(Utc(2011, 10,  6,  8), D3.UtcHour.Ceil(Utc(2011, 10,  6,  7, 59)));
        Assert.Equal(Utc(2011, 10,  6,  8), D3.UtcHour.Ceil(Utc(2011, 10,  6,  8,  0)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.UtcHour.Ceil(Utc(2011, 10,  6,  8,  1)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.UtcHour.Ceil(Utc(2011, 10,  6,  8, 59)));
        Assert.Equal(Utc(2011, 10,  6,  9), D3.UtcHour.Ceil(Utc(2011, 10,  6,  9,  0)));
        Assert.Equal(Utc(2011, 10,  6, 10), D3.UtcHour.Ceil(Utc(2011, 10,  6,  9,  1)));
    }

    // it("utcHour.offset(date) does not modify the passed-in date")
    [Fact]
    public void UtcHourOffsetDateDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcHour.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcHour.offset(date) does not round the passed-in-date")
    [Fact]
    public void UtcHourOffsetDateDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011,  0,  1,  0, 59, 59, 999), D3.UtcHour.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2010, 11, 31, 21, 59, 59, 456), D3.UtcHour.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcHour.offset(date) allows negative offsets")
    [Fact]
    public void UtcHourOffsetDateAllowsNegativeOffsets()
    {
        Assert.Equal(Utc(2010, 11, 31, 11), D3.UtcHour.Offset(Utc(2010, 11, 31, 12), -1));
        Assert.Equal(Utc(2010, 11, 31, 23), D3.UtcHour.Offset(Utc(2011,  0,  1,  1), -2));
        Assert.Equal(Utc(2010, 11, 31, 23), D3.UtcHour.Offset(Utc(2011,  0,  1,  0), -1));
    }

    // it("utcHour.offset(date) allows positive offsets")
    [Fact]
    public void UtcHourOffsetDateAllowsPositiveOffsets()
    {
        Assert.Equal(Utc(2010, 11, 31, 12), D3.UtcHour.Offset(Utc(2010, 11, 31, 11), +1));
        Assert.Equal(Utc(2011,  0,  1,  1), D3.UtcHour.Offset(Utc(2010, 11, 31, 23), +2));
        Assert.Equal(Utc(2011,  0,  1,  0), D3.UtcHour.Offset(Utc(2010, 11, 31, 23), +1));
    }

    // it("utcHour.offset(date) allows zero offset")
    [Fact]
    public void UtcHourOffsetDateAllowsZeroOffset()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UtcHour.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UtcHour.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("utcHour.range(start, stop) returns hours")
    [Fact]
    public void UtcHourRangeStartStopReturnsHours()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2010, 11, 31, 13),
            Utc(2010, 11, 31, 14),
            Utc(2010, 11, 31, 15)
        }, D3.UtcHour.Range(Utc(2010, 11, 31, 12, 30), Utc(2010, 11, 31, 15, 30)));
    }

    // it("utcHour.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void UtcHourRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Utc(2010, 11, 31, 23), D3.UtcHour.Range(Utc(2010, 11, 31, 23), Utc(2011, 0, 1, 2))[0]);
    }

    // it("utcHour.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void UtcHourRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Utc(2011, 0, 1, 1), D3.UtcHour.Range(Utc(2010, 11, 31, 23), Utc(2011, 0, 1, 2))[2]);
    }

    // it("utcHour.range(start, stop) can skip hours")
    [Fact]
    public void UtcHourRangeStartStopCanSkipHours()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 1, 1, 1),
            Utc(2011, 1, 1, 4),
            Utc(2011, 1, 1, 7),
            Utc(2011, 1, 1, 10)
        }, D3.UtcHour.Range(Utc(2011, 1, 1, 1), Utc(2011, 1, 1, 13), 3));
    }

    // it("utcHour.range(start, stop) does not observe the start of daylight savings time")
    [Fact]
    public void UtcHourRangeStartStopDoesNotObserveTheStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 2, 13, 1),
            Utc(2011, 2, 13, 2),
            Utc(2011, 2, 13, 3),
            Utc(2011, 2, 13, 4)
        }, D3.UtcHour.Range(Utc(2011, 2, 13, 1), Utc(2011, 2, 13, 5)));
    }

    // it("utcHour.range(start, stop) does not observe the end of daylight savings time")
    [Fact]
    public void UtcHourRangeStartStopDoesNotObserveTheEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 10, 6, 0),
            Utc(2011, 10, 6, 1)
        }, D3.UtcHour.Range(Utc(2011, 10, 6, 0), Utc(2011, 10, 6, 2)));
    }

    // it("utcHour.every(step) returns every stepth hour, starting with the first hour of the day")
    [Fact]
    public void UtcHourEveryStepReturnsEveryStepthHourStartingWithTheFirstHourOfTheDay()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 30, 16),
            Utc(2008, 11, 30, 20),
            Utc(2008, 11, 31, 0),
            Utc(2008, 11, 31, 4),
            Utc(2008, 11, 31, 8),
            Utc(2008, 11, 31, 12)
        }, D3.UtcHour.Every(4)!.Range(Utc(2008, 11, 30, 12, 47), Utc(2008, 11, 31, 13, 57)));
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 31, 0),
            Utc(2008, 11, 31, 12)
        }, D3.UtcHour.Every(12)!.Range(Utc(2008, 11, 30, 12, 47), Utc(2008, 11, 31, 13, 57)));
    }
}
