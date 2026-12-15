// Port of d3-time/test/utcSunday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcSundayTest
{
    // it("utcSundays in an alias for utcSunday.range")
    [Fact]
    public void UtcSundaysInAnAliasForUtcSundayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.UtcSundays, D3.UtcSunday);
    }

    // it("utcSunday.floor(date) returns Sundays")
    [Fact]
    public void UtcSundayFloorDateReturnsSundays()
    {
        Assert.Equal(Utc(2010, 11, 26), D3.UtcSunday.Floor(Utc(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2010, 11, 26), D3.UtcSunday.Floor(Utc(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2010, 11, 26), D3.UtcSunday.Floor(Utc(2011,  0,  1,  0,  0,  1)));
        Assert.Equal(Utc(2010, 11, 26), D3.UtcSunday.Floor(Utc(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcSunday.Floor(Utc(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcSunday.Floor(Utc(2011,  0,  2,  0,  0,  1)));
    }

    // it("utcSunday.floor(date) observes daylight saving")
    [Fact]
    public void UtcSundayFloorDateObservesDaylightSaving()
    {
        Assert.Equal(Utc(2011,  2, 13), D3.UtcSunday.Floor(Utc(2011,  2, 13,  1)));
        Assert.Equal(Utc(2011, 10,  6), D3.UtcSunday.Floor(Utc(2011, 10,  6,  1)));
    }

    // it("utcSunday.floor(date) handles years in the first century")
    [Fact]
    public void UtcSundayFloorDateHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Utc(9, 10,  1), D3.UtcSunday.Floor(Utc(9, 10,  6,  7)));
    }

    // it("utcSunday.ceil(date) returns Sundays")
    [Fact]
    public void UtcSundayCeilDateReturnsSundays()
    {
        Assert.Equal(Utc(2011,  0,  2), D3.UtcSunday.Ceil(Utc(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcSunday.Ceil(Utc(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcSunday.Ceil(Utc(2011,  0,  1,  0,  0,  1)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcSunday.Ceil(Utc(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  2), D3.UtcSunday.Ceil(Utc(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  9), D3.UtcSunday.Ceil(Utc(2011,  0,  2,  0,  0,  1)));
    }

    // it("utcSunday.ceil(date) observes daylight saving")
    [Fact]
    public void UtcSundayCeilDateObservesDaylightSaving()
    {
        Assert.Equal(Utc(2011,  2, 20), D3.UtcSunday.Ceil(Utc(2011,  2, 13,  1)));
        Assert.Equal(Utc(2011, 10, 13), D3.UtcSunday.Ceil(Utc(2011, 10,  6,  1)));
    }

    // it("utcSunday.offset(date) is an alias for utcSunday.offset(date, 1)")
    [Fact]
    public void UtcSundayOffsetDateIsAnAliasForUtcSundayOffsetDate1()
    {
        Assert.Equal(Utc(2011,  0,  7, 23, 59, 59, 999), D3.UtcSunday.Offset(Utc(2010, 11, 31, 23, 59, 59, 999)));
    }

    // it("utcSunday.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void UtcSundayOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcSunday.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcSunday.offset(date, step) does not round the passed-in date")
    [Fact]
    public void UtcSundayOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011,  0,  7, 23, 59, 59, 999), D3.UtcSunday.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2010, 11, 17, 23, 59, 59, 456), D3.UtcSunday.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcSunday.offset(date, step) allows step to be negative")
    [Fact]
    public void UtcSundayOffsetDateStepAllowsStepToBeNegative()
    {
        Assert.Equal(Utc(2010, 10, 24), D3.UtcSunday.Offset(Utc(2010, 11,  1), -1));
        Assert.Equal(Utc(2010, 11, 18), D3.UtcSunday.Offset(Utc(2011,  0,  1), -2));
        Assert.Equal(Utc(2010, 11, 25), D3.UtcSunday.Offset(Utc(2011,  0,  1), -1));
    }

    // it("utcSunday.offset(date, step) allows step to be positive")
    [Fact]
    public void UtcSundayOffsetDateStepAllowsStepToBePositive()
    {
        Assert.Equal(Utc(2010, 11,  1), D3.UtcSunday.Offset(Utc(2010, 10, 24), +1));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcSunday.Offset(Utc(2010, 11, 18), +2));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcSunday.Offset(Utc(2010, 11, 25), +1));
    }

    // it("utcSunday.offset(date, step) allows step to be zero")
    [Fact]
    public void UtcSundayOffsetDateStepAllowsStepToBeZero()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UtcSunday.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UtcSunday.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("utcSunday.range(start, stop) returns Sundays between start (inclusive) and stop (exclusive)")
    [Fact]
    public void UtcSundayRangeStartStopReturnsSundaysBetweenStartInclusiveAndStopExclusive()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 11,  4),
            Utc(2011, 11, 11),
            Utc(2011, 11, 18),
            Utc(2011, 11, 25),
            Utc(2012,  0,  1),
            Utc(2012,  0,  8)
        }, D3.UtcSunday.Range(Utc(2011, 11,  1), Utc(2012,  0, 15)));
    }

    // it("utcSunday.range(start, stop) returns Sundays")
    [Fact]
    public void UtcSundayRangeStartStopReturnsSundays()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 11,  4),
            Utc(2011, 11, 11),
            Utc(2011, 11, 18),
            Utc(2011, 11, 25),
            Utc(2012,  0,  1),
            Utc(2012,  0,  8)
        }, D3.UtcSunday.Range(Utc(2011, 11,  1, 12, 23), Utc(2012,  0, 14, 12, 23)));
    }

    // it("utcSunday.range(start, stop) coerces start and stop to dates")
    [Fact]
    public void UtcSundayRangeStartStopCoercesStartAndStopToDates()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 11,  4),
            Utc(2011, 11, 11),
            Utc(2011, 11, 18),
            Utc(2011, 11, 25),
            Utc(2012,  0,  1),
            Utc(2012,  0,  8)
        }, D3.UtcSunday.Range(UtcJs(2011, 11,  1).GetTime(), UtcJs(2012,  0, 15).GetTime()).ConvertAll(d => d.ToDateTime())); // numbers, as JS +date
    }

    // it("utcSunday.range(start, stop) returns the empty array for invalid dates")
    [Fact]
    public void UtcSundayRangeStartStopReturnsTheEmptyArrayForInvalidDates()
    {
        Assert.Empty(D3.UtcSunday.Range(new JsDate(double.NaN), double.PositiveInfinity));
    }

    // it("utcSunday.range(start, stop) returns the empty array if start >= stop")
    [Fact]
    public void UtcSundayRangeStartStopReturnsTheEmptyArrayIfStartStop()
    {
        Assert.Empty(D3.UtcSunday.Range(Utc(2011, 11, 10), Utc(2011, 10,  4)));
        Assert.Empty(D3.UtcSunday.Range(Utc(2011, 10,  1), Utc(2011, 10,  1)));
    }

    // it("utcSunday.range(start, stop, step) returns every step Sunday")
    [Fact]
    public void UtcSundayRangeStartStopStepReturnsEveryStepSunday()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 11,  4),
            Utc(2011, 11, 18),
            Utc(2012,  0,  1)
        }, D3.UtcSunday.Range(Utc(2011, 11,  1), Utc(2012,  0, 15), 2));
    }

    // it("utcSunday.count(start, end) counts Sundays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void UtcSundayCountStartEndCountsSundaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //     January 2014
        // Su Mo Tu We Th Fr Sa
        //           1  2  3  4
        //  5  6  7  8  9 10 11
        // 12 13 14 15 16 17 18
        // 19 20 21 22 23 24 25
        // 26 27 28 29 30 31
        Assert.Equal(0, D3.UtcSunday.Count(Utc(2014,  0,  1), Utc(2014,  0,  4)));
        Assert.Equal(1, D3.UtcSunday.Count(Utc(2014,  0,  1), Utc(2014,  0,  5)));
        Assert.Equal(1, D3.UtcSunday.Count(Utc(2014,  0,  1), Utc(2014,  0,  6)));
        Assert.Equal(2, D3.UtcSunday.Count(Utc(2014,  0,  1), Utc(2014,  0, 12)));
        
        //       January 2012
        // Su Mo Tu We Th Fr Sa
        //  1  2  3  4  5  6  7
        //  8  9 10 11 12 13 14
        // 15 16 17 18 19 20 21
        // 22 23 24 25 26 27 28
        // 29 30 31
        Assert.Equal(0, D3.UtcSunday.Count(Utc(2012,  0,  1), Utc(2012,  0,  7)));
        Assert.Equal(1, D3.UtcSunday.Count(Utc(2012,  0,  1), Utc(2012,  0,  8)));
        Assert.Equal(1, D3.UtcSunday.Count(Utc(2012,  0,  1), Utc(2012,  0,  9)));
    }

    // it("utcSunday.count(start, end) does not observe daylight saving")
    [Fact]
    public void UtcSundayCountStartEndDoesNotObserveDaylightSaving()
    {
        Assert.Equal(11, D3.UtcSunday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  1)));
        Assert.Equal(11, D3.UtcSunday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  3)));
        Assert.Equal(11, D3.UtcSunday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  4)));
        Assert.Equal(45, D3.UtcSunday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  0)));
        Assert.Equal(45, D3.UtcSunday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  1)));
        Assert.Equal(45, D3.UtcSunday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  2)));
    }
}
