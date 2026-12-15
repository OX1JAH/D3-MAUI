// Port of d3-scale/test/time-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class ScaleTimeTest
{
    // it("time.domain([-1e50, 1e50]) is equivalent to time.domain([NaN, NaN])")
    [Fact]
    public void TimeDomain1e501e50IsEquivalentToTimeDomainNaNNaN()
    {
        var x = D3.ScaleTime().Domain([-1e50, 1e50]);
        Assert.True(double.IsNaN(x.DomainJs()[0])); // Note: also coerced on retrieval, so insufficient test!
        Assert.True(double.IsNaN(x.DomainJs()[1]));
        Assert.Equal((DateTime[])[], x.Ticks(10));
    }

    // it("time.domain(domain) accepts an iterable")
    [Fact]
    public void TimeDomainDomainAcceptsAnIterable()
    {
        var x = D3.ScaleTime().Domain(new HashSet<DateTime> { Local(2009), Local(2010) });
        Assert.Equal((DateTime[])[Local(2009), Local(2010)], x.Domain());
    }

    // it("time.nice() is an alias for time.nice(10)")
    [Fact]
    public void TimeNiceIsAnAliasForTimeNice10()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1, 0, 17), Local(2009, 0, 1, 23, 42)]);
        Assert.Equal((DateTime[])[Local(2009, 0, 1), Local(2009, 0, 2)], x.Nice().Domain());
    }

    // it("time.nice() can nice sub-second domains")
    [Fact]
    public void TimeNiceCanNiceSubSecondDomains()
    {
        var x = D3.ScaleTime().Domain([Local(2013, 0, 1, 12, 0, 0, 0), Local(2013, 0, 1, 12, 0, 0, 128)]);
        Assert.Equal((DateTime[])[Local(2013, 0, 1, 12, 0, 0, 0), Local(2013, 0, 1, 12, 0, 0, 130)], x.Nice().Domain());
    }

    // it("time.nice() can nice multi-year domains")
    [Fact]
    public void TimeNiceCanNiceMultiYearDomains()
    {
        var x = D3.ScaleTime().Domain([Local(2001, 0, 1), Local(2138, 0, 1)]);
        Assert.Equal((DateTime[])[Local(2000, 0, 1), Local(2140, 0, 1)], x.Nice().Domain());
    }

    // it("time.nice() can nice empty domains")
    [Fact]
    public void TimeNiceCanNiceEmptyDomains()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1, 0, 12), Local(2009, 0, 1, 0, 12)]);
        Assert.Equal((DateTime[])[Local(2009, 0, 1, 0, 12), Local(2009, 0, 1, 0, 12)], x.Nice().Domain());
    }

    // it("time.nice(count) nices using the specified tick count")
    [Fact]
    public void TimeNiceCountNicesUsingTheSpecifiedTickCount()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1, 0, 17), Local(2009, 0, 1, 23, 42)]);
        Assert.Equal((DateTime[])[Local(2009, 0, 1, 0, 15), Local(2009, 0, 1, 23, 45)], x.Nice(100).Domain());
        Assert.Equal((DateTime[])[Local(2009, 0, 1), Local(2009, 0, 2)], x.Nice(10).Domain());
    }

    // it("time.nice(interval) nices using the specified time interval")
    [Fact]
    public void TimeNiceIntervalNicesUsingTheSpecifiedTimeInterval()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1, 0, 12), Local(2009, 0, 1, 23, 48)]);
        Assert.Equal((DateTime[])[Local(2009, 0, 1), Local(2009, 0, 2)], x.Nice(D3.TimeDay).Domain());
        Assert.Equal((DateTime[])[Local(2008, 11, 28), Local(2009, 0, 4)], x.Nice(D3.TimeWeek).Domain());
        Assert.Equal((DateTime[])[Local(2008, 11, 1), Local(2009, 1, 1)], x.Nice(D3.TimeMonth).Domain());
        Assert.Equal((DateTime[])[Local(2008, 0, 1), Local(2010, 0, 1)], x.Nice(D3.TimeYear).Domain());
    }

    // it("time.nice(interval) can nice empty domains")
    [Fact]
    public void TimeNiceIntervalCanNiceEmptyDomains()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1, 0, 12), Local(2009, 0, 1, 0, 12)]);
        Assert.Equal((DateTime[])[Local(2009, 0, 1), Local(2009, 0, 2)], x.Nice(D3.TimeDay).Domain());
    }

    // it("time.nice(interval) can nice a polylinear domain, only affecting its extent")
    [Fact]
    public void TimeNiceIntervalCanNiceAPolylinearDomainOnlyAffectingItsExtent()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1, 0, 12), Local(2009, 0, 1, 23, 48), Local(2009, 0, 2, 23, 48)]).Nice(D3.TimeDay);
        Assert.Equal((DateTime[])[Local(2009, 0, 1), Local(2009, 0, 1, 23, 48), Local(2009, 0, 3)], x.Domain());
    }

    // it("time.nice(interval.every(step)) nices using the specified time interval and step")
    [Fact]
    public void TimeNiceIntervalEveryStepNicesUsingTheSpecifiedTimeIntervalAndStep()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1, 0, 12), Local(2009, 0, 1, 23, 48)]);
        Assert.Equal((DateTime[])[Local(2009, 0, 1), Local(2009, 0, 4)], x.Nice(D3.TimeDay.Every(3)!).Domain());
        Assert.Equal((DateTime[])[Local(2008, 11, 21), Local(2009, 0, 4)], x.Nice(D3.TimeWeek.Every(2)!).Domain());
        Assert.Equal((DateTime[])[Local(2008, 9, 1), Local(2009, 3, 1)], x.Nice(D3.TimeMonth.Every(3)!).Domain());
        Assert.Equal((DateTime[])[Local(2000, 0, 1), Local(2010, 0, 1)], x.Nice(D3.TimeYear.Every(10)!).Domain());
    }

    // it("time.copy() isolates changes to the domain")
    [Fact]
    public void TimeCopyIsolatesChangesToTheDomain()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1), Local(2010, 0, 1)]); var y = x.Copy();
        x.Domain([Local(2010, 0, 1), Local(2011, 0, 1)]);
        Assert.Equal((DateTime[])[Local(2009, 0, 1), Local(2010, 0, 1)], y.Domain());
        Assert.Equal(0, x.Invoke(Local(2010, 0, 1)));
        Assert.Equal(1, y.Invoke(Local(2010, 0, 1)));
        y.Domain([Local(2011, 0, 1), Local(2012, 0, 1)]);
        Assert.Equal(1, x.Invoke(Local(2011, 0, 1)));
        Assert.Equal(0, y.Invoke(Local(2011, 0, 1)));
        Assert.Equal((DateTime[])[Local(2010, 0, 1), Local(2011, 0, 1)], x.Domain());
        Assert.Equal((DateTime[])[Local(2011, 0, 1), Local(2012, 0, 1)], y.Domain());
    }

    // it("time.copy() isolates changes to the range")
    [Fact]
    public void TimeCopyIsolatesChangesToTheRange()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1), Local(2010, 0, 1)]); var y = x.Copy();
        x.Range([1, 2]);
        Assert.Equal(Local(2009, 0, 1), x.Invert(1));
        Assert.Equal(Local(2010, 0, 1), y.Invert(1));
        Assert.Equal((double[])[0, 1], y.Range());
        y.Range([2, 3]);
        Assert.Equal(Local(2010, 0, 1), x.Invert(2));
        Assert.Equal(Local(2009, 0, 1), y.Invert(2));
        Assert.Equal((double[])[1, 2], x.Range());
        Assert.Equal((double[])[2, 3], y.Range());
    }

    // it("time.copy() isolates changes to the interpolator")
    [Fact]
    public void TimeCopyIsolatesChangesToTheInterpolator()
    {
        var x = D3.ScaleTime<string>().Domain([Local(2009, 0, 1), Local(2010, 0, 1)]).Range(["red", "blue"]);
        var i = x.Interpolate();
        var y = x.Copy();
        x.Interpolate(D3.InterpolateHsl);
        Assert.Equal("rgb(255, 0, 253)", x.Invoke(Local(2009, 6, 1)));
        Assert.Equal("rgb(129, 0, 126)", y.Invoke(Local(2009, 6, 1)));
        Assert.Same(i, y.Interpolate());
    }

    // it("time.copy() isolates changes to clamping")
    [Fact]
    public void TimeCopyIsolatesChangesToClamping()
    {
        var x = D3.ScaleTime().Domain([Local(2009, 0, 1), Local(2010, 0, 1)]).Clamp(true); var y = x.Copy();
        x.Clamp(false);
        Assert.Equal(2, x.Invoke(Local(2011, 0, 1)));
        Assert.Equal(1, y.Invoke(Local(2011, 0, 1)));
        Assert.True(y.Clamp());
        y.Clamp(false);
        Assert.Equal(2, x.Invoke(Local(2011, 0, 1)));
        Assert.Equal(2, y.Invoke(Local(2011, 0, 1)));
        Assert.False(x.Clamp());
    }

    // it("time.clamp(true).invert(value) never returns a value outside the domain")
    [Fact]
    public void TimeClampTrueInvertValueNeverReturnsAValueOutsideTheDomain()
    {
        var x = D3.ScaleTime().Clamp(true);
        Assert.IsType<JsDate>(x.InvertJs(0));
        Assert.NotSame(x.InvertJs(0), x.InvertJs(0)); // returns a distinct copy
        Assert.Equal(+x.DomainJs()[0], +x.InvertJs(-1));
        Assert.Equal(+x.DomainJs()[0], +x.InvertJs(0));
        Assert.Equal(+x.DomainJs()[1], +x.InvertJs(1));
        Assert.Equal(+x.DomainJs()[1], +x.InvertJs(2));
    }

    // it("time.ticks(interval) observes the specified tick interval")
    [Fact]
    public void TimeTicksIntervalObservesTheSpecifiedTickInterval()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 1, 0), Local(2011, 0, 1, 12, 4, 4)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 1),
                Local(2011, 0, 1, 12, 2),
                Local(2011, 0, 1, 12, 3),
                Local(2011, 0, 1, 12, 4)
        ], x.Ticks(D3.TimeMinute));
    }

    // it("time.ticks(interval.every(step)) observes the specified tick interval and step")
    [Fact]
    public void TimeTicksIntervalEveryStepObservesTheSpecifiedTickIntervalAndStep()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 33, 4)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 0),
                Local(2011, 0, 1, 12, 10),
                Local(2011, 0, 1, 12, 20),
                Local(2011, 0, 1, 12, 30)
        ], x.Ticks(D3.TimeMinute.Every(10)!));
    }

    // it("time.ticks(count) can generate sub-second ticks")
    [Fact]
    public void TimeTicksCountCanGenerateSubSecondTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 0, 1)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 0, 0,   0),
                Local(2011, 0, 1, 12, 0, 0, 200),
                Local(2011, 0, 1, 12, 0, 0, 400),
                Local(2011, 0, 1, 12, 0, 0, 600),
                Local(2011, 0, 1, 12, 0, 0, 800),
                Local(2011, 0, 1, 12, 0, 1,   0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 1-second ticks")
    [Fact]
    public void TimeTicksCountCanGenerate1SecondTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 0, 4)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 0, 0),
                Local(2011, 0, 1, 12, 0, 1),
                Local(2011, 0, 1, 12, 0, 2),
                Local(2011, 0, 1, 12, 0, 3),
                Local(2011, 0, 1, 12, 0, 4)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 5-second ticks")
    [Fact]
    public void TimeTicksCountCanGenerate5SecondTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 0, 20)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 0, 0),
                Local(2011, 0, 1, 12, 0, 5),
                Local(2011, 0, 1, 12, 0, 10),
                Local(2011, 0, 1, 12, 0, 15),
                Local(2011, 0, 1, 12, 0, 20)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 15-second ticks")
    [Fact]
    public void TimeTicksCountCanGenerate15SecondTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 0, 50)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 0, 0),
                Local(2011, 0, 1, 12, 0, 15),
                Local(2011, 0, 1, 12, 0, 30),
                Local(2011, 0, 1, 12, 0, 45)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 30-second ticks")
    [Fact]
    public void TimeTicksCountCanGenerate30SecondTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 0, 0), Local(2011, 0, 1, 12, 1, 50)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 0, 0),
                Local(2011, 0, 1, 12, 0, 30),
                Local(2011, 0, 1, 12, 1, 0),
                Local(2011, 0, 1, 12, 1, 30)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 1-minute ticks")
    [Fact]
    public void TimeTicksCountCanGenerate1MinuteTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 0, 27), Local(2011, 0, 1, 12, 4, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 1),
                Local(2011, 0, 1, 12, 2),
                Local(2011, 0, 1, 12, 3),
                Local(2011, 0, 1, 12, 4)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 5-minute ticks")
    [Fact]
    public void TimeTicksCountCanGenerate5MinuteTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 3, 27), Local(2011, 0, 1, 12, 21, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 5),
                Local(2011, 0, 1, 12, 10),
                Local(2011, 0, 1, 12, 15),
                Local(2011, 0, 1, 12, 20)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 15-minute ticks")
    [Fact]
    public void TimeTicksCountCanGenerate15MinuteTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 8, 27), Local(2011, 0, 1, 13, 4, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 15),
                Local(2011, 0, 1, 12, 30),
                Local(2011, 0, 1, 12, 45),
                Local(2011, 0, 1, 13, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 30-minute ticks")
    [Fact]
    public void TimeTicksCountCanGenerate30MinuteTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 28, 27), Local(2011, 0, 1, 14, 4, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 12, 30),
                Local(2011, 0, 1, 13, 0),
                Local(2011, 0, 1, 13, 30),
                Local(2011, 0, 1, 14, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 1-hour ticks")
    [Fact]
    public void TimeTicksCountCanGenerate1HourTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 12, 28, 27), Local(2011, 0, 1, 16, 34, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 13, 0),
                Local(2011, 0, 1, 14, 0),
                Local(2011, 0, 1, 15, 0),
                Local(2011, 0, 1, 16, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 3-hour ticks")
    [Fact]
    public void TimeTicksCountCanGenerate3HourTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 14, 28, 27), Local(2011, 0, 2, 1, 34, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 15, 0),
                Local(2011, 0, 1, 18, 0),
                Local(2011, 0, 1, 21, 0),
                Local(2011, 0, 2, 0, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 6-hour ticks")
    [Fact]
    public void TimeTicksCountCanGenerate6HourTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 16, 28, 27), Local(2011, 0, 2, 14, 34, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 18, 0),
                Local(2011, 0, 2, 0, 0),
                Local(2011, 0, 2, 6, 0),
                Local(2011, 0, 2, 12, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 12-hour ticks")
    [Fact]
    public void TimeTicksCountCanGenerate12HourTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 16, 28, 27), Local(2011, 0, 3, 21, 34, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 2, 0, 0),
                Local(2011, 0, 2, 12, 0),
                Local(2011, 0, 3, 0, 0),
                Local(2011, 0, 3, 12, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 1-day ticks")
    [Fact]
    public void TimeTicksCountCanGenerate1DayTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 16, 28, 27), Local(2011, 0, 5, 21, 34, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 2, 0, 0),
                Local(2011, 0, 3, 0, 0),
                Local(2011, 0, 4, 0, 0),
                Local(2011, 0, 5, 0, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 2-day ticks")
    [Fact]
    public void TimeTicksCountCanGenerate2DayTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 2, 16, 28, 27), Local(2011, 0, 9, 21, 34, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 3, 0, 0),
                Local(2011, 0, 5, 0, 0),
                Local(2011, 0, 7, 0, 0),
                Local(2011, 0, 9, 0, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 1-week ticks")
    [Fact]
    public void TimeTicksCountCanGenerate1WeekTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 1, 16, 28, 27), Local(2011, 0, 23, 21, 34, 12)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 2, 0, 0),
                Local(2011, 0, 9, 0, 0),
                Local(2011, 0, 16, 0, 0),
                Local(2011, 0, 23, 0, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 1-month ticks")
    [Fact]
    public void TimeTicksCountCanGenerate1MonthTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2011, 0, 18), Local(2011, 4, 2)]);
        Assert.Equal((DateTime[])[
                Local(2011, 1, 1, 0, 0),
                Local(2011, 2, 1, 0, 0),
                Local(2011, 3, 1, 0, 0),
                Local(2011, 4, 1, 0, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 3-month ticks")
    [Fact]
    public void TimeTicksCountCanGenerate3MonthTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2010, 11, 18), Local(2011, 10, 2)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 0, 0),
                Local(2011, 3, 1, 0, 0),
                Local(2011, 6, 1, 0, 0),
                Local(2011, 9, 1, 0, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate 1-year ticks")
    [Fact]
    public void TimeTicksCountCanGenerate1YearTicks()
    {
        var x = D3.ScaleTime().Domain([Local(2010, 11, 18), Local(2014, 2, 2)]);
        Assert.Equal((DateTime[])[
                Local(2011, 0, 1, 0, 0),
                Local(2012, 0, 1, 0, 0),
                Local(2013, 0, 1, 0, 0),
                Local(2014, 0, 1, 0, 0)
        ], x.Ticks(4));
    }

    // it("time.ticks(count) can generate multi-year ticks")
    [Fact]
    public void TimeTicksCountCanGenerateMultiYearTicks()
    {
        var x = D3.ScaleTime().Domain([LocalJs(0, 11, 18), LocalJs(2014, 2, 2)]);
        Assert.Equal((DateTime[])[
                Local( 500, 0, 1, 0, 0),
                Local(1000, 0, 1, 0, 0),
                Local(1500, 0, 1, 0, 0),
                Local(2000, 0, 1, 0, 0)
        ], x.Ticks(6));
    }

    // it("time.ticks(count) returns one tick for an empty domain")
    [Fact]
    public void TimeTicksCountReturnsOneTickForAnEmptyDomain()
    {
        var x = D3.ScaleTime().Domain([Local(2014, 2, 2), Local(2014, 2, 2)]);
        Assert.Equal((DateTime[])[Local(2014, 2, 2)], x.Ticks(6));
    }

    // it("time.ticks() returns descending ticks for a descending domain")
    [Fact]
    public void TimeTicksReturnsDescendingTicksForADescendingDomain()
    {
        var x = D3.ScaleTime();
        Assert.Equal((DateTime[])[Local(2014, 0, 1, 0, 0), Local(2013, 0, 1, 0, 0), Local(2012, 0, 1, 0, 0), Local(2011, 0, 1, 0, 0)], x.Domain([Local(2014, 2, 2), Local(2010, 11, 18)]).Ticks(4));
        Assert.Equal((DateTime[])[Local(2011, 9, 1, 0, 0), Local(2011, 6, 1, 0, 0), Local(2011, 3, 1, 0, 0), Local(2011, 0, 1, 0, 0)], x.Domain([Local(2011, 10, 2), Local(2010, 11, 18)]).Ticks(4));
    }

    // it("time.tickFormat()(date) formats year on New Year's")
    [Fact]
    public void TimeTickFormatDateFormatsYearOnNewYearS()
    {
        var f = D3.ScaleTime().TickFormat();
        Assert.Equal("2011", f.Invoke(Local(2011, 0, 1)));
        Assert.Equal("2012", f.Invoke(Local(2012, 0, 1)));
        Assert.Equal("2013", f.Invoke(Local(2013, 0, 1)));
    }

    // it("time.tickFormat()(date) formats month on the 1st of each month")
    [Fact]
    public void TimeTickFormatDateFormatsMonthOnThe1stOfEachMonth()
    {
        var f = D3.ScaleTime().TickFormat();
        Assert.Equal("February", f.Invoke(Local(2011, 1, 1)));
        Assert.Equal("March", f.Invoke(Local(2011, 2, 1)));
        Assert.Equal("April", f.Invoke(Local(2011, 3, 1)));
    }

    // it("time.tickFormat()(date) formats week on Sunday midnight")
    [Fact]
    public void TimeTickFormatDateFormatsWeekOnSundayMidnight()
    {
        var f = D3.ScaleTime().TickFormat();
        Assert.Equal("Feb 06", f.Invoke(Local(2011, 1, 6)));
        Assert.Equal("Feb 13", f.Invoke(Local(2011, 1, 13)));
        Assert.Equal("Feb 20", f.Invoke(Local(2011, 1, 20)));
    }

    // it("time.tickFormat()(date) formats date on midnight")
    [Fact]
    public void TimeTickFormatDateFormatsDateOnMidnight()
    {
        var f = D3.ScaleTime().TickFormat();
        Assert.Equal("Wed 02", f.Invoke(Local(2011, 1, 2)));
        Assert.Equal("Thu 03", f.Invoke(Local(2011, 1, 3)));
        Assert.Equal("Fri 04", f.Invoke(Local(2011, 1, 4)));
    }

    // it("time.tickFormat()(date) formats hour on minute zero")
    [Fact]
    public void TimeTickFormatDateFormatsHourOnMinuteZero()
    {
        var f = D3.ScaleTime().TickFormat();
        Assert.Equal("11 AM", f.Invoke(Local(2011, 1, 2, 11)));
        Assert.Equal("12 PM", f.Invoke(Local(2011, 1, 2, 12)));
        Assert.Equal("01 PM", f.Invoke(Local(2011, 1, 2, 13)));
    }

    // it("time.tickFormat()(date) formats minute on second zero")
    [Fact]
    public void TimeTickFormatDateFormatsMinuteOnSecondZero()
    {
        var f = D3.ScaleTime().TickFormat();
        Assert.Equal("11:59", f.Invoke(Local(2011, 1, 2, 11, 59)));
        Assert.Equal("12:01", f.Invoke(Local(2011, 1, 2, 12,  1)));
        Assert.Equal("12:02", f.Invoke(Local(2011, 1, 2, 12,  2)));
    }

    // it("time.tickFormat()(date) otherwise, formats second")
    [Fact]
    public void TimeTickFormatDateOtherwiseFormatsSecond()
    {
        var f = D3.ScaleTime().TickFormat();
        Assert.Equal(":09", f.Invoke(Local(2011, 1, 2, 12,  1,  9)));
        Assert.Equal(":10", f.Invoke(Local(2011, 1, 2, 12,  1, 10)));
        Assert.Equal(":11", f.Invoke(Local(2011, 1, 2, 12,  1, 11)));
    }

    // it("time.tickFormat(count, specifier) returns a time format for the specified specifier")
    [Fact]
    public void TimeTickFormatCountSpecifierReturnsATimeFormatForTheSpecifiedSpecifier()
    {
        var f = D3.ScaleTime().TickFormat(10, "%c");
        Assert.Equal("2/2/2011, 12:00:00 PM", f.Invoke(Local(2011, 1, 2, 12)));
    }
}
