#if IOS || MACCATALYST
using CoreAnimation;
using Foundation;

namespace D3Net.Maui;

/// <summary>Frames from <see cref="CADisplayLink"/> (vsync, on the main run loop); paused while nothing waits.</summary>
internal sealed class DisplayLinkFrameSource : IFrameSource
{
    private readonly List<Action> _pending = [];
    private CADisplayLink? _link;

    public void RequestFrame(Action onFrame)
    {
        ArgumentNullException.ThrowIfNull(onFrame);
        if (!NSThread.IsMain)
        {
            NSRunLoop.Main.BeginInvokeOnMainThread(() => RequestFrame(onFrame));
            return;
        }
        _pending.Add(onFrame);
        if (_link is null)
        {
            _link = CADisplayLink.Create(Tick);
            _link.AddToRunLoop(NSRunLoop.Main, NSRunLoopMode.Common);
        }
        _link.Paused = false;
    }

    private void Tick()
    {
        if (_link is not null) _link.Paused = true;
        var callbacks = _pending.ToArray();
        _pending.Clear();
        foreach (var cb in callbacks) cb();
    }
}
#endif
