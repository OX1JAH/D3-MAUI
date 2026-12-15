// Port of d3-timer/src/timer.js
namespace D3Net;

/// <summary>
/// The timer queue and its scheduling state: a port of the module-level state and functions of
/// <c>d3-timer/src/timer.js</c> (<c>frame</c>, <c>timeout</c>, <c>interval</c>, <c>taskHead</c>/<c>taskTail</c>,
/// <c>clockLast</c>/<c>clockNow</c>/<c>clockSkew</c>, <c>now</c>, <c>timerFlush</c>, <c>wake</c>, <c>poke</c>,
/// <c>nap</c>, <c>sleep</c>). JavaScript has exactly one such state per realm; in C# it lives in an instance so
/// that tests and hosts can create isolated schedulers. <see cref="Default"/> is the instance used by
/// <see cref="D3.Now"/>, <see cref="D3.Timer(Action{double}, double?, double?)"/>, <see cref="D3.TimerFlush"/>,
/// <see cref="D3.Timeout"/> and <see cref="D3.Interval"/>.
/// <para>
/// <b>Serialization.</b> The JS code relies on a single-threaded event loop. Here every public entry point and every
/// callback the scheduler hands to its <see cref="TimerHost"/> runs while holding <see cref="SyncRoot"/> (a
/// re-entrant <see cref="System.Threading.Monitor"/> lock), so timer callbacks never run concurrently with each other
/// or with other scheduler calls, whatever thread the host uses. Code that must observe or mutate state shared with
/// timer callbacks atomically (one "task" of the JS event loop) can do <c>lock (scheduler.SyncRoot) { … }</c>.
/// </para>
/// </summary>
public sealed partial class TimerScheduler
{
    private const double PokeDelay = 1000; // how frequently we check for clock skew

    private int frame; // is an animation frame pending?
    private object? timeout; // is a timeout pending? (host handle, null = none)
    private object? interval; // are any timers active? (host handle, null = none)
    internal Timer? taskHead;
    internal Timer? taskTail;
    private double clockLast;
    private double clockNow;
    private double clockSkew;
    private TimerHost host;

    private readonly Action clearNowCallback, wakeCallback, pokeCallback;

    /// <summary>
    /// The scheduler used by the static <c>D3.*</c> timer functions. Its host is
    /// <see cref="DefaultTimerHost.Instance"/> unless replaced through <see cref="Host"/> (e.g. by a MAUI app at
    /// startup).
    /// </summary>
    public static TimerScheduler Default { get; } = new(DefaultTimerHost.Instance);

    /// <summary>Creates a scheduler with its own timer queue, driven by <paramref name="host"/>.</summary>
    public TimerScheduler(TimerHost host)
    {
        ArgumentNullException.ThrowIfNull(host);
        this.host = host;
        clearNowCallback = () => { lock (SyncRoot) ClearNow(); };
        wakeCallback = () => { lock (SyncRoot) Wake(); };
        pokeCallback = () => { lock (SyncRoot) Poke(); };
    }

    /// <summary>
    /// The lock that serializes everything this scheduler does (the C# stand-in for the JS event loop's
    /// run-to-completion guarantee). Re-entrant.
    /// </summary>
    public object SyncRoot { get; } = new();

    /// <summary>
    /// The host providing the clock, animation frames and timeouts. Like replacing the global
    /// <c>setTimeout</c> in JS, the new host is used for every subsequent request; requests already handed to the
    /// previous host stay with it, and the clock state (cached now, skew) is kept, so swap hosts only when no timer
    /// is active (e.g. at startup) or when the new host shares the old host's clock and event loop.
    /// </summary>
    public TimerHost Host
    {
        get { lock (SyncRoot) return host; }
        set { ArgumentNullException.ThrowIfNull(value); lock (SyncRoot) host = value; }
    }

    private void SetFrame(Action f) => host.RequestFrame(f);

