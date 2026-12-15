// Extra tests (no JS file): the accessor API, defaults and the C#-specific shapes (subjects, listeners, timeouts).
// Values marked "expected value from node d3@7.9.2" were checked with d3-drag 3.0.1 in node (.work/Drag/probe2.mjs).
namespace D3Net.Tests;

public class DragExtraTest : SelectionJsdomTest
{
    private static readonly DomEventInit Init = new() { Bubbles = true, Cancelable = true };

    private sealed class FieldNode
    {
        public double X = 3;
        public double Y = 4;
    }

    private sealed class LowerCaseNode
    {
        public string x { get; set; } = "12";
        public int y { get; set; } = 5;
    }

    // ForceNode's shape (d3-force): public double X/Y properties, no IDragSubject.
    private sealed class ForceLikeNode
    {
        public int Index { get; set; }
        public double X { get; set; } = 40;
        public double Y { get; set; } = 30;
        public double? Fx { get; set; }
        public double? Fy { get; set; }
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ClickDistanceGetterSetter()
    {
        var drag = D3.Drag();
        Assert.Equal(0, drag.ClickDistance());
        Assert.Same(drag, drag.ClickDistance(-2));
        Assert.Equal(2, drag.ClickDistance());
        Assert.True(double.IsNaN(drag.ClickDistance(double.NaN).ClickDistance()));
    }

    // expected value from node d3@7.9.2: filter(null)/touchable(null) are constant false, container(null)/subject(null) constant null
    [Fact]
    public void NullAccessorsAreConstants()
    {
        var drag = D3.Drag();
        var node = document.Body!;
        var evt = new DomMouseEvent("mousedown");
        Assert.False(drag.Filter((DragAccessor<bool>?)null).Filter()(node, evt, null));
        Assert.False(drag.Touchable((SelectionFn<bool>?)null).Touchable()(node, null, 0, [node]));
        Assert.Null(drag.Container((DomEventTarget?)null).Container()(node, evt, null));
        Assert.Null(drag.Subject((object?)null).Subject()(node, null!, null));
        Assert.True(drag.Filter(true).Filter()(node, evt, null));
        Assert.False(drag.Touchable(false).Touchable()(node, null, 0, [node]));
    }

    [Fact]
    public void DefaultFilterIgnoresCtrlAndSecondaryButtons()
    {
        var filter = D3.Drag().Filter();
        var node = document.Body!;
        Assert.True(filter(node, new DomMouseEvent("mousedown"), null));
        Assert.False(filter(node, new DomMouseEvent("mousedown") { CtrlKey = true }, null));
        Assert.False(filter(node, new DomMouseEvent("mousedown") { Button = 1 }, null));
        Assert.False(filter(node, new DomPointerEvent("mousedown") { Button = 2 }, null));
        Assert.True(filter(node, new DomTouchEvent("touchstart"), null));
        Assert.False(filter(node, new DomTouchEvent("touchstart") { CtrlKey = true }, null));
        Assert.True(filter(node, new DomEvent("custom"), null));
    }

    [Fact]
    public void DefaultContainerIsTheParentNode()
    {
        var parent = document.Body!.AppendChild(document.CreateElement("div"));
        var child = parent.AppendChild(document.CreateElement("span"));
        Assert.Same(parent, D3.Drag().Container()(child, new DomMouseEvent("mousedown"), null));
        Assert.Null(D3.Drag().Container()(document.DefaultView!, new DomMouseEvent("mousedown"), null));
    }

    [Fact]
    public void ContainerOverloads()
    {
        var drag = D3.Drag();
        var body = document.Body!;
        Assert.Same(drag, drag.Container(body));
        Assert.Same(body, drag.Container()(document.CreateElement("p"), new DomEvent("x"), null));
        drag.Container((DomEvent e, object? d) => d as DomEventTarget);
        Assert.Same(body, drag.Container()(body, new DomEvent("x"), body));
    }

