// Port of d3-time/test/utcDay-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcDayTest
{
    // it("utcDays in an alias for utcDay.range")
    [Fact]
    public void UtcDaysInAnAliasForUtcDayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.UtcDays, D3.UtcDay);
    }

    // it("utcDay.floor(date) returns days")
    [Fact]
    public void UtcDayFloorDateReturnsDays()
    {
        Assert.Equal(Utc(2010, 11, 31), D3.UtcDay.Floor(Utc(2010, 11, 31, 23)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcDay.Floor(Utc(2011,  0,  1,  0)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcDay.Floor(Utc(2011,  0,  1,  1)));
    }

    // it("utcDay.floor(date) does not observe daylight saving")
    [Fact]
    public void UtcDayFloorDateDoesNotObserveDaylightSaving()
    {
        Assert.Equal(Utc(2011,  2, 13), D3.UtcDay.Floor(Utc(2011,  2, 13,  7)));
        Assert.Equal(Utc(2011,  2, 13), D3.UtcDay.Floor(Utc(2011,  2, 13,  8)));
        Assert.Equal(Utc(2011,  2, 13), D3.UtcDay.Floor(Utc(2011,  2, 13,  9)));
        Assert.Equal(Utc(2011,  2, 13), D3.UtcDay.Floor(Utc(2011,  2, 13, 10)));
        Assert.Equal(Utc(2011, 10,  6), D3.UtcDay.Floor(Utc(2011, 10,  6,  5)));
        Assert.Equal(Utc(2011, 10,  6), D3.UtcDay.Floor(Utc(2011, 10,  6,  6)));
        Assert.Equal(Utc(2011, 10,  6), D3.UtcDay.Floor(Utc(2011, 10,  6,  7)));
        Assert.Equal(Utc(2011, 10,  6), D3.UtcDay.Floor(Utc(2011, 10,  6,  8)));
    }

    // it("utcDay.round(date) returns days")
    [Fact]
    public void UtcDayRoundDateReturnsDays()
    {
        Assert.Equal(Utc(2010, 11, 31), D3.UtcDay.Round(Utc(2010, 11, 30, 13)));
        Assert.Equal(Utc(2010, 11, 30), D3.UtcDay.Round(Utc(2010, 11, 30, 11)));
    }

    // it("utcDay.ceil(date) returns days")
    [Fact]
    public void UtcDayCeilDateReturnsDays()
    {
        Assert.Equal(Utc(2010, 11, 31), D3.UtcDay.Ceil(Utc(2010, 11, 30, 23)));
        Assert.Equal(Utc(2010, 11, 31), D3.UtcDay.Ceil(Utc(2010, 11, 31,  0)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcDay.Ceil(Utc(2010, 11, 31,  1)));
    }

    // it("utcDay.ceil(date) does not observe daylight saving")
    [Fact]
    public void UtcDayCeilDateDoesNotObserveDaylightSaving()
    {
        Assert.Equal(Utc(2011,  2, 14), D3.UtcDay.Ceil(Utc(2011,  2, 13,  7)));
        Assert.Equal(Utc(2011,  2, 14), D3.UtcDay.Ceil(Utc(2011,  2, 13,  8)));
        Assert.Equal(Utc(2011,  2, 14), D3.UtcDay.Ceil(Utc(2011,  2, 13,  9)));
        Assert.Equal(Utc(2011,  2, 14), D3.UtcDay.Ceil(Utc(2011,  2, 13, 10)));
        Assert.Equal(Utc(2011, 10,  7), D3.UtcDay.Ceil(Utc(2011, 10,  6,  5)));
        Assert.Equal(Utc(2011, 10,  7), D3.UtcDay.Ceil(Utc(2011, 10,  6,  6)));
        Assert.Equal(Utc(2011, 10,  7), D3.UtcDay.Ceil(Utc(2011, 10,  6,  7)));
        Assert.Equal(Utc(2011, 10,  7), D3.UtcDay.Ceil(Utc(2011, 10,  6,  8)));
    }

    // it("utcDay.offset(date) is an alias for utcDay.offset(date, 1)")
    [Fact]
    public void UtcDayOffsetDateIsAnAliasForUtcDayOffsetDate1()
    {
        Assert.Equal(Utc(2011,  0,  1, 23, 59, 59, 999), D3.UtcDay.Offset(Utc(2010, 11, 31, 23, 59, 59, 999)));
    }

    // it("utcDay.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void UtcDayOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcDay.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcDay.offset(date, step) does not round the passed-in date")
    [Fact]
    public void UtcDayOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011,  0,  1, 23, 59, 59, 999), D3.UtcDay.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2010, 11, 29, 23, 59, 59, 456), D3.UtcDay.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcDay.offset(date, step) allows step to be negative")
    [Fact]
    public void UtcDayOffsetDateStepAllowsStepToBeNegative()
    {
        Assert.Equal(Utc(2010, 11, 30), D3.UtcDay.Offset(Utc(2010, 11, 31), -1));
        Assert.Equal(Utc(2010, 11, 30), D3.UtcDay.Offset(Utc(2011,  0,  1), -2));
        Assert.Equal(Utc(2010, 11, 31), D3.UtcDay.Offset(Utc(2011,  0,  1), -1));
    }

    // it("utcDay.offset(date, step) allows step to be positive")
    [Fact]
    public void UtcDayOffsetDateStepAllowsStepToBePositive()
    {
        Assert.Equal(Utc(2011,  0,  1), D3.UtcDay.Offset(Utc(2010, 11, 31), +1));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcDay.Offset(Utc(2010, 11, 30), +2));
        Assert.Equal(Utc(2010, 11, 31), D3.UtcDay.Offset(Utc(2010, 11, 30), +1));
    }

    // it("utcDay.offset(date, step) allows step to be zero")
    [Fact]
    public void UtcDayOffsetDateStepAllowsStepToBeZero()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UtcDay.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UtcDay.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("utcDay.count(start, end) counts days after start (exclusive) and before end (inclusive)")
    [Fact]
    public void UtcDayCountStartEndCountsDaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        Assert.Equal(128, D3.UtcDay.Count(Utc(2011,  0,  1,  0), Utc(2011,  4,  9,  0)));
        Assert.Equal(128, D3.UtcDay.Count(Utc(2011,  0,  1,  1), Utc(2011,  4,  9,  0)));
        Assert.Equal(129, D3.UtcDay.Count(Utc(2010, 11, 31, 23), Utc(2011,  4,  9,  0)));
        Assert.Equal(127, D3.UtcDay.Count(Utc(2011,  0,  1,  0), Utc(2011,  4,  8, 23)));
        Assert.Equal(128, D3.UtcDay.Count(Utc(2011,  0,  1,  0), Utc(2011,  4,  9,  1)));
    }

    // it("utcDay.count(start, end) does not observe daylight saving")
    [Fact]
    public void UtcDayCountStartEndDoesNotObserveDaylightSaving()
    {
        Assert.Equal(71, D3.UtcDay.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  1)));
        Assert.Equal(71, D3.UtcDay.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  3)));
        Assert.Equal(71, D3.UtcDay.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  4)));
        Assert.Equal(309, D3.UtcDay.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  0)));
        Assert.Equal(309, D3.UtcDay.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  1)));
        Assert.Equal(309, D3.UtcDay.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  2)));
    }

    // it("utcDay.count(start, end) returns 364 or 365 for a full year")
    [Fact]
    public void UtcDayCountStartEndReturns364Or365ForAFullYear()
    {
        Assert.Equal(364, D3.UtcDay.Count(Utc(1999,  0,  1), Utc(1999, 11, 31)));
        Assert.Equal(365, D3.UtcDay.Count(Utc(2000,  0,  1), Utc(2000, 11, 31))); // leap year
        Assert.Equal(364, D3.UtcDay.Count(Utc(2001,  0,  1), Utc(2001, 11, 31)));
        Assert.Equal(364, D3.UtcDay.Count(Utc(2002,  0,  1), Utc(2002, 11, 31)));
        Assert.Equal(364, D3.UtcDay.Count(Utc(2003,  0,  1), Utc(2003, 11, 31)));
        Assert.Equal(365, D3.UtcDay.Count(Utc(2004,  0,  1), Utc(2004, 11, 31))); // leap year
        Assert.Equal(364, D3.UtcDay.Count(Utc(2005,  0,  1), Utc(2005, 11, 31)));
        Assert.Equal(364, D3.UtcDay.Count(Utc(2006,  0,  1), Utc(2006, 11, 31)));
        Assert.Equal(364, D3.UtcDay.Count(Utc(2007,  0,  1), Utc(2007, 11, 31)));
        Assert.Equal(365, D3.UtcDay.Count(Utc(2008,  0,  1), Utc(2008, 11, 31))); // leap year
        Assert.Equal(364, D3.UtcDay.Count(Utc(2009,  0,  1), Utc(2009, 11, 31)));
        Assert.Equal(364, D3.UtcDay.Count(Utc(2010,  0,  1), Utc(2010, 11, 31)));
        Assert.Equal(364, D3.UtcDay.Count(Utc(2011,  0,  1), Utc(2011, 11, 31)));
    }

    // it("utcDay.every(step) returns every stepth day, starting with the first day of the month")
    [Fact]
    public void UtcDayEveryStepReturnsEveryStepthDayStartingWithTheFirstDayOfTheMonth()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 31),
            Utc(2009, 0, 1),
            Utc(2009, 0, 4)
        }, D3.UtcDay.Every(3)!.Range(Utc(2008, 11, 30, 0, 12), Utc(2009, 0, 5, 23, 48)));
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 31),
            Utc(2009, 0, 1),
            Utc(2009, 0, 6)
        }, D3.UtcDay.Every(5)!.Range(Utc(2008, 11, 30, 0, 12), Utc(2009, 0, 6, 23, 48)));
        Assert.Equal(new DateTime[]
        {
            Utc(2009, 0, 1),
            Utc(2009, 0, 8)
        }, D3.UtcDay.Every(7)!.Range(Utc(2008, 11, 30, 0, 12), Utc(2009, 0, 8, 23, 48)));
    }
}
