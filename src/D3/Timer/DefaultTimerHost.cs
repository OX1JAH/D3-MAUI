// Not a port of a JS file: a Node.js-like event loop used as the default TimerHost in a plain .NET process.
using System.Diagnostics;

namespace D3Net;

/// <summary>
/// The default <see cref="TimerHost"/>: behaves like Node.js, where d3-timer falls back to
/// <c>setTimeout(f, 17)</c> for frames. A single dedicated background thread ("D3 event loop") runs every
/// timeout/interval callback one at a time, in order of due time and then of scheduling (like Node's timers phase),
/// so callbacks are serialized even before the scheduler's lock is taken.
/// <list type="bullet">
/// <item><see cref="Now"/> is milliseconds since process start (like <c>performance.now()</c>), from
/// <see cref="Stopwatch"/>, quantized to 1/1024 ms (≈1 µs — browsers coarsen <c>performance.now</c> too) so that
/// sums/differences of times are exact in binary floating point.</item>
/// <item>Delays follow Node: a delay that is not in [1, 2147483647] (including NaN) becomes 1 ms.</item>
/// <item>An exception escaping a callback is reported through <see cref="UnhandledException"/> (or written to
/// standard error when nobody listens) and the loop keeps running, like an error in a browser task.</item>
/// </list>
/// </summary>
public sealed class DefaultTimerHost : TimerHost
{
    /// <summary>The shared instance (one event loop per process), used by <see cref="TimerScheduler.Default"/>.</summary>
    public static DefaultTimerHost Instance { get; } = new();

    private sealed class Entry(Action callback, double due, long seq, double repeat)
    {
        public readonly Action Callback = callback;
        public double Due = due;
        public long Seq = seq;
        public readonly double Repeat = repeat; // 0 = one-shot
        public bool Cancelled;
    }

    private static readonly long OriginTimestamp = Stopwatch.GetTimestamp();
    private static readonly double OriginOffset = ComputeOriginOffset();

    private readonly object gate = new();
    private readonly PriorityQueue<Entry, (double Due, long Seq)> queue = new();
    private long seq;
    private Thread? thread;

    private DefaultTimerHost() { }

    /// <summary>
    /// Raised (on the event-loop thread) when a callback throws. If there is no handler, the exception is written to
    /// <see cref="Console.Error"/>. The loop continues either way.
    /// </summary>
    public event Action<Exception>? UnhandledException;

    /// <summary>The managed thread id of the event-loop thread, or -1 if it has not started.</summary>
    public int ThreadId => thread?.ManagedThreadId ?? -1;

    private static double ComputeOriginOffset()
    {
        try
        {
            double ms = (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalMilliseconds;
            return ms >= 1 && ms < 1e9 ? ms : 1;
        }
        catch
        {
            return 1;
        }
    }

    /// <inheritdoc/>
    public override double Now()
    {
        double ms = OriginOffset + Stopwatch.GetElapsedTime(OriginTimestamp).TotalMilliseconds;
        return Math.Floor(ms * 1024) / 1024;
    }

    /// <inheritdoc/>
    public override object SetTimeout(Action callback, double delay) => Enqueue(callback, NodeDelay(delay), 0);

    /// <inheritdoc/>
    public override void ClearTimeout(object handle) => Cancel(handle);

    /// <inheritdoc/>
    public override object SetInterval(Action callback, double delay)
    {
        double d = NodeDelay(delay);
        return Enqueue(callback, d, d);
    }

    /// <inheritdoc/>
    public override void ClearInterval(object handle) => Cancel(handle);

    /// <summary>Queues <paramref name="callback"/> to run on the event loop as soon as possible (after due timers).</summary>
    public void Post(Action callback) => Enqueue(callback, 0, 0);

    private static double NodeDelay(double delay) => delay >= 1 && delay <= int.MaxValue ? delay : 1;

    private Entry Enqueue(Action callback, double delay, double repeat)
    {
        ArgumentNullException.ThrowIfNull(callback);
        lock (gate)
        {
            var task = new Entry(callback, Now() + delay, ++seq, repeat);
            queue.Enqueue(task, (task.Due, task.Seq));
            if (thread == null)
            {
                thread = new Thread(Loop) { IsBackground = true, Name = "D3 event loop" };
                thread.Start();
            }
            Monitor.PulseAll(gate);
            return task;
        }
    }

    private void Cancel(object handle)
    {
        if (handle is Entry task) lock (gate) task.Cancelled = true;
    }

    private void Loop()
    {
        while (true)
        {
            Entry task;
            lock (gate)
            {
                while (true)
                {
                    while (queue.TryPeek(out var top, out _) && top.Cancelled) queue.Dequeue();
                    if (!queue.TryPeek(out var next, out _)) { Monitor.Wait(gate); continue; }
                    double wait = next.Due - Now();
                    if (wait <= 0) { task = queue.Dequeue(); break; }
                    Monitor.Wait(gate, TimeSpan.FromMilliseconds(Math.Ceiling(wait)));
                }
            }

            double start = Now();
            try
            {
                task.Callback();
            }
            catch (Exception e)
            {
                var handler = UnhandledException;
                if (handler != null)
                {
                    try { handler(e); }
                    catch (Exception e2) { Console.Error.WriteLine("Exception in D3 event loop error handler: " + e2); }
                }
                else Console.Error.WriteLine("Unhandled exception in D3 event loop: " + e);
            }

            if (task.Repeat > 0)
            {
                lock (gate)
                {
                    if (!task.Cancelled)
                    {
                        task.Due = start + task.Repeat; // Node reschedules relative to the start of this run
                        task.Seq = ++seq;
                        queue.Enqueue(task, (task.Due, task.Seq));
                    }
                }
            }
        }
    }
}
