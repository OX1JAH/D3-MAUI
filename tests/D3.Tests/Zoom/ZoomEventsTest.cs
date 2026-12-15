// Port of d3-zoom/test/zoom-events-test.js
namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class ZoomEventsTest : TransitionJsdomTest
{
    // it("zoom.filter receives (event, d) and filters")
    [Fact]
    public void ZoomFilterReceivesEventDAndFilters() => TransitionTestLoop.Run(() =>
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        div.Call(z.Transform, D3.ZoomIdentity);
        z.Filter();
        var @event = new DomCustomEventInit { Bubbles = true, Cancelable = true, Detail = new Dictionary<string, object?> { ["type"] = "fake" } };
        object?[]? a = null, b = null;
        z.On("zoom", (that, e, d) => { b = [e, d]; }).Filter((that, e, d) => { a = [e, d]; return false; }); // returns undefined
        div.Dispatch("dblclick", @event);
        Assert.Equal("fake", ((Dictionary<string, object?>)((DomCustomEvent)a![0]!).Detail!)["type"]);
        Assert.Equal("hello", a[1]);
        Assert.Null(b); // our fake dblclick was rejected
        // temporary: avoid a crash due to starting a transition
        z.Duration(0);
        z.Filter((DomEvent e) => true);
        div.Dispatch("dblclick", @event);
        Assert.NotNull(b); // our fake dblclick was accepted
        div.Interrupt();
    });

    // it("zoom.extent receives (d)")
    [Fact]
    public void ZoomExtentReceivesD() => TransitionTestLoop.Run(() =>
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        div.Call(z.Transform, D3.ZoomIdentity);
        var extent = z.Extent();
        var @event = new DomCustomEventInit { Bubbles = true, Cancelable = true, Detail = new Dictionary<string, object?> { ["type"] = "fake" } };
        object?[]? a = null;
        DomEventTarget? self = null;
        z.Extent((that, d, i, nodes) =>
        {
            a = i == null ? [d] : [d, i, nodes]; // JS `arguments`: (d) for an input event
            self = that; // a[-1] = this
            return extent(that, d, i, nodes);
        });
        div.Dispatch("dblclick", @event);
        Assert.Equal("hello", a![0]);
        Assert.Single(a);
        Assert.Same(div.Node(), self);
        div.Interrupt();
    });
}
