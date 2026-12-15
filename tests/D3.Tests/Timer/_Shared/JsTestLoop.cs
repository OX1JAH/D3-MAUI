// Port of d3-timer/test/setup.js plus the vitest/Node event-loop plumbing the JS tests rely on.
namespace D3Net.Tests;

/// <summary>
/// Every test that touches <see cref="TimerScheduler.Default"/> (the global d3 timer queue) must be in this
/// collection: like vitest's <c>fileParallelism: false</c>, they never run in parallel with each other.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class D3TimerCollection
{
    public const string Name = "D3 global timer";
}

/// <summary>
/// Runs JS-style tests on the <see cref="DefaultTimerHost"/> event loop.
/// <list type="bullet">
/// <item><see cref="Async"/>: <c>it("…", () =&gt; new Promise(end =&gt; { … }))</c>. The body runs as one task on
/// the event loop (under the scheduler lock); call <c>end</c> to finish. An exception thrown by any event-loop
/// callback (timer callbacks, <see cref="SetTimeout0"/> callbacks) while the test runs fails the test, like an
/// uncaught error in vitest.</item>
/// <item><see cref="Sync"/>: a synchronous <c>it</c>; the body runs atomically w.r.t. the event loop.</item>
/// <item>Both first wait 20 ms (setup.js <c>beforeEach</c>) and afterwards restore the default host (setup.js
/// <c>afterEach</c> restores <c>setTimeout</c>). An error raised by a callback left over from an earlier test
/// (vitest: "Unhandled Errors") fails the next test.</item>
/// </list>
/// </summary>
public static class JsTestLoop
{
    private static readonly object Gate = new();
    private static TaskCompletionSource? current;
    private static readonly List<Exception> Stray = [];

    static JsTestLoop()
    {
        DefaultTimerHost.Instance.UnhandledException += e =>
        {
            lock (Gate)
            {
                if (current != null) current.TrySetException(e);
                else Stray.Add(e);
            }
        };
    }

    /// <summary>The real (un-patched) setTimeout, i.e. JS <c>setTimeout0</c>; the callback runs as an event-loop task.</summary>
    public static object SetTimeout0(Action callback, double delay) =>
        DefaultTimerHost.Instance.SetTimeout(() => { lock (TimerScheduler.Default.SyncRoot) callback(); }, delay);

    private static async Task BeforeEach()
    {
        lock (Gate)
        {
            if (Stray.Count > 0)
            {
                var errors = Stray.ToArray();
                Stray.Clear();
                throw new AggregateException("Unhandled error(s) from timer callbacks of an earlier test", errors);
            }
        }
        // now() caches the current time until the next frame (setTimeout 17ms), so wait for any time cached by a
        // previous test to be cleared.
        var waited = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        DefaultTimerHost.Instance.SetTimeout(() => waited.TrySetResult(), 20);
        await waited.Task;
    }

    private static void AfterEach()
    {
        // Some tests replace the global setTimeout; restore it even if they fail.
        TimerScheduler.Default.Host = DefaultTimerHost.Instance;
    }

    public static async Task Async(Action<Action> body, int timeoutMs = 10000)
    {
        await BeforeEach();
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (Gate) current = tcs;
        try
        {
            DefaultTimerHost.Instance.Post(() =>
            {
                lock (TimerScheduler.Default.SyncRoot)
                {
                    try { body(() => tcs.TrySetResult()); }
                    catch (Exception e) { tcs.TrySetException(e); }
                }
            });
            var done = await Task.WhenAny(tcs.Task, Task.Delay(timeoutMs));
            if (done != tcs.Task) throw new TimeoutException($"Test timed out in {timeoutMs}ms");
            await tcs.Task;
        }
        finally
        {
            lock (Gate) current = null;
            AfterEach();
        }
    }

    public static async Task Sync(Action body)
    {
        await BeforeEach();
        try
        {
            lock (TimerScheduler.Default.SyncRoot) body();
        }
        finally
        {
            AfterEach();
        }
    }
}

/// <summary>
/// A host that forwards to <see cref="DefaultTimerHost.Instance"/> but lets a test intercept <c>setTimeout</c>
/// (JS tests assign a wrapper to the global <c>setTimeout</c>). Frames go through <see cref="SetTimeout"/>
/// (<c>setTimeout(f, 17)</c>), exactly like d3-timer in Node.
/// </summary>
public sealed class PatchedTimerHost(Func<Action, double, object> setTimeout) : TimerHost
{
    public override double Now() => DefaultTimerHost.Instance.Now();
    public override object SetTimeout(Action callback, double delay) => setTimeout(callback, delay);
    public override void ClearTimeout(object handle) => DefaultTimerHost.Instance.ClearTimeout(handle);
    public override object SetInterval(Action callback, double delay) => DefaultTimerHost.Instance.SetInterval(callback, delay);
    public override void ClearInterval(object handle) => DefaultTimerHost.Instance.ClearInterval(handle);
}
