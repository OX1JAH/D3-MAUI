// Port of d3-time/test/month-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeMonthTest
{
    // it("timeMonths in an alias for timeMonth.range")
    [Fact]
    public void TimeMonthsInAnAliasForTimeMonthRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.TimeMonths, D3.TimeMonth);
    }

    // it("timeMonth.floor(date) returns months")
    [Fact]
    public void TimeMonthFloorDateReturnsMonths()
    {
        Assert.Equal(Local(2010, 11,  1), D3.TimeMonth.Floor(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Floor(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Floor(Local(2011,  0,  1,  0,  0,  1)));
    }

    // it("timeMonth.floor(date) observes the start of daylight savings time")
    [Fact]
    public void TimeMonthFloorDateObservesTheStartOfDaylightSavingsTime()
    {
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Floor(Local(2011,  2, 13,  1)));
    }

    // it("timeMonth.floor(date) observes the end of the daylight savings time")
    [Fact]
    public void TimeMonthFloorDateObservesTheEndOfTheDaylightSavingsTime()
    {
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Floor(Local(2011, 10,  6,  1)));
    }

    // it("timeMonth.floor(date) correctly handles years in the first century")
    [Fact]
    public void TimeMonthFloorDateCorrectlyHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Local(9, 10,  1), D3.TimeMonth.Floor(Local(9, 10,  6,  7)));
    }

    // it("timeMonth.ceil(date) returns months")
    [Fact]
    public void TimeMonthCeilDateReturnsMonths()
    {
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Ceil(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Ceil(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2011,  1,  1), D3.TimeMonth.Ceil(Local(2011,  0,  1,  0,  0,  1)));
    }

    // it("timeMonth.ceil(date) observes the start of daylight savings time")
    [Fact]
    public void TimeMonthCeilDateObservesTheStartOfDaylightSavingsTime()
    {
        Assert.Equal(Local(2011,  3,  1), D3.TimeMonth.Ceil(Local(2011,  2, 13,  1)));
    }

    // it("timeMonth.ceil(date) observes the end of the daylight savings time")
    [Fact]
    public void TimeMonthCeilDateObservesTheEndOfTheDaylightSavingsTime()
    {
        Assert.Equal(Local(2011, 11,  1), D3.TimeMonth.Ceil(Local(2011, 10,  6,  1)));
    }

    // it("timeMonth.offset(date) does not modify the passed-in date")
    [Fact]
    public void TimeMonthOffsetDateDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeMonth.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeMonth.offset(date) does not round the passed-in-date")
    [Fact]
    public void TimeMonthOffsetDateDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011,  0, 31, 23, 59, 59, 999), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2010,  9, 31, 23, 59, 59, 456), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeMonth.offset(date) allows negative offsets")
    [Fact]
    public void TimeMonthOffsetDateAllowsNegativeOffsets()
    {
        Assert.Equal(Local(2010, 10,  1), D3.TimeMonth.Offset(Local(2010, 11,  1), -1));
        Assert.Equal(Local(2010, 10,  1), D3.TimeMonth.Offset(Local(2011,  0,  1), -2));
        Assert.Equal(Local(2010, 11,  1), D3.TimeMonth.Offset(Local(2011,  0,  1), -1));
    }

    // it("timeMonth.offset(date) allows positive offsets")
    [Fact]
    public void TimeMonthOffsetDateAllowsPositiveOffsets()
    {
        Assert.Equal(Local(2010, 11,  1), D3.TimeMonth.Offset(Local(2010, 10,  1), +1));
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Offset(Local(2010, 10,  1), +2));
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Offset(Local(2010, 11,  1), +1));
    }

    // it("timeMonth.offset(date) allows zero offset")
    [Fact]
    public void TimeMonthOffsetDateAllowsZeroOffset()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeMonths in an alias for timeMonth.range")
    [Fact]
    public void TimeMonthsInAnAliasForTimeMonthRange_2()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.TimeMonths, D3.TimeMonth);
    }

    // it("timeMonth.floor(date) returns months")
    [Fact]
    public void TimeMonthFloorDateReturnsMonths_2()
    {
        Assert.Equal(Local(2010, 11,  1), D3.TimeMonth.Floor(Local(2010, 11, 31, 23)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Floor(Local(2011,  0,  1,  0)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Floor(Local(2011,  0,  1,  1)));
    }

    // it("timeMonth.floor(date) observes daylight saving")
    [Fact]
    public void TimeMonthFloorDateObservesDaylightSaving()
    {
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Floor(Utc(2011,  2, 13,  7)));
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Floor(Utc(2011,  2, 13,  8)));
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Floor(Utc(2011,  2, 13,  9)));
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Floor(Utc(2011,  2, 13, 10)));
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Floor(Utc(2011, 10,  6,  7)));
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Floor(Utc(2011, 10,  6,  8)));
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Floor(Utc(2011, 10,  6,  9)));
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Floor(Utc(2011, 10,  6, 10)));
    }

    // it("timeMonth.floor(date) handles years in the first century")
    [Fact]
    public void TimeMonthFloorDateHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Local(9, 10,  1), D3.TimeMonth.Floor(Local(9, 10,  6,  7)));
    }

    // it("timeMonth.round(date) returns months")
    [Fact]
    public void TimeMonthRoundDateReturnsMonths()
    {
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Round(Local(2010, 11, 16, 12)));
        Assert.Equal(Local(2010, 11,  1), D3.TimeMonth.Round(Local(2010, 11, 16, 11)));
    }

    // it("timeMonth.round(date) observes daylight saving")
    [Fact]
    public void TimeMonthRoundDateObservesDaylightSaving()
    {
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Round(Utc(2011,  2, 13,  7)));
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Round(Utc(2011,  2, 13,  8)));
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Round(Utc(2011,  2, 13,  9)));
        Assert.Equal(Local(2011,  2,  1), D3.TimeMonth.Round(Utc(2011,  2, 13, 20)));
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Round(Utc(2011, 10,  6,  7)));
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Round(Utc(2011, 10,  6,  8)));
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Round(Utc(2011, 10,  6,  9)));
        Assert.Equal(Local(2011, 10,  1), D3.TimeMonth.Round(Utc(2011, 10,  6, 20)));
    }

    // it("timeMonth.round(date) handles midnight for leap years")
    [Fact]
    public void TimeMonthRoundDateHandlesMidnightForLeapYears()
    {
        Assert.Equal(Local(2012,  2,  1), D3.TimeMonth.Round(Utc(2012,  2,  1,  0)));
        Assert.Equal(Local(2012,  2,  1), D3.TimeMonth.Round(Utc(2012,  2,  1,  0)));
    }

    // it("timeMonth.ceil(date) returns months")
    [Fact]
    public void TimeMonthCeilDateReturnsMonths_2()
    {
        Assert.Equal(Local(2010, 11,  1), D3.TimeMonth.Ceil(Local(2010, 10, 30, 23)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeMonth.Ceil(Local(2010, 11,  1,  1)));
        Assert.Equal(Local(2011, 1, 1), D3.TimeMonth.Ceil(Local(2011, 1, 1)));
        Assert.Equal(Local(2011, 2, 1), D3.TimeMonth.Ceil(Local(2011, 2, 1)));
        Assert.Equal(Local(2011, 3, 1), D3.TimeMonth.Ceil(Local(2011, 3, 1)));
    }

    // it("timeMonth.ceil(date) observes daylight saving")
    [Fact]
    public void TimeMonthCeilDateObservesDaylightSaving()
    {
        Assert.Equal(Local(2011,  3,  1), D3.TimeMonth.Ceil(Utc(2011,  2, 13,  7)));
        Assert.Equal(Local(2011,  3,  1), D3.TimeMonth.Ceil(Utc(2011,  2, 13,  8)));
        Assert.Equal(Local(2011,  3,  1), D3.TimeMonth.Ceil(Utc(2011,  2, 13,  9)));
        Assert.Equal(Local(2011,  3,  1), D3.TimeMonth.Ceil(Utc(2011,  2, 13, 10)));
        Assert.Equal(Local(2011, 11,  1), D3.TimeMonth.Ceil(Utc(2011, 10,  6,  7)));
        Assert.Equal(Local(2011, 11,  1), D3.TimeMonth.Ceil(Utc(2011, 10,  6,  8)));
        Assert.Equal(Local(2011, 11,  1), D3.TimeMonth.Ceil(Utc(2011, 10,  6,  9)));
        Assert.Equal(Local(2011, 11,  1), D3.TimeMonth.Ceil(Utc(2011, 10,  6, 10)));
    }

    // it("timeMonth.ceil(date) handles midnight for leap years")
    [Fact]
    public void TimeMonthCeilDateHandlesMidnightForLeapYears()
    {
        Assert.Equal(Local(2012,  2,  1), D3.TimeMonth.Ceil(Utc(2012,  2,  1,  0)));
        Assert.Equal(Local(2012,  2,  1), D3.TimeMonth.Ceil(Utc(2012,  2,  1,  0)));
    }

    // it("timeMonth.offset(date) is an alias for timeMonth.offset(date, 1)")
    [Fact]
    public void TimeMonthOffsetDateIsAnAliasForTimeMonthOffsetDate1()
    {
        Assert.Equal(Local(2011,  0, 31, 23, 59, 59, 999), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 59, 999)));
    }

    // it("timeMonth.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void TimeMonthOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeMonth.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeMonth.offset(date, step) does not round the passed-in date")
    [Fact]
    public void TimeMonthOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011,  0, 31, 23, 59, 59, 999), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2010,  9, 31, 23, 59, 59, 456), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeMonth.offset(date, step) allows step to be negative")
    [Fact]
    public void TimeMonthOffsetDateStepAllowsStepToBeNegative()
    {
        Assert.Equal(Local(2010, 10, 31), D3.TimeMonth.Offset(Local(2010, 11, 31), -1));
        Assert.Equal(Local(2010, 10,  1), D3.TimeMonth.Offset(Local(2011,  0,  1), -2));
        Assert.Equal(Local(2010, 11,  1), D3.TimeMonth.Offset(Local(2011,  0,  1), -1));
    }

    // it("timeMonth.offset(date, step) allows step to be positive")
    [Fact]
    public void TimeMonthOffsetDateStepAllowsStepToBePositive()
    {
        Assert.Equal(Local(2011,  0, 31), D3.TimeMonth.Offset(Local(2010, 11, 31), +1));
        Assert.Equal(Local(2011,  1, 30), D3.TimeMonth.Offset(Local(2010, 11, 30), +2));
        Assert.Equal(Local(2011,  0, 30), D3.TimeMonth.Offset(Local(2010, 11, 30), +1));
    }

    // it("timeMonth.offset(date, step) allows step to be zero")
    [Fact]
    public void TimeMonthOffsetDateStepAllowsStepToBeZero()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeMonth.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeMonth.range(start, stop) returns months between start (inclusive) and stop (exclusive)")
    [Fact]
    public void TimeMonthRangeStartStopReturnsMonthsBetweenStartInclusiveAndStopExclusive()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 11,  1),
            Local(2012,  0,  1),
            Local(2012,  1,  1),
            Local(2012,  2,  1),
            Local(2012,  3,  1),
            Local(2012,  4,  1)
        }, D3.TimeMonth.Range(Local(2011, 11,  1), Local(2012,  5,  1)));
    }

    // it("timeMonth.range(start, stop) returns months")
    [Fact]
    public void TimeMonthRangeStartStopReturnsMonths()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 11,  1),
            Local(2012,  0,  1),
            Local(2012,  1,  1),
            Local(2012,  2,  1),
            Local(2012,  3,  1),
            Local(2012,  4,  1)
        }, D3.TimeMonth.Range(Local(2011, 10,  4,  2), Local(2012,  4, 10, 13)));
    }

    // it("timeMonth.range(start, stop) coerces start and stop to dates")
    [Fact]
    public void TimeMonthRangeStartStopCoercesStartAndStopToDates()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 11,  1),
            Local(2012,  0,  1),
            Local(2012,  1,  1)
        }, D3.TimeMonth.Range(LocalJs(2011, 10,  4).GetTime(), LocalJs(2012,  1,  7).GetTime()).ConvertAll(d => d.ToDateTime())); // numbers, as JS +date
    }

    // it("timeMonth.range(start, stop) returns the empty array for invalid dates")
    [Fact]
    public void TimeMonthRangeStartStopReturnsTheEmptyArrayForInvalidDates()
    {
        Assert.Empty(D3.TimeMonth.Range(new JsDate(double.NaN), double.PositiveInfinity));
    }

    // it("timeMonth.range(start, stop) returns the empty array if start >= stop")
    [Fact]
    public void TimeMonthRangeStartStopReturnsTheEmptyArrayIfStartStop()
    {
        Assert.Empty(D3.TimeMonth.Range(Local(2011, 11, 10), Local(2011, 10,  4)));
        Assert.Empty(D3.TimeMonth.Range(Local(2011, 10,  1), Local(2011, 10,  1)));
    }

    // it("timeMonth.range(start, stop) returns months")
    [Fact]
    public void TimeMonthRangeStartStopReturnsMonths_2()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2010, 11, 1),
            Local(2011, 0, 1),
            Local(2011, 1, 1)
        }, D3.TimeMonth.Range(Local(2010, 10, 31), Local(2011, 2, 1)));
    }

    // it("timeMonth.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void TimeMonthRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Local(2010, 11, 1), D3.TimeMonth.Range(Local(2010, 10, 31), Local(2011, 2, 1))[0]);
    }

    // it("timeMonth.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void TimeMonthRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Local(2011, 1, 1), D3.TimeMonth.Range(Local(2010, 10, 31), Local(2011, 2, 1))[2]);
    }

    // it("timeMonth.range(start, stop) can skip months")
    [Fact]
    public void TimeMonthRangeStartStopCanSkipMonths()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 1, 1),
            Local(2011, 4, 1),
            Local(2011, 7, 1),
            Local(2011, 10, 1)
        }, D3.TimeMonth.Range(Local(2011, 1, 1), Local(2012, 1, 1), 3));
    }

    // it("timeMonth.range(start, stop) observes start of daylight savings time")
    [Fact]
    public void TimeMonthRangeStartStopObservesStartOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1),
            Local(2011, 1, 1),
            Local(2011, 2, 1),
            Local(2011, 3, 1)
        }, D3.TimeMonth.Range(Local(2011, 0, 1), Local(2011, 4, 1)));
    }

    // it("timeMonth.range(start, stop) observes end of daylight savings time")
    [Fact]
    public void TimeMonthRangeStartStopObservesEndOfDaylightSavingsTime()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 9, 1),
            Local(2011, 10, 1),
            Local(2011, 11, 1),
            Local(2012, 0, 1)
        }, D3.TimeMonth.Range(Local(2011, 9, 1), Local(2012, 1, 1)));
    }

    // it("timeMonth.count(start, end) counts months after start (exclusive) and before end (inclusive)")
    [Fact]
    public void TimeMonthCountStartEndCountsMonthsAfterStartExclusiveAndBeforeEndInclusive()
    {
        Assert.Equal(4, D3.TimeMonth.Count(Local(2011,  0,  1), Local(2011,  4,  1)));
        Assert.Equal(3, D3.TimeMonth.Count(Local(2011,  0,  1), Local(2011,  3, 30)));
        Assert.Equal(4, D3.TimeMonth.Count(Local(2010, 11, 31), Local(2011,  3, 30)));
        Assert.Equal(5, D3.TimeMonth.Count(Local(2010, 11, 31), Local(2011,  4,  1)));
        Assert.Equal(29, D3.TimeMonth.Count(Local(2009, 11, 31), Local(2012,  4,  1)));
        Assert.Equal(-29, D3.TimeMonth.Count(Local(2012,  4,  1), Local(2009, 11, 31)));
    }

    // it("timeMonth.every(step) returns every stepth month, starting with the first month of the year")
    [Fact]
    public void TimeMonthEveryStepReturnsEveryStepthMonthStartingWithTheFirstMonthOfTheYear()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2009, 0, 1),
            Local(2009, 3, 1),
            Local(2009, 6, 1),
            Local(2009, 9, 1),
            Local(2010, 0, 1),
            Local(2010, 3, 1),
            Local(2010, 6, 1)
        }, D3.TimeMonth.Every(3)!.Range(Local(2008, 11, 3), Local(2010, 6, 5)));
    }
}
