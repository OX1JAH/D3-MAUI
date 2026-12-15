// Port of d3-timer/src/timeout.js
namespace D3Net;

public sealed partial class TimerScheduler
{
    /// <summary>Like <see cref="Timer(Action{double}, double?, double?)"/>, except the timer automatically stops on
    /// its first callback. See <see cref="D3.Timeout"/>.</summary>
    public Timer Timeout(Action<double> callback, double? delay = null, double? time = null)
    {
        lock (SyncRoot)
        {
            var t = new Timer(this);
            double d = delay == null ? 0 : delay.Value;
            t.Restart(elapsed =>
            {
                t.Stop();
                callback(elapsed + d);
            }, d, time);
            return t;
        }
    }
}

public static partial class D3
{
    /// <summary>
    /// Like <see cref="Timer(Action{double}, double?, double?)"/>, except the timer automatically stops on its
    /// first callback. A suitable replacement for <c>setTimeout</c> that is guaranteed to not run in the
    /// background. The <paramref name="callback"/> is passed the elapsed time.
    /// </summary>
    public static Timer Timeout(Action<double> callback, double? delay = null, double? time = null) =>
        TimerScheduler.Default.Timeout(callback, delay, time);
}
