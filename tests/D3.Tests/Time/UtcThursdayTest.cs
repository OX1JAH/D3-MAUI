// Port of d3-time/test/utcThursday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcThursdayTest
{
    // it("utcThursdays in an alias for utcThursday.range")
    [Fact]
    public void UtcThursdaysInAnAliasForUtcThursdayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.UtcThursdays, D3.UtcThursday);
    }

    // it("utcThursday.floor(date) returns Thursdays")
    [Fact]
    public void UtcThursdayFloorDateReturnsThursdays()
    {
        Assert.Equal(Utc(2010, 11, 30), D3.UtcThursday.Floor(Utc(2011,  0,  4, 23, 59, 59)));
        Assert.Equal(Utc(2010, 11, 30), D3.UtcThursday.Floor(Utc(2011,  0,  5,  0,  0,  0)));
        Assert.Equal(Utc(2010, 11, 30), D3.UtcThursday.Floor(Utc(2011,  0,  5,  0,  0,  1)));
        Assert.Equal(Utc(2010, 11, 30), D3.UtcThursday.Floor(Utc(2011,  0,  5, 23, 59, 59)));
        Assert.Equal(Utc(2011,  0,  6), D3.UtcThursday.Floor(Utc(2011,  0,  6,  0,  0,  0)));
        Assert.Equal(Utc(2011,  0,  6), D3.UtcThursday.Floor(Utc(2011,  0,  6,  0,  0,  1)));
    }

    // it("utcThursday.count(start, end) counts Thursdays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void UtcThursdayCountStartEndCountsThursdaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //       January 2012
        // Su Mo Tu We Th Fr Sa
        //  1  2  3  4  5  6  7
        //  8  9 10 11 12 13 14
        // 15 16 17 18 19 20 21
        // 22 23 24 25 26 27 28
        // 29 30 31
        Assert.Equal(0, D3.UtcThursday.Count(Utc(2012,  0,  1), Utc(2012,  0,  4)));
        Assert.Equal(1, D3.UtcThursday.Count(Utc(2012,  0,  1), Utc(2012,  0,  5)));
        Assert.Equal(1, D3.UtcThursday.Count(Utc(2012,  0,  1), Utc(2012,  0,  6)));
        Assert.Equal(2, D3.UtcThursday.Count(Utc(2012,  0,  1), Utc(2012,  0, 12)));
        
        //     January 2015
        // Su Mo Tu We Th Fr Sa
        //              1  2  3
        //  4  5  6  7  8  9 10
        // 11 12 13 14 15 16 17
        // 18 19 20 21 22 23 24
        // 25 26 27 28 29 30 31
        Assert.Equal(0, D3.UtcThursday.Count(Utc(2015,  0,  1), Utc(2015,  0,  7)));
        Assert.Equal(1, D3.UtcThursday.Count(Utc(2015,  0,  1), Utc(2015,  0,  8)));
        Assert.Equal(1, D3.UtcThursday.Count(Utc(2015,  0,  1), Utc(2015,  0,  9)));
    }

    // it("utcThursday.count(start, end) does not observe daylight saving")
    [Fact]
    public void UtcThursdayCountStartEndDoesNotObserveDaylightSaving()
    {
        Assert.Equal(10, D3.UtcThursday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  1)));
        Assert.Equal(10, D3.UtcThursday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  3)));
        Assert.Equal(10, D3.UtcThursday.Count(Utc(2011,  0,  1), Utc(2011,  2, 13,  4)));
        Assert.Equal(44, D3.UtcThursday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  0)));
        Assert.Equal(44, D3.UtcThursday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  1)));
        Assert.Equal(44, D3.UtcThursday.Count(Utc(2011,  0,  1), Utc(2011, 10,  6,  2)));
    }
}
