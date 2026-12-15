// Port of d3-time/test/friday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeFridayTest
{
    // it("timeFridays in an alias for timeFriday.range")
    [Fact]
    public void TimeFridaysInAnAliasForTimeFridayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.TimeFridays, D3.TimeFriday);
    }

    // it("timeFriday.floor(date) returns Fridays")
    [Fact]
    public void TimeFridayFloorDateReturnsFridays()
    {
        Assert.Equal(Local(2010, 11, 31), D3.TimeFriday.Floor(Local(2011,  0,  5, 23, 59, 59)));
        Assert.Equal(Local(2010, 11, 31), D3.TimeFriday.Floor(Local(2011,  0,  6,  0,  0,  0)));
        Assert.Equal(Local(2010, 11, 31), D3.TimeFriday.Floor(Local(2011,  0,  6,  0,  0,  1)));
        Assert.Equal(Local(2010, 11, 31), D3.TimeFriday.Floor(Local(2011,  0,  6, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  7), D3.TimeFriday.Floor(Local(2011,  0,  7,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  7), D3.TimeFriday.Floor(Local(2011,  0,  7,  0,  0,  1)));
    }

    // it("timeFriday.count(start, end) counts Fridays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void TimeFridayCountStartEndCountsFridaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //       January 2012
        // Su Mo Tu We Th Fr Sa
        //  1  2  3  4  5  6  7
        //  8  9 10 11 12 13 14
        // 15 16 17 18 19 20 21
        // 22 23 24 25 26 27 28
        // 29 30 31
        Assert.Equal(0, D3.TimeFriday.Count(Local(2012,  0,  1), Local(2012,  0,  5)));
        Assert.Equal(1, D3.TimeFriday.Count(Local(2012,  0,  1), Local(2012,  0,  6)));
        Assert.Equal(1, D3.TimeFriday.Count(Local(2012,  0,  1), Local(2012,  0,  7)));
        Assert.Equal(2, D3.TimeFriday.Count(Local(2012,  0,  1), Local(2012,  0, 13)));
        
        //     January 2010
        // Su Mo Tu We Th Fr Sa
        //                 1  2
        //  3  4  5  6  7  8  9
        // 10 11 12 13 14 15 16
        // 17 18 19 20 21 22 23
        // 24 25 26 27 28 29 30
        // 31
        Assert.Equal(0, D3.TimeFriday.Count(Local(2010,  0,  1), Local(2010,  0,  7)));
        Assert.Equal(1, D3.TimeFriday.Count(Local(2010,  0,  1), Local(2010,  0,  8)));
        Assert.Equal(1, D3.TimeFriday.Count(Local(2010,  0,  1), Local(2010,  0,  9)));
    }

    // it("timeFriday.count(start, end) observes daylight saving")
    [Fact]
    public void TimeFridayCountStartEndObservesDaylightSaving()
    {
        Assert.Equal(10, D3.TimeFriday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  1)));
        Assert.Equal(10, D3.TimeFriday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  3)));
        Assert.Equal(10, D3.TimeFriday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  4)));
        Assert.Equal(44, D3.TimeFriday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  0)));
        Assert.Equal(44, D3.TimeFriday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  1)));
        Assert.Equal(44, D3.TimeFriday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  2)));
    }
}
