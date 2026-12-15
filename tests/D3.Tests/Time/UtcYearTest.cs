// Port of d3-time/test/utcYear-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcYearTest
{
    // it("utcYear.floor(date) returns years")
    [Fact]
    public void UtcYearFloorDateReturnsYears()
    {
        Assert.Equal(Utc(2010,  0,  1), D3.UtcYear.Floor(Utc(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcYear.Floor(Utc(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcYear.Floor(Utc(2011,  0,  1,  0,  0,  1)));
    }

    // it("utcYear.floor(date) does not modify the specified date")
    [Fact]
    public void UtcYearFloorDateDoesNotModifyTheSpecifiedDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59);
        Assert.Equal(Utc(2010,  0,  1), D3.UtcYear.Floor(d));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59), d);
    }

    // it("utcYear.floor(date) correctly handles years in the first century")
    [Fact]
    public void UtcYearFloorDateCorrectlyHandlesYearsInTheFirstCentury()
    {
        Assert.Equal(Utc(9,  0,  1), D3.UtcYear.Floor(Utc(9, 10,  6,  7)));
    }

    // it("utcYear.ceil(date) returns years")
    [Fact]
    public void UtcYearCeilDateReturnsYears()
    {
        Assert.Equal(Utc(2011,  0,  1), D3.UtcYear.Ceil(Utc(2010, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcYear.Ceil(Utc(2011,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2012,  0,  1), D3.UtcYear.Ceil(Utc(2011,  0,  1,  0,  0,  1)));
    }

    // it("utcYear.offset(date, count) does not modify the passed-in date")
    [Fact]
    public void UtcYearOffsetDateCountDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcYear.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcYear.offset(date, count) does not round the passed-in-date")
    [Fact]
    public void UtcYearOffsetDateCountDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2011, 11, 31, 23, 59, 59, 999), D3.UtcYear.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2008, 11, 31, 23, 59, 59, 456), D3.UtcYear.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcYear.offset(date, count) allows negative offsets")
    [Fact]
    public void UtcYearOffsetDateCountAllowsNegativeOffsets()
    {
        Assert.Equal(Utc(2009, 11,  1), D3.UtcYear.Offset(Utc(2010, 11,  1), -1));
        Assert.Equal(Utc(2009,  0,  1), D3.UtcYear.Offset(Utc(2011,  0,  1), -2));
        Assert.Equal(Utc(2010,  0,  1), D3.UtcYear.Offset(Utc(2011,  0,  1), -1));
    }

    // it("utcYear.offset(date, count) allows positive offsets")
    [Fact]
    public void UtcYearOffsetDateCountAllowsPositiveOffsets()
    {
        Assert.Equal(Utc(2010, 11,  1), D3.UtcYear.Offset(Utc(2009, 11,  1), +1));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcYear.Offset(Utc(2009,  0,  1), +2));
        Assert.Equal(Utc(2011,  0,  1), D3.UtcYear.Offset(Utc(2010,  0,  1), +1));
    }

    // it("utcYear.offset(date, count) allows zero offset")
    [Fact]
    public void UtcYearOffsetDateCountAllowsZeroOffset()
    {
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), D3.UtcYear.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), 0));
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 58,   0), D3.UtcYear.Offset(Utc(2010, 11, 31, 23, 59, 58,   0), 0));
    }

    // it("utcYear.every(step) returns every stepth year, starting with year zero")
    [Fact]
    public void UtcYearEveryStepReturnsEveryStepthYearStartingWithYearZero()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2010),
            Utc(2015),
            Utc(2020)
        }, D3.UtcYear.Every(5)!.Range(Utc(2008), Utc(2023)));
    }

    // it("utcYear.range(start, stop) returns years")
    [Fact]
    public void UtcYearRangeStartStopReturnsYears()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2010, 0, 1),
            Utc(2011, 0, 1),
            Utc(2012, 0, 1)
        }, D3.UtcYear.Range(Utc(2010, 0, 1), Utc(2013, 0, 1)));
    }

    // it("utcYear.range(start, stop) has an inclusive lower bound")
    [Fact]
    public void UtcYearRangeStartStopHasAnInclusiveLowerBound()
    {
        Assert.Equal(Utc(2010, 0, 1), D3.UtcYear.Range(Utc(2010, 0, 1), Utc(2013, 0, 1))[0]);
    }

    // it("utcYear.range(start, stop) has an exclusive upper bound")
    [Fact]
    public void UtcYearRangeStartStopHasAnExclusiveUpperBound()
    {
        Assert.Equal(Utc(2012, 0, 1), D3.UtcYear.Range(Utc(2010, 0, 1), Utc(2013, 0, 1))[2]);
    }

    // it("utcYear.range(start, stop, step) can skip years")
    [Fact]
    public void UtcYearRangeStartStopStepCanSkipYears()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2009, 0, 1),
            Utc(2014, 0, 1),
            Utc(2019, 0, 1),
            Utc(2024, 0, 1)
        }, D3.UtcYear.Range(Utc(2009, 0, 1), Utc(2029, 0, 1), 5));
    }
}
