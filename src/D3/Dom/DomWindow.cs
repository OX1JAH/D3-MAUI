// Part of the C# element tree (src/D3/Dom) — mirrors the parts of HTML §7.2 Window (+ CSSOM getComputedStyle,
// CSSOM View innerWidth/devicePixelRatio/scroll, Navigator.maxTouchPoints) that D3 reads.
namespace D3Net;

/// <summary>
/// The window of a document (HTML <c>Window</c>): the top of the event path (above the document), the source of
/// computed styles, and the viewport values D3 reads (<c>devicePixelRatio</c> in d3-axis,
/// <c>navigator.maxTouchPoints</c> in d3-drag/zoom/brush). All viewport values are plain settable properties a host
/// (e.g. the MAUI view) keeps up to date. There is no timer/animation-frame API here (see the Timer module's host).
/// </summary>
public class DomWindow : DomEventTarget
{
    /// <summary>Creates a window for <paramref name="document"/> (normally done by the document itself).</summary>
    public DomWindow(DomDocument document) => Document = document;

    /// <summary>The document shown in this window.</summary>
    public DomDocument Document { get; }

    /// <summary>The window itself (JS <c>window.window</c>).</summary>
    public DomWindow Window => this;

    /// <summary>The window itself (JS <c>window.self</c>).</summary>
    public DomWindow Self => this;

    /// <summary>Viewport width in CSS pixels (default 1024, like jsdom).</summary>
    public double InnerWidth { get; set; } = 1024;

    /// <summary>Viewport height in CSS pixels (default 768, like jsdom).</summary>
    public double InnerHeight { get; set; } = 768;

    /// <summary>Device pixels per CSS pixel (default 1). d3-axis uses 0 offset when it is greater than 1.</summary>
    public double DevicePixelRatio { get; set; } = 1;

    /// <summary>Horizontal scroll offset (default 0).</summary>
    public double ScrollX { get; set; }

    /// <summary>Vertical scroll offset (default 0).</summary>
    public double ScrollY { get; set; }

    /// <summary>Alias of <see cref="ScrollX"/>.</summary>
    public double PageXOffset => ScrollX;

    /// <summary>Alias of <see cref="ScrollY"/>.</summary>
    public double PageYOffset => ScrollY;

    /// <summary>The user-agent information D3 reads (<c>maxTouchPoints</c>).</summary>
    public DomNavigator Navigator { get; } = new();

    /// <summary>
    /// Whether touch event handler properties exist (<c>"ontouchstart" in element</c>). d3-drag/zoom/brush use this
    /// (with <see cref="DomNavigator.MaxTouchPoints"/>) to decide whether to listen for touch events. Default false.
    /// </summary>
    public bool TouchEventsSupported { get; set; }

    /// <summary>
    /// Supplies computed style values (e.g. from the application's design system or a stylesheet engine). Consulted
    /// by <see cref="GetComputedStyle"/> after the inline style; return null to fall through.
    /// </summary>
    public IDomStyleResolver? StyleResolver { get; set; }

    /// <summary>
    /// The initial values used by <see cref="GetComputedStyle"/> when nothing else supplies a value. Defaults to
    /// <see cref="DomCssDefaults.Browser"/>; <see cref="DomCssDefaults.Minimal"/> behaves more like jsdom (which
    /// resolves almost nothing).
    /// </summary>
    public IReadOnlyDictionary<string, string> ComputedStyleDefaults { get; set; } = DomCssDefaults.Browser;

    /// <summary>
    /// Receives exceptions thrown by event listeners (with the event being dispatched). When null, the first such
    /// exception is rethrown by <see cref="DomEventTarget.DispatchEvent"/> after the dispatch completes.
    /// </summary>
    public Action<Exception, DomEvent>? ListenerError { get; set; }

    /// <summary>
    /// The computed style of <paramref name="element"/> (CSSOM <c>getComputedStyle</c>): a read-only declaration whose
    /// values come, in order, from the inline style, <see cref="StyleResolver"/>, SVG presentation attributes,
    /// inheritance (for inherited properties) and <see cref="ComputedStyleDefaults"/>. Pseudo-elements are not
    /// supported (the argument is ignored).
    /// </summary>
    public virtual DomStyleDeclaration GetComputedStyle(DomElement element, string? pseudoElement = null) =>
        new DomComputedStyle(element, this);

    /// <summary>The window an event target belongs to: a node's document's window, a document's window, or the window itself.</summary>
    public static DomWindow? Of(DomEventTarget target) => target switch
    {
        DomWindow w => w,
        DomNode n => n.NodeDocument.DefaultView,
        _ => null,
    };

    /// <inheritdoc/>
    public override object? GetProperty(string name) => name switch
    {
        "document" => Document,
        "window" or "self" => this,
        "innerWidth" => InnerWidth,
        "innerHeight" => InnerHeight,
        "devicePixelRatio" => DevicePixelRatio,
        "scrollX" or "pageXOffset" => ScrollX,
        "scrollY" or "pageYOffset" => ScrollY,
        "navigator" => Navigator,
        _ => base.GetProperty(name),
    };

    /// <inheritdoc/>
    public override bool HasProperty(string name) =>
        name is "document" or "window" or "self" or "innerWidth" or "innerHeight" or "devicePixelRatio" or "scrollX"
            or "scrollY" or "pageXOffset" or "pageYOffset" or "navigator"
        || DomEventHandlers.IsSupported(name, this) || base.HasProperty(name);
}

/// <summary>The navigator values D3 reads (HTML <c>Navigator</c>).</summary>
public sealed class DomNavigator
{
    /// <summary>The maximum number of simultaneous touch points (0 = no touch screen; default 0, like jsdom).</summary>
    public int MaxTouchPoints { get; set; }

    /// <summary>The user-agent string.</summary>
    public string UserAgent { get; set; } = "Mozilla/5.0 (D3Net element tree)";
}

/// <summary>The names of the standard event handler properties (<c>"onclick" in element</c> is true).</summary>
internal static class DomEventHandlers
{
    private static readonly HashSet<string> Names = new(StringComparer.Ordinal)
    {
        "onabort", "onauxclick", "onblur", "oncancel", "onchange", "onclick", "onclose", "oncontextmenu", "oncopy",
        "oncut", "ondblclick", "ondrag", "ondragend", "ondragenter", "ondragleave", "ondragover", "ondragstart",
        "ondrop", "onerror", "onfocus", "onfocusin", "onfocusout", "oninput", "oninvalid", "onkeydown", "onkeypress",
        "onkeyup", "onload", "onmousedown", "onmouseenter", "onmouseleave", "onmousemove", "onmouseout",
        "onmouseover", "onmouseup", "onpaste", "onpointercancel", "onpointerdown", "onpointerenter",
        "onpointerleave", "onpointermove", "onpointerout", "onpointerover", "onpointerup", "onreset", "onresize",
        "onscroll", "onselect", "onselectstart", "onsubmit", "ontoggle", "onwheel", "ongotpointercapture",
        "onlostpointercapture", "onanimationstart", "onanimationend", "ontransitionend",
    };

    private static readonly HashSet<string> TouchNames = new(StringComparer.Ordinal)
    {
        "ontouchstart", "ontouchmove", "ontouchend", "ontouchcancel",
    };

    public static bool IsSupported(string name, DomWindow? window) =>
        Names.Contains(name) || (window?.TouchEventsSupported == true && TouchNames.Contains(name));
}
