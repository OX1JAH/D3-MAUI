// Extra tests (no JS file): the C#-specific surface of the brush (typed selections, overloads, accessors) and a few
// JS behaviours checked directly. Values marked "expected value from node" come from d3@7.9.2 + jsdom 21
// (.work/Brush/probe.mjs); the gesture behaviour itself is covered by ExtraBrushScenarioTest.
namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class BrushExtraTest : SelectionJsdomTest
{
    private DomElement Svg(string inner = "<g id=\"g\"></g>")
    {
        document.Body!.InnerHTML = "<svg id=\"s\" width=\"400\" height=\"300\">" + inner + "</svg>";
        return (DomElement)document.QuerySelector("#g")!;
    }

    // expected value from node d3@7.9.2: 6 true undefined 7 false
    [Fact]
    public void AccessorsHaveJsDefaultsAndChain()
    {
        var b = D3.BrushX();
        Assert.Equal(6, b.HandleSize());
        Assert.True(b.KeyModifiers());
        Assert.Null(b.On("start"));
        Assert.Same(b, b.HandleSize(7));
        Assert.Equal(7, b.HandleSize());
        Assert.Same(b, b.KeyModifiers(false));
        Assert.False(b.KeyModifiers());
    }

    // expected value from node d3@7.9.2: brush.extent([[1, 2], [3, 4]]).extent() returns a copy, the same array each call
    [Fact]
    public void ConstantExtentIsACopyReturnedEachTime()
    {
        double[][] input = [[1, 2], [3, 4]];
        var b = D3.Brush().Extent(input);
        var e = b.Extent()(document.Body!, null, 0, []);
        Assert.NotSame(input, e);
        Assert.Equal(input, e);
        Assert.Same(e, b.Extent()(document.Body!, null, 0, []));
    }

    // expected value from node d3@7.9.2 (number2 errors)
    [Fact]
    public void InvalidExtentThrowsJsMessage()
    {
        var b = D3.Brush();
        Assert.Equal("Cannot read properties of undefined (reading '0')", Assert.Throws<ArgumentException>(() => b.Extent([[0, 0]])).Message);
        Assert.Equal("Cannot read properties of undefined (reading '0')", Assert.Throws<ArgumentException>(() => b.Extent([])).Message);
        Assert.Equal("Cannot read properties of null (reading '0')", Assert.Throws<ArgumentException>(() => b.Extent((double[][]?)null)).Message);
        Assert.Equal("Cannot read properties of null (reading '0')", Assert.Throws<ArgumentException>(() => b.Extent([null!, [1, 2]])).Message);
    }

    // expected value from node d3@7.9.2: "Cannot read properties of undefined (reading 'baseVal')" for div,
    // div[viewBox] and a detached g
    [Fact]
    public void DefaultExtentNeedsAnSvgElement()
    {
        document.Body!.InnerHTML = "<div id=\"div\" viewBox=\"0 0 1 1\"></div><div id=\"div2\"></div>";
        var g = document.CreateElementNS(DomNamespaces.Svg, "g");
        foreach (var node in new DomEventTarget[] { document.QuerySelector("#div")!, document.QuerySelector("#div2")!, g })
        {
            var e = Assert.Throws<InvalidOperationException>(() => D3.Select(node).Call(D3.Brush()));
            Assert.Equal("Cannot read properties of undefined (reading 'baseVal')", e.Message);
            Assert.Null(BrushState.Of(node));
        }
    }

    [Fact]
    public void DefaultExtentUsesWidthHeightOrViewBox()
    {
        var g = Svg();
        D3.Select(g).Call(D3.Brush());
        Assert.Equal([[0.0, 0], [400, 300]], BrushState.Of(g)!.Extent);
        g.ParentElement!.SetAttribute("viewBox", "10 20 30 40");
        D3.Select(g).Call(D3.Brush());
        Assert.Equal([[10.0, 20], [40, 60]], BrushState.Of(g)!.Extent);
    }

    [Fact]
    public void BrushSelectionIsTypedPerDimension()
    {
        var g = Svg("<g id=\"g\"></g><g id=\"h\"></g>");
        var h = (DomElement)document.QuerySelector("#h")!;
        var x = D3.BrushX();
        var xy = D3.Brush();
        D3.Select(g).Call(x);
        D3.Select(h).Call(xy);
        Assert.Null(D3.BrushSelection(g));
        Assert.Null(D3.BrushSelection(document.Body!));

        x.Move(D3.Select(g), [10, 20]);
        xy.Move(D3.Select(h), [[1, 2], [3, 4]]);
        Assert.Equal([10.0, 20], D3.BrushSelection<double[]>(g)!);
        Assert.Equal([[1.0, 2], [3, 4]], D3.BrushSelection<double[][]>(h));
        Assert.Same(BrushState.Of(h)!.Selection, D3.BrushSelection(h)); // xy output is the state's own array, as in JS
        Assert.Throws<InvalidCastException>(() => D3.BrushSelection<double[][]>(g));

        x.Clear(D3.Select(g));
        xy.Move(D3.Select(h), (double[][]?)null);
        Assert.Null(D3.BrushSelection<double[]>(g));
        Assert.Null(D3.BrushSelection(h));
    }

    [Fact]
    public void MoveWithFunctionGetsThisDatumAndIndex()
    {
        var g = Svg("<g id=\"g\"></g><g id=\"h\"></g>");
        var groups = D3.SelectAll("#g, #h").Datum(5);
        var b = D3.BrushY();
        groups.Call(b);
        var seen = new List<string>();
        b.Move(groups, (node, d, i, nodes) => { seen.Add($"{((DomElement)node).Id} {d} {i} {nodes.Count}"); return [i, i + 10.0]; });
        Assert.Equal(["g 5 0 2", "h 5 1 2"], seen);
        Assert.Equal([1.0, 11], D3.BrushSelection<double[]>(document.QuerySelector("#h")!)!);
    }

    [Fact]
    public void ListenersKeepTheirIdentityAndReceiveTypedEvents()
    {
        var g = Svg();
        var b = D3.Brush();
        var events = new List<string>();
        Action<BrushEvent<double[][]>> listener = e => events.Add($"{e.Type} {e.Mode ?? "undefined"} {e.Selection![0][0]} {e.SourceEvent} {e.Target == b}");
        Assert.Same(b, b.On("start.a brush.a end.a", listener));
        Assert.Same(listener, b.On("brush.a"));
        D3.Select(g).Call(b);
        b.Move(D3.Select(g), [[1, 2], [3, 4]], "src");
        Assert.Equal(["start undefined 1 src True", "brush undefined 1 src True", "end undefined 1 src True"], events);
        b.On(".a", (BrushListener<double[][]>?)null);
        Assert.Null(b.On("start.a"));
    }

    [Fact]
    public void NullFilterAndTouchableAreConstantFalse()
    {
        var b = D3.BrushX().Filter((BrushFilter?)null).Touchable((SelectionFn<bool>?)null);
        Assert.False(b.Filter()(document.Body!, new DomEvent("mousedown"), null));
        Assert.False(b.Touchable()(document.Body!, null, 0, []));
    }

    [Fact]
    public void TouchableElementsGetTouchListenersAndStyles()
    {
        var g = Svg();
        D3.Select(g).Call(D3.BrushX().Touchable(true));
        Assert.Equal("touch-action: none; -webkit-tap-highlight-color: rgba(0,0,0,0);", g.GetAttribute("style"));
        Assert.NotNull(D3.Select(g).On("touchstart.brush"));
        Assert.NotNull(D3.Select(g).On("touchcancel.brush"));
    }

    // expected value from node d3@7.9.2 (scenario "touch-two-fingers-y"): __brush.selection = [[undefined, 30], [undefined, 200]]
    [Fact]
    public void UndefinedCoordinatesAreAReservedNaN()
    {
        var g = Svg();
        var b = D3.BrushY().Touchable(true);
        D3.Select(g).Call(b);
        double[]? seen = null;
        b.On("start", e => seen = e.Selection);
        var overlay = g.QuerySelector(".overlay")!;
        var touches = new DomTouchList(new DomTouch { Identifier = 1, ClientX = 60, ClientY = 200 }, new DomTouch { Identifier = 2, ClientX = 160, ClientY = 30 });
        overlay.DispatchEvent(new DomTouchEvent("touchstart", new DomEventInit { Bubbles = true }) { View = document.DefaultView, Touches = touches, ChangedTouches = touches });
        Assert.Equal([30.0, 200], seen!);
        var state = BrushState.Of(g)!.Selection!;
        Assert.True(double.IsNaN(state[0][0]) && BrushJs.IsUndefined(state[0][0]) && BrushJs.IsUndefined(state[1][0]));
        Assert.Equal(30, state[0][1]);
        Assert.Null(g.QuerySelector(".selection")!.GetAttribute("x")); // attr("x", undefined) removes the attribute
    }

    [Fact]
    public void PointerUnwrapsBrushEvents()
    {
        var g = Svg();
        document.Layout = new TranslateLayout();
        var b = D3.Brush();
        double[]? p = null;
        b.On("start", e => p = D3.Pointer(e, g));
        D3.Select(g).Call(b);
        g.QuerySelector(".overlay")!.DispatchEvent(new DomMouseEvent("mousedown", new DomEventInit { Bubbles = true }) { View = document.DefaultView, ClientX = 30, ClientY = 40 });
        Assert.Equal([20.0, 35], p!);
        Assert.Equal([[20.0, 35], [20, 35]], D3.BrushSelection<double[][]>(g));
    }

    private sealed class TranslateLayout : DomLayout
    {
        public override DomMatrix? GetScreenCTM(DomSvgElement element) => new(1, 0, 0, 1, 10, 5);
    }
}
