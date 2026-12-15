// Part of the C# element tree (src/D3/Dom) — mirrors DOM §2.7 EventListener / AddEventListenerOptions.
namespace D3Net;

/// <summary>
/// An event listener (DOM <c>EventListener</c> callback). JS listeners receive the node they are registered on as
/// <c>this</c>; in C# read it from <see cref="DomEvent.CurrentTarget"/>.
/// </summary>
/// <param name="evt">The event being dispatched.</param>
public delegate void DomEventListener(DomEvent evt);

/// <summary>
/// The options of <see cref="DomEventTarget.AddEventListener"/> (DOM <c>AddEventListenerOptions</c>). A plain
/// <see cref="bool"/> converts implicitly to <c>{ Capture = value }</c>, so <c>AddEventListener("click", f, true)</c>
/// reads like the JS <c>addEventListener("click", f, true)</c>.
/// </summary>
public sealed class DomEventListenerOptions
{
    /// <summary>Register for the capturing phase instead of target/bubbling (JS <c>capture</c>).</summary>
    public bool Capture { get; init; }

    /// <summary>The listener will not call <see cref="DomEvent.PreventDefault"/> (JS <c>passive</c>); a call is ignored.
    /// <c>null</c> = not specified (the DOM default, false, applies).</summary>
    public bool? Passive { get; init; }

    /// <summary>Remove the listener after its first invocation (JS <c>once</c>).</summary>
    public bool Once { get; init; }

    /// <summary>True when this options object was created from a bare boolean (JS <c>addEventListener(t, f, true)</c>).</summary>
    public bool IsBooleanForm { get; init; }

    /// <summary>JS <c>addEventListener(type, listener, capture)</c> with a boolean third argument.</summary>
    public static implicit operator DomEventListenerOptions(bool capture) => new() { Capture = capture, IsBooleanForm = true };
}
