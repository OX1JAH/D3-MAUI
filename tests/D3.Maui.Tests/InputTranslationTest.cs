namespace D3Net.Maui.Tests;

public class InputTranslationTest
{
    private const string Markup = "<svg width='200' height='100'><rect id='bg' width='200' height='100' fill='white'/>" +
                                  "<circle id='c' cx='50' cy='50' r='10' fill='red'/><rect id='other' x='150' y='10' width='20' height='20'/></svg>";

    [Fact]
    public void MouseSequenceRaisesDomEventsWithClickAndDblclick()
    {
        using var h = new InputHarness(Markup);
        var log = new List<string>();
        foreach (var type in new[] { "pointerdown", "mousedown", "pointerup", "mouseup", "click", "dblclick", "mousemove", "mouseover", "mouseenter", "mouseout", "mouseleave" })
            h["c"].AddEventListener(type, e => log.Add(e.Type + (e is DomMouseEvent m ? $"@{m.ClientX},{m.ClientY}/{m.Detail}" : "")));
        h.Input.MouseMove(50, 50);
        h.Input.MouseDown(50, 50);
        h.Input.MouseUp(50, 50);
        h.Dispatcher.Advance(100);
        h.Input.MouseDown(51, 50);
        h.Input.MouseUp(51, 50);
        h.Input.MouseMove(150, 15);
        Assert.Equal([
            "mouseover@50,50/0", "mouseenter@50,50/0", "mousemove@50,50/0",
            "pointerdown@50,50/0", "mousedown@50,50/1", "pointerup@50,50/0", "mouseup@50,50/1", "click@50,50/1",
            "pointerdown@51,50/0", "mousedown@51,50/2", "pointerup@51,50/0", "mouseup@51,50/2", "click@51,50/2", "dblclick@51,50/2",
            "mouseout@150,15/0", "mouseleave@150,15/0"], log);
    }

    [Fact]
    public void EventsCarryViewModifiersAndButtons()
    {
        using var h = new InputHarness(Markup);
        DomMouseEvent? down = null;
        h["c"].AddEventListener("mousedown", e => down = (DomMouseEvent)e);
        var keys = new List<string>();
        h.Scene.Document.DefaultView!.AddEventListener("keydown", e => keys.Add(((DomKeyboardEvent)e).Key));
        h.Input.SetModifiers(KeyModifiers.Shift | KeyModifiers.Meta);
        h.Input.MouseDown(50, 50, 2);
        Assert.NotNull(down);
        Assert.Same(h.Scene.Document.DefaultView, down!.View);
        Assert.True(down.ShiftKey);
        Assert.True(down.MetaKey);
        Assert.False(down.CtrlKey);
        Assert.Equal(2, down.Button);
        Assert.Equal(2, down.Buttons);
        Assert.Equal(["Shift", "Meta"], keys);
    }

    [Fact]
    public void DragFollowsMouse()
    {
        using var h = new InputHarness(Markup);
        var log = new List<string>();
        h.Select("c").Call(D3.Drag().On("start drag end", (DragEvent e) => log.Add($"{e.Type} {e.X},{e.Y} {e.Dx},{e.Dy}")));
        h.Input.MouseDown(50, 50);
        h.Input.MouseMove(60, 55);
        h.Input.MouseMove(70, 65);
        h.Input.MouseUp(70, 65);
        Assert.Equal(["start 50,50 0,0", "drag 60,55 10,5", "drag 70,65 10,10", "end 70,65 0,0"], log);
    }

    [Fact]
    public void DragWithTouchesWhenTouchIsSupported()
    {
        using var h = new InputHarness(Markup, maxTouchPoints: 5);
        var log = new List<string>();
        h.Select("c").Call(D3.Drag().On("start drag end", (DragEvent e) => log.Add($"{e.Type} {e.Identifier} {e.X},{e.Y}")));
        h.Input.TouchStart(7, 50, 50);
        h.Input.TouchMove(7, 55, 52);
        h.Input.TouchEnd(7, 55, 52);
        Assert.Equal(["start 7 50,50", "drag 7 55,52", "end 7 55,52"], log);
        Assert.Equal(0, h.Input.ActiveTouchCount);
    }

    [Fact]
    public void TouchEventsCarryTouchLists()
    {
        using var h = new InputHarness(Markup, maxTouchPoints: 5);
        DomTouchEvent? last = null;
        h.Scene.Root.AddEventListener("touchstart", e => last = (DomTouchEvent)e);
        h.Input.TouchStart(1, 50, 50);
        h.Input.TouchStart(2, 160, 20);
        Assert.NotNull(last);
        Assert.Equal(2, last!.Touches.Length);
        Assert.Single(last.ChangedTouches);
        Assert.Equal(2, last.ChangedTouches[0].Identifier);
        Assert.Same(h["other"], last.ChangedTouches[0].Target);
        Assert.Single(last.TargetTouches);
        h.Input.CancelAllTouches();
        Assert.Equal(0, h.Input.ActiveTouchCount);
    }

