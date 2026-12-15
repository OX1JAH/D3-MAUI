// Extra tests for d3-timer (not in upstream): the exact scheduling algorithm, driven deterministically.
// Each scenario runs d3-timer against a fake clock + event loop with the same semantics as ManualTimerHost
// (see .work/Timer/js/trace.mjs) and compares the full trace of host calls and callbacks.
// expected value from node d3@7.9.2 (d3-timer 3.0.1), via .work/Timer/js/trace.mjs <scenario>
using System.Globalization;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)] // keeps CPU-heavy cases from perturbing the real-time tests
public class ExtraTimerTest
{
    /// <summary>Logs every host call like the fake globals in trace.mjs, and delegates to a ManualTimerHost.</summary>
    private sealed class LoggingHost(ManualTimerHost inner, List<string> log) : TimerHost
    {
        public override double Now() => inner.Now();
        public override object SetTimeout(Action callback, double delay) { log.Add("setTimeout " + N(delay)); return inner.SetTimeout(callback, delay); }
        public override void ClearTimeout(object handle) { log.Add("clearTimeout"); inner.ClearTimeout(handle); }
        public override object SetInterval(Action callback, double delay) { log.Add("setInterval " + N(delay)); return inner.SetInterval(callback, delay); }
        public override void ClearInterval(object handle) { log.Add("clearInterval"); inner.ClearInterval(handle); }
    }

    // Test-only number formatting; every value in these traces is an integer.
    private static string N(double x) => x == Math.Floor(x) && Math.Abs(x) < 1e15
        ? ((long)x).ToString(CultureInfo.InvariantCulture) : x.ToString("R", CultureInfo.InvariantCulture);

    private sealed class Env
    {
        public readonly List<string> Log = [];
        public readonly ManualTimerHost Host = new(1);
        public readonly TimerScheduler S;
        public Env() => S = new TimerScheduler(new LoggingHost(Host, Log));
        public void Advance(double ms) => Host.Advance(ms);
        public string Finish()
        {
            Host.Advance(5000);
            Log.Add($"end T={N(Host.Time)} pending={Host.PendingCount}");
            return string.Join("\n", Log);
        }
    }

    private static void Check(string expected, string actual) => Assert.Equal(expected.Replace("\r\n", "\n").Trim(), actual);

    // plain timer, a few frames
    [Fact]
    public void Scenario_A_TimerFrames()
    {
        var env = new Env(); var s = env.S; var log = env.Log;
        Timer t = null!;
        t = s.Timer(e => { log.Add($"A {N(e)} now={N(s.Now())}"); if (e > 50) t.Stop(); });
        env.Advance(200);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
A 17 now=18
setTimeout 17
A 34 now=35
setTimeout 17
A 51 now=52
clearInterval
end T=5201 pending=0", env.Finish());
    }

    // long delay timer: frame then timeout
    [Fact]
    public void Scenario_B_LongDelaySwitchesToTimeout()
    {
        var env = new Env(); var s = env.S; var log = env.Log;
        Timer t = null!;
        t = s.Timer(e => { log.Add($"B {N(e)} now={N(s.Now())}"); t.Stop(); }, 100);
        env.Advance(300);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
setTimeout 84
clearInterval
B 1 now=102
end T=5301 pending=0", env.Finish());
    }

    // stop recomputes wake time
    [Fact]
    public void Scenario_C_StopRecomputesWakeTime()
    {
        var env = new Env(); var s = env.S;
        s.Now();
        Timer t0 = s.Timer(_ => { }, 1000), t1 = s.Timer(_ => { }, 500);
        env.Advance(100); t1.Stop(); env.Advance(100); t0.Stop(); env.Advance(2000);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
setTimeout 484
clearInterval
clearTimeout
setInterval 1000
setTimeout 17
setTimeout 884
clearInterval
clearTimeout
setInterval 1000
setTimeout 17
clearInterval
end T=7201 pending=0", env.Finish());
    }

    // interval
    [Fact]
    public void Scenario_D_Interval()
    {
        var env = new Env(); var s = env.S; var log = env.Log;
        int n = 0; Timer t = null!;
        t = s.Interval(e => { log.Add($"D {N(e)} now={N(s.Now())}"); if (++n >= 5) t.Stop(); }, 50);
        env.Advance(400);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
setTimeout 34
clearInterval
D 51 now=52
setTimeout 50
D 101 now=102
setTimeout 50
D 151 now=152
setTimeout 50
D 201 now=202
setTimeout 50
D 251 now=252
end T=5401 pending=0", env.Finish());
    }

    // timeout relative to time
    [Fact]
    public void Scenario_E_TimeoutRelativeToTime()
    {
        var env = new Env(); var s = env.S; var log = env.Log;
        double then = s.Now();
        s.Timeout(e => log.Add($"E {N(e)} now={N(s.Now())}"), 30, then - 10);
        s.Timeout(e => log.Add($"E2 {N(e)} now={N(s.Now())}"), 60, then);
        env.Advance(200);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
setTimeout 17
E 44 now=35
setTimeout 27
clearInterval
E2 61 now=62
end T=5201 pending=0", env.Finish());
    }

