// Port of d3-timer/test/timeout-test.js
using static D3Net.Tests.TimerAsserts;
using static D3Net.Tests.JsTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class TimeoutTest
{
    // it("timeout(callback) invokes the callback once")
    [Fact]
    public Task Timeout_InvokesTheCallbackOnce() => Async(end =>
    {
        int count = 0;
        D3.Timeout(_ =>
        {
            Assert.Equal(1, ++count);
            end();
        });
    });

    // it("timeout(callback, delay) invokes the callback once after the specified delay")
    [Fact]
    public Task Timeout_Delay_InvokesTheCallbackOnceAfterTheSpecifiedDelay() => Async(end =>
    {
        double then = D3.Now(), delay = 50;
        D3.Timeout(_ =>
        {
            AssertInRange(D3.Now() - then, delay - 10, delay + 10);
            end();
        }, delay);
    });

    // it("timeout(callback, delay, time) invokes the callback once after the specified delay relative to the given time")
    [Fact]
    public Task Timeout_DelayTime_InvokesTheCallbackOnceAfterTheDelayRelativeToTheGivenTime() => Async(end =>
    {
        double then = D3.Now() + 50, delay = 50;
        D3.Timeout(_ =>
        {
            AssertInRange(D3.Now() - then, delay - 10, delay + 10);
            end();
        }, delay, then);
    });

    // it("timeout(callback) uses the undefined context for the callback")
    [Fact]
    public Task Timeout_UsesTheUndefinedContextForTheCallback() => Async(end =>
    {
        // JS asserts `this === undefined`. A C# Action<double> has no `this` context at all, which is the typed
        // equivalent; the test still checks that the callback is invoked.
        D3.Timeout(_ =>
        {
            end();
        });
    });

    // it("timeout(callback) passes the callback the elapsed time")
    [Fact]
    public Task Timeout_PassesTheCallbackTheElapsedTime() => Async(end =>
    {
        double then = D3.Now();
        D3.Timeout(elapsed =>
        {
            Assert.Equal(D3.Now() - then, elapsed);
            end();
        });
    });

    // it("timeout(callback) returns a timer")
    [Fact]
    public Task Timeout_ReturnsATimer() => Async(end =>
    {
        int count = 0;
        var t = D3.Timeout(_ => { ++count; });
        Assert.IsType<Timer>(t);
        t.Stop();
        SetTimeout0(() =>
        {
            Assert.Equal(0, count);
            end();
        }, 100);
    });
}