    [Fact]
    public void WheelZoomsAroundThePointer()
    {
        using var h = new InputHarness(Markup);
        ZoomTransform? t = null;
        var types = new List<string>();
        D3.Select(h.Scene.Root).Call(D3.Zoom().On("start zoom end", (ZoomEvent e) => { t = e.Transform; types.Add(e.Type); }));
        var defaultPrevented = h.Input.Wheel(100, 50, 0, -100, 0); // methods return "default prevented"
        Assert.True(defaultPrevented);
        Assert.NotNull(t);
        double k = Math.Pow(2, 100 * 0.002);
        Assert.Equal(k, t!.K, 6);
        Assert.Equal(100 - 100 * k, t.X, 6);
        Assert.Equal(50 - 50 * k, t.Y, 6);
        h.Dispatcher.Advance(200);
        Assert.Equal(["start", "zoom", "end"], types);
    }

    [Fact]
    public void PinchIsCtrlWheelAndMatchesTheScale()
    {
        using var h = new InputHarness(Markup);
        ZoomTransform? t = null;
        D3.Select(h.Scene.Root).Call(D3.Zoom().On("zoom", (ZoomEvent e) => t = e.Transform));
        h.Input.Pinch(100, 50, 1.5);
        Assert.NotNull(t);
        Assert.Equal(1.5, t!.K, 6);
        Assert.Equal(100 - 100 * 1.5, t.X, 6);
    }

    [Fact]
    public void TwoFingerTouchPinchZooms()
    {
        using var h = new InputHarness(Markup, maxTouchPoints: 5);
        ZoomTransform? t = null;
        D3.Select(h.Scene.Root).Call(D3.Zoom().On("zoom", (ZoomEvent e) => t = e.Transform));
        h.Input.TouchStart(1, 80, 50);
        h.Input.TouchStart(2, 120, 50);
        h.Input.TouchMove([(1, 60, 50), (2, 140, 50)]);
        Assert.NotNull(t);
        Assert.Equal(2, t!.K, 6);
        Assert.Equal(100 - 100 * 2, t.X, 6);
        h.Input.TouchEnd(1, 60, 50);
        h.Input.TouchEnd(2, 140, 50);
    }

    [Fact]
    public void MouseDragPansZoom()
    {
        using var h = new InputHarness(Markup);
        ZoomTransform? t = null;
        D3.Select(h.Scene.Root).Call(D3.Zoom().On("zoom", (ZoomEvent e) => t = e.Transform));
        h.Input.MouseDown(100, 50);
        h.Input.MouseMove(130, 40);
        h.Input.MouseUp(130, 40);
        Assert.Equal((1, 30, -10), (t!.K, t.X, t.Y));
    }

    [Fact]
    public void BrushXSelectsARange()
    {
        using var h = new InputHarness("<svg width='200' height='100'><g id='brush'/></svg>");
        double[]? selection = null;
        var types = new List<string>();
        var brush = D3.BrushX().Extent([[0, 0], [200, 100]]).On("start brush end", (BrushEvent<double[]> e) => { types.Add(e.Type); selection = e.Selection; });
        h.Select("brush").Call(brush);
        h.Scene.Layout();
        h.Input.MouseDown(40, 50);
        h.Input.MouseMove(90, 50);
        h.Input.MouseMove(120, 50);
        h.Input.MouseUp(120, 50);
        Assert.Equal("start", types[0]);
        Assert.Equal("end", types[^1]);
        Assert.Contains("brush", types);
        Assert.Equal([40.0, 120], selection!);
        Assert.Equal([40.0, 120], D3.BrushSelection<double[]>(h["brush"])!);
        // The brush overlay and selection rects are painted.
        var painted = h.Scene.Paint().Calls;
        Assert.Contains(painted, c => c.Op == "FillPath" && Math.Abs(c.Path!.Bounds.Width - 80) < 0.01);
    }

    [Fact]
    public void PreventDefaultIsReported()
    {
        using var h = new InputHarness(Markup);
        h["c"].AddEventListener("mousedown", e => e.PreventDefault());
        Assert.True(h.Input.MouseDown(50, 50));
        h.Input.MouseUp(50, 50);
        Assert.False(h.Input.MouseDown(150, 80));
    }
}
