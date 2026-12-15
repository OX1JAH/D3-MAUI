// Port of d3-time/test/saturday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeSaturdayTest
{
    // it("timeSaturdays in an alias for timeSaturday.range")
    [Fact]
    public void TimeSaturdaysInAnAliasForTimeSaturdayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.TimeSaturdays, D3.TimeSaturday);
    }

    // it("timeSaturday.floor(date) returns Saturdays")
    [Fact]
    public void TimeSaturdayFloorDateReturnsSaturdays()
    {
        Assert.Equal(Local(2011,  0,  1), D3.TimeSaturday.Floor(Local(2011,  0,  6, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeSaturday.Floor(Local(2011,  0,  7,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeSaturday.Floor(Local(2011,  0,  7,  0,  0,  1)));
        Assert.Equal(Local(2011,  0,  1), D3.TimeSaturday.Floor(Local(2011,  0,  7, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  8), D3.TimeSaturday.Floor(Local(2011,  0,  8,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  8), D3.TimeSaturday.Floor(Local(2011,  0,  8,  0,  0,  1)));
    }

    // it("timeSaturday.count(start, end) counts Saturdays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void TimeSaturdayCountStartEndCountsSaturdaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //       January 2012
        // Su Mo Tu We Th Fr Sa
        //  1  2  3  4  5  6  7
        //  8  9 10 11 12 13 14
        // 15 16 17 18 19 20 21
        // 22 23 24 25 26 27 28
        // 29 30 31
        Assert.Equal(0, D3.TimeSaturday.Count(Local(2012,  0,  1), Local(2012,  0,  6)));
        Assert.Equal(1, D3.TimeSaturday.Count(Local(2012,  0,  1), Local(2012,  0,  7)));
        Assert.Equal(1, D3.TimeSaturday.Count(Local(2012,  0,  1), Local(2012,  0,  8)));
        Assert.Equal(2, D3.TimeSaturday.Count(Local(2012,  0,  1), Local(2012,  0, 14)));
        
        //     January 2011
        // Su Mo Tu We Th Fr Sa
        //                    1
        //  2  3  4  5  6  7  8
        //  9 10 11 12 13 14 15
        // 16 17 18 19 20 21 22
        // 23 24 25 26 27 28 29
        // 30 31
        Assert.Equal(0, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011,  0,  7)));
        Assert.Equal(1, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011,  0,  8)));
        Assert.Equal(1, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011,  0,  9)));
    }

    // it("timeSaturday.count(start, end) observes daylight saving")
    [Fact]
    public void TimeSaturdayCountStartEndObservesDaylightSaving()
    {
        Assert.Equal(10, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  1)));
        Assert.Equal(10, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  3)));
        Assert.Equal(10, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  4)));
        Assert.Equal(44, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  0)));
        Assert.Equal(44, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  1)));
        Assert.Equal(44, D3.TimeSaturday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  2)));
    }
}
