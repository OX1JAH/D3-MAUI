// Port of d3-transition/test/setup.js, plus a deterministic, virtual-time version of the Node event loop the
// asynchronous upstream tests run in.
using System.Diagnostics;

namespace D3Net.Tests;

/// <summary>
/// Base class of the transition tests: a fresh jsdom-like global document per test (setup.js's fresh document
/// element), whose window computes styles like jsdom (<see cref="DomCssDefaults.Minimal"/>: unset properties compute to
/// ""). Tests using the global timer must also be in <c>[Collection(D3TimerCollection.Name)]</c>.
/// </summary>
public abstract class TransitionJsdomTest : SelectionJsdomTest
{
    /// <summary>Creates the test document.</summary>
    protected TransitionJsdomTest()
    {
        document.DefaultView!.ComputedStyleDefaults = DomCssDefaults.Minimal;
    }
}

/// <summary>
/// Runs a JS-style test body against <see cref="TimerScheduler.Default"/> deterministically, in virtual time.
/// <para>
/// While the body runs, the default scheduler's host is a fresh <see cref="ManualTimerHost"/> (frames are
/// <c>setTimeout(f, 17)</c> and delays follow Node's rules, exactly like d3-timer under Node), and the calling thread
/// is the event loop: it runs the body, then repeatedly runs every queued continuation (the C# stand-in for promise
/// microtasks: <c>await</c> continuations, posted to a single-threaded <see cref="SynchronizationContext"/>) and then
/// the next due timer callback (one macrotask), moving the virtual clock to its due time. The scheduler lock is held
/// for the whole test, so nothing else can touch the timer queue meanwhile.
/// </para>
/// <para>
/// The host is swapped only while the queue is idle (no timer linked), as <see cref="TimerScheduler.Host"/> requires.
/// Before the body, a stopped dummy timer forces one wake, which clears any cached <c>now()</c> (setup.js waits 20 ms
/// for the same reason). After the body, the loop keeps running until no callback is pending (transitions left by the
/// test run to their end, as they would in the next tests in JS), so the next test again starts idle. An exception
/// from a timer callback fails the test (vitest reports it as an uncaught error) unless <c>allowUncaught</c> is set
/// (error-test.js swallows them with an <c>uncaughtException</c> listener).
/// </para>
/// </summary>
public static class TransitionTestLoop
{
    /// <summary>The virtual time (ms) at which every test starts (the clock of the fake host).</summary>
    public const double StartTime = 1000;

    private const double MaxVirtualTime = 600_000;

    [ThreadStatic] private static ManualTimerHost? current;

    /// <summary>The virtual host of the running test.</summary>
    public static ManualTimerHost Host => current ?? throw new InvalidOperationException("No transition test loop is running.");

    /// <summary>Runs a synchronous JS test body (on the virtual event loop, which then drains).</summary>
    public static void Run(Action body) => Run(() => { body(); return Task.CompletedTask; });

    /// <summary>Runs an asynchronous JS test body (see the class summary).</summary>
    public static void Run(Func<Task> body, bool allowUncaught = false)
    {
        var scheduler = TimerScheduler.Default;
        AcquireIdle(scheduler);
        try
        {
            var previousHost = scheduler.Host;
            var previousContext = SynchronizationContext.Current;
            var host = new ManualTimerHost(StartTime);
            var context = new LoopContext();
            scheduler.Host = host;
            current = host;
            SynchronizationContext.SetSynchronizationContext(context);
            bool clean = false;
            try
            {
                // Clear the scheduler's cached now() (and any state left by an earlier test) with one wake.
                scheduler.Timer(_ => { }).Stop();
                Pump(host, context, () => false, allowUncaught: false);

                Task task;
                try { task = body(); }
                catch (Exception e) { task = Task.FromException(e); }
                Pump(host, context, () => task.IsCompleted, allowUncaught);
                if (!task.IsCompleted)
                    throw new InvalidOperationException("The test waits for something that never happens: no timer or continuation is pending.");
                task.GetAwaiter().GetResult();

                // Let whatever the test left behind finish, like the JS event loop would.
                Pump(host, context, () => false, allowUncaught);
                // Timers whose time is NaN (e.g. delay(fn) returning undefined) never fire: in JS they stay in the
                // queue harmlessly. Anything else still active is a test bug.
                bool dormant = host.PendingCount == 0;
                for (var t = scheduler.taskHead; t != null; t = t._next)
                    if (t._call != null && !double.IsNaN(t._time)) dormant = false;
                clean = scheduler.taskHead == null;
                if (!clean && !dormant) throw new InvalidOperationException("Timers are still active after the test.");
            }
            finally
            {
                if (!clean) StopAll(scheduler, host, context);
                SynchronizationContext.SetSynchronizationContext(previousContext);
                current = null;
                scheduler.Host = previousHost;
            }
        }
        finally
        {
            Monitor.Exit(scheduler.SyncRoot);
        }
    }

    /// <summary>JS <c>new Promise(executor)</c>: the executor receives <c>resolve</c>; an exception rejects.</summary>
    public static Task Promise(Action<Action> executor)
    {
        var promise = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        try { executor(() => promise.TrySetResult()); }
        catch (Exception e) { promise.TrySetException(e); }
        return promise.Task;
    }

    /// <summary>JS <c>new Promise(resolve =&gt; timeout(resolve, delay))</c> (d3-timer's timeout).</summary>
    public static Task Timeout(double? delay = null) => Promise(resolve => D3.Timeout(_ => resolve(), delay));

