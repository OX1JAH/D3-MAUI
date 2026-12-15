// Port of d3-timer/test/timer-test.js
using static D3Net.Tests.TimerAsserts;
using static D3Net.Tests.JsTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class TimerTest
{
    // it("timer(callback) returns an instanceof timer")
    [Fact]
    public Task Timer_ReturnsAnInstanceofTimer() => Sync(() =>
    {
        var t = D3.Timer(_ => { });
        Assert.IsType<Timer>(t);
        t.Stop();
    });

    // it("timer(callback) verifies that callback is a function")
    [Fact]
    public Task Timer_VerifiesThatCallbackIsAFunction() => Sync(() =>
    {
        // JS: timer() and timer(null) throw TypeError; C# has a single null (ArgumentException, same message).
        Assert.Equal("callback is not a function", Assert.Throws<ArgumentException>(() => { D3.Timer(null!); }).Message);
        // JS: timer("42") throws TypeError — a string cannot be passed where an Action<double> is expected in C#.
        Assert.Throws<ArgumentException>(() => { D3.Timer(null!, 0, 0); });
    });

    // It’s difficult to test the timing behavior reliably, since there can be small
    // hiccups that cause a timer to be delayed. So we test only the mean rate.
    // it("timer(callback) invokes the callback about every 17ms")
    [Fact]
    public Task Timer_InvokesTheCallbackAboutEvery17ms() => Async(end =>
    {
        double then = D3.Now();
        int count = 0;
        Timer t = null!;
        t = D3.Timer(_ =>
        {
            if (++count > 10)
            {
                t.Stop();
                AssertInRange(D3.Now() - then, (17 - 5) * count, (17 + 5) * count);
                end();
            }
        });
    });

    // it("timer(callback) invokes the callback until the timer is stopped")
    [Fact]
    public Task Timer_InvokesTheCallbackUntilTheTimerIsStopped() => Async(end =>
    {
        int count = 0;
        Timer t = null!;
        t = D3.Timer(_ =>
        {
            if (++count > 2)
            {
                t.Stop();
                end();
            }
        });
    });

    // it("timer(callback) uses the undefined context for the callback")
    [Fact]
    public Task Timer_UsesTheUndefinedContextForTheCallback() => Async(end =>
    {
        // JS asserts `this === undefined`; a C# Action<double> has no `this` context (typed equivalent).
        Timer t = null!;
        t = D3.Timer(_ =>
        {
            t.Stop();
            end();
        });
    });

    // it("timer(callback) passes the callback the elapsed time")
    [Fact]
    public Task Timer_PassesTheCallbackTheElapsedTime() => Async(end =>
    {
        double then = D3.Now();
        int count = 0;
        Timer t = null!;
        t = D3.Timer(elapsed =>
        {
            ++count;
            Assert.Equal(D3.Now() - then, elapsed);
            if (count > 10)
            {
                t.Stop();
                end();
            }
        });
    });

    // it("timer(callback, delay) first invokes the callback after the specified delay")
    [Fact]
    public Task Timer_Delay_FirstInvokesTheCallbackAfterTheSpecifiedDelay() => Async(end =>
    {
        double then = D3.Now(), delay = 150;
        Timer t = null!;
        t = D3.Timer(_ =>
        {
            t.Stop();
            AssertInRange(D3.Now() - then, delay - 10, delay + 10);
            end();
        }, delay);
    });

    // it("timer(callback, delay) computes the elapsed time relative to the delay")
    [Fact]
    public Task Timer_Delay_ComputesTheElapsedTimeRelativeToTheDelay() => Async(end =>
    {
        double delay = 150;
        Timer t = null!;
        t = D3.Timer(elapsed =>
        {
            t.Stop();
            AssertInRange(elapsed, 0, 10);
            end();
        }, delay);
    });

    // it("timer(callback, delay, time) computes the effective delay relative to the specified time")
    [Fact]
    public Task Timer_DelayTime_ComputesTheEffectiveDelayRelativeToTheSpecifiedTime() => Async(end =>
    {
        double delay = 150, skew = 200;
        Timer t = null!;
        t = D3.Timer(elapsed =>
        {
            t.Stop();
            AssertInRange(elapsed, skew - delay + 17 - 10, skew - delay + 17 + 10);
            end();
        }, delay, D3.Now() - skew);
    });

    // it("timer(callback) invokes callbacks in scheduling order during synchronous flush")
    [Fact]
    public Task Timer_InvokesCallbacksInSchedulingOrderDuringSynchronousFlush() => Sync(() =>
    {
        var results = new List<int>();
        Timer t0 = null!, t1 = null!, t2 = null!;
        t0 = D3.Timer(_ => { results.Add(1); t0.Stop(); });
        t1 = D3.Timer(_ => { results.Add(2); t1.Stop(); });
        t2 = D3.Timer(_ => { results.Add(3); t2.Stop(); });
        D3.TimerFlush();
        Assert.Equal(new[] { 1, 2, 3 }, results);
    });

    // it("timer(callback) invokes callbacks in scheduling order during asynchronous flush")
    [Fact]
    public Task Timer_InvokesCallbacksInSchedulingOrderDuringAsynchronousFlush() => Async(end =>
    {
        var results = new List<int>();
        Timer t0 = null!, t1 = null!, t2 = null!, t3 = null!;
        t0 = D3.Timer(_ => { results.Add(1); t0.Stop(); });
        t1 = D3.Timer(_ => { results.Add(2); t1.Stop(); });
        t2 = D3.Timer(_ => { results.Add(3); t2.Stop(); });
        t3 = D3.Timer(_ =>
        {
            t3.Stop();
            Assert.Equal(new[] { 1, 2, 3 }, results);
            end();
        });
    });

    // Even though these timers have different delays, they are still called back in
    // scheduling order when they are simultaneously active.
    // it("timer(callback, delay) invokes callbacks in scheduling order during asynchronous flush")
    [Fact]
    public Task Timer_Delay_InvokesCallbacksInSchedulingOrderDuringAsynchronousFlush() => Async(end =>
    {
        double then = D3.Now();
        List<int>? results = null;
        Timer t0 = null!, t1 = null!, t2 = null!, t3 = null!;
        t0 = D3.Timer(_ => { results = [1]; t0.Stop(); }, 60, then);
        t1 = D3.Timer(_ => { if (results != null) { results.Add(2); t1.Stop(); } }, 40, then);
        t2 = D3.Timer(_ => { if (results != null) { results.Add(3); t2.Stop(); } }, 80, then);
        t3 = D3.Timer(_ =>
        {
            t3.Stop();
            Assert.Equal(new[] { 1, 2, 3 }, results);
            end();
        }, 100, then);
    });

    // it("timer(callback) within a frame invokes the callback at the end of the same frame")
    [Fact]
    public Task Timer_WithinAFrameInvokesTheCallbackAtTheEndOfTheSameFrame() => Async(end =>
    {
        double then = D3.Now();
        Timer t0 = null!;
        t0 = D3.Timer(elapsed1 =>
        {
            // JS declares function(elapsed1, now1), but timers are called with only `elapsed`, so now1 (and now2)
            // are undefined: here null.
            double? now1 = null;
            double delay = D3.Now() - then;
            Timer t1 = null!;
            t1 = D3.Timer(elapsed2 =>
            {
                double? now2 = null;
                t1.Stop();
                Assert.Equal(0, elapsed2);
                Assert.Equal(now1, now2);
                AssertInRange(D3.Now() - then, delay, delay + 3);
                end();
            }, 0, now1);
            t0.Stop();
        });
    });

    // Note: assumes that Node doesn’t support requestAnimationFrame, falling back to setTimeout.
    // (C#: DefaultTimerHost frames are setTimeout(f, 17), and PatchedTimerHost routes them through the patch.)
    // it("timer(callback, delay) within a timerFlush() does not request duplicate frames")
    [Fact]
    public Task Timer_Delay_WithinATimerFlushDoesNotRequestDuplicateFrames() => Async(end =>
    {
        // A small delay before starting this test to give existing timers a chance to clear.
        SetTimeout0(() =>
        {
            int frames = 0;

            // This requests a frame, too, so do it before the test starts.
            D3.Now();

            TimerScheduler.Default.Host = new PatchedTimerHost((callback, delay) =>
            {
                ++frames;
                return DefaultTimerHost.Instance.SetTimeout(callback, delay);
            });

            Timer t0 = null!;
            t0 = D3.Timer(_ =>
            {
                // 2. The first timer is invoked synchronously by timerFlush, so only the
                // first frame—when this timer was created—has been requested.
                Assert.Equal(1, frames);

                t0.Stop();

                // 3. This timer was stopped during flush, so it doesn’t request a frame.
                Assert.Equal(1, frames);

                Timer t1 = null!;
                t1 = D3.Timer(_ =>
                {
                    // 6. Still only one frame has been requested so far: the second timer has
                    // a <17ms delay, and so was called back during the first frame requested
                    // by the first timer on creation. If the second timer had a longer delay,
                    // it might need another frame (or timeout) before invocation.
                    Assert.Equal(1, frames);

                    t1.Stop();

                    // 7. Stopping the second timer doesn’t immediately request a frame since
                    // we’re now within an implicit flush (initiated by this timer).
                    Assert.Equal(1, frames);

                    SetTimeout0(() =>
                    {
                        // 8. Since the timer queue was empty when we stopped the second timer,
                        // no additional frame was requested after the timers were flushed.
                        Assert.Equal(1, frames);

                        TimerScheduler.Default.Host = DefaultTimerHost.Instance;
                        end();
                    }, 50);
                }, 1);

                // 4. Creating a second timer during flush also doesn’t immediately request
                // a frame; the request would happen AFTER all the timers are called back,
                // and we still have the request active from when the first timer was
                // created, since the first timer is invoked synchronously.
                Assert.Equal(1, frames);
            });

            // 1. Creating the first timer requests the first frame.
            Assert.Equal(1, frames);

            D3.TimerFlush();

            // 5. Still only one frame active!
            Assert.Equal(1, frames);
        }, 100);
    });

    // Note: assumes that Node doesn’t support requestAnimationFrame, falling back to setTimeout.
    // it("timer(callback) switches to setTimeout for long delays")
    [Fact]
    public Task Timer_SwitchesToSetTimeoutForLongDelays() => Async(end =>
    {
        // A small delay before starting this test to give existing timers a chance to clear.
        SetTimeout0(() =>
        {
            int frames = 0, timeouts = 0;

            // This requests a frame, too, so do it before the test starts.
            D3.Now();

            TimerScheduler.Default.Host = new PatchedTimerHost((callback, delay) =>
            {
                if (delay == 17) ++frames; else ++timeouts;
                return DefaultTimerHost.Instance.SetTimeout(callback, delay);
            });

            Timer t0 = null!;
            t0 = D3.Timer(_ =>
            {
                // 2. The first timer had a delay >24ms, so after the first scheduling
                // frame, we used a longer timeout to wake up.
                Assert.Equal(1, frames);
                Assert.Equal(1, timeouts);

                t0.Stop();

                // 3. Stopping a timer during flush doesn’t request a new frame.
                Assert.Equal(1, frames);
                Assert.Equal(1, timeouts);

                Timer t1 = null!;
                t1 = D3.Timer(_ =>
                {
                    // 5. The second timer had a short delay, so it’s not immediately invoked
                    // during the same tick as the first timer; it gets a new frame.
                    Assert.Equal(2, frames);
                    Assert.Equal(1, timeouts);

                    t1.Stop();

                    // 6. Stopping a timer during flush doesn’t request a new frame.
                    Assert.Equal(2, frames);
                    Assert.Equal(1, timeouts);

                    SetTimeout0(() =>
                    {
                        // 7. Since the timer queue was empty when we stopped the second timer,
                        // no additional frame was requested after the timers were flushed.
                        Assert.Equal(2, frames);
                        Assert.Equal(1, timeouts);

                        TimerScheduler.Default.Host = DefaultTimerHost.Instance;
                        end();
                    }, 50);
                }, 1);

                // 4. Scheduling a new timer during flush doesn’t request a new frame;
                // that happens after all the timers have been invoked.
                Assert.Equal(1, frames);
                Assert.Equal(1, timeouts);
            }, 100);

            // 1. Creating the first timer requests the first frame. Even though the timer
            // has a long delay, we always use a frame to consolidate timer creation for
            // multiple timers. That way, if you schedule a bunch of timers with different
            // delays, we don’t thrash timeouts.
            Assert.Equal(1, frames);
            Assert.Equal(0, timeouts);
        }, 100);
    });

    // it("timer.stop() immediately stops the timer")
    [Fact]
    public Task Stop_ImmediatelyStopsTheTimer() => Async(end =>
    {
        int count = 0;
        var t = D3.Timer(_ => { ++count; });
        SetTimeout0(() =>
        {
            t.Stop();
            Assert.Equal(1, count);
            end();
        }, 24);
    });

    // it("timer.stop() recomputes the new wake time after one frame")
    [Fact]
    public Task Stop_RecomputesTheNewWakeTimeAfterOneFrame() => Async(end =>
    {
        // A small delay before starting this test to give existing timers a chance to clear.
        SetTimeout0(() =>
        {
            var delays = new List<double>();

            // This requests a frame, too, so do it before the test starts.
            D3.Now();

            TimerScheduler.Default.Host = new PatchedTimerHost((callback, delay) =>
            {
                delays.Add(delay);
                return DefaultTimerHost.Instance.SetTimeout(callback, delay);
            });

            var t0 = D3.Timer(_ => { }, 1000);
            var t1 = D3.Timer(_ => { }, 500);
            SetTimeout0(() =>
            {
                // 1. The two timers are scheduling in the first frame, and then the new
                // wake time is computed based on minimum relative time of active timers.
                Assert.Equal(2, delays.Count);
                Assert.Equal(17, delays[0]);
                AssertInRange(delays[1], 500 - 17 - 10, 500 - 17 + 10 + 2); // +2 for rounding up

                t1.Stop();

                // 2. The second timer (with the smaller delay) was stopped, but the new
                // wake time isn’t computed until the next frame, since we stopped the timer
                // outside of a flush.
                Assert.Equal(3, delays.Count);
                Assert.Equal(17, delays[2]);

                SetTimeout0(() =>
                {
                    // 3. The alarm was reset to wake for the long-delay.
                    Assert.Equal(4, delays.Count);
                    AssertInRange(delays[3], 1000 - 100 - 17 * 1.5 - 10, 1000 - 100 - 17 * 1.5 + 10 + 2); // +2 for rounding up

                    t0.Stop();

                    SetTimeout0(() =>
                    {
                        // 4. The alarm was cleared after the long-delay timer was cancelled.
                        Assert.Equal(5, delays.Count);
                        Assert.Equal(17, delays[4]);

                        TimerScheduler.Default.Host = DefaultTimerHost.Instance;
                        end();
                    }, 100);
                }, 100);
            }, 100);
        }, 100);
    });

    // it("timer.restart(callback) verifies that callback is a function")
    [Fact]
    public Task Restart_VerifiesThatCallbackIsAFunction() => Sync(() =>
    {
        var t = D3.Timer(_ => { });
        // JS: t.restart() and t.restart(null) throw TypeError; C# has a single null.
        Assert.Equal("callback is not a function", Assert.Throws<ArgumentException>(() => { t.Restart(null); }).Message);
        Assert.Throws<ArgumentException>(() => { t.Restart(null, 0); });
        // JS: t.restart("42") throws TypeError — a string cannot be passed as an Action<double> in C#.
        t.Stop();
    });

    // it("timer.restart(callback) implicitly uses zero delay and the current time")
    [Fact]
    public Task Restart_ImplicitlyUsesZeroDelayAndTheCurrentTime() => Async(end =>
    {
        var t = D3.Timer(_ => { }, 1000);
        t.Restart(elapsed =>
        {
            AssertInRange(elapsed, 17 - 10, 17 + 10);
            t.Stop();
            end();
        });
    });

    // it("timer.restart(callback, delay, time) recomputes the new wake time after one frame")
    [Fact]
    public Task Restart_DelayTime_RecomputesTheNewWakeTimeAfterOneFrame() => Async(end =>
    {
        // A small delay before starting this test to give existing timers a chance to clear.
        SetTimeout0(() =>
        {
            double then = D3.Now();
            var delays = new List<double>();

            TimerScheduler.Default.Host = new PatchedTimerHost((callback, delay) =>
            {
                delays.Add(delay);
                return DefaultTimerHost.Instance.SetTimeout(callback, delay);
            });

            var t = D3.Timer(_ => { }, 500, then);
            SetTimeout0(() =>
            {
                // 1. The timer is scheduled in the first frame, and then the new wake time
                // is computed based on its relative time.
                Assert.Equal(2, delays.Count);
                Assert.Equal(17, delays[0]);
                AssertInRange(delays[1], 500 - 17 - 10, 500 - 17 + 10 + 2); // +2 for rounding up

                t.Restart(_ => { }, 1000, then);

                // 2. The timer was delayed, but the new wake time isn’t computed until the
                // next frame, since we restarted the timer outside of a flush.
                Assert.Equal(3, delays.Count);
                Assert.Equal(17, delays[2]);

                SetTimeout0(() =>
                {
                    // 3. The alarm was reset to wake for the longer delay.
                    Assert.Equal(4, delays.Count);
                    AssertInRange(delays[3], 1000 - 100 - 17 * 1.5 - 10, 1000 - 100 - 17 * 1.5 + 10 + 2); // +2 for rounding up

                    t.Stop();

                    SetTimeout0(() =>
                    {
                        // 4. The alarm was cleared after the timer was cancelled.
                        Assert.Equal(5, delays.Count);
                        Assert.Equal(17, delays[4]);

                        TimerScheduler.Default.Host = DefaultTimerHost.Instance;
                        end();
                    }, 100);
                }, 100);
            }, 100);
        }, 100);
    });

    // JS `!last`: undefined, 0 and NaN are falsy.
    private static bool Falsy(double? x) => x is not double v || v == 0 || double.IsNaN(v);

    // it("timer.stop() immediately followed by restart() doesn’t cause an infinite loop")
    [Fact]
    public Task Stop_ImmediatelyFollowedByRestartDoesNotCauseAnInfiniteLoop() => Sync(() =>
    {
        var t = D3.Timer(_ => { });
        double? last = null;
        t.Stop();
        t.Restart(elapsed =>
        {
            if (Falsy(last)) { last = elapsed; return; }
            if (elapsed == last) Assert.Fail("repeated invocation");
            t.Stop();
        });
    });

    // it("timer.stop() immediately followed by restart() doesn’t cause an infinite loop (2)")
    [Fact]
    public Task Stop_ImmediatelyFollowedByRestartDoesNotCauseAnInfiniteLoop2() => Sync(() =>
    {
        Timer t0 = D3.Timer(_ => { }), t1 = D3.Timer(_ => { });
        double? last = null;
        t0.Stop();
        t0.Restart(elapsed =>
        {
            if (Falsy(last)) { last = elapsed; return; }
            if (elapsed == last) Assert.Fail("repeated invocation");
            t0.Stop();
        });
        t1.Stop();
    });

    // it("timer.stop() clears the internal _next field after a timeout")
    [Fact]
    public Task Stop_ClearsTheInternalNextFieldAfterATimeout() => Async(end =>
    {
        Timer t0 = D3.Timer(_ => { }), t1 = D3.Timer(_ => { });
        t0.Stop();
        SetTimeout0(() =>
        {
            Assert.True(t0._next == null);
            t1.Stop();
            end();
        }, 100);
    });
}
