// Port of d3-time/test/utcMonday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcMondayTest
{
    // it("utcMondays in an alias for utcMonday.range")
    [Fact]
    public void UtcMondaysInAnAliasForUtcMondayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.UtcMondays, D3.UtcMonday);
    }

    // it("utcMonday.floor(date) returns Mondays")
    [Fact]
    public void UtcMondayFloorDateReturnsMondays()
    {
        Assert.Equal(Utc(2010, 11, 27), D3.UtcMonday.Floor(Utc(2011,  0,  1, 23, 59, 59)));
        Assert.Equal(Utc(2010, 11, 27), D3.UtcMonday.Floor(Utc(2011,  0,  2,  0,  0,  0)));
        Assert.Equal(Utc(2010, 11, 27), D3.UtcMonday.Floor(Utc(2011,  0,  2,  0,  0,  1)));
        Assert.Equal(Utc(2010, 11, 27), D3.UtcMonday.Floor(Utc(2011,  0,  2, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  3), D3.UtcMonday.Floor(Utc(2011,  0,  3,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  3), D3.UtcMonday.Floor(Utc(2011,  0,  3,  0,  0,  1)));
    }

    // it("utcMonday.range(start, stop, step) returns every step Monday")
    [Fact]
    public void UtcMondayRangeStartStopStepReturnsEveryStepMonday()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 11,  5),
            Utc(2011, 11, 19),
            Utc(2012,  0,  2)
        }, D3.UtcMonday.Range(Utc(2011, 11,  1), Utc(2012,  0, 15), 2));
    }

    // it("utcMonday.count(start, end) counts Mondays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void UtcMondayCountStartEndCountsMondaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //     January 2014
        // Su Mo Tu We Th Fr Sa
        //           1  2  3  4
        //  5  6  7  8  9 10 11
        // 12 13 14 15 16 17 18
        // 19 20 21 22 23 24 25
        // 26 27 28 29 30 31
        Assert.Equal(0, D3.UtcMonday.Count(Utc(2014,  0,  1), Utc(2014,  0,  5)));
        Assert.Equal(1, D3.UtcMonday.Count(Utc(2014,  0,  1), Utc(2014,  0,  6)));
        Assert.Equal(1, D3.UtcMonday.Count(Utc(2014,  0,  1), Utc(2014,  0,  7)));
        Assert.Equal(2, D3.UtcMonday.Count(Utc(2014,  0,  1), Utc(2014,  0, 13)));
        
        //     January 2018
        // Su Mo Tu We Th Fr Sa
        //     1  2  3  4  5  6
        //  7  8  9 10 11 12 13
        // 14 15 16 17 18 19 20
        // 21 22 23 24 25 26 27
        // 28 29 30 31
        Assert.Equal(0, D3.UtcMonday.Count(Utc(2018,  0,  1), Utc(2018,  0,  7)));
        Assert.Equal(1, D3.UtcMonday.Count(Utc(2018,  0,  1), Utc(2018,  0,  8)));
        Assert.Equal(1, D3.UtcMonday.Count(Utc(2018,  0,  1), Utc(2018,  0,  9)));
    }

    // it("utcMonday.count(start, end) does not observe daylight saving")
    [Fact]
    public void UtcMondayCountStartEndDoesNotObserveDaylightSaving()
    {
        Assert.Equal(10, D3.UtcMonday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  1)));
        Assert.Equal(10, D3.UtcMonday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  3)));
        Assert.Equal(10, D3.UtcMonday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  4)));
        Assert.Equal(44, D3.UtcMonday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  0)));
        Assert.Equal(44, D3.UtcMonday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  1)));
        Assert.Equal(44, D3.UtcMonday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  2)));
    }
}
