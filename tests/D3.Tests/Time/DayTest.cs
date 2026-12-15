// Port of d3-time/test/day-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeDayTest
{
    // it("timeDays in an alias for timeDay.range")
    [Fact]
    public void TimeDaysInAnAliasForTimeDayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.TimeDays, D3.TimeDay);
    }

    // it("timeDay() is equivalent to timeDay.floor(new Date)")
    [Fact]
    public void TimeDayIsEquivalentToTimeDayFloorNewDate()
    {
        var t = new JsDate();
        Assert.Equal(D3.TimeDay.Floor(t).ToDateTime(), D3.TimeDay.Invoke());
    }

    // it("timeDay(date) is equivalent to timeDay.floor(date)")
    [Fact]
    public void TimeDayDateIsEquivalentToTimeDayFloorDate()
    {
        var t = new JsDate();
        Assert.Equal(D3.TimeDay.Floor(t).GetTime(), D3.TimeDay.Invoke(t).GetTime());
    }

    // it("timeDay.floor(date) returns days")
    [Fact]
    public void TimeDayFloorDateReturnsDays()
    {
        Assert.Equal(Local(2010, 11, 31), D3.TimeDay.Floor(Local(2010, 11, 31, 23)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeDay.Floor(Local(2011,  0,  1,  0)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeDay.Floor(Local(2011,  0,  1,  1)));
    }

    // it("timeDay.floor(date) observes daylight saving")
    [Fact]
    public void TimeDayFloorDateObservesDaylightSaving()
    {
        Assert.Equal(Local(2011,  2, 12), D3.TimeDay.Floor(Utc(2011,  2, 13,  7)));
        Assert.Equal(Local(2011,  2, 13), D3.TimeDay.Floor(Utc(2011,  2, 13,  8)));
        Assert.Equal(Local(2011,  2, 13), D3.TimeDay.Floor(Utc(2011,  2, 13,  9)));
        Assert.Equal(Local(2011,  2, 13), D3.TimeDay.Floor(Utc(2011,  2, 13, 10)));
        Assert.Equal(Local(2011, 10,  6), D3.TimeDay.Floor(Utc(2011, 10,  6,  7)));
        Assert.Equal(Local(2011, 10,  6), D3.TimeDay.Floor(Utc(2011, 10,  6,  8)));
        Assert.Equal(Local(2011, 10,  6), D3.TimeDay.Floor(Utc(2011, 10,  6,  9)));
        Assert.Equal(Local(2011, 10,  6), D3.TimeDay.Floor(Utc(2011, 10,  6, 10)));
    }

    // it("timeDay.floor(date) handles years in the first century")
    [Fact]
    public void TimeDayFloorDateHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Local(9, 10,  6), D3.TimeDay.Floor(Local(9, 10,  6,  7)));
    }

    // it("timeDay.round(date) returns days")
    [Fact]
    public void TimeDayRoundDateReturnsDays()
    {
        Assert.Equal(Local(2010, 11, 31), D3.TimeDay.Round(Local(2010, 11, 30, 13)));
        Assert.Equal(Local(2010, 11, 30), D3.TimeDay.Round(Local(2010, 11, 30, 11)));
    }

    // it("timeDay.round(date) observes daylight saving")
    [Fact]
    public void TimeDayRoundDateObservesDaylightSaving()
    {
        Assert.Equal(Local(2011,  2, 13), D3.TimeDay.Round(Utc(2011,  2, 13,  7)));
        Assert.Equal(Local(2011,  2, 13), D3.TimeDay.Round(Utc(2011,  2, 13,  8)));
        Assert.Equal(Local(2011,  2, 13), D3.TimeDay.Round(Utc(2011,  2, 13,  9)));
        Assert.Equal(Local(2011,  2, 14), D3.TimeDay.Round(Utc(2011,  2, 13, 20)));
        Assert.Equal(Local(2011, 10,  6), D3.TimeDay.Round(Utc(2011, 10,  6,  7)));
        Assert.Equal(Local(2011, 10,  6), D3.TimeDay.Round(Utc(2011, 10,  6,  8)));
        Assert.Equal(Local(2011, 10,  6), D3.TimeDay.Round(Utc(2011, 10,  6,  9)));
        Assert.Equal(Local(2011, 10,  7), D3.TimeDay.Round(Utc(2011, 10,  6, 20)));
    }

    // it("timeDay.round(date) handles midnight in leap years")
    [Fact]
    public void TimeDayRoundDateHandlesMidnightInLeapYears()
    {
        Assert.Equal(Local(2012,  2,  1), D3.TimeDay.Round(Utc(2012,  2,  1,  0)));
        Assert.Equal(Local(2012,  2,  1), D3.TimeDay.Round(Utc(2012,  2,  1,  0)));
    }

    // it("timeDay.ceil(date) returns days")
    [Fact]
    public void TimeDayCeilDateReturnsDays()
    {
        Assert.Equal(Local(2010, 11, 31), D3.TimeDay.Ceil(Local(2010, 11, 30, 23)));
        Assert.Equal(Local(2010, 11, 31), D3.TimeDay.Ceil(Local(2010, 11, 31,  0)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeDay.Ceil(Local(2010, 11, 31,  1)));
    }

    // it("timeDay.ceil(date) observes start of daylight saving")
    [Fact]
    public void TimeDayCeilDateObservesStartOfDaylightSaving()
    {
        Assert.Equal(Local(2011,  2, 13), D3.TimeDay.Ceil(Utc(2011,  2, 13,  7)));
        Assert.Equal(Local(2011,  2, 13), D3.TimeDay.Ceil(Utc(2011,  2, 13,  8)));
        Assert.Equal(Local(2011,  2, 14), D3.TimeDay.Ceil(Utc(2011,  2, 13,  9)));
        Assert.Equal(Local(2011,  2, 14), D3.TimeDay.Ceil(Utc(2011,  2, 13, 10)));
    }

    // it("timeDay.ceil(date) observes end of daylight saving")
    [Fact]
    public void TimeDayCeilDateObservesEndOfDaylightSaving()
    {
        Assert.Equal(Local(2011, 10,  6), D3.TimeDay.Ceil(Utc(2011, 10,  6,  7)));
        Assert.Equal(Local(2011, 10,  7), D3.TimeDay.Ceil(Utc(2011, 10,  6,  8)));
        Assert.Equal(Local(2011, 10,  7), D3.TimeDay.Ceil(Utc(2011, 10,  6,  9)));
        Assert.Equal(Local(2011, 10,  7), D3.TimeDay.Ceil(Utc(2011, 10,  6, 10)));
    }

    // it("timeDay.ceil(date) handles midnight for leap years")
    [Fact]
    public void TimeDayCeilDateHandlesMidnightForLeapYears()
    {
        Assert.Equal(Local(2012,  2,  1), D3.TimeDay.Ceil(Utc(2012,  2,  1,  0)));
        Assert.Equal(Local(2012,  2,  1), D3.TimeDay.Ceil(Utc(2012,  2,  1,  0)));
    }

    // it("timeDay.offset(date) is an alias for timeDay.offset(date, 1)")
    [Fact]
    public void TimeDayOffsetDateIsAnAliasForTimeDayOffsetDate1()
    {
        Assert.Equal(Local(2011,  0,  1, 23, 59, 59, 999), D3.TimeDay.Offset(Local(2010, 11, 31, 23, 59, 59, 999)));
    }

    // it("timeDay.offset(date, step) does not modify the passed-in date")
    [Fact]
    public void TimeDayOffsetDateStepDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeDay.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeDay.offset(date, step) does not round the passed-in date")
    [Fact]
    public void TimeDayOffsetDateStepDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011,  0,  1, 23, 59, 59, 999), D3.TimeDay.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2010, 11, 29, 23, 59, 59, 456), D3.TimeDay.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeDay.offset(date, step) allows step to be negative")
    [Fact]
    public void TimeDayOffsetDateStepAllowsStepToBeNegative()
    {
        Assert.Equal(Local(2010, 11, 30), D3.TimeDay.Offset(Local(2010, 11, 31), -1));
        Assert.Equal(Local(2010, 11, 30), D3.TimeDay.Offset(Local(2011,  0,  1), -2));
        Assert.Equal(Local(2010, 11, 31), D3.TimeDay.Offset(Local(2011,  0,  1), -1));
    }

    // it("timeDay.offset(date, step) allows step to be positive")
    [Fact]
    public void TimeDayOffsetDateStepAllowsStepToBePositive()
    {
        Assert.Equal(Local(2011,  0,  1), D3.TimeDay.Offset(Local(2010, 11, 31), +1));
        Assert.Equal(Local(2011,  0,  1), D3.TimeDay.Offset(Local(2010, 11, 30), +2));
        Assert.Equal(Local(2010, 11, 31), D3.TimeDay.Offset(Local(2010, 11, 30), +1));
    }

    // it("timeDay.offset(date, step) allows step to be zero")
    [Fact]
    public void TimeDayOffsetDateStepAllowsStepToBeZero()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeDay.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeDay.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeDay.range(start, stop) returns days between start (inclusive) and stop (exclusive)")
    [Fact]
    public void TimeDayRangeStartStopReturnsDaysBetweenStartInclusiveAndStopExclusive()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 10,  4),
            Local(2011, 10,  5),
            Local(2011, 10,  6),
            Local(2011, 10,  7),
            Local(2011, 10,  8),
            Local(2011, 10,  9)
        }, D3.TimeDay.Range(Local(2011, 10,  4), Local(2011, 10, 10)));
    }

    // it("timeDay.range(start, stop) returns days")
    [Fact]
    public void TimeDayRangeStartStopReturnsDays()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 10,  5),
            Local(2011, 10,  6),
            Local(2011, 10,  7),
            Local(2011, 10,  8),
            Local(2011, 10,  9),
            Local(2011, 10, 10)
        }, D3.TimeDay.Range(Local(2011, 10,  4,  2), Local(2011, 10, 10, 13)));
    }

    // it("timeDay.range(start, stop) coerces start and stop to dates")
    [Fact]
    public void TimeDayRangeStartStopCoercesStartAndStopToDates()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 10,  4),
            Local(2011, 10,  5),
            Local(2011, 10,  6)
        }, D3.TimeDay.Range(LocalJs(2011, 10,  4).GetTime(), LocalJs(2011, 10,  7).GetTime()).ConvertAll(d => d.ToDateTime())); // numbers, as JS +date
    }

    // it("timeDay.range(start, stop) returns the empty array for invalid dates")
    [Fact]
    public void TimeDayRangeStartStopReturnsTheEmptyArrayForInvalidDates()
    {
        Assert.Empty(D3.TimeDay.Range(new JsDate(double.NaN), double.PositiveInfinity));
    }

    // it("timeDay.range(start, stop) returns the empty array if start >= stop")
    [Fact]
    public void TimeDayRangeStartStopReturnsTheEmptyArrayIfStartStop()
    {
        Assert.Empty(D3.TimeDay.Range(Local(2011, 10, 10), Local(2011, 10,  4)));
        Assert.Empty(D3.TimeDay.Range(Local(2011, 10, 10), Local(2011, 10, 10)));
    }

    // it("timeDay.range(start, stop, step) returns every step day")
    [Fact]
    public void TimeDayRangeStartStopStepReturnsEveryStepDay()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 10,  5),
            Local(2011, 10,  8),
            Local(2011, 10, 11),
            Local(2011, 10, 14)
        }, D3.TimeDay.Range(Local(2011, 10,  4,  2), Local(2011, 10, 14, 13), 3));
    }

    // it("timeDay.range(start, stop, step) returns the empty array if step is zero, negative or double.NaN")
    [Fact]
    public void TimeDayRangeStartStopStepReturnsTheEmptyArrayIfStepIsZeroNegativeOrNaN()
    {
        Assert.Empty(D3.TimeDay.Range(Local(2011,  0,  1,  0), Local(2011,  4,  9,  0), 0));
        Assert.Empty(D3.TimeDay.Range(Local(2011,  0,  1,  0), Local(2011,  4,  9,  0), -1));
        Assert.Empty(D3.TimeDay.Range(Local(2011,  0,  1,  0), Local(2011,  4,  9,  0), 0.5));
        Assert.Empty(D3.TimeDay.Range(Local(2011,  0,  1,  0), Local(2011,  4,  9,  0), double.NaN));
    }

    // it("timeDay.count(start, end) counts days after start (exclusive) and before end (inclusive)")
    [Fact]
    public void TimeDayCountStartEndCountsDaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        Assert.Equal(128, D3.TimeDay.Count(Local(2011,  0,  1,  0), Local(2011,  4,  9,  0)));
        Assert.Equal(128, D3.TimeDay.Count(Local(2011,  0,  1,  1), Local(2011,  4,  9,  0)));
        Assert.Equal(129, D3.TimeDay.Count(Local(2010, 11, 31, 23), Local(2011,  4,  9,  0)));
        Assert.Equal(127, D3.TimeDay.Count(Local(2011,  0,  1,  0), Local(2011,  4,  8, 23)));
        Assert.Equal(128, D3.TimeDay.Count(Local(2011,  0,  1,  0), Local(2011,  4,  9,  1)));
    }

    // it("timeDay.count(start, end) observes daylight saving")
    [Fact]
    public void TimeDayCountStartEndObservesDaylightSaving()
    {
        Assert.Equal(71, D3.TimeDay.Count(Local(2011,  0,  1), Local(2011,  2, 13,  1)));
        Assert.Equal(71, D3.TimeDay.Count(Local(2011,  0,  1), Local(2011,  2, 13,  3)));
        Assert.Equal(71, D3.TimeDay.Count(Local(2011,  0,  1), Local(2011,  2, 13,  4)));
        Assert.Equal(309, D3.TimeDay.Count(Local(2011,  0,  1), Local(2011, 10,  6,  0)));
        Assert.Equal(309, D3.TimeDay.Count(Local(2011,  0,  1), Local(2011, 10,  6,  1)));
        Assert.Equal(309, D3.TimeDay.Count(Local(2011,  0,  1), Local(2011, 10,  6,  2)));
    }

    // it("timeDay.count(start, stop) does not exhibit floating-point rounding error")
    [Fact]
    public void TimeDayCountStartStopDoesNotExhibitFloatingPointRoundingError()
    {
        var date = new JsDate(2011, 4, 9);
        Assert.Equal(128, D3.TimeDay.Count(D3.TimeYear.Invoke(date), date));
    }

    // it("timeDay.count(start, end) returns 364 or 365 for a full year")
    [Fact]
    public void TimeDayCountStartEndReturns364Or365ForAFullYear()
    {
        Assert.Equal(364, D3.TimeDay.Count(Local(1999,  0,  1), Local(1999, 11, 31)));
        Assert.Equal(365, D3.TimeDay.Count(Local(2000,  0,  1), Local(2000, 11, 31))); // leap year
        Assert.Equal(364, D3.TimeDay.Count(Local(2001,  0,  1), Local(2001, 11, 31)));
        Assert.Equal(364, D3.TimeDay.Count(Local(2002,  0,  1), Local(2002, 11, 31)));
        Assert.Equal(364, D3.TimeDay.Count(Local(2003,  0,  1), Local(2003, 11, 31)));
        Assert.Equal(365, D3.TimeDay.Count(Local(2004,  0,  1), Local(2004, 11, 31))); // leap year
        Assert.Equal(364, D3.TimeDay.Count(Local(2005,  0,  1), Local(2005, 11, 31)));
        Assert.Equal(364, D3.TimeDay.Count(Local(2006,  0,  1), Local(2006, 11, 31)));
        Assert.Equal(364, D3.TimeDay.Count(Local(2007,  0,  1), Local(2007, 11, 31)));
        Assert.Equal(365, D3.TimeDay.Count(Local(2008,  0,  1), Local(2008, 11, 31))); // leap year
        Assert.Equal(364, D3.TimeDay.Count(Local(2009,  0,  1), Local(2009, 11, 31)));
        Assert.Equal(364, D3.TimeDay.Count(Local(2010,  0,  1), Local(2010, 11, 31)));
        Assert.Equal(364, D3.TimeDay.Count(Local(2011,  0,  1), Local(2011, 11, 31)));
    }

    // it("timeDay.every(step) returns every stepth day, starting with the first day of the month")
    [Fact]
    public void TimeDayEveryStepReturnsEveryStepthDayStartingWithTheFirstDayOfTheMonth()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 31),
            Local(2009, 0, 1),
            Local(2009, 0, 4)
        }, D3.TimeDay.Every(3)!.Range(Local(2008, 11, 30, 0, 12), Local(2009, 0, 5, 23, 48)));
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 31),
            Local(2009, 0, 1),
            Local(2009, 0, 6)
        }, D3.TimeDay.Every(5)!.Range(Local(2008, 11, 30, 0, 12), Local(2009, 0, 6, 23, 48)));
        Assert.Equal(new DateTime[]
        {
            Local(2009, 0, 1),
            Local(2009, 0, 8)
        }, D3.TimeDay.Every(7)!.Range(Local(2008, 11, 30, 0, 12), Local(2009, 0, 8, 23, 48)));
    }
}
