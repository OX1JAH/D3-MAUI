#if IOS || MACCATALYST
using System.Runtime.CompilerServices;
using Foundation;
using UIKit;

namespace D3Net.Maui;

/// <summary>
/// iOS / Mac Catalyst input for <see cref="D3View"/>, attached to the GraphicsView's UIView:
/// <list type="bullet">
/// <item>a touch recognizer that sees every <see cref="UITouch"/> with its identity: on iOS fingers become DOM touch
/// events (multi-touch pinch/pan for d3-zoom, multi-finger d3-drag) and a trackpad/mouse pointer becomes mouse events;
/// on Mac Catalyst every press is a mouse press (secondary click = button 2);</item>
/// <item>a scroll recognizer (trackpad and mouse wheel) that sends <c>wheel</c> events (pixel deltas);</item>
/// <item>on Mac Catalyst, a pinch recognizer that sends trackpad pinches as ctrl+wheel, as browsers do;</item>
/// <item>modifier keys read from the recognizers' modifier flags; changes during a gesture are sent as
/// <c>keydown</c>/<c>keyup</c> (Shift, Ctrl, Alt/Option, Meta/Command).</item>
/// </list>
/// Hover comes from GraphicsView's own hover events. All recognizers recognize simultaneously with others and do not
/// cancel touches in the view, so a D3View inside a ScrollView still lets the page scroll.
/// </summary>
internal static class PlatformInput
{
#if MACCATALYST
    public static int MaxTouchPoints => 0;
#else
    public static int MaxTouchPoints => 5;
#endif

    private static readonly ConditionalWeakTable<D3View, AppleRecognizers> Attached = new();

    public static bool Attach(D3View view, object? platformView)
    {
        if (platformView is not UIView host) return false;
        Detach(view, platformView);
        Attached.AddOrUpdate(view, new AppleRecognizers(view, host));
        return true;
    }

    public static void Detach(D3View view, object? platformView)
    {
        _ = platformView;
        if (Attached.TryGetValue(view, out var set))
        {
            set.Dispose();
            Attached.Remove(view);
        }
    }

    internal static KeyModifiers Map(UIKeyModifierFlags flags)
    {
        var m = KeyModifiers.None;
        if (flags.HasFlag(UIKeyModifierFlags.Shift)) m |= KeyModifiers.Shift;
        if (flags.HasFlag(UIKeyModifierFlags.Control)) m |= KeyModifiers.Ctrl;
        if (flags.HasFlag(UIKeyModifierFlags.Alternate)) m |= KeyModifiers.Alt;
        if (flags.HasFlag(UIKeyModifierFlags.Command)) m |= KeyModifiers.Meta;
        return m;
    }
}

/// <summary>The recognizers attached to one view.</summary>
internal sealed class AppleRecognizers : IDisposable
{
    private readonly UIView _host;
    private readonly WeakReference<D3View> _view;
    private readonly D3TouchRecognizer _touch;
    private readonly UIPanGestureRecognizer _scroll;
    private readonly UIPinchGestureRecognizer? _pinch;
    private CoreGraphics.CGPoint _lastTranslation;
    private nfloat _lastScale = 1;

    public AppleRecognizers(D3View view, UIView host)
    {
        _host = host;
        _view = new WeakReference<D3View>(view);
        _touch = new D3TouchRecognizer(view, host);
        host.AddGestureRecognizer(_touch);
        _scroll = new UIPanGestureRecognizer(OnScroll)
        {
            AllowedScrollTypesMask = UIScrollTypeMask.All,
            MaximumNumberOfTouches = 0,
            CancelsTouchesInView = false,
            ShouldRecognizeSimultaneously = static (_, _) => true,
        };
        host.AddGestureRecognizer(_scroll);
#if MACCATALYST
        _pinch = new UIPinchGestureRecognizer(OnPinch)
        {
            CancelsTouchesInView = false,
            ShouldRecognizeSimultaneously = static (_, _) => true,
        };
        host.AddGestureRecognizer(_pinch);
#else
        _pinch = null; // iOS: two-finger pinches arrive as touches (d3-zoom handles them).
#endif
    }

    private void OnScroll(UIPanGestureRecognizer r)
    {
        if (!_view.TryGetTarget(out var view)) return;
        if (r.State == UIGestureRecognizerState.Began) _lastTranslation = CoreGraphics.CGPoint.Empty;
        if (r.State is not (UIGestureRecognizerState.Began or UIGestureRecognizerState.Changed)) return;
        var t = r.TranslationInView(_host);
        double dx = t.X - _lastTranslation.X, dy = t.Y - _lastTranslation.Y;
        _lastTranslation = t;
        if (dx == 0 && dy == 0) return;
        var p = r.LocationInView(_host);
        view.Input.SetModifiers(PlatformInput.Map(r.ModifierFlags));
        view.Input.Wheel(p.X, p.Y, -dx, -dy, 0);
    }

