// Port of d3-time/test/utcMinute-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcMinuteTest
{
    // it("utcMinute.floor(date) returns minutes")
    [Fact]
    public void UtcMinuteFloorDateReturnsMinutes()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59), D3.UtcMinute.Floor(Utc(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0), D3.UtcMinute.Floor(Utc(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0), D3.UtcMinute.Floor(Utc(2011,  0,  1,  0,  0, 59)));
        Assert.Equal(Utc(2011,  0,  1,  0,  1), D3.UtcMinute.Floor(Utc(2011,  0,  1,  0,  1,  0)));
    }

    // it("utcMinute.ceil(date) returns minutes")
    [Fact]
    public void UtcMinuteCeilDateReturnsMinutes()
    {
        Assert.Equal(Utc(2011,  0,  1,  0,  0), D3.UtcMinute.Ceil(Utc(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0), D3.UtcMinute.Ceil(Utc(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  1,  0,  1), D3.UtcMinute.Ceil(Utc(2011,  0,  1,  0,  0, 59)));
        Assert.Equal(Utc(2011,  0,  1,  0,  1), D3.UtcMinute.Ceil(Utc(2011,  0,  1,  0,  1,  0)));
    }

    // it("utcMinute.offset(date) does not modify the passed-in date")
    [Fact]
    public void UtcMinuteOffsetDateDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcMinute.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcMinute.offset(date) does not round the passed-in-date")
    [Fact]
    public void UtcMinuteOffsetDateDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011,  0,  1,  0,  0, 59, 999), D3.UtcMinute.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2010, 11, 31, 23, 57, 59, 456), D3.UtcMinute.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcMinute.offset(date) allows negative offsets")
    [Fact]
    public void UtcMinuteOffsetDateAllowsNegativeOffsets()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 11), D3.UtcMinute.Offset(Utc(2010, 11, 31, 23, 12), -1));
        Assert.Equal(Utc(2010, 11, 31, 23, 59), D3.UtcMinute.Offset(Utc(2011,  0,  1,  0,  1), -2));
        Assert.Equal(Utc(2010, 11, 31, 23, 59), D3.UtcMinute.Offset(Utc(2011,  0,  1,  0,  0), -1));
    }

    // it("utcMinute.offset(date) allows positive offsets")
    [Fact]
    public void UtcMinuteOffsetDateAllowsPositiveOffsets()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 12), D3.UtcMinute.Offset(Utc(2010, 11, 31, 23, 11), +1));
        Assert.Equal(Utc(2011,  0,  1,  0,  1), D3.UtcMinute.Offset(Utc(2010, 11, 31, 23, 59), +2));
        Assert.Equal(Utc(2011,  0,  1,  0,  0), D3.UtcMinute.Offset(Utc(2010, 11, 31, 23, 59), +1));
    }

    // it("utcMinute.offset(date) allows zero offset")
    [Fact]
    public void UtcMinuteOffsetDateAllowsZeroOffset()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UtcMinute.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UtcMinute.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("utcMinute.range(start, stop), returns minutes")
    [Fact]
    public void UtcMinuteRangeStartStopReturnsMinutes()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2010, 11, 31, 23, 59),
            Utc(2011, 0, 1, 0, 0),
            Utc(2011, 0, 1, 0, 1)
        }, D3.UtcMinute.Range(Utc(2010, 11, 31, 23, 59), Utc(2011, 0, 1, 0, 2)));
    }

    // it("utcMinute.range(start, stop), has an inclusive lower bound")
    [Fact]
    public void UtcMinuteRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59), D3.UtcMinute.Range(Utc(2010, 11, 31, 23, 59), Utc(2011, 0, 1, 0, 2))[0]);
    }

    // it("utcMinute.range(start, stop), has an exclusive upper bound")
    [Fact]
    public void UtcMinuteRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Utc(2011, 0, 1, 0, 1), D3.UtcMinute.Range(Utc(2010, 11, 31, 23, 59), Utc(2011, 0, 1, 0, 2))[2]);
    }

    // it("utcMinute.range(start, stop), can skip minutes")
    [Fact]
    public void UtcMinuteRangeStartStopCanSkipMinutes()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 1, 1, 12, 7),
            Utc(2011, 1, 1, 12, 22),
            Utc(2011, 1, 1, 12, 37),
            Utc(2011, 1, 1, 12, 52)
        }, D3.UtcMinute.Range(Utc(2011, 1, 1, 12, 7), Utc(2011, 1, 1, 13, 7), 15));
    }

    // it("utcMinute.range(start, stop), observes start of daylight savings time")
    [Fact]
    public void UtcMinuteRangeStartStopObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 2, 13, 9, 59),
            Utc(2011, 2, 13, 10, 0),
            Utc(2011, 2, 13, 10, 1)
        }, D3.UtcMinute.Range(Utc(2011, 2, 13, 9, 59), Utc(2011, 2, 13, 10, 2)));
    }

    // it("utcMinute.range(start, stop), observes end of daylight savings time")
    [Fact]
    public void UtcMinuteRangeStartStopObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 10, 6, 8, 59),
            Utc(2011, 10, 6, 9, 0),
            Utc(2011, 10, 6, 9, 1)
        }, D3.UtcMinute.Range(Utc(2011, 10, 6, 8, 59), Utc(2011, 10, 6, 9, 2)));
    }

    // it("utcMinute.every(step) returns every stepth minute, starting with the first minute of the hour")
    [Fact]
    public void UtcMinuteEveryStepReturnsEveryStepthMinuteStartingWithTheFirstMinuteOfTheHour()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 30, 13, 0),
            Utc(2008, 11, 30, 13, 15),
            Utc(2008, 11, 30, 13, 30),
            Utc(2008, 11, 30, 13, 45)
        }, D3.UtcMinute.Every(15)!.Range(Utc(2008, 11, 30, 12, 47), Utc(2008, 11, 30, 13, 57)));
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 30, 13, 0),
            Utc(2008, 11, 30, 13, 30)
        }, D3.UtcMinute.Every(30)!.Range(Utc(2008, 11, 30, 12, 47), Utc(2008, 11, 30, 13, 57)));
    }
}
