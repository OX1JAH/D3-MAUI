// Port of d3-time/test/utcWednesday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcWednesdayTest
{
    // it("utcWednesdays in an alias for utcWednesday.range")
    [Fact]
    public void UtcWednesdaysInAnAliasForUtcWednesdayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.UtcWednesdays, D3.UtcWednesday);
    }

    // it("utcWednesday.floor(date) returns Wednesdays")
    [Fact]
    public void UtcWednesdayFloorDateReturnsWednesdays()
    {
        Assert.Equal(Utc(2010, 11, 29), D3.UtcWednesday.Floor(Utc(2011,  0,  3, 23, 59, 59)));
        Assert.Equal(Utc(2010, 11, 29), D3.UtcWednesday.Floor(Utc(2011,  0,  4,  0,  0,  0)));
        Assert.Equal(Utc(2010, 11, 29), D3.UtcWednesday.Floor(Utc(2011,  0,  4,  0,  0,  1)));
        Assert.Equal(Utc(2010, 11, 29), D3.UtcWednesday.Floor(Utc(2011,  0,  4, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  5), D3.UtcWednesday.Floor(Utc(2011,  0,  5,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  5), D3.UtcWednesday.Floor(Utc(2011,  0,  5,  0,  0,  1)));
    }

    // it("utcWednesday.count(start, end) counts Wednesdays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void UtcWednesdayCountStartEndCountsWednesdaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //       January 2012
        // Su Mo Tu We Th Fr Sa
        //  1  2  3  4  5  6  7
        //  8  9 10 11 12 13 14
        // 15 16 17 18 19 20 21
        // 22 23 24 25 26 27 28
        // 29 30 31
        Assert.Equal(0, D3.UtcWednesday.Count(Utc(2012,  0,  1), Utc(2012,  0,  3)));
        Assert.Equal(1, D3.UtcWednesday.Count(Utc(2012,  0,  1), Utc(2012,  0,  4)));
        Assert.Equal(1, D3.UtcWednesday.Count(Utc(2012,  0,  1), Utc(2012,  0,  5)));
        Assert.Equal(2, D3.UtcWednesday.Count(Utc(2012,  0,  1), Utc(2012,  0, 11)));
        
        //     January 2014
        // Su Mo Tu We Th Fr Sa
        //           1  2  3  4
        //  5  6  7  8  9 10 11
        // 12 13 14 15 16 17 18
        // 19 20 21 22 23 24 25
        // 26 27 28 29 30 31
        Assert.Equal(0, D3.UtcWednesday.Count(Utc(2014,  0,  1), Utc(2014,  0,  7)));
        Assert.Equal(1, D3.UtcWednesday.Count(Utc(2014,  0,  1), Utc(2014,  0,  8)));
        Assert.Equal(1, D3.UtcWednesday.Count(Utc(2014,  0,  1), Utc(2014,  0,  9)));
    }

    // it("utcWednesday.count(start, end) does not observe daylight saving")
    [Fact]
    public void UtcWednesdayCountStartEndDoesNotObserveDaylightSaving()
    {
        Assert.Equal(10, D3.UtcWednesday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  1)));
        Assert.Equal(10, D3.UtcWednesday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  3)));
        Assert.Equal(10, D3.UtcWednesday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  4)));
        Assert.Equal(44, D3.UtcWednesday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  0)));
        Assert.Equal(44, D3.UtcWednesday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  1)));
        Assert.Equal(44, D3.UtcWednesday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  2)));
    }
}