    private void OnPinch(UIPinchGestureRecognizer r)
    {
        if (!_view.TryGetTarget(out var view)) return;
        if (r.State == UIGestureRecognizerState.Began) _lastScale = 1;
        if (r.State is not (UIGestureRecognizerState.Began or UIGestureRecognizerState.Changed)) return;
        double ratio = r.Scale / _lastScale;
        _lastScale = r.Scale;
        var p = r.LocationInView(_host);
        view.Input.Pinch(p.X, p.Y, ratio);
    }

    public void Dispose()
    {
        _host.RemoveGestureRecognizer(_touch);
        _host.RemoveGestureRecognizer(_scroll);
        if (_pinch is not null) _host.RemoveGestureRecognizer(_pinch);
        _touch.Dispose();
        _scroll.Dispose();
        _pinch?.Dispose();
    }
}

/// <summary>Observes raw touches (never blocks other recognizers or the view's own touch handling).</summary>
internal sealed class D3TouchRecognizer : UIGestureRecognizer
{
    private readonly WeakReference<D3View> _view;
    private readonly UIView _host;
    private readonly Dictionary<IntPtr, int> _mouseButtons = [];
    private int _active;

    public D3TouchRecognizer(D3View view, UIView host)
    {
        _view = new WeakReference<D3View>(view);
        _host = host;
        CancelsTouchesInView = false;
        DelaysTouchesBegan = false;
        DelaysTouchesEnded = false;
        ShouldRecognizeSimultaneously = static (_, _) => true;
    }

    public override void TouchesBegan(NSSet touches, UIEvent evt)
    {
        base.TouchesBegan(touches, evt);
        Process(touches, evt, 0);
        _active += (int)touches.Count;
        if (State == UIGestureRecognizerState.Possible) State = UIGestureRecognizerState.Began;
    }

    public override void TouchesMoved(NSSet touches, UIEvent evt)
    {
        base.TouchesMoved(touches, evt);
        Process(touches, evt, 1);
        if (State is UIGestureRecognizerState.Began or UIGestureRecognizerState.Changed) State = UIGestureRecognizerState.Changed;
    }

    public override void TouchesEnded(NSSet touches, UIEvent evt)
    {
        base.TouchesEnded(touches, evt);
        Process(touches, evt, 2);
        _active -= (int)touches.Count;
        if (_active <= 0) State = UIGestureRecognizerState.Ended;
    }

    public override void TouchesCancelled(NSSet touches, UIEvent evt)
    {
        base.TouchesCancelled(touches, evt);
        Process(touches, evt, 3);
        _active -= (int)touches.Count;
        if (_active <= 0) State = UIGestureRecognizerState.Cancelled;
    }

    public override void Reset()
    {
        base.Reset();
        _active = 0;
    }

    private void Process(NSSet touches, UIEvent evt, int phase)
    {
        if (!_view.TryGetTarget(out var view)) return;
        var input = view.Input;
        input.SetModifiers(PlatformInput.Map(ModifierFlags));
        var moves = new List<(long, double, double)>();
        foreach (var obj in touches)
        {
            if (obj is not UITouch touch) continue;
            var p = touch.LocationInView(_host);
            IntPtr key = touch.Handle.Handle;
#if MACCATALYST
            bool mouse = true;
#else
            bool mouse = touch.Type == UITouchType.IndirectPointer;
#endif
            if (mouse)
            {
                switch (phase)
                {
                    case 0:
                        int button = evt.ButtonMask.HasFlag(UIEventButtonMask.Secondary) ? 2 : 0;
                        _mouseButtons[key] = button;
                        input.MouseDown(p.X, p.Y, button);
                        break;
                    case 1:
                        input.MouseMove(p.X, p.Y);
                        break;
                    default:
                        int b = _mouseButtons.TryGetValue(key, out var held) ? held : 0;
                        _mouseButtons.Remove(key);
                        input.MouseUp(p.X, p.Y, b);
                        break;
                }
                continue;
            }
            long id = key.ToInt64();
            switch (phase)
            {
                case 0: input.TouchStart(id, p.X, p.Y); break;
                case 1: moves.Add((id, p.X, p.Y)); break;
                case 2: input.TouchEnd(id, p.X, p.Y); break;
                default: input.TouchCancel(id); break;
            }
        }
        if (moves.Count > 0) input.TouchMove(moves);
    }
}
#endif
