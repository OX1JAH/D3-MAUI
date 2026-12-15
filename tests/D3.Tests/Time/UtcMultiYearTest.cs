// Port of d3-time/test/utcMultiYear-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcMultiYearTest
{
    // it("utcYear.every(n).floor(date) returns integer multiples of n years")
    [Fact]
    public void UtcYearEveryNFloorDateReturnsIntegerMultiplesOfNYears()
    {
        Assert.Equal(Utc(2000,  0,  1), D3.UtcYear.Every(10)!.Floor(Utc(2009, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2010,  0,  1), D3.UtcYear.Every(10)!.Floor(Utc(2010,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2010,  0,  1), D3.UtcYear.Every(10)!.Floor(Utc(2010,  0,  1,  0,  0,  1)));
    }

    // it("utcYear.every(n).ceil(date) returns integer multiples of n years")
    [Fact]
    public void UtcYearEveryNCeilDateReturnsIntegerMultiplesOfNYears()
    {
        Assert.Equal(Utc(2000,  0,  1), D3.UtcYear.Every(100)!.Ceil(Utc(1999, 11, 31, 23, 59, 59)));
        Assert.Equal(Utc(2000,  0,  1), D3.UtcYear.Every(100)!.Ceil(Utc(2000,  0,  1,  0,  0,  0)));
        Assert.Equal(Utc(2100,  0,  1), D3.UtcYear.Every(100)!.Ceil(Utc(2000,  0,  1,  0,  0,  1)));
    }

    // it("utcYear.every(n).offset(date, count) does not modify the passed-in date")
    [Fact]
    public void UtcYearEveryNOffsetDateCountDoesNotModifyThePassedInDate()
    {
        var d = Utc(2010, 11, 31, 23, 59, 59, 999);
        D3.UtcYear.Every(5)!.Offset(d, +1);
        Assert.Equal(Utc(2010, 11, 31, 23, 59, 59, 999), d);
    }

    // it("utcYear.every(n).offset(date, count) does not round the passed-in-date")
    [Fact]
    public void UtcYearEveryNOffsetDateCountDoesNotRoundThePassedInDate()
    {
        Assert.Equal(Utc(2015, 11, 31, 23, 59, 59, 999), D3.UtcYear.Every(5)!.Offset(Utc(2010, 11, 31, 23, 59, 59, 999), +1));
        Assert.Equal(Utc(2000, 11, 31, 23, 59, 59, 456), D3.UtcYear.Every(5)!.Offset(Utc(2010, 11, 31, 23, 59, 59, 456), -2));
    }

    // it("utcYear.every(n) does not define interval.count or interval.every")
    [Fact]
    public void UtcYearEveryNDoesNotDefineIntervalCountOrIntervalEvery()
    {
        var decade = D3.UtcYear.Every(10)!;
        // JS: decade.count and decade.every are undefined. In C# Every on a year interval returns a plain
        // TimeInterval (not a CountableTimeInterval), which has neither member.
        Assert.IsNotType<CountableTimeInterval>(decade);
        Assert.Null(decade.GetType().GetMethod("Count"));
        Assert.Null(decade.GetType().GetMethod("Every"));
    }

    // it("utcYear.every(n).range(start, stop) returns multiples of n years")
    [Fact]
    public void UtcYearEveryNRangeStartStopReturnsMultiplesOfNYears()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2010, 0, 1),
            Utc(2020, 0, 1),
            Utc(2030, 0, 1)
        }, D3.UtcYear.Every(10)!.Range(Utc(2010, 0, 1), Utc(2031, 0, 1)));
    }
}
