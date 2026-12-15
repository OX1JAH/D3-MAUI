// Port of d3-time/test/sunday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeSundayTest
{
    // it("timeSundays in an alias for timeSunday.range")
    [Fact]
    public void TimeSundaysInAnAliasForTimeSundayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.TimeSundays, D3.TimeSunday);
    }

    // it("timeSunday.floor(date) returns Sundays")
    [Fact]
    public void TimeSundayFloorDateReturnsSundays()
    {
        Assert.Equal(Local(2010, 11, 26), D3.TimeSunday.Floor(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2010, 11, 26), D3.TimeSunday.Floor(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2010, 11, 26), D3.TimeSunday.Floor(Local(2011,  0,  1,  0,  0,  1)));
        Assert.Equal(Local(2010, 11, 26), D3.TimeSunday.Floor(Local(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeSunday.Floor(Local(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeSunday.Floor(Local(2011,  0,  2,  0,  0,  1)));
    }

    // it("timeSunday.floor(date) observes daylight saving")
    [Fact]
    public void TimeSundayFloorDateObservesDaylightSaving()
    {
        Assert.Equal(Local(2011,  2, 13), D3.TimeSunday.Floor(Local(2011,  2, 13,  1)));
        Assert.Equal(Local(2011, 10,  6), D3.TimeSunday.Floor(Local(2011, 10,  6,  1)));
    }

    // it("timeSunday.floor(date) handles years in the first century")
    [Fact]
    public void TimeSundayFloorDateHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Local(9, 10,  1), D3.TimeSunday.Floor(Local(9, 10,  6,  7)));
    }

    // it("timeSunday.ceil(date) returns Sundays")
    [Fact]
    public void TimeSundayCeilDateReturnsSundays()
    {
        Assert.Equal(Local(2011,  0,  2), D3.TimeSunday.Ceil(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeSunday.Ceil(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeSunday.Ceil(Local(2011,  0,  1,  0,  0,  1)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeSunday.Ceil(Local(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  2), D3.TimeSunday.Ceil(Local(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  9), D3.TimeSunday.Ceil(Local(2011,  0,  2,  0,  0,  1)));
    }

    // it("timeSunday.ceil(date) observes daylight saving")
    [Fact]
    public void TimeSundayCeilDateObservesDaylightSaving()
    {
        Assert.Equal(Local(2011,  2, 20), D3.TimeSunday.Ceil(Local(2011,  2, 13,  1)));
        Assert.Equal(Local(2011, 10, 13), D3.TimeSunday.Ceil(Local(2011, 10,  6,  1)));
    }

    // it("timeSunday.offset(date) is an alias for timeSunday.offset(date, 1)")
    [Fact]
    public void TimeSundayOffsetDateIsAnAliasForTimeSundayOffsetDate1()
    {
        Assert.Equal(Local(2011,  0,  7, 23, 59, 59, 999), D3.TimeSunday.Offset(Local(2010, 11, 31, 23, 59, 59, 999)));
    }

    // it("timeSunday.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void TimeSundayOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeSunday.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeSunday.offset(date, step) does not round the passed-in date")
    [Fact]
    public void TimeSundayOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011,  0,  7, 23, 59, 59, 999), D3.TimeSunday.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2010, 11, 17, 23, 59, 59, 456), D3.TimeSunday.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeSunday.offset(date, step) allows step to be negative")
    [Fact]
    public void TimeSundayOffsetDateStepAllowsStepToBeNegative()
    {
        Assert.Equal(Local(2010, 10, 24), D3.TimeSunday.Offset(Local(2010, 11,  1), -1));
        Assert.Equal(Local(2010, 11, 18), D3.TimeSunday.Offset(Local(2011,  0,  1), -2));
        Assert.Equal(Local(2010, 11, 25), D3.TimeSunday.Offset(Local(2011,  0,  1), -1));
    }

    // it("timeSunday.offset(date, step) allows step to be positive")
    [Fact]
    public void TimeSundayOffsetDateStepAllowsStepToBePositive()
    {
        Assert.Equal(Local(2010, 11,  1), D3.TimeSunday.Offset(Local(2010, 10, 24), +1));
        Assert.Equal(Local(2011,  0,  1), D3.TimeSunday.Offset(Local(2010, 11, 18), +2));
        Assert.Equal(Local(2011,  0,  1), D3.TimeSunday.Offset(Local(2010, 11, 25), +1));
    }

    // it("timeSunday.offset(date, step) allows step to be zero")
    [Fact]
    public void TimeSundayOffsetDateStepAllowsStepToBeZero()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeSunday.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeSunday.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeSunday.range(start, stop) returns Sundays between start (inclusive) and stop (exclusive)")
    [Fact]
    public void TimeSundayRangeStartStopReturnsSundaysBetweenStartInclusiveAndStopExclusive()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 11,  4),
            Local(2011, 11, 11),
            Local(2011, 11, 18),
            Local(2011, 11, 25),
            Local(2012,  0,  1),
            Local(2012,  0,  8)
        }, D3.TimeSunday.Range(Local(2011, 11,  1), Local(2012,  0, 15)));
    }

    // it("timeSunday.range(start, stop) returns Sundays")
    [Fact]
    public void TimeSundayRangeStartStopReturnsSundays()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 11,  4),
            Local(2011, 11, 11),
            Local(2011, 11, 18),
            Local(2011, 11, 25),
            Local(2012,  0,  1),
            Local(2012,  0,  8)
        }, D3.TimeSunday.Range(Local(2011, 11,  1, 12, 23), Local(2012,  0, 14, 12, 23)));
    }

    // it("timeSunday.range(start, stop) coerces start and stop to dates")
    [Fact]
    public void TimeSundayRangeStartStopCoercesStartAndStopToDates()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 11,  4),
            Local(2011, 11, 11),
            Local(2011, 11, 18),
            Local(2011, 11, 25),
            Local(2012,  0,  1),
            Local(2012,  0,  8)
        }, D3.TimeSunday.Range(LocalJs(2011, 11,  1).GetTime(), LocalJs(2012,  0, 15).GetTime()).ConvertAll(d => d.ToDateTime())); // numbers, as JS +date
    }

    // it("timeSunday.range(start, stop) returns the empty array for invalid dates")
    [Fact]
    public void TimeSundayRangeStartStopReturnsTheEmptyArrayForInvalidDates()
    {
        Assert.Empty(D3.TimeSunday.Range(new JsDate(double.NaN), double.PositiveInfinity));
    }

    // it("timeSunday.range(start, stop) returns the empty array if start >= stop")
    [Fact]
    public void TimeSundayRangeStartStopReturnsTheEmptyArrayIfStartStop()
    {
        Assert.Empty(D3.TimeSunday.Range(Local(2011, 11, 10), Local(2011, 10,  4)));
        Assert.Empty(D3.TimeSunday.Range(Local(2011, 10,  1), Local(2011, 10,  1)));
    }

    // it("timeSunday.range(start, stop, step) returns every step Sunday")
    [Fact]
    public void TimeSundayRangeStartStopStepReturnsEveryStepSunday()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 11,  4),
            Local(2011, 11, 18),
            Local(2012,  0,  1)
        }, D3.TimeSunday.Range(Local(2011, 11,  1), Local(2012,  0, 15), 2));
    }

    // it("timeSunday.count(start, end) counts Sundays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void TimeSundayCountStartEndCountsSundaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //     January 2014
        // Su Mo Tu We Th Fr Sa
        //           1  2  3  4
        //  5  6  7  8  9 10 11
        // 12 13 14 15 16 17 18
        // 19 20 21 22 23 24 25
        // 26 27 28 29 30 31
        Assert.Equal(0, D3.TimeSunday.Count(Local(2014,  0,  1), Local(2014,  0,  4)));
        Assert.Equal(1, D3.TimeSunday.Count(Local(2014,  0,  1), Local(2014,  0,  5)));
        Assert.Equal(1, D3.TimeSunday.Count(Local(2014,  0,  1), Local(2014,  0,  6)));
        Assert.Equal(2, D3.TimeSunday.Count(Local(2014,  0,  1), Local(2014,  0, 12)));
        
        //       January 2012
        // Su Mo Tu We Th Fr Sa
        //  1  2  3  4  5  6  7
        //  8  9 10 11 12 13 14
        // 15 16 17 18 19 20 21
        // 22 23 24 25 26 27 28
        // 29 30 31
        Assert.Equal(0, D3.TimeSunday.Count(Local(2012,  0,  1), Local(2012,  0,  7)));
        Assert.Equal(1, D3.TimeSunday.Count(Local(2012,  0,  1), Local(2012,  0,  8)));
        Assert.Equal(1, D3.TimeSunday.Count(Local(2012,  0,  1), Local(2012,  0,  9)));
    }

    // it("timeSunday.count(start, end) observes daylight saving")
    [Fact]
    public void TimeSundayCountStartEndObservesDaylightSaving()
    {
        Assert.Equal(11, D3.TimeSunday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  1)));
        Assert.Equal(11, D3.TimeSunday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  3)));
        Assert.Equal(11, D3.TimeSunday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  4)));
        Assert.Equal(45, D3.TimeSunday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  0)));
        Assert.Equal(45, D3.TimeSunday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  1)));
        Assert.Equal(45, D3.TimeSunday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  2)));
    }
}
