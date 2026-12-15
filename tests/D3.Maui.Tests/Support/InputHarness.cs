namespace D3Net.Maui.Tests;

/// <summary>A test scene with an input router and a manual MAUI timer host installed process-wide.</summary>
public sealed class InputHarness : IDisposable
{
    private readonly TimerHost _previousHost;
    private readonly ITimeoutHost _previousTimeouts;
    private readonly IDisposable _global;

    public InputHarness(string markup, int maxTouchPoints = 0, float width = 200, float height = 100)
    {
        Scene = new TestScene(markup, width, height);
        var window = Scene.Document.DefaultView!;
        window.Navigator.MaxTouchPoints = maxTouchPoints;
        window.TouchEventsSupported = maxTouchPoints > 0;
        window.InnerWidth = width;
        window.InnerHeight = height;
        Scene.Layout();
        Dispatcher = new ManualDispatcher();
        Host = new MauiTimerHost(Dispatcher, new DispatcherFrames(Dispatcher), () => 1 + Dispatcher.Now);
        _previousHost = TimerScheduler.Default.Host;
        _previousTimeouts = DragTimeouts.Default;
        TimerScheduler.Default.Host = Host;
        DragTimeouts.Default = Host;
        Input = new DomInputRouter(Scene.Document, Scene.Renderer.Layout.ElementFromPoint) { Clock = () => Dispatcher.Now };
        _global = DomDocument.UseGlobal(Scene.Document);
    }

    public TestScene Scene { get; }
    public ManualDispatcher Dispatcher { get; }
    public MauiTimerHost Host { get; }
    public DomInputRouter Input { get; }
    public DomElement this[string id] => Scene[id];
    public Selection Select(string id) => D3.Select(Scene[id]);

    public void Dispose()
    {
        Dispatcher.Advance(5000);
        _global.Dispose();
        TimerScheduler.Default.Host = _previousHost;
        DragTimeouts.Default = _previousTimeouts;
    }

    private sealed class DispatcherFrames(ManualDispatcher dispatcher) : IFrameSource
    {
        public void RequestFrame(Action onFrame) => dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(16), onFrame);
    }
}
