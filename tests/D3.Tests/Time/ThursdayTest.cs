// Port of d3-time/test/thursday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeThursdayTest
{
    // it("timeThursdays in an alias for timeThursday.range")
    [Fact]
    public void TimeThursdaysInAnAliasForTimeThursdayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.TimeThursdays, D3.TimeThursday);
    }

    // it("timeThursday.floor(date) returns Thursdays")
    [Fact]
    public void TimeThursdayFloorDateReturnsThursdays()
    {
        Assert.Equal(Local(2010, 11, 30), D3.TimeThursday.Floor(Local(2011,  0,  4, 23, 59, 59)));
        Assert.Equal(Local(2010, 11, 30), D3.TimeThursday.Floor(Local(2011,  0,  5,  0,  0,  0)));
        Assert.Equal(Local(2010, 11, 30), D3.TimeThursday.Floor(Local(2011,  0,  5,  0,  0,  1)));
        Assert.Equal(Local(2010, 11, 30), D3.TimeThursday.Floor(Local(2011,  0,  5, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  6), D3.TimeThursday.Floor(Local(2011,  0,  6,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  6), D3.TimeThursday.Floor(Local(2011,  0,  6,  0,  0,  1)));
    }

    // it("timeThursday.count(start, end) counts Thursdays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void TimeThursdayCountStartEndCountsThursdaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //       January 2012
        // Su Mo Tu We Th Fr Sa
        //  1  2  3  4  5  6  7
        //  8  9 10 11 12 13 14
        // 15 16 17 18 19 20 21
        // 22 23 24 25 26 27 28
        // 29 30 31
        Assert.Equal(0, D3.TimeThursday.Count(Local(2012,  0,  1), Local(2012,  0,  4)));
        Assert.Equal(1, D3.TimeThursday.Count(Local(2012,  0,  1), Local(2012,  0,  5)));
        Assert.Equal(1, D3.TimeThursday.Count(Local(2012,  0,  1), Local(2012,  0,  6)));
        Assert.Equal(2, D3.TimeThursday.Count(Local(2012,  0,  1), Local(2012,  0, 12)));
        
        //     January 2015
        // Su Mo Tu We Th Fr Sa
        //              1  2  3
        //  4  5  6  7  8  9 10
        // 11 12 13 14 15 16 17
        // 18 19 20 21 22 23 24
        // 25 26 27 28 29 30 31
        Assert.Equal(0, D3.TimeThursday.Count(Local(2015,  0,  1), Local(2015,  0,  7)));
        Assert.Equal(1, D3.TimeThursday.Count(Local(2015,  0,  1), Local(2015,  0,  8)));
        Assert.Equal(1, D3.TimeThursday.Count(Local(2015,  0,  1), Local(2015,  0,  9)));
    }

    // it("timeThursday.count(start, end) observes daylight saving")
    [Fact]
    public void TimeThursdayCountStartEndObservesDaylightSaving()
    {
        Assert.Equal(10, D3.TimeThursday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  1)));
        Assert.Equal(10, D3.TimeThursday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  3)));
        Assert.Equal(10, D3.TimeThursday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  4)));
        Assert.Equal(44, D3.TimeThursday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  0)));
        Assert.Equal(44, D3.TimeThursday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  1)));
        Assert.Equal(44, D3.TimeThursday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  2)));
    }
}