    /// <summary>
    /// Returns the current time as defined by the host clock (<c>performance.now</c> in JS). The time is fixed for
    /// the duration of a frame, and when called outside a frame it is fixed until the next frame.
    /// </summary>
    public double Now()
    {
        lock (SyncRoot)
        {
            if (clockNow != 0 && !double.IsNaN(clockNow)) return clockNow;
            SetFrame(clearNowCallback);
            return clockNow = host.Now() + clockSkew;
        }
    }

    private void ClearNow()
    {
        clockNow = 0;
    }

    /// <summary>
    /// Schedules a new timer, invoking <paramref name="callback"/> repeatedly until the timer is stopped. See
    /// <see cref="D3.Timer(Action{double}, double?, double?)"/>.
    /// </summary>
    public Timer Timer(Action<double> callback, double? delay = null, double? time = null)
    {
        var t = new Timer(this);
        t.Restart(callback, delay, time);
        return t;
    }

    /// <summary>Immediately invokes any eligible timer callbacks. See <see cref="D3.TimerFlush"/>.</summary>
    public void TimerFlush()
    {
        lock (SyncRoot)
        {
            Now(); // Get the current time, if not already set.
            ++frame; // Pretend we’ve set an alarm, if we haven’t already.
            var t = taskHead;
            double e;
            while (t != null)
            {
                if ((e = clockNow - t._time) >= 0) t._call!(e);
                t = t._next;
            }
            --frame;
        }
    }

    private void Wake()
    {
        clockNow = (clockLast = host.Now()) + clockSkew;
        frame = 0;
        timeout = null;
        try
        {
            TimerFlush();
        }
        finally
        {
            frame = 0;
            Nap();
            clockNow = 0;
        }
    }

    private void Poke()
    {
        double now = host.Now(), delay = now - clockLast;
        if (delay > PokeDelay) { clockSkew -= delay; clockLast = now; }
    }

    private void Nap()
    {
        Timer? t0 = null, t1 = taskHead, t2;
        double time = double.PositiveInfinity;
        while (t1 != null)
        {
            if (t1._call != null)
            {
                if (time > t1._time) time = t1._time;
                t0 = t1; t1 = t1._next;
            }
            else
            {
                t2 = t1._next; t1._next = null;
                t1 = t0 != null ? t0._next = t2 : taskHead = t2;
            }
        }
        taskTail = t0;
        Sleep(time);
    }

    // JS sleep(time) is also called as sleep() (time undefined), which makes delay NaN and so takes the frame branch.
    internal void Sleep(double time = double.NaN)
    {
        if (frame != 0) return; // Soonest alarm already set, or will be.
        if (timeout != null) { host.ClearTimeout(timeout); timeout = null; }
        double delay = time - clockNow; // Strictly less than if we recomputed clockNow.
        if (delay > 24)
        {
            if (time < double.PositiveInfinity) timeout = host.SetTimeout(wakeCallback, Math.Ceiling(time - host.Now() - clockSkew) + 1);
            if (interval != null) { host.ClearInterval(interval); interval = null; }
        }
        else
        {
            if (interval == null) { clockLast = host.Now(); interval = host.SetInterval(pokeCallback, PokeDelay); }
            frame = 1; SetFrame(wakeCallback);
        }
    }
}

/// <summary>
/// A timer returned by <see cref="D3.Timer(Action{double}, double?, double?)"/>, <see cref="D3.Timeout"/> or
/// <see cref="D3.Interval"/>. (Named after the JS <c>Timer</c>; outside namespace <c>D3Net</c> it may need
/// qualifying as <c>D3Net.Timer</c> to avoid <see cref="System.Threading.Timer"/>.)
/// </summary>
public class Timer
{
    internal readonly TimerScheduler _scheduler;
    internal Action<double>? _call;
    internal double _time;
    internal Timer? _next;

    // JS interval() replaces t.restart on the instance; the C# equivalent is this override hook.
    internal Action<Action<double>?, double?, double?>? _restartOverride;

    /// <summary>Creates an inactive timer on <see cref="TimerScheduler.Default"/> (JS <c>new Timer</c>).</summary>
    public Timer() : this(TimerScheduler.Default) { }