    [Fact]
    public void SubjectOverloadsTreatDelegatesAsFunctions()
    {
        var drag = D3.Drag();
        var body = document.Body!;
        // a typed lambda has a natural type and binds to Subject(object?): still used as a function, as in JS
        Func<DragEvent, object?, object?> f = (e, d) => "fn";
        Assert.Equal("fn", drag.Subject(f).Subject()(body, null!, null));
        Assert.Equal("fn", drag.Subject((object)f).Subject()(body, null!, null));
        Assert.Equal("one", drag.Subject((DragEvent e) => "one").Subject()(body, null!, null));
        Assert.Equal("acc", drag.Subject((that, e, d) => "acc").Subject()(body, null!, null));
        var constant = new DragSubject(1, 2);
        Assert.Same(constant, drag.Subject(constant).Subject()(body, null!, null));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void OnGetterSetterAndErrors()
    {
        var drag = D3.Drag();
        DragListener f = (that, e, d) => { };
        Action<DragEvent> g = e => { };
        Assert.Same(drag, drag.On("start.x", f));
        Assert.Same(f, drag.On("start.x"));
        Assert.Null(drag.On("start.y"));
        Assert.Same(drag, drag.On("drag", g));
        Assert.Same(g, drag.On("drag"));
        Assert.Null(drag.On("start.x", (DragListener?)null).On("start.x"));
        var error = Assert.Throws<ArgumentException>(() => drag.On("foo", f));
        Assert.Equal("unknown type: foo", error.Message);
    }

    [Fact]
    public void ListenersReceiveThisEventAndDatumInEveryShape()
    {
        var div = (DomElement)document.Body!.AppendChild(document.CreateElement("div"));
        div.Datum = new DragSubject(1, 2);
        var calls = new List<string>();
        var drag = D3.Drag()
            .On("start.a", (that, e, d) => calls.Add($"a {((DomElement)that).LocalName} {e.Type} {d == div.Datum}"))
            .On("start.b", (DragEvent e, object? d) => calls.Add($"b {e.Type} {d == div.Datum}"))
            .On("start.c", (DragEvent e) => calls.Add($"c {e.Type}"));
        D3.Select(div).Call(drag);
        div.DispatchEvent(new DomMouseEvent("mousedown", Init) { View = document.DefaultView });
        Assert.Equal(["a div start True", "b start True", "c start"], calls);
    }

    [Fact]
    public void TouchableElementsGetTouchListenersAndStyles()
    {
        var a = (DomElement)document.Body!.AppendChild(document.CreateElement("div"));
        var b = (DomElement)document.Body!.AppendChild(document.CreateElement("div"));
        D3.SelectAll([a, b]).Call(D3.Drag().Touchable((node, d, i, nodes) => i == 0));
        Assert.Equal("none", a.Style.GetPropertyValue("touch-action"));
        Assert.Equal("rgba(0,0,0,0)", a.Style.GetPropertyValue("-webkit-tap-highlight-color"));
        Assert.True(a.HasEventListener("touchstart") && a.HasEventListener("touchmove") && a.HasEventListener("touchend") && a.HasEventListener("touchcancel"));
        Assert.True(a.HasEventListener("mousedown") && b.HasEventListener("mousedown"));
        Assert.False(b.HasEventListener("touchstart"));
        Assert.Null(b.GetAttribute("style"));
        // the selection's listener registry, as d3-selection keeps it
        Assert.Equal(["mousedown.drag", "touchstart.drag", "touchmove.drag", "touchend.drag", "touchcancel.drag"],
            ((List<SelectionOnEntry>)a.GetProperty("__on")!).Select(o => o.Type + "." + o.Name));
        Assert.False(((List<SelectionOnEntry>)a.GetProperty("__on")!)[2].Options!.Passive);
    }

    [Fact]
    public void DefaultTouchableUsesTheWindowNavigatorAndOntouchstart()
    {
        var a = document.Body!.AppendChild(document.CreateElement("div"));
        var touchable = D3.Drag().Touchable();
        Assert.False(touchable(a, null, 0, [a]));
        document.DefaultView!.TouchEventsSupported = true;
        Assert.True(touchable(a, null, 0, [a]));
        document.DefaultView!.TouchEventsSupported = false;
        document.DefaultView!.Navigator.MaxTouchPoints = 5;
        Assert.True(touchable(a, null, 0, [a]));
    }

    [Fact]
    public void SubjectsAreReadByDuckTyping()
    {
        var timers = new DragManualTimeoutHost();
        using var scope = DragTimeouts.Use(timers);
        var window = document.DefaultView!;
        var div = (DomElement)document.Body!.AppendChild(document.CreateElement("div"));
        var bag = new DomEventTarget();
        bag.SetProperty("x", 7.0);
        bag.SetProperty("y", "8");
        object[] subjects =
        [
            new FieldNode(), new LowerCaseNode(), new ForceLikeNode(), bag,
            new Dictionary<string, object?> { ["x"] = 1.5, ["y"] = null }, "no x/y here",
        ];
        var results = new List<string>();
        foreach (var subject in subjects)
        {
            var drag = D3.Drag().Container((DomEventTarget?)null).Subject(subject)
                .On("start", (DragEvent e) => results.Add(Js.NumberToString(e.X) + "," + Js.NumberToString(e.Y)));
            D3.Select(div).Call(drag);
            div.DispatchEvent(new DomMouseEvent("mousedown", Init) { View = window, ClientX = 100, ClientY = 100 });
            window.DispatchEvent(new DomMouseEvent("mouseup", Init) { View = window, ClientX = 100, ClientY = 100 });
        }
        // x = p + (s.x - p || 0): the subject's position, or the pointer's (100) when s.x is missing (JS undefined)
        Assert.Equal(["3,4", "12,5", "40,30", "7,8", "1.5,100", "100,100"], results);
    }

    [Fact]
    public void DragEventIsASourceEventWrapper()
    {
        var window = document.DefaultView!;
        var div = (DomElement)document.Body!.AppendChild(document.CreateElement("div"));
        DragEvent? start = null;
        D3.Select(div).Call(D3.Drag().On("start", (DragEvent e) => start = e));
        var mousedown = new DomMouseEvent("mousedown", Init) { View = window, ClientX = 5, ClientY = 6 };
        div.DispatchEvent(mousedown);
        Assert.NotNull(start);
        Assert.Same(mousedown, start.SourceEvent);
        Assert.Same(mousedown, ((IHasSourceEvent)start).SourceEvent);
        Assert.Equal("mouse", start.Identifier);
        Assert.Equal([5.0, 6.0], D3.Pointer(start, null));
        // the default subject (no datum) is a DragSubject at the pointer
        var s = Assert.IsType<DragSubject>(start.Subject);
        Assert.Equal((5.0, 6.0), (s.X, s.Y));
    }

    [Fact]
    public void PointerEventsCanDriveTheMouseGesture()
    {
        // A MAUI layer may dispatch DomPointerEvents with the mouse event types (DomPointerEvent : DomMouseEvent).
        var timers = new DragManualTimeoutHost();
        using var scope = DragTimeouts.Use(timers);
        var window = document.DefaultView!;
        var div = (DomElement)document.Body!.AppendChild(document.CreateElement("div"));
        var log = new List<string>();
        D3.Select(div).Call(D3.Drag().Container((DomEventTarget?)null)
            .On("start drag end", (DragEvent e) => log.Add($"{e.Type} {Js.NumberToString(e.X)},{Js.NumberToString(e.Y)}")));
        div.DispatchEvent(new DomPointerEvent("mousedown", Init) { View = window, ClientX = 1, ClientY = 2, PointerType = "touch" });
        div.DispatchEvent(new DomPointerEvent("mousemove", Init) { View = window, ClientX = 4, ClientY = 6, PointerType = "touch" });
        div.DispatchEvent(new DomPointerEvent("mouseup", Init) { View = window, ClientX = 4, ClientY = 6, PointerType = "touch" });
        Assert.Equal(["start 1,2", "drag 4,6", "end 4,6"], log);
        Assert.Equal(1, timers.Pending); // the click-suppression timeout
        timers.Advance(0);
        Assert.Null(window.GetProperty("__on"));
    }

    [Fact]
    public void DragDisableRequiresAView()
    {
        Assert.Throws<ArgumentNullException>(() => D3.DragDisable(null!));
        Assert.Throws<ArgumentNullException>(() => D3.DragEnable(null!));
    }

    [Fact]
    public void DragDisableUsesSelectstartWhenTheRootSupportsIt()
    {
        // The C# element tree, like browsers (and unlike jsdom), has onselectstart on elements.
        var window = document.DefaultView!;
        var root = document.DocumentElement!;
        Assert.True(root.HasProperty("onselectstart"));
        D3.DragDisable(window);
        Assert.Equal(["dragstart.drag", "selectstart.drag"], ((List<SelectionOnEntry>)window.GetProperty("__on")!).Select(o => o.Type + "." + o.Name));
        Assert.Null(root.GetAttribute("style"));
        var e = new DomEvent("selectstart", Init);
        root.DispatchEvent(e);
        Assert.True(e.DefaultPrevented);
        D3.DragEnable(window);
        Assert.Null(window.GetProperty("__on"));
    }

    [Fact]
    public void DragTimeoutsScopes()
    {
        var outer = new DragManualTimeoutHost();
        var inner = new DragManualTimeoutHost();
        Assert.Same(DragTimeouts.Default, DragTimeouts.Current);
        using (DragTimeouts.Use(outer))
        {
            Assert.Same(outer, DragTimeouts.Current);
            using (DragTimeouts.Use(inner)) Assert.Same(inner, DragTimeouts.Current);
            Assert.Same(outer, DragTimeouts.Current);
        }
        Assert.Same(DragTimeouts.Default, DragTimeouts.Current);
        Assert.Throws<ArgumentNullException>(() => DragTimeouts.Default = null!);
    }

    [Fact]
    public void DelegateTimeoutHostForwards()
    {
        var calls = new List<string>();
        var host = new DelegateTimeoutHost((cb, ms) => { calls.Add("set " + ms); cb(); return "h"; }, h => calls.Add("clear " + h));
        var handle = host.SetTimeout(() => calls.Add("run"), 500);
        host.ClearTimeout(handle);
        Assert.Equal(["set 500", "run", "clear h"], calls);
    }

    [Fact]
    public async Task SystemTimeoutHostRunsAndCancels()
    {
        var host = SystemTimeoutHost.Instance;
        var fired = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        bool cancelledRan = false;
        var cancelled = host.SetTimeout(() => cancelledRan = true, 1);
        host.ClearTimeout(cancelled);
        host.SetTimeout(() => fired.SetResult(), 5);
        await fired.Task.WaitAsync(TimeSpan.FromSeconds(10));
        await Task.Delay(20);
        Assert.False(cancelledRan);
    }
}
