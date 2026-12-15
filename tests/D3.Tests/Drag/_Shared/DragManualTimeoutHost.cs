// Test support (no JS file): a virtual-clock ITimeoutHost, the C# twin of the fake setTimeout/clearTimeout that
// .work/Drag/gen.mjs installs in node. Reusable by the zoom and brush tests.
namespace D3Net.Tests;

/// <summary>
/// A deterministic <see cref="ITimeoutHost"/>: time moves only through <see cref="Advance"/>, which runs every due
/// callback in order of due time, then of scheduling, with <see cref="Now"/> set to each callback's due time.
/// </summary>
public sealed class DragManualTimeoutHost : ITimeoutHost
{
    private sealed class Entry
    {
        public required int Id;
        public required Action Callback;
        public required double Time;
    }

    private readonly List<Entry> _timers = [];
    private int _seq;

    /// <summary>The virtual time in milliseconds.</summary>
    public double Now { get; private set; }

    /// <summary>The number of pending timeouts.</summary>
    public int Pending => _timers.Count;

    /// <inheritdoc/>
    public object SetTimeout(Action callback, double delay)
    {
        int id = ++_seq;
        _timers.Add(new Entry { Id = id, Callback = callback, Time = Now + Math.Max(0, double.IsNaN(delay) ? 0 : delay) });
        return id;
    }

    /// <inheritdoc/>
    public void ClearTimeout(object handle)
    {
        if (handle is int id) _timers.RemoveAll(t => t.Id == id);
    }

    /// <summary>Moves the clock forward by <paramref name="ms"/>, running every callback that falls due.</summary>
    public void Advance(double ms)
    {
        double end = Now + ms;
        for (;;)
        {
            Entry? next = null;
            foreach (var t in _timers)
                if (t.Time <= end && (next == null || t.Time < next.Time || (t.Time == next.Time && t.Id < next.Id))) next = t;
            if (next == null) break;
            _timers.Remove(next);
            Now = next.Time;
            next.Callback();
        }
        Now = end;
    }
}
