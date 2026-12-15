// d3-drag port support (no JS file): the host for the JS globals setTimeout/clearTimeout that nodrag.js
// (click suppression, 0 ms) and drag.js (touchending ghost-click guard, 500 ms) call. JS has one timer queue per
// realm; here a pluggable host stands in for it so tests, MAUI and plain .NET processes can each supply their own.
namespace D3Net;

/// <summary>
/// One-shot timeouts (JS <c>setTimeout</c>/<c>clearTimeout</c>). Implement this over the UI dispatcher of the host
/// application (e.g. MAUI's <c>IDispatcher.DispatchDelayed</c>) so callbacks run on the thread that feeds input events.
/// The Timer module's <c>TimerHost</c> has the same two members, so it can be adapted with
/// <c>new DelegateTimeoutHost(timerHost.SetTimeout, timerHost.ClearTimeout)</c>.
/// </summary>
public interface ITimeoutHost
{
    /// <summary>Schedules <paramref name="callback"/> to run once after <paramref name="delay"/> milliseconds and returns a non-null handle.</summary>
    object SetTimeout(Action callback, double delay);

    /// <summary>Cancels a pending timeout; clearing a handle that already fired (or an unknown handle) does nothing.</summary>
    void ClearTimeout(object handle);
}

/// <summary>An <see cref="ITimeoutHost"/> built from two delegates (e.g. the Timer module's <c>TimerHost</c> methods).</summary>
public sealed class DelegateTimeoutHost : ITimeoutHost
{
    private readonly Func<Action, double, object> _setTimeout;
    private readonly Action<object> _clearTimeout;

    /// <summary>Creates a host that forwards to <paramref name="setTimeout"/> and <paramref name="clearTimeout"/>.</summary>
    public DelegateTimeoutHost(Func<Action, double, object> setTimeout, Action<object> clearTimeout)
    {
        _setTimeout = setTimeout ?? throw new ArgumentNullException(nameof(setTimeout));
        _clearTimeout = clearTimeout ?? throw new ArgumentNullException(nameof(clearTimeout));
    }

    /// <inheritdoc/>
    public object SetTimeout(Action callback, double delay) => _setTimeout(callback, delay);

    /// <inheritdoc/>
    public void ClearTimeout(object handle) => _clearTimeout(handle);
}

/// <summary>
/// The default host: when <see cref="SetTimeout"/> is called on a thread with a <see cref="SynchronizationContext"/>
/// (a UI thread), the callback is posted back to that context after the delay; otherwise it runs on the thread pool
/// after the delay. Built on <see cref="Task.Delay(TimeSpan, CancellationToken)"/> (no dedicated threads).
/// </summary>
public sealed class SystemTimeoutHost : ITimeoutHost
{
    /// <summary>The shared instance.</summary>
    public static SystemTimeoutHost Instance { get; } = new();

    /// <inheritdoc/>
    public object SetTimeout(Action callback, double delay)
    {
        ArgumentNullException.ThrowIfNull(callback);
        var cts = new CancellationTokenSource();
        var context = SynchronizationContext.Current;
        double ms = double.IsNaN(delay) || delay < 0 ? 0 : Math.Min(delay, int.MaxValue);
        _ = Task.Delay(TimeSpan.FromMilliseconds(ms), cts.Token).ContinueWith(t =>
        {
            if (t.IsCanceled || cts.IsCancellationRequested) return;
            if (context != null) context.Post(_ => { if (!cts.IsCancellationRequested) callback(); }, null);
            else callback();
        }, TaskScheduler.Default);
        return cts;
    }

    /// <inheritdoc/>
    public void ClearTimeout(object handle)
    {
        if (handle is CancellationTokenSource cts) cts.Cancel();
    }
}

/// <summary>
/// Where d3-drag (and d3-zoom/d3-brush, which reuse it) find their JS <c>setTimeout</c>/<c>clearTimeout</c>:
/// <see cref="Current"/> is the host installed for the current async flow by <see cref="Use"/>, else
/// <see cref="Default"/> (a <see cref="SystemTimeoutHost"/> unless the application replaces it, e.g. with a host
/// over the MAUI dispatcher). The host is looked up each time a timeout is scheduled.
/// </summary>
public static class DragTimeouts
{
    private static readonly AsyncLocal<ITimeoutHost?> Scoped = new();
    private static ITimeoutHost _default = SystemTimeoutHost.Instance;

    /// <summary>The process-wide host (default <see cref="SystemTimeoutHost.Instance"/>).</summary>
    public static ITimeoutHost Default
    {
        get => _default;
        set => _default = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>The host used now: the one installed by <see cref="Use"/> for this async flow, else <see cref="Default"/>.</summary>
    public static ITimeoutHost Current => Scoped.Value ?? _default;

    /// <summary>
    /// Installs <paramref name="host"/> for the current async flow (e.g. a test with a virtual clock) until the
    /// returned scope is disposed.
    /// </summary>
    public static IDisposable Use(ITimeoutHost host)
    {
        ArgumentNullException.ThrowIfNull(host);
        var previous = Scoped.Value;
        Scoped.Value = host;
        return new Scope(previous);
    }

    private sealed class Scope(ITimeoutHost? previous) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Scoped.Value = previous;
        }
    }
}