    /// <summary>Creates an inactive timer on the given scheduler.</summary>
    public Timer(TimerScheduler scheduler)
    {
        ArgumentNullException.ThrowIfNull(scheduler);
        _scheduler = scheduler;
        _call = null;
        _time = 0; // JS: null (coerces to 0)
        _next = null;
    }

    /// <summary>
    /// Restart a timer with the specified <paramref name="callback"/> and optional <paramref name="delay"/> and
    /// <paramref name="time"/>. This is equivalent to stopping this timer and creating a new timer with the
    /// specified arguments, although this timer retains the original invocation priority. Throws
    /// <see cref="ArgumentException"/> <c>"callback is not a function"</c> (JS <c>TypeError</c>) if the callback is
    /// null. A null delay means 0; a null time means <see cref="TimerScheduler.Now"/>.
    /// </summary>
    public void Restart(Action<double>? callback, double? delay = null, double? time = null)
    {
        lock (_scheduler.SyncRoot)
        {
            if (_restartOverride != null) _restartOverride(callback, delay, time);
            else RestartCore(callback, delay, time);
        }
    }

    internal void RestartCore(Action<double>? callback, double? delay, double? time)
    {
        var s = _scheduler;
        lock (s.SyncRoot)
        {
            if (callback == null) throw new ArgumentException("callback is not a function");
            double t = (time == null ? s.Now() : time.Value) + (delay == null ? 0 : delay.Value);
            if (_next == null && s.taskTail != this)
            {
                if (s.taskTail != null) s.taskTail._next = this;
                else s.taskHead = this;
                s.taskTail = this;
            }
            _call = callback;
            _time = t;
            s.Sleep();
        }
    }

    /// <summary>
    /// Stops this timer, preventing subsequent callbacks. This method has no effect if the timer has already
    /// stopped.
    /// </summary>
    public void Stop()
    {
        lock (_scheduler.SyncRoot)
        {
            if (_call != null)
            {
                _call = null;
                _time = double.PositiveInfinity;
                _scheduler.Sleep();
            }
        }
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns the current time as defined by <c>performance.now</c> (here: the clock of
    /// <see cref="TimerScheduler.Default"/>'s host, in milliseconds). The current time is updated at the start of a
    /// frame; it is thus consistent during the frame, and any timers scheduled during the same frame will be
    /// synchronized. If this method is called outside of a frame, such as in response to a user event, the current
    /// time is calculated and then fixed until the next frame, again ensuring consistent timing during event
    /// handling.
    /// </summary>
    public static double Now() => TimerScheduler.Default.Now();

    /// <summary>
    /// Schedules a new timer, invoking the specified <paramref name="callback"/> repeatedly until the timer is
    /// stopped. An optional numeric <paramref name="delay"/> in milliseconds may be specified to invoke the given
    /// callback after a delay; if delay is not specified, it defaults to zero. The delay is relative to the
    /// specified <paramref name="time"/> in milliseconds; if time is not specified, it defaults to now.
    /// The callback is passed the (apparent) elapsed time since the timer became active.
    /// If timer is called within the callback of another timer, the new timer callback (if eligible as determined
    /// by the specified delay and time) will be invoked immediately at the end of the current frame, rather than
    /// waiting until the next frame. Within a frame, timer callbacks are guaranteed to be invoked in the order they
    /// were scheduled, regardless of their start time.
    /// </summary>
    public static Timer Timer(Action<double> callback, double? delay = null, double? time = null) =>
        TimerScheduler.Default.Timer(callback, delay, time);

    /// <summary>
    /// Immediately invoke any eligible timer callbacks. Note that zero-delay timers are normally first executed
    /// after one frame (~17ms). By flushing the timer queue at the end of the first event loop, you can run any
    /// zero-delay timers immediately and avoid a flicker.
    /// </summary>
    public static void TimerFlush() => TimerScheduler.Default.TimerFlush();
}
