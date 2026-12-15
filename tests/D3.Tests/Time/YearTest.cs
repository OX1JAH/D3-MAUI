// Port of d3-time/test/year-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeYearTest
{
    // it("timeYear.floor(date) returns years")
    [Fact]
    public void TimeYearFloorDateReturnsYears()
    {
        Assert.Equal(Local(2010,  0,  1), D3.TimeYear.Floor(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeYear.Floor(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeYear.Floor(Local(2011,  0,  1,  0,  0,  1)));
    }

    // it("timeYear.floor(date) does not modify the specified date")
    [Fact]
    public void TimeYearFloorDateDoesNotModifyTheSpecifiedDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59);
        Assert.Equal(Local(2010,  0,  1), D3.TimeYear.Floor(d));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59), d);
    }

    // it("timeYear.floor(date) correctly handles years in the first century")
    [Fact]
    public void TimeYearFloorDateCorrectlyHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Local(9,  0,  1), D3.TimeYear.Floor(Local(9, 10,  6,  7)));
    }

    // it("timeYear.ceil(date) returns years")
    [Fact]
    public void TimeYearCeilDateReturnsYears()
    {
        Assert.Equal(Local(2011,  0,  1), D3.TimeYear.Ceil(Local(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeYear.Ceil(Local(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2012,  0,  1), D3.TimeYear.Ceil(Local(2011,  0,  1,  0,  0,  1)));
    }

    // it("timeYear.offset(date, count) does not modify the passed-in date")
    [Fact]
    public void TimeYearOffsetDateCountDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeYear.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeYear.offset(date, count) does not round the passed-in-date")
    [Fact]
    public void TimeYearOffsetDateCountDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2011, 11, 31, 23, 59, 59, 999), D3.TimeYear.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2008, 11, 31, 23, 59, 59, 456), D3.TimeYear.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeYear.offset(date, count) allows negative offsets")
    [Fact]
    public void TimeYearOffsetDateCountAllowsNegativeOffsets()
    {
        Assert.Equal(Local(2009, 11,  1), D3.TimeYear.Offset(Local(2010, 11,  1), -1));
        Assert.Equal(Local(2009,  0,  1), D3.TimeYear.Offset(Local(2011,  0,  1), -2));
        Assert.Equal(Local(2010,  0,  1), D3.TimeYear.Offset(Local(2011,  0,  1), -1));
    }

    // it("timeYear.offset(date, count) allows positive offsets")
    [Fact]
    public void TimeYearOffsetDateCountAllowsPositiveOffsets()
    {
        Assert.Equal(Local(2010, 11,  1), D3.TimeYear.Offset(Local(2009, 11,  1), +1));
        Assert.Equal(Local(2011,  0,  1), D3.TimeYear.Offset(Local(2009,  0,  1), +2));
        Assert.Equal(Local(2011,  0,  1), D3.TimeYear.Offset(Local(2010,  0,  1), +1));
    }

    // it("timeYear.offset(date, count) allows zero offset")
    [Fact]
    public void TimeYearOffsetDateCountAllowsZeroOffset()
    {
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), D3.TimeYear.Offset(Local(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Local(2010, 11, 31, 23, 59, 58,   0), D3.TimeYear.Offset(Local(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("timeYear.every(step) returns every stepth year, starting with year zero")
    [Fact]
    public void TimeYearEveryStepReturnsEveryStepthYearStartingWithYearZero()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2010),
            Local(2015),
            Local(2020)
        }, D3.TimeYear.Every(5)!.Range(Local(2008), Local(2023)));
    }

    // it("timeYear.range(start, stop) returns years")
    [Fact]
    public void TimeYearRangeStartStopReturnsYears()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2010, 0, 1),
            Local(2011, 0, 1),
            Local(2012, 0, 1)
        }, D3.TimeYear.Range(Local(2010, 0, 1), Local(2013, 0, 1)));
    }

    // it("timeYear.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void TimeYearRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Local(2010, 0, 1), D3.TimeYear.Range(Local(2010, 0, 1), Local(2013, 0, 1))[0]);
    }

    // it("timeYear.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void TimeYearRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Local(2012, 0, 1), D3.TimeYear.Range(Local(2010, 0, 1), Local(2013, 0, 1))[2]);
    }

    // it("timeYear.range(start, stop, step) can skip years")
    [Fact]
    public void TimeYearRangeStartStopStepCanSkipYears()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2009, 0, 1),
            Local(2014, 0, 1),
            Local(2019, 0, 1),
            Local(2024, 0, 1)
        }, D3.TimeYear.Range(Local(2009, 0, 1), Local(2029, 0, 1), 5));
    }
}