    // suspended process: frames resume late
    [Fact]
    public void Scenario_F_SuspendedProcess()
    {
        var env = new Env(); var s = env.S; var log = env.Log;
        int n = 0; Timer t = null!;
        t = s.Timer(e => { log.Add($"F {N(e)} now={N(s.Now())}"); if (++n >= 6) t.Stop(); });
        env.Advance(40); env.Host.Skip(5000); env.Advance(3000);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
F 17 now=18
setTimeout 17
F 34 now=35
setTimeout 17
F 5040 now=5041
setTimeout 17
F 5057 now=5058
setTimeout 17
F 5074 now=5075
setTimeout 17
F 5091 now=5092
clearInterval
end T=13041 pending=0", env.Finish());
    }

    // nested timers in a frame, timerFlush, restart
    [Fact]
    public void Scenario_G_NestedTimersFlushRestart()
    {
        var env = new Env(); var s = env.S; var log = env.Log;
        double then = s.Now();
        Timer t0 = null!;
        t0 = s.Timer(e =>
        {
            log.Add($"G0 {N(e)}");
            s.Timer(e2 => { log.Add($"G1 {N(e2)}"); }, 0).Stop();
            Timer t2 = null!;
            t2 = s.Timer(e2 => { log.Add($"G2 {N(e2)}"); t2.Restart(e3 => { log.Add($"G2r {N(e3)}"); t2.Stop(); }, 20); }, 0);
            t0.Stop();
        }, 5, then);
        s.TimerFlush(); log.Add("flushed");
        env.Advance(10); env.Advance(100);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
flushed
G0 12
G2 0
setTimeout 17
setTimeout 17
G2r 14
clearInterval
end T=5111 pending=0", env.Finish());
    }

    // interval restart from inside its callback
    [Fact]
    public void Scenario_H_IntervalRestart()
    {
        var env = new Env(); var s = env.S; var log = env.Log;
        int n = 0; Timer t = null!;
        Action<double> cb2 = e => { log.Add($"H2 {N(e)}"); if (++n >= 5) t.Stop(); };
        Action<double> cb = null!;
        cb = e => { log.Add($"H {N(e)}"); if (++n == 2) t.Restart(cb2, 30); };
        t = s.Interval(cb, 20);
        env.Advance(400);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
setTimeout 17
H 34
setTimeout 17
H 51
setTimeout 31
clearInterval
H2 61
setTimeout 60
H2 91
setTimeout 30
H2 121
end T=5401 pending=0", env.Finish());
    }

    // clock skew applied by poke: the process is suspended right before the poke interval fires
    [Fact]
    public void Scenario_I_ClockSkew()
    {
        var env = new Env(); var s = env.S; var log = env.Log;
        Timer t = null!;
        t = s.Timer(e => { if (e > 950) log.Add($"I {N(e)} now={N(s.Now())}"); if (e > 1100) t.Stop(); });
        env.Advance(995); env.Host.Skip(3000); env.Advance(3000);
        Check(@"setTimeout 17
setInterval 1000
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
setTimeout 17
I 952 now=953
setTimeout 17
I 969 now=970
setTimeout 17
I 986 now=987
setTimeout 17
I 986 now=987
setTimeout 17
I 1003 now=1004
setTimeout 17
I 1020 now=1021
setTimeout 17
I 1037 now=1038
setTimeout 17
I 1054 now=1055
setTimeout 17
I 1071 now=1072
setTimeout 17
I 1088 now=1089
setTimeout 17
I 1105 now=1106
clearInterval
end T=11996 pending=0", env.Finish());
    }

    // Each scheduler is isolated: a ManualTimerHost scheduler never touches the default one.
    [Fact]
    public void Schedulers_AreIsolated()
    {
        var host = new ManualTimerHost(10);
        var s = new TimerScheduler(host);
        int calls = 0;
        var t = s.Timer(_ => ++calls);
        Assert.Equal(10, s.Now());
        Assert.Null(TimerScheduler.Default.taskHead == t ? t : null);
        host.Advance(17);
        Assert.Equal(1, calls);
        t.Stop();
        host.Advance(100);
        Assert.Equal(1, calls);
        Assert.Equal(0, host.PendingCount);
    }

    // An exception from a callback propagates out of the frame but leaves the queue consistent (JS try/finally).
    [Fact]
    public void CallbackException_PropagatesAndQueueStaysConsistent()
    {
        var host = new ManualTimerHost();
        var s = new TimerScheduler(host);
        int n = 0;
        Timer t = null!;
        t = s.Timer(_ => { if (++n == 1) throw new InvalidOperationException("boom"); if (n == 3) t.Stop(); });
        Assert.Throws<InvalidOperationException>(() => host.Advance(17));
        host.Advance(100);
        Assert.Equal(3, n);
        Assert.Equal(0, host.PendingCount);
    }

    // Callbacks are serialized: concurrent callers from many threads never run inside a callback concurrently.
    [Fact]
    public void Callbacks_NeverRunConcurrently()
    {
        var host = new ManualTimerHost();
        var s = new TimerScheduler(host);
        int inside = 0, overlaps = 0, calls = 0;
        var timers = new List<Timer>();
        Parallel.For(0, 64, _ =>
        {
            var t = s.Timer(e =>
            {
                if (Interlocked.Increment(ref inside) != 1) Interlocked.Increment(ref overlaps);
                Thread.SpinWait(200);
                Interlocked.Increment(ref calls);
                Interlocked.Decrement(ref inside);
            });
            lock (timers) timers.Add(t);
        });
        Parallel.Invoke(() => host.Advance(17), () => s.TimerFlush(), () => s.TimerFlush());
        Assert.Equal(0, overlaps);
        Assert.True(calls >= 64);
        foreach (var t in timers) t.Stop();
    }
}
