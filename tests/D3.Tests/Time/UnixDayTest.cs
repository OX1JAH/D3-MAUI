// Port of d3-time/test/unixDay-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUnixDayTest
{
    // it("unixDays in an alias for unixDay.range")
    [Fact]
    public void UnixDaysInAnAliasForUnixDayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.UnixDays, D3.UnixDay);
    }

    // it("unixDay.floor(date) returns days")
    [Fact]
    public void UnixDayFloorDateReturnsDays()
    {
        Assert.Equal(Utc(2010, 11, 31), D3.UnixDay.Floor(Utc(2010, 11, 31, 23)));
        Assert.Equal(Utc(2011,  0,  1), D3.UnixDay.Floor(Utc(2011,  0,  1,  0)));
        Assert.Equal(Utc(2011,  0,  1), D3.UnixDay.Floor(Utc(2011,  0,  1,  1)));
    }

    // it("unixDay.floor(date) does not observe daylight saving")
    [Fact]
    public void UnixDayFloorDateDoesNotObserveDaylightSaving()
    {
        Assert.Equal(Utc(2011,  2, 13), D3.UnixDay.Floor(Utc(2011,  2, 13,  7)));
        Assert.Equal(Utc(2011,  2, 13), D3.UnixDay.Floor(Utc(2011,  2, 13,  8)));
        Assert.Equal(Utc(2011,  2, 13), D3.UnixDay.Floor(Utc(2011,  2, 13,  9)));
        Assert.Equal(Utc(2011,  2, 13), D3.UnixDay.Floor(Utc(2011,  2, 13, 10)));
        Assert.Equal(Utc(2011, 10,  6), D3.UnixDay.Floor(Utc(2011, 10,  6,  5)));
        Assert.Equal(Utc(2011, 10,  6), D3.UnixDay.Floor(Utc(2011, 10,  6,  6)));
        Assert.Equal(Utc(2011, 10,  6), D3.UnixDay.Floor(Utc(2011, 10,  6,  7)));
        Assert.Equal(Utc(2011, 10,  6), D3.UnixDay.Floor(Utc(2011, 10,  6,  8)));
    }

    // it("unixDay.round(date) returns days")
    [Fact]
    public void UnixDayRoundDateReturnsDays()
    {
        Assert.Equal(Utc(2010, 11, 31), D3.UnixDay.Round(Utc(2010, 11, 30, 13)));
        Assert.Equal(Utc(2010, 11, 30), D3.UnixDay.Round(Utc(2010, 11, 30, 11)));
    }

    // it("unixDay.ceil(date) returns days")
    [Fact]
    public void UnixDayCeilDateReturnsDays()
    {
        Assert.Equal(Utc(2010, 11, 31), D3.UnixDay.Ceil(Utc(2010, 11, 30, 23)));
        Assert.Equal(Utc(2010, 11, 31), D3.UnixDay.Ceil(Utc(2010, 11, 31,  0)));
        Assert.Equal(Utc(2011,  0,  1), D3.UnixDay.Ceil(Utc(2010, 11, 31,  1)));
    }

    // it("unixDay.ceil(date) does not observe daylight saving")
    [Fact]
    public void UnixDayCeilDateDoesNotObserveDaylightSaving()
    {
        Assert.Equal(Utc(2011,  2, 14), D3.UnixDay.Ceil(Utc(2011,  2, 13,  7)));
        Assert.Equal(Utc(2011,  2, 14), D3.UnixDay.Ceil(Utc(2011,  2, 13,  8)));
        Assert.Equal(Utc(2011,  2, 14), D3.UnixDay.Ceil(Utc(2011,  2, 13,  9)));
        Assert.Equal(Utc(2011,  2, 14), D3.UnixDay.Ceil(Utc(2011,  2, 13, 10)));
        Assert.Equal(Utc(2011, 10,  7), D3.UnixDay.Ceil(Utc(2011, 10,  6,  5)));
        Assert.Equal(Utc(2011, 10,  7), D3.UnixDay.Ceil(Utc(2011, 10,  6,  6)));
        Assert.Equal(Utc(2011, 10,  7), D3.UnixDay.Ceil(Utc(2011, 10,  6,  7)));
        Assert.Equal(Utc(2011, 10,  7), D3.UnixDay.Ceil(Utc(2011, 10,  6,  8)));
    }

    // it("unixDay.offset(date) is an alias for unixDay.offset(date, 1)")
    [Fact]
    public void UnixDayOffsetDateIsAnAliasForUnixDayOffsetDate1()
    {
        Assert.Equal(Utc(2011,  0,  1, 23, 59, 59, 999), D3.UnixDay.Offset(Utc(2010, 11, 31, 23, 59, 59, 999)));
    }

    // it("unixDay.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void UnixDayOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UnixDay.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("unixDay.offset(date, step) does not round the passed-in date")
    [Fact]
    public void UnixDayOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011,  0,  1, 23, 59, 59, 999), D3.UnixDay.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2010, 11, 29, 23, 59, 59, 456), D3.UnixDay.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("unixDay.offset(date, step) allows step to be negative")
    [Fact]
    public void UnixDayOffsetDateStepAllowsStepToBeNegative()
    {
        Assert.Equal(Utc(2010, 11, 30), D3.UnixDay.Offset(Utc(2010, 11, 31), -1));
        Assert.Equal(Utc(2010, 11, 30), D3.UnixDay.Offset(Utc(2011,  0,  1), -2));
        Assert.Equal(Utc(2010, 11, 31), D3.UnixDay.Offset(Utc(2011,  0,  1), -1));
    }

    // it("unixDay.offset(date, step) allows step to be positive")
    [Fact]
    public void UnixDayOffsetDateStepAllowsStepToBePositive()
    {
        Assert.Equal(Utc(2011,  0,  1), D3.UnixDay.Offset(Utc(2010, 11, 31), +1));
        Assert.Equal(Utc(2011,  0,  1), D3.UnixDay.Offset(Utc(2010, 11, 30), +2));
        Assert.Equal(Utc(2010, 11, 31), D3.UnixDay.Offset(Utc(2010, 11, 30), +1));
    }

    // it("unixDay.offset(date, step) allows step to be zero")
    [Fact]
    public void UnixDayOffsetDateStepAllowsStepToBeZero()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UnixDay.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UnixDay.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("unixDay.count(start, end) counts days after start (exclusive) and before end (inclusive)")
    [Fact]
    public void UnixDayCountStartEndCountsDaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        Assert.Equal(128, D3.UnixDay.Count(Utc(2011,  0,  1,  0), Utc(2011,  4,  9,  0)));
        Assert.Equal(128, D3.UnixDay.Count(Utc(2011,  0,  1,  1), Utc(2011,  4,  9,  0)));
        Assert.Equal(129, D3.UnixDay.Count(Utc(2010, 11, 31, 23), Utc(2011,  4,  9,  0)));
        Assert.Equal(127, D3.UnixDay.Count(Utc(2011,  0,  1,  0), Utc(2011,  4,  8, 23)));
        Assert.Equal(128, D3.UnixDay.Count(Utc(2011,  0,  1,  0), Utc(2011,  4,  9,  1)));
    }

    // it("unixDay.count(start, end) does not observe daylight saving")
    [Fact]
    public void UnixDayCountStartEndDoesNotObserveDaylightSaving()
    {
        Assert.Equal(71, D3.UnixDay.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  1)));
        Assert.Equal(71, D3.UnixDay.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  3)));
        Assert.Equal(71, D3.UnixDay.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  4)));
        Assert.Equal(309, D3.UnixDay.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  0)));
        Assert.Equal(309, D3.UnixDay.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  1)));
        Assert.Equal(309, D3.UnixDay.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  2)));
    }

    // it("unixDay.count(start, end) returns 364 or 365 for a full year")
    [Fact]
    public void UnixDayCountStartEndReturns364Or365ForAFullYear()
    {
        Assert.Equal(364, D3.UnixDay.Count(Utc(1999,  0,  1), Utc(1999, 11, 31)));
        Assert.Equal(365, D3.UnixDay.Count(Utc(2000,  0,  1), Utc(2000, 11, 31))); // leap year
        Assert.Equal(364, D3.UnixDay.Count(Utc(2001,  0,  1), Utc(2001, 11, 31)));
        Assert.Equal(364, D3.UnixDay.Count(Utc(2002,  0,  1), Utc(2002, 11, 31)));
        Assert.Equal(364, D3.UnixDay.Count(Utc(2003,  0,  1), Utc(2003, 11, 31)));
        Assert.Equal(365, D3.UnixDay.Count(Utc(2004,  0,  1), Utc(2004, 11, 31))); // leap year
        Assert.Equal(364, D3.UnixDay.Count(Utc(2005,  0,  1), Utc(2005, 11, 31)));
        Assert.Equal(364, D3.UnixDay.Count(Utc(2006,  0,  1), Utc(2006, 11, 31)));
        Assert.Equal(364, D3.UnixDay.Count(Utc(2007,  0,  1), Utc(2007, 11, 31)));
        Assert.Equal(365, D3.UnixDay.Count(Utc(2008,  0,  1), Utc(2008, 11, 31))); // leap year
        Assert.Equal(364, D3.UnixDay.Count(Utc(2009,  0,  1), Utc(2009, 11, 31)));
        Assert.Equal(364, D3.UnixDay.Count(Utc(2010,  0,  1), Utc(2010, 11, 31)));
        Assert.Equal(364, D3.UnixDay.Count(Utc(2011,  0,  1), Utc(2011, 11, 31)));
    }

    // it("unixDay.every(step) returns every stepth day")
    [Fact]
    public void UnixDayEveryStepReturnsEveryStepthDay()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 31),
            Utc(2009, 0, 3)
        }, D3.UnixDay.Every(3)!.Range(Utc(2008, 11, 30, 0, 12), Utc(2009, 0, 5, 23, 48)));
        Assert.Equal(new DateTime[]
        {
            Utc(2009, 0, 1),
            Utc(2009, 0, 6)
        }, D3.UnixDay.Every(5)!.Range(Utc(2008, 11, 30, 0, 12), Utc(2009, 0, 6, 23, 48)));
        Assert.Equal(new DateTime[]
        {
            Utc(2009, 0, 1),
            Utc(2009, 0, 8)
        }, D3.UnixDay.Every(7)!.Range(Utc(2008, 11, 30, 0, 12), Utc(2009, 0, 8, 23, 48)));
    }
}
