// Port of d3-timer/test/interval-test.js
using static D3Net.Tests.TimerAsserts;
using static D3Net.Tests.JsTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class IntervalTest
{
    // It’s difficult to test the timing behavior reliably, since there can be small
    // hiccups that cause a timer to be delayed. So we test only the mean rate.
    // it("interval(callback) invokes the callback about every 17ms")
    [Fact]
    public Task Interval_InvokesTheCallbackAboutEvery17ms() => Async(end =>
    {
        double then = D3.Now();
        int count = 0;
        Timer t = null!;
        t = D3.Interval(_ =>
        {
            if (++count > 10)
            {
                t.Stop();
                AssertInRange(D3.Now() - then, (17 - 5) * count, (17 + 5) * count);
                end();
            }
        });
    });

    // it("interval(callback) invokes the callback until the timer is stopped")
    [Fact]
    public Task Interval_InvokesTheCallbackUntilTheTimerIsStopped() => Async(end =>
    {
        int count = 0;
        Timer t = null!;
        t = D3.Interval(_ =>
        {
            if (++count > 2)
            {
                t.Stop();
                end();
            }
        });
    });

    // it("interval(callback, delay) invokes the callback about every delay milliseconds")
    [Fact]
    public Task Interval_Delay_InvokesTheCallbackAboutEveryDelayMilliseconds() => Async(end =>
    {
        double then = D3.Now(), delay = 50;
        var nows = new List<double> { then };
        Timer t = null!;
        t = D3.Interval(_ =>
        {
            nows.Add(D3.Now());
            if (nows.Count > 10)
            {
                t.Stop();
                for (int i = 0; i < nows.Count; ++i) AssertInRange(nows[i] - then, delay * i - 20, delay * i + 20);
                end();
            }
        }, delay);
    });

    // it("interval(callback, delay, time) invokes the callback repeatedly after the specified delay relative to the given time")
    [Fact]
    public Task Interval_DelayTime_InvokesTheCallbackAfterTheDelayRelativeToTheGivenTime() => Async(end =>
    {
        double then = D3.Now() + 50, delay = 50;
        Timer t = null!;
        t = D3.Interval(_ =>
        {
            AssertInRange(D3.Now() - then, delay - 10, delay + 10);
            t.Stop();
            end();
        }, delay, then);
    });

    // it("interval(callback) uses the undefined context for the callback")
    [Fact]
    public Task Interval_UsesTheUndefinedContextForTheCallback() => Async(end =>
    {
        // JS asserts `this === undefined`; a C# Action<double> has no `this` context (typed equivalent).
        Timer t = null!;
        t = D3.Interval(_ =>
        {
            t.Stop();
            end();
        });
    });

    // it("interval(callback) passes the callback the elapsed time")
    [Fact]
    public Task Interval_PassesTheCallbackTheElapsedTime() => Async(end =>
    {
        double then = D3.Now();
        Timer t = null!;
        t = D3.Interval(elapsed =>
        {
            Assert.Equal(D3.Now() - then, elapsed);
            t.Stop();
            end();
        }, 100);
    });

    // it("interval(callback) returns a timer")
    [Fact]
    public Task Interval_ReturnsATimer() => Async(end =>
    {
        int count = 0;
        var t = D3.Interval(_ => { ++count; });
        Assert.IsType<Timer>(t);
        t.Stop();
        SetTimeout0(() =>
        {
            Assert.Equal(0, count);
            end();
        }, 100);
    });

    // it("interval(callback).restart restarts as an interval")
    [Fact]
    public Task Interval_Restart_RestartsAsAnInterval() => Async(end =>
    {
        double then = D3.Now(), delay = 50;
        var nows = new List<double> { then };
        Timer t = null!;
        Action<double> callback = _ =>
        {
            nows.Add(D3.Now());
            if (nows.Count > 10)
            {
                t.Stop();
                for (int i = 0; i < nows.Count; ++i) AssertInRange(nows[i] - then, delay * i - 20, delay * i + 20);
                end();
            }
        };
        t = D3.Interval(callback, delay);
        t.Stop();
        t.Restart(callback, delay);
    });
}
