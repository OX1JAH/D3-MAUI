// Extra tests (no JS file): exact ZoomTransform arithmetic, rescaleX/Y, defaultConstrain and defaultWheelDelta
// against node d3@7.9.2 (data/zoom-unit.json, written by data/gen-zoom-logs.mjs), plus checks of the C# API surface.
using System.Text.Json;

namespace D3Net.Tests;

public class ZoomExtraTest : SelectionJsdomTest
{
    private static readonly Lazy<JsonElement> Unit = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Zoom", "data", "zoom-unit.json"))).RootElement);

    private static double N(JsonElement e) => Js.ToNumber(e.GetString());
    private static double[] Ns(JsonElement e) => e.EnumerateArray().Select(N).ToArray();
    private static string S(double v) => Js.IsNegativeZero(v) ? "-0" : Js.NumberToString(v);
    private static string[] Ss(IEnumerable<double> v) => v.Select(Js.NumberToString).ToArray();
    private static string[] Strs(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()!).ToArray();
    private static string[] TDesc(ZoomTransform t) => [S(t.K), S(t.X), S(t.Y)];
    private static ZoomTransform T(JsonElement e) { var a = Ns(e); return new ZoomTransform(a[0], a[1], a[2]); }

    /// <summary>A minimal d3.scaleLinear (two-element domain and range, no clamp) implementing <see cref="IZoomScale{TScale}"/>.</summary>
    private sealed class LinearScale(double[] domain, double[] range) : IZoomScale<LinearScale>
    {
        public double[] DomainValues { get; private set; } = domain;
        public double[] RangeValues { get; } = range;

        public LinearScale Copy() => new([.. DomainValues], [.. RangeValues]);

        public IReadOnlyList<double> Range() => RangeValues;

        // d3-scale continuous.js: invert = piecewise(range, domain, interpolateNumber) = bimap(range, domain).
        public object? Invert(double value)
        {
            double d0 = RangeValues[0], d1 = RangeValues[1], r0 = DomainValues[0], r1 = DomainValues[1];
            Func<double, double> n, i;
            if (d1 < d0) { n = Normalize(d1, d0); i = InterpolateNumber(r1, r0); }
            else { n = Normalize(d0, d1); i = InterpolateNumber(r0, r1); }
            return i(n(value));
        }

        public LinearScale Domain(IEnumerable<object?> domain)
        {
            DomainValues = domain.Select(d => Js.ToNumber(d)).ToArray();
            return this;
        }

        private static Func<double, double> Normalize(double a, double b)
        {
            b -= a;
            return Js.Truthy(b) ? x => (x - a) / b : _ => double.IsNaN(b) ? double.NaN : 0.5;
        }

