// Port of d3-time/test/utcSecond-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcSecondTest
{
    // it("utcSecond.floor(date) returns seconds")
    [Fact]
    public void UtcSecondFloorDateReturnsSeconds()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59), D3.UtcSecond.Floor(Utc(2010, 11, 31, 23, 59, 59, 999)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0), D3.UtcSecond.Floor(Utc(2011,  0,  1,  0,  0,  0,   0)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0), D3.UtcSecond.Floor(Utc(2011,  0,  1,  0,  0,  0,   1)));
    }

    // it("utcSecond.round(date) returns seconds")
    [Fact]
    public void UtcSecondRoundDateReturnsSeconds()
    {
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0), D3.UtcSecond.Round(Utc(2010, 11, 31, 23, 59, 59, 999)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0), D3.UtcSecond.Round(Utc(2011,  0,  1,  0,  0,  0, 499)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  1), D3.UtcSecond.Round(Utc(2011,  0,  1,  0,  0,  0, 500)));
    }

    // it("utcSecond.ceil(date) returns seconds")
    [Fact]
    public void UtcSecondCeilDateReturnsSeconds()
    {
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0), D3.UtcSecond.Ceil(Utc(2010, 11, 31, 23, 59, 59, 999)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0), D3.UtcSecond.Ceil(Utc(2011,  0,  1,  0,  0,  0,   0)));
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  1), D3.UtcSecond.Ceil(Utc(2011,  0,  1,  0,  0,  0,   1)));
    }

    // it("utcSecond.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void UtcSecondOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcSecond.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcSecond.offset(date, step) does not round the passed-in-date")
    [Fact]
    public void UtcSecondOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0, 999), D3.UtcSecond.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 57, 456), D3.UtcSecond.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcSecond.offset(date, step) allows negative offsets")
    [Fact]
    public void UtcSecondOffsetDateStepAllowsNegativeOffsets()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58), D3.UtcSecond.Offset(Utc(2010, 11, 31, 23, 59, 59), -1));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58), D3.UtcSecond.Offset(Utc(2011,  0,  1,  0,  0,  0), -2));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59), D3.UtcSecond.Offset(Utc(2011,  0,  1,  0,  0,  0), -1));
    }

    // it("utcSecond.offset(date, step) allows positive offsets")
    [Fact]
    public void UtcSecondOffsetDateStepAllowsPositiveOffsets()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59), D3.UtcSecond.Offset(Utc(2010, 11, 31, 23, 59, 58), +1));
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0), D3.UtcSecond.Offset(Utc(2010, 11, 31, 23, 59, 58), +2));
        Assert.Equal(Utc(2011,  0,  1,  0,  0,  0), D3.UtcSecond.Offset(Utc(2010, 11, 31, 23, 59, 59), +1));
    }

    // it("utcSecond.offset(date, step) allows zero offset")
    [Fact]
    public void UtcSecondOffsetDateStepAllowsZeroOffset()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UtcSecond.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UtcSecond.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("utcSecond.range(start, stop) returns seconds")
    [Fact]
    public void UtcSecondRangeStartStopReturnsSeconds()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2010, 11, 31, 23, 59, 59),
            Utc(2011, 0, 1, 0, 0, 0),
            Utc(2011, 0, 1, 0, 0, 1)
        }, D3.UtcSecond.Range(Utc(2010, 11, 31, 23, 59, 59), Utc(2011, 0, 1, 0, 0, 2)));
    }

    // it("utcSecond.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void UtcSecondRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59), D3.UtcSecond.Range(Utc(2010, 11, 31, 23, 59, 59), Utc(2011, 0, 1, 0, 0, 2))[0]);
    }

    // it("utcSecond.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void UtcSecondRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Utc(2011, 0, 1, 0, 0, 1), D3.UtcSecond.Range(Utc(2010, 11, 31, 23, 59, 59), Utc(2011, 0, 1, 0, 0, 2))[2]);
    }

    // it("utcSecond.range(start, stop, step) can skip seconds")
    [Fact]
    public void UtcSecondRangeStartStopStepCanSkipSeconds()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 1, 1, 12, 0, 7),
            Utc(2011, 1, 1, 12, 0, 22),
            Utc(2011, 1, 1, 12, 0, 37),
            Utc(2011, 1, 1, 12, 0, 52)
        }, D3.UtcSecond.Range(Utc(2011, 1, 1, 12, 0, 7), Utc(2011, 1, 1, 12, 1, 7), 15));
    }

    // it("utcSecond.range(start, stop) observes start of daylight savings time")
    [Fact]
    public void UtcSecondRangeStartStopObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 2, 13, 9, 59, 59),
            Utc(2011, 2, 13, 10, 0, 0),
            Utc(2011, 2, 13, 10, 0, 1)
        }, D3.UtcSecond.Range(Utc(2011, 2, 13, 9, 59, 59), Utc(2011, 2, 13, 10, 0, 2)));
    }

    // it("utcSecond.range(start, stop) observes end of daylight savings time")
    [Fact]
    public void UtcSecondRangeStartStopObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 10, 6, 8, 59, 59),
            Utc(2011, 10, 6, 9, 0, 0),
            Utc(2011, 10, 6, 9, 0, 1)
        }, D3.UtcSecond.Range(Utc(2011, 10, 6, 8, 59, 59), Utc(2011, 10, 6, 9, 0, 2)));
    }

    // it("utcSecond.every(step) returns every stepth second, starting with the first second of the minute")
    [Fact]
    public void UtcSecondEveryStepReturnsEveryStepthSecondStartingWithTheFirstSecondOfTheMinute()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 30, 12, 37, 0),
            Utc(2008, 11, 30, 12, 37, 15),
            Utc(2008, 11, 30, 12, 37, 30),
            Utc(2008, 11, 30, 12, 37, 45)
        }, D3.UtcSecond.Every(15)!.Range(Utc(2008, 11, 30, 12, 36, 47), Utc(2008, 11, 30, 12, 37, 57)));
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 30, 12, 37, 0),
            Utc(2008, 11, 30, 12, 37, 30)
        }, D3.UtcSecond.Every(30)!.Range(Utc(2008, 11, 30, 12, 36, 47), Utc(2008, 11, 30, 12, 37, 57)));
    }
}
