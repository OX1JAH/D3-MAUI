using System.Diagnostics;

namespace D3Net.Maui;

/// <summary>
/// The d3-timer host for MAUI apps: <c>now()</c> from a monotonic clock, frames from the display (a
/// <c>CADisplayLink</c> on iOS/Mac Catalyst, the dispatcher elsewhere), <c>setTimeout</c>/<c>setInterval</c> on the
/// UI dispatcher. It is also an <see cref="ITimeoutHost"/>, so d3-drag/zoom/brush timeouts (wheel idle, touch
/// guards, click suppression) run on the same thread and clock. Install it once with
/// <see cref="D3Maui.Initialize(IDispatcher, IFrameSource?)"/> (or <c>builder.UseD3()</c>); transitions, force simulations and zoom
/// animations then tick on the UI thread.
/// <para>An exception thrown by a timer callback is caught (as a browser reports errors from callbacks and keeps
/// running) and raised through <see cref="UnhandledException"/>, or written to <see cref="Trace"/> when nobody
/// listens.</para>
/// </summary>
public sealed class MauiTimerHost : TimerHost, ITimeoutHost
{
    private readonly IDispatcher _dispatcher;
    private readonly Func<double> _now;
    private readonly List<Action> _frameCallbacks = [];
    private readonly Lock _gate = new();
    private bool _frameRequested;

    /// <summary>Creates a host on <paramref name="dispatcher"/> with frames from <paramref name="frames"/> (the
    /// platform display link when null). <paramref name="clock"/> replaces the monotonic clock (milliseconds; for
    /// tests and recordings).</summary>
    public MauiTimerHost(IDispatcher dispatcher, IFrameSource? frames = null, Func<double>? clock = null)
    {
        _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
        Frames = frames ?? PlatformFrames.Create(dispatcher);
        if (clock is null)
        {
            var watch = Stopwatch.StartNew();
            _now = () => 1 + watch.Elapsed.TotalMilliseconds;
        }
        else
        {
            _now = clock;
        }
    }

    /// <summary>The frame clock.</summary>
    public IFrameSource Frames { get; }

    /// <summary>The dispatcher callbacks run on.</summary>
    public IDispatcher Dispatcher => _dispatcher;

    /// <summary>Raised when a timer, frame or timeout callback throws.</summary>
    public event EventHandler<Exception>? UnhandledException;

    /// <inheritdoc/>
    public override double Now() => _now();

    /// <inheritdoc/>
    public override void RequestFrame(Action callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        bool request;
        lock (_gate)
        {
            _frameCallbacks.Add(callback);
            request = !_frameRequested;
            _frameRequested = true;
        }
        if (request) Frames.RequestFrame(RunFrame);
    }

    private void RunFrame()
    {
        Action[] callbacks;
        lock (_gate)
        {
            callbacks = [.. _frameCallbacks];
            _frameCallbacks.Clear();
            _frameRequested = false;
        }
        foreach (var cb in callbacks) Run(cb);
    }

    /// <inheritdoc/>
    public override object SetTimeout(Action callback, double delay)
    {
        ArgumentNullException.ThrowIfNull(callback);
        var handle = new TimeoutHandle();
        double ms = double.IsNaN(delay) || delay < 1 ? 1 : Math.Min(delay, int.MaxValue);
        _dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(ms), () =>
        {
            if (handle.Cancelled) return;
            handle.Cancelled = true;
            Run(callback);
        });
        return handle;
    }

    /// <inheritdoc/>
    public override void ClearTimeout(object handle)
    {
        if (handle is TimeoutHandle h) h.Cancelled = true;
    }

    /// <inheritdoc/>
    public override object SetInterval(Action callback, double delay)
    {
        ArgumentNullException.ThrowIfNull(callback);
        var timer = _dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(double.IsNaN(delay) || delay < 1 ? 1 : delay);
        timer.IsRepeating = true;
        timer.Tick += (_, _) => Run(callback);
        timer.Start();
        return timer;
    }

    /// <inheritdoc/>
    public override void ClearInterval(object handle)
    {
        if (handle is IDispatcherTimer t) t.Stop();
    }

    private void Run(Action callback)
    {
        try
        {
            callback();
        }
#pragma warning disable CA1031 // A callback error must not stop the clock (browser semantics); it is reported.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            if (UnhandledException is { } handler) handler(this, ex);
            else Trace.TraceError("D3 timer callback failed: " + ex);
        }
    }

    private sealed class TimeoutHandle
    {
        public volatile bool Cancelled;
    }
}
