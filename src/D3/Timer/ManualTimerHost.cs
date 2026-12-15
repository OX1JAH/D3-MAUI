// Not a port of a JS file: a deterministic, manually advanced TimerHost (virtual clock), for tests and offline
// rendering. Comparable to fake timers (e.g. @sinonjs/fake-timers) in JS.
namespace D3Net;

/// <summary>
/// A <see cref="TimerHost"/> with a virtual clock that only moves when you call <see cref="Advance"/> or
/// <see cref="RunNext"/>. Callbacks run synchronously on the calling thread, in order of due time and then of
/// scheduling; exceptions propagate to the caller. Frames are the default <c>SetTimeout(f, 17)</c>, and delays use
/// Node's rule (a delay not in [1, 2147483647] becomes 1), so traces match Node with faked
/// <c>performance.now</c>/<c>setTimeout</c>. Use it with its own scheduler:
/// <code>var host = new ManualTimerHost(); var s = new TimerScheduler(host); s.Timer(…); host.Advance(100);</code>
/// </summary>
public sealed class ManualTimerHost : TimerHost
{
    private sealed class Entry(Action callback, double due, long seq, double repeat)
    {
        public readonly Action Callback = callback;
        public double Due = due;
        public long Seq = seq;
        public readonly double Repeat = repeat;
        public bool Cancelled;
    }

    private readonly object gate = new();
    private readonly List<Entry> entries = [];
    private long seq;

    /// <summary>Creates a host whose clock starts at <paramref name="startTime"/> ms (JS <c>performance.now()</c> is &gt; 0).</summary>
    public ManualTimerHost(double startTime = 1) => Time = startTime;

    /// <summary>The current virtual time in milliseconds.</summary>
    public double Time { get; private set; }

    /// <summary>Number of pending (not cancelled) timeouts and intervals, frames included.</summary>
    public int PendingCount { get { lock (gate) return entries.Count(e => !e.Cancelled); } }

    /// <summary>Due time of the next pending callback, or null if none.</summary>
    public double? NextDue { get { lock (gate) return Peek()?.Due; } }

    /// <inheritdoc/>
    public override double Now() => Time;

    /// <inheritdoc/>
    public override object SetTimeout(Action callback, double delay) => Add(callback, NodeDelay(delay), 0);

    /// <inheritdoc/>
    public override void ClearTimeout(object handle) { if (handle is Entry e) lock (gate) e.Cancelled = true; }

    /// <inheritdoc/>
    public override object SetInterval(Action callback, double delay)
    {
        double d = NodeDelay(delay);
        return Add(callback, d, d);
    }

    /// <inheritdoc/>
    public override void ClearInterval(object handle) => ClearTimeout(handle);

    private static double NodeDelay(double delay) => delay >= 1 && delay <= int.MaxValue ? delay : 1;

    private Entry Add(Action callback, double delay, double repeat)
    {
        ArgumentNullException.ThrowIfNull(callback);
        lock (gate)
        {
            var e = new Entry(callback, Time + delay, ++seq, repeat);
            entries.Add(e);
            return e;
        }
    }

    private Entry? Peek()
    {
        entries.RemoveAll(e => e.Cancelled);
        Entry? best = null;
        foreach (var e in entries)
            if (best == null || e.Due < best.Due || (e.Due == best.Due && e.Seq < best.Seq)) best = e;
        return best;
    }

    /// <summary>
    /// Moves the clock forward by <paramref name="ms"/>, running every callback that falls due on the way (the clock
    /// is set to each callback's due time before it runs), then sets the clock to the target time.
    /// </summary>
    public void Advance(double ms)
    {
        double target = Time + ms;
        while (true)
        {
            Entry? e;
            lock (gate)
            {
                e = Peek();
                if (e == null || e.Due > target) break;
            }
            Run(e);
        }
        if (Time < target) Time = target;
    }

    /// <summary>
    /// Moves the clock forward by <paramref name="ms"/> without running anything, like a suspended process or a
    /// blocked event loop; overdue callbacks run on the next <see cref="Advance"/>/<see cref="RunNext"/>.
    /// </summary>
    public void Skip(double ms)
    {
        lock (gate) Time += ms;
    }

    /// <summary>Runs the next pending callback, moving the clock to its due time. Returns false if none is pending.</summary>
    public bool RunNext()
    {
        Entry? e;
        lock (gate) e = Peek();
        if (e == null) return false;
        Run(e);
        return true;
    }

    private void Run(Entry e)
    {
        lock (gate)
        {
            if (e.Due > Time) Time = e.Due;
            if (e.Repeat > 0) { e.Due = Time + e.Repeat; e.Seq = ++seq; }
            else entries.Remove(e);
        }
        e.Callback();
    }
}
