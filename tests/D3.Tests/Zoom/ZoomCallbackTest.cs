// Port of d3-zoom/test/zoom-callback-test.js
namespace D3Net.Tests;

public class ZoomCallbackTest : SelectionJsdomTest
{
    private sealed record Call(ZoomEvent Event, object? D, DomEventTarget That);

    // assert.deepStrictEqual(a.event, new ZoomEvent(type, {sourceEvent: null, target: z, transform: zoomIdentity}))
    private static void AssertEvent(ZoomEvent expected, ZoomEvent actual)
    {
        Assert.Equal(expected.Type, actual.Type);
        Assert.Equal(expected.SourceEvent, actual.SourceEvent);
        Assert.Same(expected.Target, actual.Target);
        Assert.Equal(expected.Transform, actual.Transform);
    }

    private void CallbackTest(string type)
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        Call? a = null;
        z.On(type, (that, @event, d) => { a = new Call(@event, d, that); });
        div.Call(z.Transform, D3.ZoomIdentity);
        var @event = new ZoomEvent(type, sourceEvent: null, target: z, transform: D3.ZoomIdentity, dispatch: null);
        Assert.NotNull(a);
        AssertEvent(@event, a!.Event);
        Assert.Equal("hello", a.D);
        Assert.Same(div.Node(), a.That);
        a = null;
        z.On(type, (ZoomListener?)null);
        Assert.Null(a);
    }

    // it("zoom.on('zoom') callback")
    [Fact]
    public void ZoomOnZoomCallback() => CallbackTest("zoom");

    // it("zoom.on('start') callback")
    [Fact]
    public void ZoomOnStartCallback() => CallbackTest("start");

    // it("zoom.on('end') callback")
    [Fact]
    public void ZoomOnEndCallback() => CallbackTest("end");

    // it("zoom.on('start zoom end') callback order")
    [Fact]
    public void ZoomOnStartZoomEndCallbackOrder()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        var a = new List<string>();
        z.On("start zoom end", (ZoomEvent @event) => { a.Add(@event.Type); });
        div.Call(z.Transform, D3.ZoomIdentity);
        Assert.Equal(["start", "zoom", "end"], a);
        z.On("start zoom end", (ZoomListener?)null);
    }
}
