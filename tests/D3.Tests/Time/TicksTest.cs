// Port of d3-time/test/ticks-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeTicksTest
{
    // it("timeTicks(start, stop, interval) respects the specified interval")
    [Fact]
    public void TimeTicksStartStopIntervalRespectsTheSpecifiedInterval()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 1),
            Local(2011, 0, 1, 12, 2),
            Local(2011, 0, 1, 12, 3),
            Local(2011, 0, 1, 12, 4)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 1, 0), Local(2011, 0, 1, 12, 4, 4), D3.TimeMinute));
    }

    // it("timeTicks(start, stop, interval) returns the empty array for invalid intervals")
    [Fact]
    public void TimeTicksStartStopIntervalReturnsTheEmptyArrayForInvalidIntervals()
    {
        Assert.Empty(D3.TimeTicks(double.NaN, double.NaN, 10));
    }

    // it("timeTicks(start, stop, interval.every(step)) observes the specified tick interval and step")
    [Fact]
    public void TimeTicksStartStopIntervalEveryStepObservesTheSpecifiedTickIntervalAndStep()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 0),
            Local(2011, 0, 1, 12, 10),
            Local(2011, 0, 1, 12, 20),
            Local(2011, 0, 1, 12, 30)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 33, 4), D3.TimeMinute.Every(10)!));
    }

    // it("timeTicks(start, stop, count) can generate sub-second ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerateSubSecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 0, 0,   0),
            Local(2011, 0, 1, 12, 0, 0, 200),
            Local(2011, 0, 1, 12, 0, 0, 400),
            Local(2011, 0, 1, 12, 0, 0, 600),
            Local(2011, 0, 1, 12, 0, 0, 800),
            Local(2011, 0, 1, 12, 0, 1,   0)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 0, 1), 4));
    }

    // it("timeTicks(start, stop, count) can generate 1-second ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate1SecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 0, 0),
            Local(2011, 0, 1, 12, 0, 1),
            Local(2011, 0, 1, 12, 0, 2),
            Local(2011, 0, 1, 12, 0, 3),
            Local(2011, 0, 1, 12, 0, 4)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 0, 4), 4));
    }

    // it("timeTicks(start, stop, count) can generate 5-second ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate5SecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 0, 0),
            Local(2011, 0, 1, 12, 0, 5),
            Local(2011, 0, 1, 12, 0, 10),
            Local(2011, 0, 1, 12, 0, 15),
            Local(2011, 0, 1, 12, 0, 20)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 0, 20), 4));
    }

    // it("timeTicks(start, stop, count) can generate 15-second ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate15SecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 0, 0),
            Local(2011, 0, 1, 12, 0, 15),
            Local(2011, 0, 1, 12, 0, 30),
            Local(2011, 0, 1, 12, 0, 45)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 0, 50), 4));
    }

    // it("timeTicks(start, stop, count) can generate 30-second ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate30SecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 0, 0),
            Local(2011, 0, 1, 12, 0, 30),
            Local(2011, 0, 1, 12, 1, 0),
            Local(2011, 0, 1, 12, 1, 30)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 1, 50), 4));
    }

    // it("timeTicks(start, stop, count) can generate 1-minute ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate1MinuteTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 1),
            Local(2011, 0, 1, 12, 2),
            Local(2011, 0, 1, 12, 3),
            Local(2011, 0, 1, 12, 4)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 0, 27), Local(2011, 0, 1, 12, 4, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 5-minute ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate5MinuteTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 5),
            Local(2011, 0, 1, 12, 10),
            Local(2011, 0, 1, 12, 15),
            Local(2011, 0, 1, 12, 20)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 3, 27), Local(2011, 0, 1, 12, 21, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 15-minute ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate15MinuteTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 15),
            Local(2011, 0, 1, 12, 30),
            Local(2011, 0, 1, 12, 45),
            Local(2011, 0, 1, 13, 0)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 8, 27), Local(2011, 0, 1, 13, 4, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 30-minute ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate30MinuteTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 12, 30),
            Local(2011, 0, 1, 13, 0),
            Local(2011, 0, 1, 13, 30),
            Local(2011, 0, 1, 14, 0)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 28, 27), Local(2011, 0, 1, 14, 4, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 1-hour ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate1HourTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 13, 0),
            Local(2011, 0, 1, 14, 0),
            Local(2011, 0, 1, 15, 0),
            Local(2011, 0, 1, 16, 0)
        }, D3.TimeTicks(Local(2011, 0, 1, 12, 28, 27), Local(2011, 0, 1, 16, 34, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 3-hour ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate3HourTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 15, 0),
            Local(2011, 0, 1, 18, 0),
            Local(2011, 0, 1, 21, 0),
            Local(2011, 0, 2, 0, 0)
        }, D3.TimeTicks(Local(2011, 0, 1, 14, 28, 27), Local(2011, 0, 2, 1, 34, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 6-hour ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate6HourTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 18, 0),
            Local(2011, 0, 2, 0, 0),
            Local(2011, 0, 2, 6, 0),
            Local(2011, 0, 2, 12, 0)
        }, D3.TimeTicks(Local(2011, 0, 1, 16, 28, 27), Local(2011, 0, 2, 14, 34, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 12-hour ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate12HourTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 2, 0, 0),
            Local(2011, 0, 2, 12, 0),
            Local(2011, 0, 3, 0, 0),
            Local(2011, 0, 3, 12, 0)
        }, D3.TimeTicks(Local(2011, 0, 1, 16, 28, 27), Local(2011, 0, 3, 21, 34, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 1-day ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate1DayTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 2, 0, 0),
            Local(2011, 0, 3, 0, 0),
            Local(2011, 0, 4, 0, 0),
            Local(2011, 0, 5, 0, 0)
        }, D3.TimeTicks(Local(2011, 0, 1, 16, 28, 27), Local(2011, 0, 5, 21, 34, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 2-day ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate2DayTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 3, 0, 0),
            Local(2011, 0, 5, 0, 0),
            Local(2011, 0, 7, 0, 0),
            Local(2011, 0, 9, 0, 0)
        }, D3.TimeTicks(Local(2011, 0, 2, 16, 28, 27), Local(2011, 0, 9, 21, 34, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 1-week ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate1WeekTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 2, 0, 0),
            Local(2011, 0, 9, 0, 0),
            Local(2011, 0, 16, 0, 0),
            Local(2011, 0, 23, 0, 0)
        }, D3.TimeTicks(Local(2011, 0, 1, 16, 28, 27), Local(2011, 0, 23, 21, 34, 12), 4));
    }

    // it("timeTicks(start, stop, count) can generate 1-month ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate1MonthTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 1, 1, 0, 0),
            Local(2011, 2, 1, 0, 0),
            Local(2011, 3, 1, 0, 0),
            Local(2011, 4, 1, 0, 0)
        }, D3.TimeTicks(Local(2011, 0, 18), Local(2011, 4, 2), 4));
    }

    // it("timeTicks(start, stop, count) can generate 3-month ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate3MonthTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 0, 0),
            Local(2011, 3, 1, 0, 0),
            Local(2011, 6, 1, 0, 0),
            Local(2011, 9, 1, 0, 0)
        }, D3.TimeTicks(Local(2010, 11, 18), Local(2011, 10, 2), 4));
    }

    // it("timeTicks(start, stop, count) can generate 1-year ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerate1YearTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2011, 0, 1, 0, 0),
            Local(2012, 0, 1, 0, 0),
            Local(2013, 0, 1, 0, 0),
            Local(2014, 0, 1, 0, 0)
        }, D3.TimeTicks(Local(2010, 11, 18), Local(2014, 2, 2), 4));
    }

    // it("timeTicks(start, stop, count) can generate multi-year ticks")
    [Fact]
    public void TimeTicksStartStopCountCanGenerateMultiYearTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Local( 500, 0, 1, 0, 0),
            Local(1000, 0, 1, 0, 0),
            Local(1500, 0, 1, 0, 0),
            Local(2000, 0, 1, 0, 0)
        }, D3.TimeTicks(LocalJs(0, 11, 18), LocalJs(2014, 2, 2), 6).ConvertAll(d => d.ToDateTime())); // year 0 is not a DateTime: JsDate overload
    }

    // it("timeTicks(start, stop, count) returns one tick for an empty domain")
    [Fact]
    public void TimeTicksStartStopCountReturnsOneTickForAnEmptyDomain()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2014, 2, 2)
        }, D3.TimeTicks(Local(2014, 2, 2), Local(2014, 2, 2), 6));
    }

    // it("timeTicks(start, stop, count) returns descending ticks for a descending domain")
    [Fact]
    public void TimeTicksStartStopCountReturnsDescendingTicksForADescendingDomain()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2014, 0, 1, 0, 0),
            Local(2013, 0, 1, 0, 0),
            Local(2012, 0, 1, 0, 0),
            Local(2011, 0, 1, 0, 0)
        }, D3.TimeTicks(Local(2014, 2, 2), Local(2010, 11, 18), 4));
        Assert.Equal(new DateTime[]
        {
            Local(2011, 9, 1, 0, 0),
            Local(2011, 6, 1, 0, 0),
            Local(2011, 3, 1, 0, 0),
            Local(2011, 0, 1, 0, 0)
        }, D3.TimeTicks(Local(2011, 10, 2), Local(2010, 11, 18), 4));
    }
}
