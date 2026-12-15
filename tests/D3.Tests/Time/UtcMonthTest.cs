// Port of d3-time/test/utcMonth-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcMonthTest
{
    // it("utcMonths in an alias for utcMonth.range")
    [Fact]
    public void UtcMonthsInAnAliasForUtcMonthRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.UtcMonths, D3.UtcMonth);
    }

    // it("utcMonth.floor(date) returns months")
    [Fact]
    public void UtcMonthFloorDateReturnsMonths()
    {
        Assert.Equal(Utc(2010, 11,  1), D3.UtcMonth.Floor(Utc(2010, 11, 31, 23)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcMonth.Floor(Utc(2011,  0,  1,  0)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcMonth.Floor(Utc(2011,  0,  1,  1)));
    }

    // it("utcMonth.floor(date) observes daylight saving")
    [Fact]
    public void UtcMonthFloorDateObservesDaylightSaving()
    {
        Assert.Equal(Utc(2011,  2,  1), D3.UtcMonth.Floor(Utc(2011,  2, 13,  7)));
        Assert.Equal(Utc(2011,  2,  1), D3.UtcMonth.Floor(Utc(2011,  2, 13,  8)));
        Assert.Equal(Utc(2011,  2,  1), D3.UtcMonth.Floor(Utc(2011,  2, 13,  9)));
        Assert.Equal(Utc(2011,  2,  1), D3.UtcMonth.Floor(Utc(2011,  2, 13, 10)));
        Assert.Equal(Utc(2011, 10,  1), D3.UtcMonth.Floor(Utc(2011, 10,  6,  7)));
        Assert.Equal(Utc(2011, 10,  1), D3.UtcMonth.Floor(Utc(2011, 10,  6,  8)));
        Assert.Equal(Utc(2011, 10,  1), D3.UtcMonth.Floor(Utc(2011, 10,  6,  9)));
        Assert.Equal(Utc(2011, 10,  1), D3.UtcMonth.Floor(Utc(2011, 10,  6, 10)));
    }

    // it("utcMonth.floor(date) handles years in the first century")
    [Fact]
    public void UtcMonthFloorDateHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Utc(9, 10,  1), D3.UtcMonth.Floor(Utc(9, 10,  6,  7)));
    }

    // it("utcMonth.round(date) returns months")
    [Fact]
    public void UtcMonthRoundDateReturnsMonths()
    {
        Assert.Equal(Utc(2011,  0,  1), D3.UtcMonth.Round(Utc(2010, 11, 16, 12)));
        Assert.Equal(Utc(2010, 11,  1), D3.UtcMonth.Round(Utc(2010, 11, 16, 11)));
    }

    // it("utcMonth.round(date) observes daylight saving")
    [Fact]
    public void UtcMonthRoundDateObservesDaylightSaving()
    {
        Assert.Equal(Utc(2011,  2,  1), D3.UtcMonth.Round(Utc(2011,  2, 13,  7)));
        Assert.Equal(Utc(2011,  2,  1), D3.UtcMonth.Round(Utc(2011,  2, 13,  8)));
        Assert.Equal(Utc(2011,  2,  1), D3.UtcMonth.Round(Utc(2011,  2, 13,  9)));
        Assert.Equal(Utc(2011,  2,  1), D3.UtcMonth.Round(Utc(2011,  2, 13, 20)));
        Assert.Equal(Utc(2011, 10,  1), D3.UtcMonth.Round(Utc(2011, 10,  6,  7)));
        Assert.Equal(Utc(2011, 10,  1), D3.UtcMonth.Round(Utc(2011, 10,  6,  8)));
        Assert.Equal(Utc(2011, 10,  1), D3.UtcMonth.Round(Utc(2011, 10,  6,  9)));
        Assert.Equal(Utc(2011, 10,  1), D3.UtcMonth.Round(Utc(2011, 10,  6, 20)));
    }

    // it("utcMonth.round(date) handles midnight for leap years")
    [Fact]
    public void UtcMonthRoundDateHandlesMidnightForLeapYears()
    {
        Assert.Equal(Utc(2012,  2,  1), D3.UtcMonth.Round(Utc(2012,  2,  1,  0)));
        Assert.Equal(Utc(2012,  2,  1), D3.UtcMonth.Round(Utc(2012,  2,  1,  0)));
    }

    // it("utcMonth.ceil(date) returns months")
    [Fact]
    public void UtcMonthCeilDateReturnsMonths()
    {
        Assert.Equal(Utc(2010, 11,  1), D3.UtcMonth.Ceil(Utc(2010, 10, 30, 23)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcMonth.Ceil(Utc(2010, 11,  1,  1)));
    }

    // it("utcMonth.ceil(date) observes daylight saving")
    [Fact]
    public void UtcMonthCeilDateObservesDaylightSaving()
    {
        Assert.Equal(Utc(2011,  3,  1), D3.UtcMonth.Ceil(Utc(2011,  2, 13,  7)));
        Assert.Equal(Utc(2011,  3,  1), D3.UtcMonth.Ceil(Utc(2011,  2, 13,  8)));
        Assert.Equal(Utc(2011,  3,  1), D3.UtcMonth.Ceil(Utc(2011,  2, 13,  9)));
        Assert.Equal(Utc(2011,  3,  1), D3.UtcMonth.Ceil(Utc(2011,  2, 13, 10)));
        Assert.Equal(Utc(2011, 11,  1), D3.UtcMonth.Ceil(Utc(2011, 10,  6,  7)));
        Assert.Equal(Utc(2011, 11,  1), D3.UtcMonth.Ceil(Utc(2011, 10,  6,  8)));
        Assert.Equal(Utc(2011, 11,  1), D3.UtcMonth.Ceil(Utc(2011, 10,  6,  9)));
        Assert.Equal(Utc(2011, 11,  1), D3.UtcMonth.Ceil(Utc(2011, 10,  6, 10)));
    }

    // it("utcMonth.ceil(date) handles midnight for leap years")
    [Fact]
    public void UtcMonthCeilDateHandlesMidnightForLeapYears()
    {
        Assert.Equal(Utc(2012,  2,  1), D3.UtcMonth.Ceil(Utc(2012,  2,  1,  0)));
        Assert.Equal(Utc(2012,  2,  1), D3.UtcMonth.Ceil(Utc(2012,  2,  1,  0)));
    }

    // it("utcMonth.offset(date) is an alias for utcMonth.offset(date, 1)")
    [Fact]
    public void UtcMonthOffsetDateIsAnAliasForUtcMonthOffsetDate1()
    {
        Assert.Equal(Utc(2011,  0, 31, 23, 59, 59, 999), D3.UtcMonth.Offset(Utc(2010, 11, 31, 23, 59, 59, 999)));
    }

    // it("utcMonth.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void UtcMonthOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcMonth.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcMonth.offset(date, step) does not round the passed-in date")
    [Fact]
    public void UtcMonthOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011,  0, 31, 23, 59, 59, 999), D3.UtcMonth.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2010,  9, 31, 23, 59, 59, 456), D3.UtcMonth.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcMonth.offset(date, step) allows step to be negative")
    [Fact]
    public void UtcMonthOffsetDateStepAllowsStepToBeNegative()
    {
        Assert.Equal(Utc(2010, 10, 31), D3.UtcMonth.Offset(Utc(2010, 11, 31), -1));
        Assert.Equal(Utc(2010, 10,  1), D3.UtcMonth.Offset(Utc(2011,  0,  1), -2));
        Assert.Equal(Utc(2010, 11,  1), D3.UtcMonth.Offset(Utc(2011,  0,  1), -1));
    }

    // it("utcMonth.offset(date, step) allows step to be positive")
    [Fact]
    public void UtcMonthOffsetDateStepAllowsStepToBePositive()
    {
        Assert.Equal(Utc(2011,  0, 31), D3.UtcMonth.Offset(Utc(2010, 11, 31), +1));
        Assert.Equal(Utc(2011,  1, 30), D3.UtcMonth.Offset(Utc(2010, 11, 30), +2));
        Assert.Equal(Utc(2011,  0, 30), D3.UtcMonth.Offset(Utc(2010, 11, 30), +1));
    }

    // it("utcMonth.offset(date, step) allows step to be zero")
    [Fact]
    public void UtcMonthOffsetDateStepAllowsStepToBeZero()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UtcMonth.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UtcMonth.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("utcMonth.range(start, stop) returns months between start (inclusive) and stop (exclusive)")
    [Fact]
    public void UtcMonthRangeStartStopReturnsMonthsBetweenStartInclusiveAndStopExclusive()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 11,  1),
            Utc(2012,  0,  1),
            Utc(2012,  1,  1),
            Utc(2012,  2,  1),
            Utc(2012,  3,  1),
            Utc(2012,  4,  1)
        }, D3.UtcMonth.Range(Utc(2011, 11,  1), Utc(2012,  5,  1)));
    }

    // it("utcMonth.range(start, stop) returns months")
    [Fact]
    public void UtcMonthRangeStartStopReturnsMonths()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 11,  1),
            Utc(2012,  0,  1),
            Utc(2012,  1,  1),
            Utc(2012,  2,  1),
            Utc(2012,  3,  1),
            Utc(2012,  4,  1)
        }, D3.UtcMonth.Range(Utc(2011, 10,  4,  2), Utc(2012,  4, 10, 13)));
    }

    // it("utcMonth.range(start, stop) coerces start and stop to dates")
    [Fact]
    public void UtcMonthRangeStartStopCoercesStartAndStopToDates()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 11,  1),
            Utc(2012,  0,  1),
            Utc(2012,  1,  1)
        }, D3.UtcMonth.Range(UtcJs(2011, 10,  4).GetTime(), UtcJs(2012,  1,  7).GetTime()).ConvertAll(d => d.ToDateTime())); // numbers, as JS +date
    }

    // it("utcMonth.range(start, stop) returns the empty array for invalid dates")
    [Fact]
    public void UtcMonthRangeStartStopReturnsTheEmptyArrayForInvalidDates()
    {
        Assert.Empty(D3.UtcMonth.Range(new JsDate(double.NaN), double.PositiveInfinity));
    }

    // it("utcMonth.range(start, stop) returns the empty array if start >= stop")
    [Fact]
    public void UtcMonthRangeStartStopReturnsTheEmptyArrayIfStartStop()
    {
        Assert.Empty(D3.UtcMonth.Range(Utc(2011, 11, 10), Utc(2011, 10,  4)));
        Assert.Empty(D3.UtcMonth.Range(Utc(2011, 10,  1), Utc(2011, 10,  1)));
    }

    // it("utcMonth.range(start, stop) returns months")
    [Fact]
    public void UtcMonthRangeStartStopReturnsMonths_2()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2010, 11, 1),
            Utc(2011, 0, 1),
            Utc(2011, 1, 1)
        }, D3.UtcMonth.Range(Utc(2010, 10, 31), Utc(2011, 2, 1)));
    }

    // it("utcMonth.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void UtcMonthRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Utc(2010, 11, 1), D3.UtcMonth.Range(Utc(2010, 10, 31), Utc(2011, 2, 1))[0]);
    }

    // it("utcMonth.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void UtcMonthRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Utc(2011, 1, 1), D3.UtcMonth.Range(Utc(2010, 10, 31), Utc(2011, 2, 1))[2]);
    }

    // it("utcMonth.range(start, stop) can skip months")
    [Fact]
    public void UtcMonthRangeStartStopCanSkipMonths()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 1, 1),
            Utc(2011, 4, 1),
            Utc(2011, 7, 1),
            Utc(2011, 10, 1)
        }, D3.UtcMonth.Range(Utc(2011, 1, 1), Utc(2012, 1, 1), 3));
    }

    // it("utcMonth.range(start, stop) observes start of daylight savings time")
    [Fact]
    public void UtcMonthRangeStartStopObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1),
            Utc(2011, 1, 1),
            Utc(2011, 2, 1),
            Utc(2011, 3, 1)
        }, D3.UtcMonth.Range(Utc(2011, 0, 1), Utc(2011, 4, 1)));
    }

    // it("utcMonth.range(start, stop) observes end of daylight savings time")
    [Fact]
    public void UtcMonthRangeStartStopObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 9, 1),
            Utc(2011, 10, 1),
            Utc(2011, 11, 1),
            Utc(2012, 0, 1)
        }, D3.UtcMonth.Range(Utc(2011, 9, 1), Utc(2012, 1, 1)));
    }

    // it("utcMonth.count(start, end) counts months after start (exclusive) and before end (inclusive)")
    [Fact]
    public void UtcMonthCountStartEndCountsMonthsAfterStartExclusiveAndBeforeEndInclusive()
    {
        Assert.Equal(4, D3.UtcMonth.Count(Utc(2011,  0,  1), Utc(2011,  4,  1)));
        Assert.Equal(3, D3.UtcMonth.Count(Utc(2011,  0,  1), Utc(2011,  3, 30)));
        Assert.Equal(4, D3.UtcMonth.Count(Utc(2010, 11, 31), Utc(2011,  3, 30)));
        Assert.Equal(5, D3.UtcMonth.Count(Utc(2010, 11, 31), Utc(2011,  4,  1)));
        Assert.Equal(29, D3.UtcMonth.Count(Utc(2009, 11, 31), Utc(2012,  4,  1)));
        Assert.Equal(-29, D3.UtcMonth.Count(Utc(2012,  4,  1), Utc(2009, 11, 31)));
    }

    // it("utcMonth.every(step) returns every stepth month, starting with the first month of the year")
    [Fact]
    public void UtcMonthEveryStepReturnsEveryStepthMonthStartingWithTheFirstMonthOfTheYear()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2009, 0, 1),
            Utc(2009, 3, 1),
            Utc(2009, 6, 1),
            Utc(2009, 9, 1),
            Utc(2010, 0, 1),
            Utc(2010, 3, 1),
            Utc(2010, 6, 1)
        }, D3.UtcMonth.Every(3)!.Range(Utc(2008, 11, 3), Utc(2010, 6, 5)));
    }
}
