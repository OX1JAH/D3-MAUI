namespace D3Net.Maui.Tests;

public class MauiTimerHostTest
{
    [Fact]
    public void TimeoutsRunOnTheDispatcherAndCanBeCleared()
    {
        using var h = new InputHarness("<svg/>");
        var log = new List<string>();
        h.Host.SetTimeout(() => log.Add("a"), 50);
        var b = h.Host.SetTimeout(() => log.Add("b"), 60);
        h.Host.SetTimeout(() => log.Add("c"), 0);
        h.Host.ClearTimeout(b);
        h.Dispatcher.Advance(10);
        Assert.Equal(["c"], log);
        h.Dispatcher.Advance(100);
        Assert.Equal(["c", "a"], log);
    }

    [Fact]
    public void FramesAreBatched()
    {
        using var h = new InputHarness("<svg/>");
        int frames = 0;
        h.Host.RequestFrame(() => frames++);
        h.Host.RequestFrame(() => frames++);
        Assert.Equal(1, h.Dispatcher.Pending);
        h.Dispatcher.Advance(16);
        Assert.Equal(2, frames);
    }

    [Fact]
    public void IntervalsUseDispatcherTimers()
    {
        using var h = new InputHarness("<svg/>");
        int ticks = 0;
        var handle = h.Host.SetInterval(() => ticks++, 100);
        var timer = Assert.Single(h.Dispatcher.Timers);
        Assert.True(timer.IsRunning);
        Assert.Equal(TimeSpan.FromMilliseconds(100), timer.Interval);
        timer.Fire();
        timer.Fire();
        h.Host.ClearInterval(handle);
        Assert.False(timer.IsRunning);
        Assert.Equal(2, ticks);
    }

    [Fact]
    public void CallbackExceptionsAreReportedNotThrown()
    {
        using var h = new InputHarness("<svg/>");
        Exception? seen = null;
        h.Host.UnhandledException += (_, e) => seen = e;
        h.Host.SetTimeout(() => throw new InvalidOperationException("boom"), 1);
        h.Dispatcher.Advance(5);
        Assert.IsType<InvalidOperationException>(seen);
    }

    [Fact]
    public void D3TimerAndTransitionRunToCompletion()
    {
        using var h = new InputHarness("<svg><rect id='r' width='10' height='10'/></svg>");
        var elapsed = new List<double>();
        var timer = D3.Timer(e => elapsed.Add(e));
        h.Dispatcher.Advance(100);
        timer.Stop();
        Assert.InRange(elapsed.Count, 5, 7); // ~60 fps
        Assert.True(elapsed[^1] >= 80);

        h.Select("r").Transition().Duration(200).Ease(D3.EaseLinear).Attr("width", 110);
        h.Dispatcher.Advance(16 * 2 + 100);
        double mid = double.Parse(h["r"].GetAttribute("width")!, System.Globalization.CultureInfo.InvariantCulture);
        Assert.InRange(mid, 40, 80);
        h.Dispatcher.Advance(300);
        Assert.Equal("110", h["r"].GetAttribute("width"));
    }

    [Fact]
    public void InitializeInstallsTheHostEverywhere()
    {
        var previousHost = TimerScheduler.Default.Host;
        var previousTimeouts = DragTimeouts.Default;
        try
        {
            var dispatcher = new ManualDispatcher();
            var host = D3Maui.Initialize(dispatcher);
            Assert.True(D3Maui.IsInitialized);
            Assert.Same(host, TimerScheduler.Default.Host);
            Assert.Same(host, DragTimeouts.Default);
            Assert.Same(dispatcher, host.Dispatcher);
        }
        finally
        {
            TimerScheduler.Default.Host = previousHost;
            DragTimeouts.Default = previousTimeouts;
        }
    }
}
