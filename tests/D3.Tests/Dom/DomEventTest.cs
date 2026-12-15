// Tests of event dispatch (no JS counterpart: expected values follow the DOM standard).
namespace D3Net.Tests;

public class DomEventTest
{
    private static (DomDocument doc, DomElement outer, DomElement inner) Tree()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Body!.InnerHTML = "<div id='outer'><span id='inner'></span></div>";
        return (doc, doc.GetElementById("outer")!, doc.GetElementById("inner")!);
    }

    [Fact]
    public void DispatchRunsCaptureTargetThenBubble()
    {
        var (doc, outer, inner) = Tree();
        var log = new List<string>();
        var window = doc.DefaultView!;
        window.AddEventListener("x", e => log.Add("window capture " + e.EventPhase), true);
        window.AddEventListener("x", e => log.Add("window bubble " + e.EventPhase));
        doc.AddEventListener("x", e => log.Add("document capture"), true);
        outer.AddEventListener("x", e => log.Add("outer capture"), true);
        outer.AddEventListener("x", e => log.Add("outer bubble"));
        inner.AddEventListener("x", e => log.Add("inner bubble " + e.EventPhase));
        inner.AddEventListener("x", e => log.Add("inner capture " + e.EventPhase), true);
        inner.DispatchEvent(new DomEvent("x", new DomEventInit { Bubbles = true }));
        Assert.Equal([
            "window capture 1", "document capture", "outer capture",
            "inner capture 2", "inner bubble 2",
            "outer bubble", "window bubble 3",
        ], log);
    }

    [Fact]
    public void NonBubblingEventsSkipTheBubblePhase()
    {
        var (_, outer, inner) = Tree();
        var log = new List<string>();
        outer.AddEventListener("x", e => log.Add("outer capture"), true);
        outer.AddEventListener("x", e => log.Add("outer bubble"));
        inner.AddEventListener("x", e => log.Add("inner"));
        inner.DispatchEvent(new DomEvent("x"));
        Assert.Equal(["outer capture", "inner"], log);
    }

    [Fact]
    public void TargetAndCurrentTargetAreSetDuringDispatchAndCurrentTargetClearedAfter()
    {
        var (_, outer, inner) = Tree();
        DomEventTarget? target = null, current = null;
        outer.AddEventListener("x", e => { target = e.Target; current = e.CurrentTarget; });
        var evt = new DomEvent("x", new DomEventInit { Bubbles = true });
        inner.DispatchEvent(evt);
        Assert.Same(inner, target);
        Assert.Same(outer, current);
        Assert.Null(evt.CurrentTarget);
        Assert.Equal(DomEvent.NONE, evt.EventPhase);
    }

    [Fact]
    public void StopPropagationStopsAtTheCurrentTarget()
    {
        var (_, outer, inner) = Tree();
        var log = new List<string>();
        inner.AddEventListener("x", e => { log.Add("a"); e.StopPropagation(); });
        inner.AddEventListener("x", e => log.Add("b"));
        outer.AddEventListener("x", e => log.Add("outer"));
        inner.DispatchEvent(new DomEvent("x", new DomEventInit { Bubbles = true }));
        Assert.Equal(["a", "b"], log);
    }

    [Fact]
    public void StopImmediatePropagationStopsRemainingListeners()
    {
        var (_, _, inner) = Tree();
        var log = new List<string>();
        inner.AddEventListener("x", e => { log.Add("a"); e.StopImmediatePropagation(); });
        inner.AddEventListener("x", e => log.Add("b"));
        inner.DispatchEvent(new DomEvent("x"));
        Assert.Equal(["a"], log);
    }

    [Fact]
    public void DuplicateListenersAreIgnoredAndRemovalMatchesCapture()
    {
        var (_, _, inner) = Tree();
        int count = 0;
        DomEventListener listener = e => count++;
        inner.AddEventListener("x", listener);
        inner.AddEventListener("x", listener);
        inner.AddEventListener("x", listener, true);
        inner.DispatchEvent(new DomEvent("x"));
        Assert.Equal(2, count);
        inner.RemoveEventListener("x", listener, true);
        inner.DispatchEvent(new DomEvent("x"));
        Assert.Equal(3, count);
        inner.RemoveEventListener("x", listener);
        inner.DispatchEvent(new DomEvent("x"));
        Assert.Equal(3, count);
    }

    [Fact]
    public void OnceListenersRunOnce()
    {
        var (_, _, inner) = Tree();
        int count = 0;
        inner.AddEventListener("x", e => count++, new DomEventListenerOptions { Once = true });
        inner.DispatchEvent(new DomEvent("x"));
        inner.DispatchEvent(new DomEvent("x"));
        Assert.Equal(1, count);
    }

    [Fact]
    public void ListenersAddedDuringDispatchDoNotRunForThatEvent()
    {
        var (_, _, inner) = Tree();
        var log = new List<string>();
        inner.AddEventListener("x", e => { log.Add("a"); inner.AddEventListener("x", _ => log.Add("late")); });
        inner.DispatchEvent(new DomEvent("x"));
        Assert.Equal(["a"], log);
    }

    [Fact]
    public void PreventDefaultRequiresCancelableAndIsIgnoredWhenPassive()
    {
        var (_, _, inner) = Tree();
        inner.AddEventListener("x", e => e.PreventDefault());
        var a = new DomEvent("x");
        Assert.True(inner.DispatchEvent(a));
        Assert.False(a.DefaultPrevented);
        var b = new DomEvent("x", new DomEventInit { Cancelable = true });
        Assert.False(inner.DispatchEvent(b));
        Assert.True(b.DefaultPrevented);

        var (_, _, other) = Tree();
        other.AddEventListener("x", e => e.PreventDefault(), new DomEventListenerOptions { Passive = true });
        var c = new DomEvent("x", new DomEventInit { Cancelable = true });
        Assert.True(other.DispatchEvent(c));
        Assert.False(c.DefaultPrevented);
    }

    [Fact]
    public void CustomEventsCarryDetail()
    {
        var (_, _, inner) = Tree();
        object? detail = null;
        inner.AddEventListener("x", e => detail = ((DomCustomEvent)e).Detail);
        inner.DispatchEvent(new DomCustomEvent("x", new DomCustomEventInit { Detail = 42 }));
        Assert.Equal(42, detail);
    }

    [Fact]
    public void DispatchingAnEventTwiceConcurrentlyThrows()
    {
        var (_, _, inner) = Tree();
        var evt = new DomEvent("x");
        DomException? error = null;
        inner.AddEventListener("x", e => error = Assert.Throws<DomException>(() => inner.DispatchEvent(e)));
        inner.DispatchEvent(evt);
        Assert.Equal("InvalidStateError", error!.Name);
    }

    [Fact]
    public void ListenerExceptionsDoNotStopOtherListeners()
    {
        var (doc, _, inner) = Tree();
        var log = new List<string>();
        inner.AddEventListener("x", e => throw new InvalidOperationException("boom"));
        inner.AddEventListener("x", e => log.Add("b"));
        var ex = Assert.Throws<InvalidOperationException>(() => inner.DispatchEvent(new DomEvent("x")));
        Assert.Equal("boom", ex.Message);
        Assert.Equal(["b"], log);

        var errors = new List<Exception>();
        doc.DefaultView!.ListenerError = (e, _) => errors.Add(e);
        inner.DispatchEvent(new DomEvent("x"));
        Assert.Single(errors);
    }

    [Fact]
    public void ClickDispatchesABubblingMouseEvent()
    {
        var (doc, _, inner) = Tree();
        DomEvent? seen = null;
        doc.AddEventListener("click", e => seen = e);
        inner.Click();
        Assert.IsType<DomMouseEvent>(seen, exactMatch: false);
        Assert.Same(inner, seen!.Target);
    }

    [Fact]
    public void MouseEventPageCoordinatesDefaultToClientPlusScroll()
    {
        var e = new DomMouseEvent("mousemove") { ClientX = 10, ClientY = 20 };
        Assert.Equal(10, e.PageX);
        Assert.Equal(20, e.PageY);
    }
}
