// Port of d3-time/test/multiYear-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeMultiYearTest
{
    // it("timeYear.every(n).floor(date) returns integer multiples of n years")
    [Fact]
    public void TimeYearEveryNFloorDateReturnsIntegerMultiplesOfNYears()
    {
        Assert.Equal(Local(2000,  0,  1), D3.TimeYear.Every(10)!.Floor(Local(2009, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2010,  0,  1), D3.TimeYear.Every(10)!.Floor(Local(2010,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2010,  0,  1), D3.TimeYear.Every(10)!.Floor(Local(2010,  0,  1,  0,  0,  1)));
    }

    // it("timeYear.every(n).ceil(date) returns integer multiples of n years")
    [Fact]
    public void TimeYearEveryNCeilDateReturnsIntegerMultiplesOfNYears()
    {
        Assert.Equal(Local(2000,  0,  1), D3.TimeYear.Every(100)!.Ceil(Local(1999, 11, 31, 23, 59, 59)));
        Assert.Equal(Local(2000,  0,  1), D3.TimeYear.Every(100)!.Ceil(Local(2000,  0,  1,  0,  0,  0)));
        Assert.Equal(Local(2100,  0,  1), D3.TimeYear.Every(100)!.Ceil(Local(2000,  0,  1,  0,  0,  1)));
    }

    // it("timeYear.every(n).offset(date, count) does not modify the passed-in date")
    [Fact]
    public void TimeYearEveryNOffsetDateCountDoesNotModifyThePassedInDate()
    {
        var d = Local(2010, 11, 31, 23, 59, 59, 999);
        D3.TimeYear.Every(5)!.Offset(d, +1);
        Assert.Equal(Local(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("timeYear.every(n).offset(date, count) does not round the passed-in-date")
    [Fact]
    public void TimeYearEveryNOffsetDateCountDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Local(2015, 11, 31, 23, 59, 59, 999), D3.TimeYear.Every(5)!.Offset(Local(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Local(2000, 11, 31, 23, 59, 59, 456), D3.TimeYear.Every(5)!.Offset(Local(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("timeYear.every(n) does not define interval.count or interval.every")
    [Fact]
    public void TimeYearEveryNDoesNotDefineIntervalCountOrIntervalEvery()
    {
        var decade = D3.TimeYear.Every(10)!;
        // JS: decade.count and decade.every are undefined. In C# Every on a year interval returns a plain
        // TimeInterval (not a CountableTimeInterval), which has neither member.
        Assert.IsNotType<CountableTimeInterval>(decade);
        Assert.Null(decade.GetType().GetMethod("Count"));
        Assert.Null(decade.GetType().GetMethod("Every"));
    }

    // it("timeYear.every(n).range(start, stop) returns multiples of n years")
    [Fact]
    public void TimeYearEveryNRangeStartStopReturnsMultiplesOfNYears()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2010, 0, 1),
            Local(2020, 0, 1),
            Local(2030, 0, 1)
        }, D3.TimeYear.Every(10)!.Range(Local(2010, 0, 1), Local(2031, 0, 1)));
    }
}
