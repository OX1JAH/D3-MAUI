// Part of the C# element tree (src/D3/Dom) — mirrors DOM §2.2 Event and §2.4 CustomEvent.
using System.Diagnostics;

namespace D3Net;

/// <summary>The options of the <see cref="DomEvent"/> constructor (DOM <c>EventInit</c>).</summary>
public class DomEventInit
{
    /// <summary>Whether the event bubbles.</summary>
    public bool Bubbles { get; init; }

    /// <summary>Whether <see cref="DomEvent.PreventDefault"/> has an effect.</summary>
    public bool Cancelable { get; init; }

    /// <summary>Whether the event crosses shadow roots (stored only; there is no shadow DOM here).</summary>
    public bool Composed { get; init; }
}

/// <summary>The options of the <see cref="DomCustomEvent"/> constructor (DOM <c>CustomEventInit</c>).</summary>
public class DomCustomEventInit : DomEventInit
{
    /// <summary>The value of <see cref="DomCustomEvent.Detail"/>.</summary>
    public object? Detail { get; init; }
}

/// <summary>
/// An event (DOM <c>Event</c>). Create one with <c>new DomEvent("type", init)</c> or with object-initializer syntax
/// (<c>new DomMouseEvent("click") { ClientX = 10, Bubbles = true }</c>) and send it with
/// <see cref="DomEventTarget.DispatchEvent"/>. <see cref="Target"/> and <see cref="CurrentTarget"/> are set by the
/// dispatch; they are also settable so that a renderer or a test can build a "fake" event object the way D3's own
/// tests use plain JS objects (a later dispatch overwrites them).
/// </summary>
public class DomEvent
{
    /// <summary><see cref="EventPhase"/>: not being dispatched.</summary>
    public const int NONE = 0;
    /// <summary><see cref="EventPhase"/>: travelling from the window down to the target.</summary>
    public const int CAPTURING_PHASE = 1;
    /// <summary><see cref="EventPhase"/>: at the target.</summary>
    public const int AT_TARGET = 2;
    /// <summary><see cref="EventPhase"/>: travelling from the target back up.</summary>
    public const int BUBBLING_PHASE = 3;

    private static readonly Stopwatch Clock = Stopwatch.StartNew();

    private bool _bubbles, _cancelable;
    private bool _canceled;
    private List<DomEventTarget>? _path;

