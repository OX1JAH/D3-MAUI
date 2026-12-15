namespace D3Net.Maui;

/// <summary>Calls back once at the next display frame on the UI thread (the <c>requestAnimationFrame</c> clock).</summary>
public interface IFrameSource
{
    /// <summary>Requests one call of <paramref name="onFrame"/> at the next frame.</summary>
    void RequestFrame(Action onFrame);
}

/// <summary>A frame source over <see cref="IDispatcher.DispatchDelayed"/>, aligned to a fixed frame rate.</summary>
public sealed class DispatcherFrameSource : IFrameSource
{
    private readonly IDispatcher _dispatcher;
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();

    /// <summary>Creates a frame source ticking at <paramref name="framesPerSecond"/> on <paramref name="dispatcher"/>.</summary>
    public DispatcherFrameSource(IDispatcher dispatcher, double framesPerSecond = 60)
    {
        _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
        FrameInterval = 1000 / framesPerSecond;
    }

    /// <summary>The frame period in ms.</summary>
    public double FrameInterval { get; }

    /// <inheritdoc/>
    public void RequestFrame(Action onFrame)
    {
        double now = _clock.Elapsed.TotalMilliseconds;
        double next = Math.Ceiling((now + 1) / FrameInterval) * FrameInterval;
        _dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(next - now), onFrame);
    }
}
