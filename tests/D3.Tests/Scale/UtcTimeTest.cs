// Port of d3-scale/test/utcTime-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class ScaleUtcTimeTest
{
    // it("scaleUtc.invert() rounds to the nearest millisecond")
    [Fact]
    public void ScaleUtcInvertRoundsToTheNearestMillisecond()
    {
        var x = D3.ScaleUtc().Domain([new DateTime(2022, 8, 31, 22, 0, 0, DateTimeKind.Utc), new DateTime(2022, 9, 30, 21, 59, 59, 999, DateTimeKind.Utc)]).Range([0, 946]);
        var date = new DateTime(2022, 9, 4, 22, 0, 0, DateTimeKind.Utc);
        Assert.Equal(date, x.Invert(x.Invoke(date)));
    }

    // it("scaleUtc.domain() rounds to the nearest millisecond")
    [Fact]
    public void ScaleUtcDomainRoundsToTheNearestMillisecond()
    {
        var x = D3.ScaleUtc().Domain([1661983200000.1, 1664575199999.9]).Range([0, 946]);
        Assert.Equal((DateTime[])[Ms(1661983200000), Ms(1664575200000)], x.Domain());
    }

    // it("scaleUtc.nice() is an alias for scaleUtc.nice(10)")
    [Fact]
    public void ScaleUtcNiceIsAnAliasForScaleUtcNice10()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1, 0, 17), Utc(2009, 0, 1, 23, 42)]);
        Assert.Equal((DateTime[])[Utc(2009, 0, 1), Utc(2009, 0, 2)], x.Nice().Domain());
    }

    // it("scaleUtc.nice() can nice sub-second domains")
    [Fact]
    public void ScaleUtcNiceCanNiceSubSecondDomains()
    {
        var x = D3.ScaleUtc().Domain([Utc(2013, 0, 1, 12, 0, 0, 0), Utc(2013, 0, 1, 12, 0, 0, 128)]);
        Assert.Equal((DateTime[])[Utc(2013, 0, 1, 12, 0, 0, 0), Utc(2013, 0, 1, 12, 0, 0, 130)], x.Nice().Domain());
    }

    // it("scaleUtc.nice() can nice multi-year domains")
    [Fact]
    public void ScaleUtcNiceCanNiceMultiYearDomains()
    {
        var x = D3.ScaleUtc().Domain([Utc(2001, 0, 1), Utc(2138, 0, 1)]);
        Assert.Equal((DateTime[])[Utc(2000, 0, 1), Utc(2140, 0, 1)], x.Nice().Domain());
    }

    // it("scaleUtc.nice() can nice empty domains")
    [Fact]
    public void ScaleUtcNiceCanNiceEmptyDomains()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1, 0, 12), Utc(2009, 0, 1, 0, 12)]);
        Assert.Equal((DateTime[])[Utc(2009, 0, 1, 0, 12), Utc(2009, 0, 1, 0, 12)], x.Nice().Domain());
    }

    // it("scaleUtc.nice(count) nices using the specified tick count")
    [Fact]
    public void ScaleUtcNiceCountNicesUsingTheSpecifiedTickCount()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1, 0, 17), Utc(2009, 0, 1, 23, 42)]);
        Assert.Equal((DateTime[])[Utc(2009, 0, 1, 0, 15), Utc(2009, 0, 1, 23, 45)], x.Nice(100).Domain());
        Assert.Equal((DateTime[])[Utc(2009, 0, 1), Utc(2009, 0, 2)], x.Nice(10).Domain());
    }

    // it("scaleUtc.nice(interval) nices using the specified time interval")
    [Fact]
    public void ScaleUtcNiceIntervalNicesUsingTheSpecifiedTimeInterval()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1, 0, 12), Utc(2009, 0, 1, 23, 48)]);
        Assert.Equal((DateTime[])[Utc(2009, 0, 1), Utc(2009, 0, 2)], x.Nice(D3.UtcDay).Domain());
        Assert.Equal((DateTime[])[Utc(2008, 11, 28), Utc(2009, 0, 4)], x.Nice(D3.UtcWeek).Domain());
        Assert.Equal((DateTime[])[Utc(2008, 11, 1), Utc(2009, 1, 1)], x.Nice(D3.UtcMonth).Domain());
        Assert.Equal((DateTime[])[Utc(2008, 0, 1), Utc(2010, 0, 1)], x.Nice(D3.UtcYear).Domain());
    }

    // it("scaleUtc.nice(interval) can nice empty domains")
    [Fact]
    public void ScaleUtcNiceIntervalCanNiceEmptyDomains()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1, 0, 12), Utc(2009, 0, 1, 0, 12)]);
        Assert.Equal((DateTime[])[Utc(2009, 0, 1), Utc(2009, 0, 2)], x.Nice(D3.UtcDay).Domain());
    }

    // it("scaleUtc.nice(interval) can nice a polylinear domain, only affecting its extent")
    [Fact]
    public void ScaleUtcNiceIntervalCanNiceAPolylinearDomainOnlyAffectingItsExtent()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1, 0, 12), Utc(2009, 0, 1, 23, 48), Utc(2009, 0, 2, 23, 48)]).Nice(D3.UtcDay);
        Assert.Equal((DateTime[])[Utc(2009, 0, 1), Utc(2009, 0, 1, 23, 48), Utc(2009, 0, 3)], x.Domain());
    }

    // it("scaleUtc.nice(interval.every(step)) nices using the specified time interval and step")
    [Fact]
    public void ScaleUtcNiceIntervalEveryStepNicesUsingTheSpecifiedTimeIntervalAndStep()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1, 0, 12), Utc(2009, 0, 1, 23, 48)]);
        Assert.Equal((DateTime[])[Utc(2009, 0, 1), Utc(2009, 0, 4)], x.Nice(D3.UtcDay.Every(3)!).Domain());
        Assert.Equal((DateTime[])[Utc(2008, 11, 21), Utc(2009, 0, 4)], x.Nice(D3.UtcWeek.Every(2)!).Domain());
        Assert.Equal((DateTime[])[Utc(2008, 9, 1), Utc(2009, 3, 1)], x.Nice(D3.UtcMonth.Every(3)!).Domain());
        Assert.Equal((DateTime[])[Utc(2000, 0, 1), Utc(2010, 0, 1)], x.Nice(D3.UtcYear.Every(10)!).Domain());
    }

    // it("scaleUtc.copy() isolates changes to the domain")
    [Fact]
    public void ScaleUtcCopyIsolatesChangesToTheDomain()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1), Utc(2010, 0, 1)]); var y = x.Copy();
        x.Domain([Utc(2010, 0, 1), Utc(2011, 0, 1)]);
        Assert.Equal((DateTime[])[Utc(2009, 0, 1), Utc(2010, 0, 1)], y.Domain());
        Assert.Equal(0, x.Invoke(Utc(2010, 0, 1)));
        Assert.Equal(1, y.Invoke(Utc(2010, 0, 1)));
        y.Domain([Utc(2011, 0, 1), Utc(2012, 0, 1)]);
        Assert.Equal(1, x.Invoke(Utc(2011, 0, 1)));
        Assert.Equal(0, y.Invoke(Utc(2011, 0, 1)));
        Assert.Equal((DateTime[])[Utc(2010, 0, 1), Utc(2011, 0, 1)], x.Domain());
        Assert.Equal((DateTime[])[Utc(2011, 0, 1), Utc(2012, 0, 1)], y.Domain());
    }

    // it("scaleUtc.copy() isolates changes to the range")
    [Fact]
    public void ScaleUtcCopyIsolatesChangesToTheRange()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1), Utc(2010, 0, 1)]); var y = x.Copy();
        x.Range([1, 2]);
        Assert.Equal(Utc(2009, 0, 1), x.Invert(1));
        Assert.Equal(Utc(2010, 0, 1), y.Invert(1));
        Assert.Equal((double[])[0, 1], y.Range());
        y.Range([2, 3]);
        Assert.Equal(Utc(2010, 0, 1), x.Invert(2));
        Assert.Equal(Utc(2009, 0, 1), y.Invert(2));
        Assert.Equal((double[])[1, 2], x.Range());
        Assert.Equal((double[])[2, 3], y.Range());
    }

    // it("scaleUtc.copy() isolates changes to the interpolator")
    [Fact]
    public void ScaleUtcCopyIsolatesChangesToTheInterpolator()
    {
        var x = D3.ScaleUtc<string>().Domain([Utc(2009, 0, 1), Utc(2010, 0, 1)]).Range(["red", "blue"]);
        var i = x.Interpolate();
        var y = x.Copy();
        x.Interpolate(D3.InterpolateHsl);
        Assert.Equal("rgb(255, 0, 253)", x.Invoke(Utc(2009, 6, 1)));
        Assert.Equal("rgb(129, 0, 126)", y.Invoke(Utc(2009, 6, 1)));
        Assert.Same(i, y.Interpolate());
    }

    // it("scaleUtc.copy() isolates changes to clamping")
    [Fact]
    public void ScaleUtcCopyIsolatesChangesToClamping()
    {
        var x = D3.ScaleUtc().Domain([Utc(2009, 0, 1), Utc(2010, 0, 1)]).Clamp(true); var y = x.Copy();
        x.Clamp(false);
        Assert.Equal(2, x.Invoke(Utc(2011, 0, 1)));
        Assert.Equal(1, y.Invoke(Utc(2011, 0, 1)));
        Assert.True(y.Clamp());
        y.Clamp(false);
        Assert.Equal(2, x.Invoke(Utc(2011, 0, 1)));
        Assert.Equal(2, y.Invoke(Utc(2011, 0, 1)));
        Assert.False(x.Clamp());
    }

    // it("scaleUtc.ticks(interval) observes the specified tick interval")
    [Fact]
    public void ScaleUtcTicksIntervalObservesTheSpecifiedTickInterval()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 1, 0), Utc(2011, 0, 1, 12, 4, 4)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 1),
                Utc(2011, 0, 1, 12, 2),
                Utc(2011, 0, 1, 12, 3),
                Utc(2011, 0, 1, 12, 4)
        ], x.Ticks(D3.UtcMinute));
    }

    // it("scaleUtc.ticks(interval) observes the specified named tick interval")
    [Fact]
    public void ScaleUtcTicksIntervalObservesTheSpecifiedNamedTickInterval()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 1, 0), Utc(2011, 0, 1, 12, 4, 4)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 1),
                Utc(2011, 0, 1, 12, 2),
                Utc(2011, 0, 1, 12, 3),
                Utc(2011, 0, 1, 12, 4)
        ], x.Ticks(D3.UtcMinute));
    }

    // it("scaleUtc.ticks(interval.every(step)) observes the specified tick interval and step")
    [Fact]
    public void ScaleUtcTicksIntervalEveryStepObservesTheSpecifiedTickIntervalAndStep()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 33, 4)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 0),
                Utc(2011, 0, 1, 12, 10),
                Utc(2011, 0, 1, 12, 20),
                Utc(2011, 0, 1, 12, 30)
        ], x.Ticks(D3.UtcMinute.Every(10)!));
    }

    // it("scaleUtc.ticks(count) can generate sub-second ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerateSubSecondTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 0, 1)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 0, 0,   0),
                Utc(2011, 0, 1, 12, 0, 0, 200),
                Utc(2011, 0, 1, 12, 0, 0, 400),
                Utc(2011, 0, 1, 12, 0, 0, 600),
                Utc(2011, 0, 1, 12, 0, 0, 800),
                Utc(2011, 0, 1, 12, 0, 1,   0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 1-second ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate1SecondTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 0, 4)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 0, 0),
                Utc(2011, 0, 1, 12, 0, 1),
                Utc(2011, 0, 1, 12, 0, 2),
                Utc(2011, 0, 1, 12, 0, 3),
                Utc(2011, 0, 1, 12, 0, 4)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 5-second ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate5SecondTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 0, 20)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 0, 0),
                Utc(2011, 0, 1, 12, 0, 5),
                Utc(2011, 0, 1, 12, 0, 10),
                Utc(2011, 0, 1, 12, 0, 15),
                Utc(2011, 0, 1, 12, 0, 20)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 15-second ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate15SecondTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 0, 50)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 0, 0),
                Utc(2011, 0, 1, 12, 0, 15),
                Utc(2011, 0, 1, 12, 0, 30),
                Utc(2011, 0, 1, 12, 0, 45)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 30-second ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate30SecondTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 0, 0), Utc(2011, 0, 1, 12, 1, 50)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 0, 0),
                Utc(2011, 0, 1, 12, 0, 30),
                Utc(2011, 0, 1, 12, 1, 0),
                Utc(2011, 0, 1, 12, 1, 30)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 1-minute ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate1MinuteTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 0, 27), Utc(2011, 0, 1, 12, 4, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 1),
                Utc(2011, 0, 1, 12, 2),
                Utc(2011, 0, 1, 12, 3),
                Utc(2011, 0, 1, 12, 4)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 5-minute ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate5MinuteTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 3, 27), Utc(2011, 0, 1, 12, 21, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 5),
                Utc(2011, 0, 1, 12, 10),
                Utc(2011, 0, 1, 12, 15),
                Utc(2011, 0, 1, 12, 20)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 15-minute ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate15MinuteTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 8, 27), Utc(2011, 0, 1, 13, 4, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 15),
                Utc(2011, 0, 1, 12, 30),
                Utc(2011, 0, 1, 12, 45),
                Utc(2011, 0, 1, 13, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 30-minute ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate30MinuteTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 28, 27), Utc(2011, 0, 1, 14, 4, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 12, 30),
                Utc(2011, 0, 1, 13, 0),
                Utc(2011, 0, 1, 13, 30),
                Utc(2011, 0, 1, 14, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 1-hour ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate1HourTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 12, 28, 27), Utc(2011, 0, 1, 16, 34, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 13, 0),
                Utc(2011, 0, 1, 14, 0),
                Utc(2011, 0, 1, 15, 0),
                Utc(2011, 0, 1, 16, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 3-hour ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate3HourTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 14, 28, 27), Utc(2011, 0, 2, 1, 34, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 15, 0),
                Utc(2011, 0, 1, 18, 0),
                Utc(2011, 0, 1, 21, 0),
                Utc(2011, 0, 2, 0, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 6-hour ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate6HourTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 16, 28, 27), Utc(2011, 0, 2, 14, 34, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 18, 0),
                Utc(2011, 0, 2, 0, 0),
                Utc(2011, 0, 2, 6, 0),
                Utc(2011, 0, 2, 12, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 12-hour ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate12HourTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 16, 28, 27), Utc(2011, 0, 3, 21, 34, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 2, 0, 0),
                Utc(2011, 0, 2, 12, 0),
                Utc(2011, 0, 3, 0, 0),
                Utc(2011, 0, 3, 12, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 1-day ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate1DayTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 16, 28, 27), Utc(2011, 0, 5, 21, 34, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 2, 0, 0),
                Utc(2011, 0, 3, 0, 0),
                Utc(2011, 0, 4, 0, 0),
                Utc(2011, 0, 5, 0, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 2-day ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate2DayTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 2, 16, 28, 27), Utc(2011, 0, 9, 21, 34, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 4, 0, 0),
                Utc(2011, 0, 6, 0, 0),
                Utc(2011, 0, 8, 0, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 1-week ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate1WeekTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 1, 16, 28, 27), Utc(2011, 0, 23, 21, 34, 12)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 2, 0, 0),
                Utc(2011, 0, 9, 0, 0),
                Utc(2011, 0, 16, 0, 0),
                Utc(2011, 0, 23, 0, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 1-month ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate1MonthTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2011, 0, 18), Utc(2011, 4, 2)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 1, 1, 0, 0),
                Utc(2011, 2, 1, 0, 0),
                Utc(2011, 3, 1, 0, 0),
                Utc(2011, 4, 1, 0, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 3-month ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate3MonthTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2010, 11, 18), Utc(2011, 10, 2)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 0, 0),
                Utc(2011, 3, 1, 0, 0),
                Utc(2011, 6, 1, 0, 0),
                Utc(2011, 9, 1, 0, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate 1-year ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerate1YearTicks()
    {
        var x = D3.ScaleUtc().Domain([Utc(2010, 11, 18), Utc(2014, 2, 2)]);
        Assert.Equal((DateTime[])[
                Utc(2011, 0, 1, 0, 0),
                Utc(2012, 0, 1, 0, 0),
                Utc(2013, 0, 1, 0, 0),
                Utc(2014, 0, 1, 0, 0)
        ], x.Ticks(4));
    }

    // it("scaleUtc.ticks(count) can generate multi-year ticks")
    [Fact]
    public void ScaleUtcTicksCountCanGenerateMultiYearTicks()
    {
        var x = D3.ScaleUtc().Domain([UtcJs(0, 11, 18), UtcJs(2014, 2, 2)]);
        Assert.Equal((DateTime[])[
                Utc( 500, 0, 1, 0, 0),
                Utc(1000, 0, 1, 0, 0),
                Utc(1500, 0, 1, 0, 0),
                Utc(2000, 0, 1, 0, 0)
        ], x.Ticks(6));
    }

    // it("scaleUtc.ticks(count) returns one tick for an empty domain")
    [Fact]
    public void ScaleUtcTicksCountReturnsOneTickForAnEmptyDomain()
    {
        var x = D3.ScaleUtc().Domain([Utc(2014, 2, 2), Utc(2014, 2, 2)]);
        Assert.Equal((DateTime[])[Utc(2014, 2, 2)], x.Ticks(6));
    }

    // it("scaleUtc.tickFormat()(date) formats year on New Year's")
    [Fact]
    public void ScaleUtcTickFormatDateFormatsYearOnNewYearS()
    {
        var f = D3.ScaleUtc().TickFormat();
        Assert.Equal("2011", f.Invoke(Utc(2011, 0, 1)));
        Assert.Equal("2012", f.Invoke(Utc(2012, 0, 1)));
        Assert.Equal("2013", f.Invoke(Utc(2013, 0, 1)));
    }

    // it("scaleUtc.tickFormat()(date) formats month on the 1st of each month")
    [Fact]
    public void ScaleUtcTickFormatDateFormatsMonthOnThe1stOfEachMonth()
    {
        var f = D3.ScaleUtc().TickFormat();
        Assert.Equal("February", f.Invoke(Utc(2011, 1, 1)));
        Assert.Equal("March", f.Invoke(Utc(2011, 2, 1)));
        Assert.Equal("April", f.Invoke(Utc(2011, 3, 1)));
    }

    // it("scaleUtc.tickFormat()(date) formats week on Sunday midnight")
    [Fact]
    public void ScaleUtcTickFormatDateFormatsWeekOnSundayMidnight()
    {
        var f = D3.ScaleUtc().TickFormat();
        Assert.Equal("Feb 06", f.Invoke(Utc(2011, 1, 6)));
        Assert.Equal("Feb 13", f.Invoke(Utc(2011, 1, 13)));
        Assert.Equal("Feb 20", f.Invoke(Utc(2011, 1, 20)));
    }

    // it("scaleUtc.tickFormat()(date) formats date on midnight")
    [Fact]
    public void ScaleUtcTickFormatDateFormatsDateOnMidnight()
    {
        var f = D3.ScaleUtc().TickFormat();
        Assert.Equal("Wed 02", f.Invoke(Utc(2011, 1, 2)));
        Assert.Equal("Thu 03", f.Invoke(Utc(2011, 1, 3)));
        Assert.Equal("Fri 04", f.Invoke(Utc(2011, 1, 4)));
    }

    // it("scaleUtc.tickFormat()(date) formats hour on minute zero")
    [Fact]
    public void ScaleUtcTickFormatDateFormatsHourOnMinuteZero()
    {
        var f = D3.ScaleUtc().TickFormat();
        Assert.Equal("11 AM", f.Invoke(Utc(2011, 1, 2, 11)));
        Assert.Equal("12 PM", f.Invoke(Utc(2011, 1, 2, 12)));
        Assert.Equal("01 PM", f.Invoke(Utc(2011, 1, 2, 13)));
    }

    // it("scaleUtc.tickFormat()(date) formats minute on second zero")
    [Fact]
    public void ScaleUtcTickFormatDateFormatsMinuteOnSecondZero()
    {
        var f = D3.ScaleUtc().TickFormat();
        Assert.Equal("11:59", f.Invoke(Utc(2011, 1, 2, 11, 59)));
        Assert.Equal("12:01", f.Invoke(Utc(2011, 1, 2, 12,  1)));
        Assert.Equal("12:02", f.Invoke(Utc(2011, 1, 2, 12,  2)));
    }

    // it("scaleUtc.tickFormat()(date) otherwise, formats second")
    [Fact]
    public void ScaleUtcTickFormatDateOtherwiseFormatsSecond()
    {
        var f = D3.ScaleUtc().TickFormat();
        Assert.Equal(":09", f.Invoke(Utc(2011, 1, 2, 12,  1,  9)));
        Assert.Equal(":10", f.Invoke(Utc(2011, 1, 2, 12,  1, 10)));
        Assert.Equal(":11", f.Invoke(Utc(2011, 1, 2, 12,  1, 11)));
    }

    // it("scaleUtc.tickFormat(count, specifier) returns a time format for the specified specifier")
    [Fact]
    public void ScaleUtcTickFormatCountSpecifierReturnsATimeFormatForTheSpecifiedSpecifier()
    {
        var f = D3.ScaleUtc().TickFormat(10, "%c");
        Assert.Equal("2/2/2011, 12:00:00 PM", f.Invoke(Utc(2011, 1, 2, 12)));
    }
}