    /// <summary>Creates an event of the given type (DOM <c>new Event(type, init)</c>).</summary>
    public DomEvent(string type, DomEventInit? init = null)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        Initialized = true;
        if (init != null)
        {
            _bubbles = init.Bubbles;
            _cancelable = init.Cancelable;
            Composed = init.Composed;
        }
        TimeStamp = Clock.Elapsed.TotalMilliseconds;
    }

    /// <summary>Creates an uninitialized event (DOM <c>document.createEvent(…)</c>); call <see cref="InitEvent"/>.</summary>
    internal DomEvent()
    {
        Type = "";
        TimeStamp = Clock.Elapsed.TotalMilliseconds;
    }

    /// <summary>The event type, e.g. <c>"click"</c>.</summary>
    public string Type { get; private set; }

    /// <summary>The object the event was dispatched to.</summary>
    public DomEventTarget? Target { get; set; }

    /// <summary>Legacy alias of <see cref="Target"/>.</summary>
    public DomEventTarget? SrcElement => Target;

    /// <summary>The object whose listener is currently running (JS <c>this</c> inside a listener).</summary>
    public DomEventTarget? CurrentTarget { get; set; }

    /// <summary>One of <see cref="NONE"/>, <see cref="CAPTURING_PHASE"/>, <see cref="AT_TARGET"/>, <see cref="BUBBLING_PHASE"/>.</summary>
    public int EventPhase { get; internal set; }

    /// <summary>Whether the event bubbles.</summary>
    public bool Bubbles { get => _bubbles; init => _bubbles = value; }

    /// <summary>Whether the event can be canceled with <see cref="PreventDefault"/>.</summary>
    public bool Cancelable { get => _cancelable; init => _cancelable = value; }

    /// <summary>Stored only (no shadow DOM).</summary>
    public bool Composed { get; init; }

    /// <summary>True if <see cref="PreventDefault"/> was called on this cancelable event (outside a passive listener).</summary>
    public bool DefaultPrevented => _canceled;

    /// <summary>Legacy inverse of <see cref="DefaultPrevented"/>.</summary>
    public bool ReturnValue => !_canceled;

    /// <summary>False for events created by code (always false here unless a host marks input events as trusted).</summary>
    public bool IsTrusted { get; set; }

    /// <summary>Milliseconds since the element tree was loaded in this process (DOM <c>timeStamp</c>).</summary>
    public double TimeStamp { get; init; }

    internal bool Initialized { get; private set; }
    internal bool Dispatching { get; set; }
    internal bool PropagationStopped { get; private set; }
    internal bool ImmediatePropagationStopped { get; private set; }
    internal bool InPassiveListener { get; set; }

    /// <summary>Legacy: true once <see cref="StopPropagation"/> was called; setting true stops propagation.</summary>
    public bool CancelBubble
    {
        get => PropagationStopped;
        set { if (value) PropagationStopped = true; }
    }

    /// <summary>Stops the event from reaching further targets after the current one.</summary>
    public void StopPropagation() => PropagationStopped = true;

    /// <summary>Stops the event from reaching any further listener, including the remaining ones on the current target.</summary>
    public void StopImmediatePropagation()
    {
        PropagationStopped = true;
        ImmediatePropagationStopped = true;
    }

    /// <summary>Cancels the event if it is <see cref="Cancelable"/> and the current listener is not passive.</summary>
    public void PreventDefault()
    {
        if (_cancelable && !InPassiveListener) _canceled = true;
    }

    /// <summary>
    /// (Re)initializes an event created by <c>document.createEvent</c> (DOM <c>initEvent</c>). Ignored while the
    /// event is being dispatched.
    /// </summary>
    public void InitEvent(string type, bool bubbles = false, bool cancelable = false)
    {
        if (Dispatching) return;
        Initialized = true;
        PropagationStopped = false;
        ImmediatePropagationStopped = false;
        _canceled = false;
        IsTrusted = false;
        Target = null;
        Type = type;
        _bubbles = bubbles;
        _cancelable = cancelable;
    }

    /// <summary>The targets the event travels through, target first (DOM <c>composedPath()</c>, reversed order as in
    /// the DOM: the target first, the window last). Empty when not being dispatched.</summary>
    public IReadOnlyList<DomEventTarget> ComposedPath() => _path is null ? Array.Empty<DomEventTarget>() : _path.ToArray();

    internal void SetPath(List<DomEventTarget>? path) => _path = path;

    internal void ClearPropagationFlags()
    {
        PropagationStopped = false;
        ImmediatePropagationStopped = false;
    }
}

/// <summary>An event carrying arbitrary application data in <see cref="Detail"/> (DOM <c>CustomEvent</c>).</summary>
public class DomCustomEvent : DomEvent
{
    /// <summary>Creates a custom event (DOM <c>new CustomEvent(type, init)</c>).</summary>
    public DomCustomEvent(string type, DomCustomEventInit? init = null) : base(type, init) => Detail = init?.Detail;

    internal DomCustomEvent() { }

    /// <summary>The data passed when initializing the event (<c>null</c> by default, as in the DOM).</summary>
    public object? Detail { get; set; }

    /// <summary>Legacy initializer (DOM <c>initCustomEvent</c>).</summary>
    public void InitCustomEvent(string type, bool bubbles = false, bool cancelable = false, object? detail = null)
    {
        if (Dispatching) return;
        InitEvent(type, bubbles, cancelable);
        Detail = detail;
    }
}
