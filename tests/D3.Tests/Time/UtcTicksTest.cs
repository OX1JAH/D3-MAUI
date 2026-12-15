// Port of d3-time/test/utcTicks-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeUtcTicksTest
{
    // it("utcTicks(start, stop, interval) respects the specified interval")
    [Fact]
    public void UtcTicksStartStopIntervalRespectsTheSpecifiedInterval()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 1),
            Utc(2011, 0, 1, 12, 2),
            Utc(2011, 0, 1, 12, 3),
            Utc(2011, 0, 1, 12, 4)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 1, 0), Utc(2011, 0, 1, 12, 4, 4), D3.UtcMinute));
    }

    // it("utcTicks(start, stop, interval.every(step)) observes the specified tick interval and step")
    [Fact]
    public void UtcTicksStartStopIntervalEveryStepObservesTheSpecifiedTickIntervalAndStep()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 0),
            Utc(2011, 0, 1, 12, 10),
            Utc(2011, 0, 1, 12, 20),
            Utc(2011, 0, 1, 12, 30)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 33, 4), D3.UtcMinute.Every(10)!));
    }

    // it("utcTicks(start, stop, count) can generate sub-second ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerateSubSecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 0, 0,   0),
            Utc(2011, 0, 1, 12, 0, 0, 200),
            Utc(2011, 0, 1, 12, 0, 0, 400),
            Utc(2011, 0, 1, 12, 0, 0, 600),
            Utc(2011, 0, 1, 12, 0, 0, 800),
            Utc(2011, 0, 1, 12, 0, 1,   0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 0, 1), 4));
    }

    // it("utcTicks(start, stop, count) can generate 1-second ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate1SecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 0, 0),
            Utc(2011, 0, 1, 12, 0, 1),
            Utc(2011, 0, 1, 12, 0, 2),
            Utc(2011, 0, 1, 12, 0, 3),
            Utc(2011, 0, 1, 12, 0, 4)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 0, 4), 4));
    }

    // it("utcTicks(start, stop, count) can generate 5-second ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate5SecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 0, 0),
            Utc(2011, 0, 1, 12, 0, 5),
            Utc(2011, 0, 1, 12, 0, 10),
            Utc(2011, 0, 1, 12, 0, 15),
            Utc(2011, 0, 1, 12, 0, 20)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 0, 20), 4));
    }

    // it("utcTicks(start, stop, count) can generate 15-second ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate15SecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 0, 0),
            Utc(2011, 0, 1, 12, 0, 15),
            Utc(2011, 0, 1, 12, 0, 30),
            Utc(2011, 0, 1, 12, 0, 45)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 0, 50), 4));
    }

    // it("utcTicks(start, stop, count) can generate 30-second ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate30SecondTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 0, 0),
            Utc(2011, 0, 1, 12, 0, 30),
            Utc(2011, 0, 1, 12, 1, 0),
            Utc(2011, 0, 1, 12, 1, 30)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 1, 50), 4));
    }

    // it("utcTicks(start, stop, count) can generate 1-minute ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate1MinuteTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 1),
            Utc(2011, 0, 1, 12, 2),
            Utc(2011, 0, 1, 12, 3),
            Utc(2011, 0, 1, 12, 4)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 0, 27), Utc(2011, 0, 1, 12, 4, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 5-minute ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate5MinuteTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 5),
            Utc(2011, 0, 1, 12, 10),
            Utc(2011, 0, 1, 12, 15),
            Utc(2011, 0, 1, 12, 20)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 3, 27), Utc(2011, 0, 1, 12, 21, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 15-minute ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate15MinuteTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 15),
            Utc(2011, 0, 1, 12, 30),
            Utc(2011, 0, 1, 12, 45),
            Utc(2011, 0, 1, 13, 0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 8, 27), Utc(2011, 0, 1, 13, 4, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 30-minute ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate30MinuteTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 12, 30),
            Utc(2011, 0, 1, 13, 0),
            Utc(2011, 0, 1, 13, 30),
            Utc(2011, 0, 1, 14, 0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 28, 27), Utc(2011, 0, 1, 14, 4, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 1-hour ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate1HourTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 13, 0),
            Utc(2011, 0, 1, 14, 0),
            Utc(2011, 0, 1, 15, 0),
            Utc(2011, 0, 1, 16, 0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 12, 28, 27), Utc(2011, 0, 1, 16, 34, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 3-hour ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate3HourTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 15, 0),
            Utc(2011, 0, 1, 18, 0),
            Utc(2011, 0, 1, 21, 0),
            Utc(2011, 0, 2, 0, 0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 14, 28, 27), Utc(2011, 0, 2, 1, 34, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 6-hour ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate6HourTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 18, 0),
            Utc(2011, 0, 2, 0, 0),
            Utc(2011, 0, 2, 6, 0),
            Utc(2011, 0, 2, 12, 0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 16, 28, 27), Utc(2011, 0, 2, 14, 34, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 12-hour ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate12HourTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 2, 0, 0),
            Utc(2011, 0, 2, 12, 0),
            Utc(2011, 0, 3, 0, 0),
            Utc(2011, 0, 3, 12, 0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 16, 28, 27), Utc(2011, 0, 3, 21, 34, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 1-day ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate1DayTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 2, 0, 0),
            Utc(2011, 0, 3, 0, 0),
            Utc(2011, 0, 4, 0, 0),
            Utc(2011, 0, 5, 0, 0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 16, 28, 27), Utc(2011, 0, 5, 21, 34, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 2-day ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate2DayTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 4, 0, 0),
            Utc(2011, 0, 6, 0, 0),
            Utc(2011, 0, 8, 0, 0)
        }, D3.UtcTicks(Utc(2011, 0, 2, 16, 28, 27), Utc(2011, 0, 9, 21, 34, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 1-week ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate1WeekTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 2, 0, 0),
            Utc(2011, 0, 9, 0, 0),
            Utc(2011, 0, 16, 0, 0),
            Utc(2011, 0, 23, 0, 0)
        }, D3.UtcTicks(Utc(2011, 0, 1, 16, 28, 27), Utc(2011, 0, 23, 21, 34, 12), 4));
    }

    // it("utcTicks(start, stop, count) can generate 1-month ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate1MonthTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 1, 1, 0, 0),
            Utc(2011, 2, 1, 0, 0),
            Utc(2011, 3, 1, 0, 0),
            Utc(2011, 4, 1, 0, 0)
        }, D3.UtcTicks(Utc(2011, 0, 18), Utc(2011, 4, 2), 4));
    }

    // it("utcTicks(start, stop, count) can generate 3-month ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate3MonthTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 0, 0),
            Utc(2011, 3, 1, 0, 0),
            Utc(2011, 6, 1, 0, 0),
            Utc(2011, 9, 1, 0, 0)
        }, D3.UtcTicks(Utc(2010, 11, 18), Utc(2011, 10, 2), 4));
    }

    // it("utcTicks(start, stop, count) can generate 1-year ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerate1YearTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 0, 1, 0, 0),
            Utc(2012, 0, 1, 0, 0),
            Utc(2013, 0, 1, 0, 0),
            Utc(2014, 0, 1, 0, 0)
        }, D3.UtcTicks(Utc(2010, 11, 18), Utc(2014, 2, 2), 4));
    }

    // it("utcTicks(start, stop, count) can generate multi-year ticks")
    [Fact]
    public void UtcTicksStartStopCountCanGenerateMultiYearTicks()
    {
        Assert.Equal(new DateTime[]
        {
            Utc( 500, 0, 1, 0, 0),
            Utc(1000, 0, 1, 0, 0),
            Utc(1500, 0, 1, 0, 0),
            Utc(2000, 0, 1, 0, 0)
        }, D3.UtcTicks(UtcJs(0, 11, 18), UtcJs(2014, 2, 2), 6).ConvertAll(d => d.ToDateTime())); // year 0 is not a DateTime: JsDate overload
    }

    // it("utcTicks(start, stop, count) returns one tick for an empty domain")
    [Fact]
    public void UtcTicksStartStopCountReturnsOneTickForAnEmptyDomain()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2014, 2, 2)
        }, D3.UtcTicks(Utc(2014, 2, 2), Utc(2014, 2, 2), 6));
    }

    // it("utcTicks(start, stop, count) returns descending ticks for a descending domain")
    [Fact]
    public void UtcTicksStartStopCountReturnsDescendingTicksForADescendingDomain()
    {
        Assert.Equal(new DateTime[]
        {
            Utc(2014, 0, 1, 0, 0),
            Utc(2013, 0, 1, 0, 0),
            Utc(2012, 0, 1, 0, 0),
            Utc(2011, 0, 1, 0, 0)
        }, D3.UtcTicks(Utc(2014, 2, 2), Utc(2010, 11, 18), 4));
        Assert.Equal(new DateTime[]
        {
            Utc(2011, 9, 1, 0, 0),
            Utc(2011, 6, 1, 0, 0),
            Utc(2011, 3, 1, 0, 0),
            Utc(2011, 0, 1, 0, 0)
        }, D3.UtcTicks(Utc(2011, 10, 2), Utc(2010, 11, 18), 4));
    }
}
