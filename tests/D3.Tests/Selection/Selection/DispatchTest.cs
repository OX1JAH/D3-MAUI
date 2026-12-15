// Port of d3-selection/test/selection/dispatch-test.js

namespace D3Net.Tests;

public class SelectionDispatchTest : SelectionJsdomTest
{
    // it("selection.dispatch(type) dispatches a custom event of the specified type to each selected element in order")
    [Fact]
    public void DispatchType_DispatchesACustomEventOfTheSpecifiedTypeToEachSelectedElementInOrder()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        DomEvent? @event = null;
        var result = new List<object?>();
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection = D3.SelectAll([one, two]).Datum((d, i) => $"node-{i}").On("bang", (node, e, d) => { @event = e; result.Add(node); result.Add(d); });
        Assert.Same(selection, selection.Dispatch("bang"));
        Assert.Equal(new object?[] { one, "node-0", two, "node-1" }, result);
        Assert.Equal("bang", @event!.Type);
        Assert.False(@event.Bubbles);
        Assert.False(@event.Cancelable);
        Assert.Null(((DomCustomEvent)@event).Detail);
    }

    // it("selection.dispatch(type, params) dispatches a custom event with the specified constant parameters")
    [Fact]
    public void DispatchTypeParams_DispatchesACustomEventWithTheSpecifiedConstantParameters()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        DomEvent? @event = null;
        var result = new List<object?>();
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection = D3.SelectAll([one, two]).Datum((d, i) => $"node-{i}").On("bang", (node, e, d) => { @event = e; result.Add(node); result.Add(d); });
        Assert.Same(selection, selection.Dispatch("bang", new DomCustomEventInit { Bubbles = true, Cancelable = true, Detail = "loud" }));
        Assert.Equal(new object?[] { one, "node-0", two, "node-1" }, result);
        Assert.Equal("bang", @event!.Type);
        Assert.True(@event.Bubbles);
        Assert.True(@event.Cancelable);
        Assert.Equal("loud", ((DomCustomEvent)@event).Detail);
    }

    // it("selection.dispatch(type, function) dispatches a custom event with the specified parameter function")
    [Fact]
    public void DispatchTypeFunction_DispatchesACustomEventWithTheSpecifiedParameterFunction()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var result = new List<object?>();
        var events = new List<DomEvent>();
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection = D3.SelectAll([one, two]).Datum((d, i) => $"node-{i}").On("bang", (node, e, d) => { events.Add(e); result.Add(node); result.Add(d); });
        Assert.Same(selection, selection.Dispatch("bang", (d, i) => new DomCustomEventInit { Bubbles = true, Cancelable = true, Detail = "loud-" + i }));
        Assert.Equal(new object?[] { one, "node-0", two, "node-1" }, result);
        Assert.Equal("bang", events[0].Type);
        Assert.True(events[0].Bubbles);
        Assert.True(events[0].Cancelable);
        Assert.Equal("loud-0", ((DomCustomEvent)events[0]).Detail);
        Assert.Equal("bang", events[1].Type);
        Assert.True(events[1].Bubbles);
        Assert.True(events[1].Cancelable);
        Assert.Equal("loud-1", ((DomCustomEvent)events[1]).Detail);
    }

    // it("selection.dispatch(type) skips missing elements")
    [Fact]
    public void DispatchType_SkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        DomEvent? @event = null;
        var result = new List<object?>();
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var selection = D3.SelectAll([null, one, null, two]).Datum((d, i) => $"node-{i}").On("bang", (node, e, d) => { @event = e; result.Add(node); result.Add(d); });
        Assert.Same(selection, selection.Dispatch("bang"));
        Assert.Equal(new object?[] { one, "node-1", two, "node-3" }, result);
        Assert.Equal("bang", @event!.Type);
        Assert.Null(((DomCustomEvent)@event).Detail);
    }
}
