// Port of d3-timer/src/interval.js
namespace D3Net;

public sealed partial class TimerScheduler
{
    /// <summary>Like <see cref="Timer(Action{double}, double?, double?)"/>, except the callback is invoked only every
    /// <paramref name="delay"/> milliseconds. See <see cref="D3.Interval"/>.</summary>
    public Timer Interval(Action<double> callback, double? delay = null, double? time = null)
    {
        lock (SyncRoot)
        {
            var t = new Timer(this);
            double total = delay ?? 0; // JS: total = delay (only read when delay != null)
            if (delay == null) { t.Restart(callback, delay, time); return t; }
            // JS: t._restart = t.restart; t.restart = function(callback, delay, time) { … }
            t._restartOverride = (callback, delay, time) =>
            {
                // JS `+delay` / `+time`: an omitted (null ≙ undefined) delay is NaN.
                double dl = delay ?? double.NaN, tm = time == null ? Now() : time.Value;
                void Tick(double elapsed)
                {
                    elapsed += total;
                    t.RestartCore(Tick, total += dl, tm);
                    callback!(elapsed);
                }
                t.RestartCore(Tick, dl, tm);
            };
            t.Restart(callback, delay, time);
            return t;
        }
    }
}

public static partial class D3
{
    /// <summary>
    /// Like <see cref="Timer(Action{double}, double?, double?)"/>, except the <paramref name="callback"/> is invoked
    /// only every <paramref name="delay"/> milliseconds; if delay is not specified, this is equivalent to timer.
    /// A suitable replacement for <c>setInterval</c> that is guaranteed to not run in the background. The callback
    /// is passed the elapsed time.
    /// </summary>
    public static Timer Interval(Action<double> callback, double? delay = null, double? time = null) =>
        TimerScheduler.Default.Interval(callback, delay, time);
}