    // Waits (in real time, without the lock) until the default queue is idle, then returns holding its lock.
    private static void AcquireIdle(TimerScheduler scheduler)
    {
        var watch = Stopwatch.StartNew();
        bool stopped = false;
        while (true)
        {
            Monitor.Enter(scheduler.SyncRoot);
            if (scheduler.taskHead == null) return;
            if (!stopped && watch.ElapsedMilliseconds > 2000)
            {
                // Timers left running by an earlier test (of any module): stop them, their host naps the queue.
                for (var t = scheduler.taskHead; t != null; t = t._next) t.Stop();
                stopped = true;
            }
            Monitor.Exit(scheduler.SyncRoot);
            if (watch.ElapsedMilliseconds > 10000)
                throw new TimeoutException("The global timer queue (TimerScheduler.Default) did not become idle.");
            Thread.Sleep(2);
        }
    }

    private static void Pump(ManualTimerHost host, LoopContext context, Func<bool> done, bool allowUncaught)
    {
        while (!done())
        {
            if (context.RunOne()) continue;
            if (host.Time - StartTime > MaxVirtualTime)
                throw new TimeoutException($"The test did not finish within {MaxVirtualTime} ms of virtual time.");
            try
            {
                if (!host.RunNext()) return;
            }
            catch (Exception) when (allowUncaught)
            {
                // error-test.js: process.once("uncaughtException", () => {}).
            }
        }
    }

    // After a failure: stop every timer and let the (virtual) host nap the queue, so the next test starts idle.
    private static void StopAll(TimerScheduler scheduler, ManualTimerHost host, LoopContext context)
    {
        try
        {
            for (int k = 0; k < 3 && scheduler.taskHead != null; k++)
            {
                for (var t = scheduler.taskHead; t != null; t = t._next) t.Stop();
                for (int n = 0; n < 1000 && host.PendingCount > 0; n++)
                {
                    try { host.RunNext(); } catch (Exception) { }
                }
            }
            while (context.RunOne()) { }
        }
        catch (Exception)
        {
            // Best effort only.
        }
    }

    private sealed class LoopContext : SynchronizationContext
    {
        private readonly Queue<(SendOrPostCallback Callback, object? State)> queue = new();

        public override void Post(SendOrPostCallback d, object? state)
        {
            lock (queue) queue.Enqueue((d, state));
        }

        public override void Send(SendOrPostCallback d, object? state) => d(state);

        public override SynchronizationContext CreateCopy() => this;

        public bool RunOne()
        {
            (SendOrPostCallback Callback, object? State) item;
            lock (queue)
            {
                if (queue.Count == 0) return false;
                item = queue.Dequeue();
            }
            item.Callback(item.State);
            return true;
        }
    }
}

/// <summary>Assertion helpers shared by the transition tests.</summary>
public static class TransitionAsserts
{
    /// <summary>A recorded callback call, JS <c>[d, i, nodes, this]</c>.</summary>
    public sealed record Call(object? D, int I, IReadOnlyList<DomEventTarget?> Nodes, DomEventTarget That);

    /// <summary><c>assert.deepStrictEqual(result, [[d, i, nodes, this], …])</c>: data by value, nodes by identity.</summary>
    public static void AssertCalls(IReadOnlyList<Call> expected, IReadOnlyList<Call> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int k = 0; k < expected.Count; k++)
        {
            Assert.True(SelectionAsserts.DeepEqual(expected[k].D, actual[k].D), $"call {k}: datum {expected[k].D} != {actual[k].D}");
            Assert.Equal(expected[k].I, actual[k].I);
            AssertNodes(expected[k].Nodes, actual[k].Nodes);
            Assert.Same(expected[k].That, actual[k].That);
        }
    }

    /// <summary>Two node lists with the same nodes (by identity), like <c>assert.deepStrictEqual</c> on node arrays.</summary>
    public static void AssertNodes(IReadOnlyList<DomEventTarget?> expected, IEnumerable<DomEventTarget?> actual)
    {
        var a = actual.ToList();
        Assert.Equal(expected.Count, a.Count);
        for (int k = 0; k < expected.Count; k++) Assert.Same(expected[k], a[k]);
    }

    /// <summary>
    /// JS <c>factory.call(node)</c> for a tween/interpolator factory returned by <c>transition.tween(name)</c> or
    /// <c>attrTween(name)</c>/<c>styleTween(name)</c>: called with node as <c>this</c> and no other arguments.
    /// </summary>
    public static object? CallFactory(Delegate? factory, DomEventTarget node) => ((SelectionFn<object?>)factory!)(node, null, 0, []);

    /// <summary>JS <c>node.__transition</c> (null for undefined).</summary>
    public static TransitionSchedules? Schedules(DomEventTarget node) => TransitionSchedules.Of(node);

    /// <summary>JS <c>node.__transition[id]</c>.</summary>
    public static TransitionSchedule Schedule(DomEventTarget node, int id) => TransitionSchedules.Of(node)![id];

    /// <summary>JS <c>id in node.__transition</c>.</summary>
    public static bool Has(DomEventTarget node, int id) => TransitionSchedules.Of(node)!.ContainsKey(id);
}

/// <summary>A JS object with a <c>toString()</c> method (<c>{toString() { return value; }}</c>).</summary>
public sealed class TransitionToStringObject(string value)
{
    /// <inheritdoc/>
    public override string ToString() => value;
}
