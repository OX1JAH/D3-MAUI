// Port of d3-time/test/tuesday-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeTuesdayTest
{
    // it("timeTuesdays in an alias for timeTuesday.range")
    [Fact]
    public void TimeTuesdaysInAnAliasForTimeTuesdayRange()
    {
        // JS checks function identity; the C# alias is a method, so compare its results with Range.
        TimeAssert.SameRange(D3.TimeTuesdays, D3.TimeTuesday);
    }

    // it("timeTuesday.floor(date) returns Tuesdays")
    [Fact]
    public void TimeTuesdayFloorDateReturnsTuesdays()
    {
        Assert.Equal(Local(2010, 11, 28), D3.TimeTuesday.Floor(Local(2011,  0,  2, 23, 59, 59)));
        Assert.Equal(Local(2010, 11, 28), D3.TimeTuesday.Floor(Local(2011,  0,  3,  0,  0,  0)));
        Assert.Equal(Local(2010, 11, 28), D3.TimeTuesday.Floor(Local(2011,  0,  3,  0,  0,  1)));
        Assert.Equal(Local(2010, 11, 28), D3.TimeTuesday.Floor(Local(2011,  0,  3, 23, 59, 59)));
        Assert.Equal(Local(2011,  0,  4), D3.TimeTuesday.Floor(Local(2011,  0,  4,  0,  0,  0)));
        Assert.Equal(Local(2011,  0,  4), D3.TimeTuesday.Floor(Local(2011,  0,  4,  0,  0,  1)));
    }

    // it("timeTuesday.count(start, end) counts Tuesdays after start (exclusive) and before end (inclusive)")
    [Fact]
    public void TimeTuesdayCountStartEndCountsTuesdaysAfterStartExclusiveAndBeforeEndInclusive()
    {
        //     January 2014
        // Su Mo Tu We Th Fr Sa
        //           1  2  3  4
        //  5  6  7  8  9 10 11
        // 12 13 14 15 16 17 18
        // 19 20 21 22 23 24 25
        // 26 27 28 29 30 31
        Assert.Equal(0, D3.TimeTuesday.Count(Local(2014,  0,  1), Local(2014,  0,  6)));
        Assert.Equal(1, D3.TimeTuesday.Count(Local(2014,  0,  1), Local(2014,  0,  7)));
        Assert.Equal(1, D3.TimeTuesday.Count(Local(2014,  0,  1), Local(2014,  0,  8)));
        Assert.Equal(2, D3.TimeTuesday.Count(Local(2014,  0,  1), Local(2014,  0, 14)));
        
        //     January 2013
        // Su Mo Tu We Th Fr Sa
        //        1  2  3  4  5
        //  6  7  8  9 10 11 12
        // 13 14 15 16 17 18 19
        // 20 21 22 23 24 25 26
        // 27 28 29 30 31
        Assert.Equal(0, D3.TimeTuesday.Count(Local(2013,  0,  1), Local(2013,  0,  7)));
        Assert.Equal(1, D3.TimeTuesday.Count(Local(2013,  0,  1), Local(2013,  0,  8)));
        Assert.Equal(1, D3.TimeTuesday.Count(Local(2013,  0,  1), Local(2013,  0,  9)));
    }

    // it("timeTuesday.count(start, end) observes daylight saving")
    [Fact]
    public void TimeTuesdayCountStartEndObservesDaylightSaving()
    {
        Assert.Equal(10, D3.TimeTuesday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  1)));
        Assert.Equal(10, D3.TimeTuesday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  3)));
        Assert.Equal(10, D3.TimeTuesday.Count(Local(2011,  0,  1), Local(2011,  2, 13,  4)));
        Assert.Equal(44, D3.TimeTuesday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  0)));
        Assert.Equal(44, D3.TimeTuesday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  1)));
        Assert.Equal(44, D3.TimeTuesday.Count(Local(2011,  0,  1), Local(2011, 10,  6,  2)));
    }
}
