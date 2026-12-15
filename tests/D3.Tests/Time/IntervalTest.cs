// Port of d3-time/test/interval-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeIntervalTest
{
    // it("timeInterval() is equivalent to timeInterval.floor(new Date)")
    [Fact]
    public void TimeIntervalIsEquivalentToTimeIntervalFloorNewDate()
    {
        var t = new JsDate();
        Assert.Equal(D3.TimeYear.Floor(t).ToDateTime(), D3.TimeYear.Invoke());
    }

    // it("timeInterval(date) is equivalent to timeInterval.floor(date)")
    [Fact]
    public void TimeIntervalDateIsEquivalentToTimeIntervalFloorDate()
    {
        var t = new JsDate();
        Assert.Equal(D3.TimeYear.Floor(t).GetTime(), D3.TimeYear.Invoke(t).GetTime());
        var dt = DateTime.UtcNow;
        Assert.Equal(D3.TimeYear.Floor(dt), D3.TimeYear.Invoke(dt));
    }

    // it("timeInterval(floor, offset) returns a custom time interval")
    [Fact]
    public void TimeIntervalFloorOffsetReturnsACustomTimeInterval()
    {
        var i = D3.TimeInterval(date =>
        {
            date.SetUTCMinutes(0, 0, 0);
        }, (date, step) =>
        {
            date.SetUTCHours(date.GetUTCHours() + step);
        });
        Assert.Equal(Utc(2015, 0, 1, 12), i.Invoke(Utc(2015, 0, 1, 12, 34, 56, 789)));
    }

    // it("timeInterval(floor, offset) does not define a count method")
    [Fact]
    public void TimeIntervalFloorOffsetDoesNotDefineACountMethod()
    {
        var i = D3.TimeInterval(date =>
        {
            date.SetUTCMinutes(0, 0, 0);
        }, (date, step) =>
        {
            date.SetUTCHours(date.GetUTCHours() + step);
        });
        // JS: assert(!("count" in i)). In C# the two-function factory returns a TimeInterval, which is not a
        // CountableTimeInterval and so has no Count (or Every) member.
        Assert.IsNotType<CountableTimeInterval>(i);
        Assert.Null(typeof(TimeInterval).GetMethod("Count"));
    }

    // it("timeInterval(floor, offset) floors the step before passing it to offset")
    [Fact]
    public void TimeIntervalFloorOffsetFloorsTheStepBeforePassingItToOffset()
    {
        var steps = new List<double>();
        var i = D3.TimeInterval(date =>
        {
            date.SetUTCMinutes(0, 0, 0);
        }, (date, step) =>
        {
            steps.Add(+step);
            date.SetUTCHours(date.GetUTCHours() + step);
        });
        Assert.Equal(Utc(2015, 0, 1, 13, 34, 56, 789), i.Offset(Utc(2015, 0, 1, 12, 34, 56, 789), 1.5));
        Assert.Equal(new DateTime[]
        {
            Utc(2015, 0, 1, 12),
            Utc(2015, 0, 1, 13),
            Utc(2015, 0, 1, 14)
        }, i.Range(Utc(2015, 0, 1, 12), Utc(2015, 0, 1, 15), 1.5));
        Assert.True(steps.All(step => step == 1));
    }

    // it("timeInterval(floor, offset, count) defines a count method")
    [Fact]
    public void TimeIntervalFloorOffsetCountDefinesACountMethod()
    {
        var i = D3.TimeInterval(date =>
        {
            date.SetUTCMinutes(0, 0, 0);
        }, (date, step) =>
        {
            date.SetUTCHours(date.GetUTCHours() + step);
        }, (start, end) =>
        {
            return (end - start) / 36e5;
        });
        Assert.Equal(3, i.Count(Utc(2015, 0, 1, 12, 34), Utc(2015, 0, 1, 15, 56)));
    }

    // it("timeInterval(floor, offset, count) floors dates before passing them to count")
    [Fact]
    public void TimeIntervalFloorOffsetCountFloorsDatesBeforePassingThemToCount()
    {
        var dates = new List<DateTime>();
        var i = D3.TimeInterval(date =>
        {
            date.SetUTCMinutes(0, 0, 0);
        }, (date, step) =>
        {
            date.SetUTCHours(date.GetUTCHours() + step);
        }, (start, end) =>
        {
            dates.Add(Ms(+start));
            dates.Add(Ms(+end));
            return (end - start) / 36e5;
        });
        i.Count(Utc(2015, 0, 1, 12, 34), Utc(2015, 0, 1, 15, 56));
        Assert.Equal(new DateTime[]
        {
            Utc(2015, 0, 1, 12),
            Utc(2015, 0, 1, 15)
        }, dates);
    }

    // it("timeInterval.every(step) returns null if step is invalid")
    [Fact]
    public void TimeIntervalEveryStepReturnsNullIfStepIsInvalid()
    {
        // JS every() / every(undefined) coerce to NaN and every(null) to 0; C# passes those numbers.
        Assert.Null(D3.TimeDay.Every(double.NaN)); // every()
        Assert.Null(D3.TimeMinute.Every(0)); // every(null)
        Assert.Null(D3.TimeSecond.Every(double.NaN)); // every(undefined)
        Assert.Null(D3.TimeDay.Every(double.NaN));
        Assert.Null(D3.TimeMinute.Every(0));
        Assert.Null(D3.TimeSecond.Every(0.8));
        Assert.Null(D3.TimeHour.Every(-1));
    }

    // it("timeInterval.every(step) returns interval if step is one")
    [Fact]
    public void TimeIntervalEveryStepReturnsIntervalIfStepIsOne()
    {
        Assert.Same(D3.TimeDay, D3.TimeDay.Every(Js.ToNumber("1"))); // JS every("1"): the string is coerced to a number
        Assert.Same(D3.TimeMinute, D3.TimeMinute.Every(1));
        Assert.Same(D3.TimeSecond, D3.TimeSecond.Every(1.8));
    }

    // it("timeInterval.every(step).range(invalid, invalid) returns the empty array")
    [Fact]
    public void TimeIntervalEveryStepRangeInvalidInvalidReturnsTheEmptyArray()
    {
        Assert.Empty(D3.TimeMinute.Every(15)!.Range(double.NaN, double.NaN));
    }

    // it("timeInterval.every(…).offset(date, step) returns the expected value when step is positive")
    [Fact]
    public void TimeIntervalEveryOffsetDateStepReturnsTheExpectedValueWhenStepIsPositive()
    {
        var i = D3.TimeMinute.Every(15)!;
        Assert.Equal(Local(2015, 0, 1, 12, 34), i.Offset(Local(2015, 0, 1, 12, 34), 0));
        Assert.Equal(Local(2015, 0, 1, 12, 45), i.Offset(Local(2015, 0, 1, 12, 34), 1));
        Assert.Equal(Local(2015, 0, 1, 13,  0), i.Offset(Local(2015, 0, 1, 12, 34), 2));
        Assert.Equal(Local(2015, 0, 1, 13, 15), i.Offset(Local(2015, 0, 1, 12, 34), 3));
        Assert.Equal(Local(2015, 0, 1, 13, 30), i.Offset(Local(2015, 0, 1, 12, 34), 4));
        Assert.Equal(Local(2015, 0, 1, 13, 45), i.Offset(Local(2015, 0, 1, 12, 34), 5));
    }

    // it("timeInterval.every(…).offset(date, step) returns the expected value when step is negative")
    [Fact]
    public void TimeIntervalEveryOffsetDateStepReturnsTheExpectedValueWhenStepIsNegative()
    {
        var i = D3.TimeMinute.Every(15)!;
        Assert.Equal(Local(2015, 0, 1, 12, 30), i.Offset(Local(2015, 0, 1, 12, 34), -1));
        Assert.Equal(Local(2015, 0, 1, 12, 15), i.Offset(Local(2015, 0, 1, 12, 34), -2));
        Assert.Equal(Local(2015, 0, 1, 12,  0), i.Offset(Local(2015, 0, 1, 12, 34), -3));
    }

    // it("timeInterval.every(…).offset(date, step) returns the expected value when step is not an integer")
    [Fact]
    public void TimeIntervalEveryOffsetDateStepReturnsTheExpectedValueWhenStepIsNotAnInteger()
    {
        var i = D3.TimeMinute.Every(15)!;
        Assert.Equal(Local(2015, 0, 1, 12, 45), i.Offset(Local(2015, 0, 1, 12, 34), 1.2));
        Assert.Equal(Local(2015, 0, 1, 12, 30), i.Offset(Local(2015, 0, 1, 12, 34), -0.8));
    }
}
