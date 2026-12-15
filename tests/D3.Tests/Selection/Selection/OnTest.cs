// Port of d3-selection/test/selection/on-test.js

namespace D3Net.Tests;

public class SelectionOnTest : SelectionJsdomTest
{
    /// <summary>JS <c>{addEventListener: (type, listener, capture) =&gt; { result = capture; }}</c>.</summary>
    private sealed class MockTarget : DomEventTarget
    {
        public DomEventListenerOptions? Result;

        public override void AddEventListener(string type, DomEventListener? listener, DomEventListenerOptions? options = null) => Result = options;
    }

    // it("selection.on(type, listener) registers a listeners for the specified event type on each selected element")
    [Fact]
    public void OnTypeListener_RegistersAListenersForTheSpecifiedEventTypeOnEachSelectedElement()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        int clicks = 0;
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([one, two]);
        Assert.Same(s, s.On("click", () => { ++clicks; }));
        s.Dispatch("click");
        Assert.Equal(2, clicks);
        s.Dispatch("tick");
        Assert.Equal(2, clicks);
    }

    // it("selection.on(type, listener) observes the specified name, if any")
    [Fact]
    public void OnTypeListener_ObservesTheSpecifiedNameIfAny()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        int foo = 0;
        int bar = 0;
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([one, two]).On("click.foo", () => { ++foo; }).On("click.bar", () => { ++bar; });
        s.Dispatch("click");
        Assert.Equal(2, foo);
        Assert.Equal(2, bar);
    }

    // it("selection.on(type, listener, capture) observes the specified capture flag, if any")
    [Fact]
    public void OnTypeListenerCapture_ObservesTheSpecifiedCaptureFlagIfAny()
    {
        var target = new MockTarget();
        var s = D3.Select(target);
        Assert.Same(s, s.On("click.foo", () => { }, true));
        Assert.NotNull(target.Result);
        Assert.True(target.Result!.IsBooleanForm); // JS: the bare boolean true is passed through
        Assert.True(target.Result.Capture);
    }

    // it("selection.on(type) returns the listener for the specified event type, if any")
    [Fact]
    public void OnType_ReturnsTheListenerForTheSpecifiedEventTypeIfAny()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        Action clicked = () => { };
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([one, two]).On("click", clicked);
        Assert.Same(clicked, s.On("click"));
    }

    // it("selection.on(type) observes the specified name, if any")
    [Fact]
    public void OnType_ObservesTheSpecifiedNameIfAny()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        Action clicked = () => { };
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([one, two]).On("click.foo", clicked);
        Assert.Null(s.On("click"));
        Assert.Same(clicked, s.On("click.foo"));
        Assert.Null(s.On("click.bar"));
        Assert.Null(s.On("tick.foo"));
        Assert.Null(s.On(".foo"));
    }

    // it("selection.on(type, null) removes the listener with the specified name, if any")
    [Fact]
    public void OnTypeNull_RemovesTheListenerWithTheSpecifiedNameIfAny()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        int clicks = 0;
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([one, two]).On("click", () => { ++clicks; });
        Assert.Same(s, s.On("click", null));
        Assert.Null(s.On("click"));
        s.Dispatch("click");
        Assert.Equal(0, clicks);
    }

    // it("selection.on(type, null) observes the specified name, if any")
    [Fact]
    public void OnTypeNull_ObservesTheSpecifiedNameIfAny()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        int foo = 0;
        int bar = 0;
        Action fooed = () => { ++foo; };
        Action barred = () => { ++bar; };
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([one, two]).On("click.foo", fooed).On("click.bar", barred);
        Assert.Same(s, s.On("click.foo", null));
        Assert.Null(s.On("click.foo"));
        Assert.Same(barred, s.On("click.bar"));
        s.Dispatch("click");
        Assert.Equal(0, foo);
        Assert.Equal(2, bar);
    }

    // it("selection.on(type, null, capture) ignores the specified capture flag, if any")
    [Fact]
    public void OnTypeNullCapture_IgnoresTheSpecifiedCaptureFlagIfAny()
    {
        int clicks = 0;
        Action clicked = () => { ++clicks; };
        var s = D3.Select(document).On("click.foo", clicked, true);
        s.Dispatch("click");
        Assert.Equal(1, clicks);
        s.On(".foo", null, false).Dispatch("click");
        Assert.Equal(1, clicks);
        Assert.Null(s.On("click.foo"));
    }

    // it("selection.on(name, null) removes all listeners with the specified name")
    [Fact]
    public void OnNameNull_RemovesAllListenersWithTheSpecifiedName()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        int clicks = 0;
        int loads = 0;
        Action clicked = () => { ++clicks; };
        Action loaded = () => { ++loads; };
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([one, two]).On("click.foo", clicked).On("load.foo", loaded);
        Assert.Same(clicked, s.On("click.foo"));
        Assert.Same(loaded, s.On("load.foo"));
        s.Dispatch("click");
        s.Dispatch("load");
        Assert.Equal(2, clicks);
        Assert.Equal(2, loads);
        Assert.Same(s, s.On(".foo", null));
        Assert.Null(s.On("click.foo"));
        Assert.Null(s.On("load.foo"));
        s.Dispatch("click");
        s.Dispatch("load");
        Assert.Equal(2, clicks);
        Assert.Equal(2, loads);
    }

    // it("selection.on(name, null) can remove a listener with capture")
    [Fact]
    public void OnNameNull_CanRemoveAListenerWithCapture()
    {
        int clicks = 0;
        Action clicked = () => { ++clicks; };
        var s = D3.Select(document).On("click.foo", clicked, true);
        s.Dispatch("click");
        Assert.Equal(1, clicks);
        s.On(".foo", null).Dispatch("click");
        Assert.Equal(1, clicks);
        Assert.Null(s.On("click.foo"));
    }

    // it("selection.on(name, listener) has no effect")
    [Fact]
    public void OnNameListener_HasNoEffect()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        int clicks = 0;
        Action clicked = () => { ++clicks; };
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([one, two]).On("click.foo", clicked);
        Assert.Same(s, s.On(".foo", () => throw new Exception()));
        Assert.Same(clicked, s.On("click.foo"));
        s.Dispatch("click");
        Assert.Equal(2, clicks);
    }

    // it("selection.on(type) skips missing elements")
    [Fact]
    public void OnType_SkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        Action clicked = () => { };
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        D3.SelectAll([one, two]).On("click.foo", clicked);
        Assert.Same(clicked, D3.SelectAll([null, two]).On("click.foo"));
    }

    // it("selection.on(type, listener) skips missing elements")
    [Fact]
    public void OnTypeListener_SkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        int clicks = 0;
        Action clicked = () => { ++clicks; };
        var two = document.QuerySelector("#two");
        var s = D3.SelectAll([null, two]).On("click.foo", clicked);
        s.Dispatch("click");
        Assert.Equal(1, clicks);
    }

    // it("selection.on(type, listener) passes the event and listener data")
    [Fact]
    public void OnTypeListener_PassesTheEventAndListenerData()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child id='three'></child><child id='four'></child></parent><parent id='two'><child id='five'></child></parent>";
        var one = document.QuerySelector("#one");
        var two = document.QuerySelector("#two");
        var three = document.QuerySelector("#three");
        var four = document.QuerySelector("#four");
        var five = document.QuerySelector("#five");
        var results = new List<(DomEventTarget, string, object?)>();

        var s = D3.SelectAll([one, two])
            .Datum((d, i) => "parent-" + i)
            .SelectAll("child")
            .Data((d, i) => new[] { 0, 1 }.Select(j => "child-" + i + "-" + j).ToArray())
            .On("foo", (node, e, d) => results.Add((node, e.Type, d)));

        Assert.Empty(results);
        s.Dispatch("foo");
        Assert.Equal(new (DomEventTarget, string, object?)[]
        {
            (three!, "foo", "child-0-0"),
            (four!, "foo", "child-0-1"),
            (five!, "foo", "child-1-0"),
        }, results);
    }

    // it("selection.on(type, listener) passes the current listener data")
    [Fact]
    public void OnTypeListener_PassesTheCurrentListenerData()
    {
        document.DocumentElement!.InnerHTML = "<parent id='one'><child id='three'></child><child id='four'></child></parent><parent id='two'><child id='five'></child></parent>";
        var results = new List<object?>();
        var s = D3.Select(document).On("foo", (node, e, d) => results.Add(d));
        s.Dispatch("foo");
        document.Datum = 42;
        s.Dispatch("foo");
        Assert.Equal(new object?[] { null, 42 }, results);
    }
}