        private static Func<double, double> InterpolateNumber(double a, double b) => t => a * (1 - t) + b * t;
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void TransformMethodsMatchJs()
    {
        int n = 0;
        foreach (var c in Unit.Value.GetProperty("transforms").EnumerateArray())
        {
            var t = T(c.GetProperty("t"));
            double a = N(c.GetProperty("a")), b = N(c.GetProperty("b"));
            Assert.Equal(Strs(c.GetProperty("scale")), TDesc(t.Scale(a)));
            Assert.Equal(Strs(c.GetProperty("translate")), TDesc(t.Translate(a, b)));
            Assert.Equal(Strs(c.GetProperty("apply")), Ss(t.Apply([a, b])));
            Assert.Equal(c.GetProperty("applyX").GetString(), Js.NumberToString(t.ApplyX(a)));
            Assert.Equal(c.GetProperty("applyY").GetString(), Js.NumberToString(t.ApplyY(b)));
            Assert.Equal(Strs(c.GetProperty("invert")), Ss(t.Invert([a, b])));
            Assert.Equal(c.GetProperty("invertX").GetString(), Js.NumberToString(t.InvertX(a)));
            Assert.Equal(c.GetProperty("invertY").GetString(), Js.NumberToString(t.InvertY(b)));
            Assert.Equal(c.GetProperty("toString").GetString(), t.ToString());
            var scale = new LinearScale(Ns(c.GetProperty("sdomain")), Ns(c.GetProperty("srange")));
            Assert.Equal(Strs(c.GetProperty("rescaleX")), Ss(t.RescaleX(scale).DomainValues));
            Assert.Equal(Strs(c.GetProperty("rescaleY")), Ss(t.RescaleY(scale).DomainValues));
            Assert.Equal(Strs(c.GetProperty("sdomain")), scale.DomainValues.Select(S).ToArray()); // not modified
            n++;
        }
        Assert.Equal(60, n);
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void DefaultConstrainMatchesJs()
    {
        var constrain = D3.Zoom().Constrain();
        int n = 0;
        foreach (var c in Unit.Value.GetProperty("constrains").EnumerateArray())
        {
            double[][] e = c.GetProperty("e").EnumerateArray().Select(Ns).ToArray();
            double[][] te = c.GetProperty("te").EnumerateArray().Select(Ns).ToArray();
            Assert.Equal(Strs(c.GetProperty("r")), TDesc(constrain(T(c.GetProperty("t")), e, te)));
            n++;
        }
        Assert.Equal(80, n);
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void DefaultWheelDeltaMatchesJs()
    {
        var wheelDelta = D3.Zoom().WheelDelta();
        var div = document.CreateElement("div");
        int n = 0;
        foreach (var c in Unit.Value.GetProperty("wheels").EnumerateArray())
        {
            var e = new DomWheelEvent("wheel") { DeltaY = N(c.GetProperty("deltaY")), DeltaMode = c.GetProperty("deltaMode").GetInt32(), CtrlKey = c.GetProperty("ctrlKey").GetBoolean() };
            Assert.Equal(c.GetProperty("r").GetString(), Js.NumberToString(wheelDelta(div, e, null)));
            n++;
        }
        Assert.Equal(72, n);
        // JS: a non-wheel event has no deltaY (undefined → NaN)
        Assert.True(double.IsNaN(wheelDelta(div, new DomMouseEvent("wheel"), null)));
    }

    [Fact]
    public void ZoomTransformEqualityIsObjectIsPerComponent()
    {
        Assert.Equal(new ZoomTransform(double.NaN, 1, 2), new ZoomTransform(double.NaN, 1, 2));
        Assert.NotEqual(new ZoomTransform(1, 0, 0), new ZoomTransform(1, -0.0, 0));
        Assert.Same(D3.ZoomIdentity, D3.ZoomIdentity.Scale(1));
        Assert.Same(D3.ZoomIdentity, D3.ZoomIdentity.Translate(-0.0, 0));
        Assert.Equal("translate(1e-7,-1e+21) scale(NaN)", new ZoomTransform(double.NaN, 1e-7, -1e21).ToString());
    }

    [Fact]
    public void ZoomTransformOfNonNodesAndAncestors()
    {
        Assert.Same(D3.ZoomIdentity, D3.ZoomTransform(document.DefaultView!));
        Assert.Same(D3.ZoomIdentity, D3.ZoomTransform(new DomEventTarget()));
        var div = D3.Select(document.Body).Append("div");
        var span = div.Append("span");
        div.Call(D3.Zoom());
        Assert.Same(D3.ZoomIdentity, D3.ZoomTransform(span.Node()!));
        var t = new ZoomTransform(3, 1, 2);
        D3.Zoom().Transform(div, t);
        Assert.Same(t, D3.ZoomTransform(span.Node()!));
    }

    // expected values follow zoom.js's getters/setters (copies, coercions, defaults)
    [Fact]
    public void GettersAndSetters()
    {
        var z = D3.Zoom();
        Assert.Equal([0, double.PositiveInfinity], z.ScaleExtent());
        Assert.Equal(new double[][] { [double.NegativeInfinity, double.NegativeInfinity], [double.PositiveInfinity, double.PositiveInfinity] }, z.TranslateExtent());
        Assert.Equal(250, z.Duration());
        Assert.Equal(0, z.ClickDistance());
        Assert.Equal(10, z.TapDistance());
        Assert.Same(D3.InterpolateZoom, z.Interpolate());

        var se = new double[] { 1, 8 };
        Assert.Same(z, z.ScaleExtent(se));
        se[0] = 99;
        var got = z.ScaleExtent();
        Assert.Equal([1, 8], got);
        got[1] = 77;
        Assert.Equal([1, 8], z.ScaleExtent());

        double[][] te = [[0, 1], [2, 3]];
        Assert.Same(z, z.TranslateExtent(te));
        te[0][0] = 99;
        Assert.Equal(new double[][] { [0, 1], [2, 3] }, z.TranslateExtent());

        double[][] ex = [[1, 2], [3, 4]];
        z.Extent(ex);
        ex[1][1] = 99;
        Assert.Equal(new double[][] { [1, 2], [3, 4] }, z.Extent()(document.Body!, null, null, null));

        Assert.Equal(5, z.ClickDistance(5).ClickDistance());
        Assert.Equal(3, z.TapDistance(3).TapDistance());
        Assert.Equal(0, z.Duration(0).Duration());

        var rho = D3.InterpolateZoom.Rho(1);
        Assert.Same(rho, z.Interpolate(rho).Interpolate());
        Func<double[], double[], Func<double, double[]>> custom = (a, b) => t => b;
        Assert.Same(custom, z.Interpolate(custom).Interpolate());

        ZoomConstrain c = (t, e, te2) => t;
        Assert.Same(c, z.Constrain(c).Constrain());

        Assert.False(z.Filter(false).Filter()(document.Body!, new DomEvent("x"), null));
        Assert.True(z.Filter(true).Filter()(document.Body!, new DomEvent("x"), null));
        Assert.False(z.Filter((ZoomEventFn<bool>?)null).Filter()(document.Body!, new DomEvent("x"), null)); // constant(!!null)
        Assert.Equal(2, z.WheelDelta(2).WheelDelta()(document.Body!, new DomEvent("x"), null));
        Assert.False(z.Touchable(false).Touchable()(document.Body!, null, 0, []));
    }

    [Fact]
    public void DefaultFilter()
    {
        var f = D3.Zoom().Filter();
        var div = document.CreateElement("div");
        Assert.True(f(div, new DomMouseEvent("mousedown"), null));
        Assert.False(f(div, new DomMouseEvent("mousedown") { CtrlKey = true }, null));
        Assert.True(f(div, new DomWheelEvent("wheel") { CtrlKey = true }, null));
        Assert.False(f(div, new DomMouseEvent("mousedown") { Button = 2 }, null));
        Assert.False(f(div, new DomWheelEvent("wheel") { Button = 1 }, null));
        Assert.True(f(div, new DomCustomEvent("dblclick"), null));
        Assert.False(f(div, new DomTouchEvent("touchstart") { CtrlKey = true }, null));
    }

    [Fact]
    public void DefaultExtentForSvgAndHtml()
    {
        var extent = D3.Zoom().Extent();
        var body = D3.Select(document.Body);
        var div = body.Append("div").Style("width", "120px").Style("height", "80px").Node()!;
        Assert.Equal(new double[][] { [0, 0], [120, 80] }, extent(div, null, null, null));
        var svg = body.Append("svg").Attr("viewBox", "5 6 100 50");
        var g = svg.Append("g").Node()!;
        Assert.Equal(new double[][] { [5, 6], [105, 56] }, extent(g, null, null, null));
        Assert.Equal(new double[][] { [5, 6], [105, 56] }, extent(svg.Node()!, null, null, null));
        var svg2 = body.Append("svg").Attr("width", 300).Attr("height", 200);
        Assert.Equal(new double[][] { [0, 0], [300, 200] }, extent(svg2.Append("g").Node()!, null, null, null));
        var window = document.DefaultView!;
        var e = extent(window, null, null, null);
        Assert.True(double.IsNaN(e[1][0]) && double.IsNaN(e[1][1])); // JS: clientWidth is undefined
    }

    [Fact]
    public void ListenersKeepIdentityAndAllShapesWork()
    {
        var z = D3.Zoom();
        var div = D3.Select(document.Body).Append("div").Datum(7);
        div.Call(z);
        var log = new List<string>();
        ZoomListener full = (that, e, d) => log.Add($"full {e.Type} {d}");
        Action<ZoomEvent, object?> two = (e, d) => log.Add($"two {e.Type} {d}");
        Action<ZoomEvent> one = e => log.Add($"one {e.Type} {e.Transform}");
        Assert.Same(z, z.On("start", full).On("zoom", two).On("end", one));
        Assert.Same(full, z.On("start"));
        Assert.Same(two, z.On("zoom"));
        Assert.Same(one, z.On("end"));
        z.Transform(div, new ZoomTransform(2, 0, 0));
        Assert.Equal(["full start 7", "two zoom 7", "one end translate(0,0) scale(2)"], log);
        Assert.Throws<ArgumentException>(() => z.On("foo", full));
        z.On(".", (ZoomListener?)null);
    }

    [Fact]
    public void TransformValueShapes()
    {
        var z = D3.Zoom();
        var sel = D3.Select(document.Body).SelectAll("p").Data(new[] { 1.0, 2.0 }).Enter().Append("p");
        sel.Call(z);
        z.Transform(sel, (SelectionFn<ZoomTransform>)((node, d, i, nodes) => new ZoomTransform((double)d!, i, nodes.Count)));
        Assert.Equal(new object?[] { new ZoomTransform(1, 0, 2), new ZoomTransform(2, 1, 2) }, sel.Nodes().Select(n => n!.GetProperty("__zoom")));
        z.Transform(sel, (object)(Func<object?, int, ZoomTransform>)((d, i) => new ZoomTransform(i + 1, 0, 0)));
        Assert.Equal(new object?[] { new ZoomTransform(1, 0, 0), new ZoomTransform(2, 0, 0) }, sel.Nodes().Select(n => n!.GetProperty("__zoom")));
        z.ScaleTo(sel, (object)(Func<object?, double>)(d => (double)d! * 3), new List<double> { 0, 0 });
        Assert.Equal(new object?[] { new ZoomTransform(3, 0, 0), new ZoomTransform(6, 0, 0) }, sel.Nodes().Select(n => n!.GetProperty("__zoom")));
        z.TranslateBy(sel, 1, 2.5f); // int and float are numbers too
        Assert.Equal(new object?[] { new ZoomTransform(3, 3, 7.5), new ZoomTransform(6, 6, 15) }, sel.Nodes().Select(n => n!.GetProperty("__zoom")));
        z.TranslateBy(sel, null, 0); // JS undefined → NaN
        Assert.True(double.IsNaN(((ZoomTransform)sel.Node()!.GetProperty("__zoom")!).X));
        Assert.Throws<InvalidOperationException>(() => z.Transform(sel, (object?)null));
    }

    [Fact]
    public void ZoomEventUnwrapsToSourceEventForPointer()
    {
        var z = D3.Zoom();
        var div = D3.Select(document.Body).Append("div");
        div.Call(z);
        var source = new DomMouseEvent("dblclick") { ClientX = 3, ClientY = 4, PageX = 30, PageY = 40 };
        double[]? p = null;
        object? src = null;
        z.On("zoom", e => { p = D3.Pointer(e); src = e.SourceEvent; });
        z.Transform(div, D3.ZoomIdentity, null, source);
        Assert.Same(source, src);
        Assert.Equal([30, 40], p!); // no current target: page coordinates
        IHasSourceEvent ev = null!;
        z.On("zoom", e => ev = e);
        z.Transform(div, D3.ZoomIdentity);
        Assert.Null(ev.SourceEvent);
    }

    [Fact]
    public void DoubleTapReroutesToTypedDblclickListeners()
    {
        // touchended calls select(this).on("dblclick.zoom") with (event, d), whatever shape the listener has.
        var div = D3.Select(document.Body).Append("div").Datum("d0");
        var z = D3.Zoom().Touchable(true);
        div.Call(z);
        var log = new List<string>();
        div.On<DomTouchEvent, string>("dblclick.zoom", (e, d) => log.Add($"{e.Type} {d}"));
        var timers = new DragManualTimeoutHost();
        using var scope = DragTimeouts.Use(timers);
        DomTouchEvent Touch(string type, double id) => new(type, new DomEventInit { Bubbles = true, Cancelable = true })
        {
            View = document.DefaultView,
            ChangedTouches = new DomTouchList(new DomTouch { Identifier = id }),
            Touches = new DomTouchList(type == "touchstart" ? [new DomTouch { Identifier = id }] : []),
        };
        div.Node()!.DispatchEvent(Touch("touchstart", 1));
        div.Node()!.DispatchEvent(Touch("touchend", 1));
        div.Node()!.DispatchEvent(Touch("touchstart", 2));
        div.Node()!.DispatchEvent(Touch("touchend", 2));
        Assert.Equal(["touchend d0"], log);
        timers.Advance(1000);
        Assert.Equal(0, timers.Pending);
    }

    [Fact]
    public void MethodGroupsWorkWithSelectionCall()
    {
        var z = D3.Zoom();
        var div = D3.Select(document.Body).Append("div");
        div.Call(z);
        div.Call(z.Transform, new ZoomTransform(2, 1, 1));
        Assert.Equal(new ZoomTransform(2, 1, 1), div.Node()!.GetProperty("__zoom"));
        div.Call(z.Transform, new ZoomTransform(3, 0, 0), new double[] { 0, 0 }, new DomEvent("custom"));
        Assert.Equal(new ZoomTransform(3, 0, 0), div.Node()!.GetProperty("__zoom"));
        div.Call(z.Transform, (SelectionFn<ZoomTransform>)((n, d, i, g) => D3.ZoomIdentity));
        Assert.Same(D3.ZoomIdentity, div.Node()!.GetProperty("__zoom"));
    }

    [Fact]
    public void ApplyingKeepsAnExistingTransformAndRegistersListeners()
    {
        var div = D3.Select(document.Body).Append("div");
        var t = new ZoomTransform(4, 1, 1);
        div.Node()!.SetProperty("__zoom", t);
        var z = D3.Zoom();
        div.Call(z);
        Assert.Same(t, div.Node()!.GetProperty("__zoom"));
        Assert.NotNull(div.On("wheel.zoom"));
        Assert.NotNull(div.On("mousedown.zoom"));
        Assert.NotNull(div.On("dblclick.zoom"));
        Assert.Null(div.On("touchstart.zoom")); // not touchable by default (no maxTouchPoints, no ontouchstart)
        var div2 = D3.Select(document.Body).Append("div");
        div2.Call(D3.Zoom().Touchable(true));
        Assert.NotNull(div2.On("touchstart.zoom"));
        Assert.NotNull(div2.On("touchmove.zoom"));
        Assert.NotNull(div2.On("touchend.zoom"));
        Assert.NotNull(div2.On("touchcancel.zoom"));
        Assert.Equal("rgba(0,0,0,0)", ((DomElement)div2.Node()!).Style.GetPropertyValue("-webkit-tap-highlight-color").Replace(" ", ""));
    }
}

[Collection(D3TimerCollection.Name)]
public class ZoomExtraTransitionTest : TransitionJsdomTest
{
    // transition.call(zoom.transform, t): the zoom is interpolated and ends exactly on t (zoom.js: `if (t === 1) t = b`)
    [Fact]
    public void TransitionCallWithZoomTransform() => TransitionTestLoop.Run(() =>
    {
        var z = D3.Zoom();
        var div = D3.Select(document.Body).Append("div");
        div.Call(z);
        var types = new List<string>();
        z.On("start zoom end", e => types.Add(e.Type));
        var target = new ZoomTransform(2, 10, 20);
        div.Transition().Duration(100).Call(z.Transform, target);
        TransitionTestLoop.Host.Advance(1000);
        Assert.Same(target, div.Node()!.GetProperty("__zoom"));
        Assert.Equal("start", types[0]);
        Assert.Equal("end", types[^1]);
        Assert.True(types.Count > 3);
        Assert.Null(div.Node()!.GetProperty("__zooming"));
    });
}
