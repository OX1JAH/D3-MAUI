// Extra tests (no JS file): replays the gesture scenarios of data/scenarios.json against the C# element tree and
// compares the complete log with the log real d3-zoom 3.0.1 (d3@7.9.2) produced in jsdom 21 (data/zoom-logs.json,
// written by data/gen-zoom-logs.mjs: cd .work/jsref && node ../../tests/D3.Tests/Zoom/data/gen-zoom-logs.mjs).
// Every line of the expected logs comes from node. This file is the C# twin of the generator's run(): same document,
// geometry stubs, data, accessor wrappers, probes, virtual clock and log format.
using System.Text.Json;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class ZoomExtraScenarioTest
{
    private static readonly Lazy<Dictionary<string, JsonElement>> Scenarios = new(() =>
        Load("scenarios.json").EnumerateArray().ToDictionary(s => s.GetProperty("name").GetString()!));

    private static readonly Lazy<Dictionary<string, string[]>> Logs = new(() =>
        Load("zoom-logs.json").EnumerateArray().ToDictionary(
            s => s.GetProperty("name").GetString()!,
            s => s.GetProperty("log").EnumerateArray().Select(l => l.GetString()!).ToArray()));

    private static JsonElement Load(string file) =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Zoom", "data", file))).RootElement;

    public static TheoryData<string> Names()
    {
        var data = new TheoryData<string>();
        foreach (var name in Scenarios.Value.Keys) data.Add(name);
        return data;
    }

    // expected value from node d3@7.9.2 (d3-zoom 3.0.1) + jsdom 21
    [Theory]
    [MemberData(nameof(Names))]
    public void ScenarioMatchesJs(string name)
    {
        var expected = Logs.Value[name];
        var actual = ZoomScenario.Run(Scenarios.Value[name]);
        for (int i = 0; i < Math.Min(expected.Length, actual.Count); i++)
            Assert.True(expected[i] == actual[i], $"line {i}:\nexpected: {expected[i]}\nactual:   {actual[i]}");
        Assert.Equal(expected.Length, actual.Count);
    }

    [Fact]
    public void EveryScenarioHasALog()
    {
        Assert.Equal(Scenarios.Value.Keys.Order(), Logs.Value.Keys.Order());
        Assert.True(Scenarios.Value.Count >= 40);
    }
}

/// <summary>The C# twin of gen-zoom-logs.mjs's run(scenario).</summary>
internal static class ZoomScenario
{
    private const string Html = "<head></head><body><div id=\"box\"><div id=\"child\"></div></div><div id=\"outer\"><div id=\"inner\"><div id=\"leaf\"></div></div></div><div id=\"plain\"></div><svg id=\"svgv\" viewBox=\"10 20 300 150\"><g id=\"gv\"><rect id=\"rv\"></rect></g></svg><svg id=\"svgw\" width=\"320\" height=\"160\"><g id=\"gw\"></g></svg></body>";
    private static readonly string[] Ids = ["body", "box", "child", "outer", "inner", "leaf", "plain", "svgv", "gv", "rv", "svgw", "gw"];
    private static readonly string[] Types = ["wheel", "mousedown", "mousemove", "mouseup", "click", "dblclick", "touchstart", "touchmove", "touchend", "touchcancel", "dragstart"];

    // [left, top, clientLeft, clientTop, clientWidth, clientHeight]
    private static readonly Dictionary<string, double[]> Rects = new()
    {
        ["body"] = [8, 8, 0, 0, 0, 0],
        ["box"] = [100, 50, 2, 3, 400, 300],
        ["child"] = [120, 60, 0, 0, 50, 50],
        ["outer"] = [150, 400, 1, 1, 200, 100],
        ["inner"] = [160, 410, 0, 0, 50, 40],
        ["leaf"] = [165, 415, 0, 0, 10, 10],
    };

    private static readonly Dictionary<string, double[]> Ctms = new()
    {
        ["svgv"] = [1.5, 0, 0, 1.5, 20, 600],
        ["gv"] = [3, 0, 0, 3, 25, 610],
        ["rv"] = [3, 0, 0, 3, 25, 610],
        ["svgw"] = [1, 0, 0, 1, 700, 50],
        ["gw"] = [2, 0, 0, 2, 710, 60],
    };

    /// <summary>A datum object (JS <c>{name}</c>).</summary>
    private sealed class Item(string name)
    {
        public string Name { get; } = name;
    }

    /// <summary>The html element of jsdom, which (unlike browsers) has no <c>onselectstart</c> property.</summary>
    private sealed class JsdomRootElement(DomDocument doc, string? ns, string? prefix, string local) : DomElement(doc, ns, prefix, local)
    {
        public override bool HasProperty(string name) => name != "onselectstart" && base.HasProperty(name);
    }

    private sealed class StubLayout(Dictionary<DomElement, double[]> rects, Dictionary<DomElement, double[]> ctms) : DomLayout
    {
        private double[] R(DomElement e) => rects.TryGetValue(e, out var r) ? r : [0, 0, 0, 0, 0, 0];
        public override DomRect GetBoundingClientRect(DomElement element) => new(R(element)[0], R(element)[1], R(element)[4], R(element)[5]);
        public override double GetClientLeft(DomElement element) => R(element)[2];
        public override double GetClientTop(DomElement element) => R(element)[3];
        public override double GetClientWidth(DomElement element) => R(element)[4];
        public override double GetClientHeight(DomElement element) => R(element)[5];
        public override DomMatrix? GetScreenCTM(DomSvgElement element) =>
            ctms.TryGetValue(element, out var m) ? new DomMatrix(m[0], m[1], m[2], m[3], m[4], m[5]) : null;
    }

    private static string Str(double v) => Js.NumberToString(v);
    private static string Bool(bool v) => v ? "true" : "false";
    private static string TStr(ZoomTransform? t) => t == null ? "undefined" : $"{Str(t.K)},{Str(t.X)},{Str(t.Y)}";
    private static string PStr(IReadOnlyList<double>? p) => p == null ? "undefined" : "[" + string.Join(",", p.Select(Str)) + "]";
    private static string EStr(double[][] e) => "[" + string.Join(",", e.Select(PStr)) + "]";

    private static string Name(object? n) => n switch
    {
        null => "undefined",
        DomWindow => "window",
        DomElement e when e.Id.Length > 0 => e.Id,
        DomNode node => node.NodeName,
        _ => "?",
    };

    private static string DName(object? d) => d switch
    {
        null => "undefined",
        Item i => i.Name,
        _ => Js.ToJsString(d),
    };

    private static string SrcName(object? e) => e switch
    {
        null => "null",
        DomEvent de => de.Type,
        ZoomEvent ze => ze.Type,
        _ => "?",
    };

    private static string? OptString(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static bool? OptBool(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False ? v.GetBoolean() : null;

    private static double[] Doubles(JsonElement e) => e.EnumerateArray().Select(x => x.GetDouble()).ToArray();

    private static double[][] Doubles2(JsonElement e) => e.EnumerateArray().Select(Doubles).ToArray();

    public static List<string> Run(JsonElement sc)
    {
        var log = new List<string>();
        var document = new DomDocument();
        document.ElementFactory = (doc, ns, prefix, local) =>
            ns == DomNamespaces.Xhtml && local == "html" ? new JsdomRootElement(doc, ns, prefix, local) : null;
        var root = document.CreateElement("html");
        document.AppendChild(root);
        root.InnerHTML = Html;
        using var globalScope = DomDocument.UseGlobal(document);
        TransitionTestLoop.Run(() =>
        {
            var host = TransitionTestLoop.Host;
            using var timeoutScope = DragTimeouts.Use(new DelegateTimeoutHost(host.SetTimeout, host.ClearTimeout));
            Body(sc, document, root, host, log);
        });
        return log;
    }

    private static void Body(JsonElement sc, DomDocument document, DomElement root, ManualTimerHost host, List<string> log)
    {
        var window = document.DefaultView!;
        DomElement El(string id) => id == "body" ? document.Body! : document.GetElementById(id)!;

        string? touch = OptString(sc, "touch");
        if (touch == "navigator") window.Navigator.MaxTouchPoints = 2;
        if (touch == "element") foreach (var id in Ids) El(id).SetProperty("ontouchstart", null);

        // geometry stubs (same values as the generator)
        document.Layout = new StubLayout(
            Rects.ToDictionary(kv => El(kv.Key), kv => kv.Value),
            Ctms.ToDictionary(kv => El(kv.Key), kv => kv.Value));

        // data
        El("box").Datum = new Item("boxD");
        El("outer").Datum = new Item("outerD");
        El("svgv").Datum = new Item("svgD");

        SelectionFn<T> Fn<T>(string label, T value) => (that, d, i, nodes) =>
        {
            log.Add($"A {label} this={Name(that)} d={DName(d)} i={i} n={nodes.Count}");
            return value;
        };
        object? TVal(JsonElement v) => v.ValueKind == JsonValueKind.Object
            ? Fn("transform", Transform(v.GetProperty("fn")))
            : Transform(v);
        static ZoomTransform Transform(JsonElement v) { var a = Doubles(v); return new ZoomTransform(a[0], a[1], a[2]); }
        object? NVal(string label, JsonElement v) => v.ValueKind == JsonValueKind.Object ? Fn(label, v.GetProperty("fn").GetDouble()) : v.GetDouble();
        object? PVal(JsonElement step, string name)
        {
            if (!step.TryGetProperty(name, out var v) || v.ValueKind == JsonValueKind.Null) return null;
            return v.ValueKind == JsonValueKind.Array ? Doubles(v) : Fn("point", Doubles(v.GetProperty("fn")));
        }

        var zooms = new List<ZoomBehavior>();
        int k = 0;
        foreach (var cfg in sc.GetProperty("zooms").EnumerateArray())
        {
            int kk = k++;
            var zoom = D3.Zoom();
            zooms.Add(zoom);
            if (cfg.TryGetProperty("duration", out var du)) zoom.Duration(du.GetDouble());
            if (cfg.TryGetProperty("scaleExtent", out var se)) zoom.ScaleExtent(Doubles(se));
            if (cfg.TryGetProperty("translateExtent", out var te)) zoom.TranslateExtent(Doubles2(te));
            if (cfg.TryGetProperty("extent", out var ex)) zoom.Extent(Doubles2(ex));
            if (cfg.TryGetProperty("clickDistance", out var cd)) zoom.ClickDistance(cd.GetDouble());
            if (cfg.TryGetProperty("tapDistance", out var td)) zoom.TapDistance(td.GetDouble());
            if (OptString(cfg, "filter") == "false") zoom.Filter(false);
            if (OptString(cfg, "filter") == "true") zoom.Filter(true);
            if (cfg.TryGetProperty("wheelDelta", out var wd)) zoom.WheelDelta(wd.GetDouble());
            if (OptBool(cfg, "touchable") is bool tb) zoom.Touchable(tb);
            if (OptString(cfg, "constrain") == "none") zoom.Constrain((t, e, te2) => t);
            if (OptString(cfg, "interpolate") == "rho") zoom.Interpolate(D3.InterpolateZoom.Rho(0.5));
            if (OptString(cfg, "interpolate") == "linear")
                zoom.Interpolate((double[] a, double[] b) => (Func<double, double[]>)(t => [a[0] * (1 - t) + b[0] * t, a[1] * (1 - t) + b[1] * t, a[2] * (1 - t) + b[2] * t]));

            // logging wrappers
            var filter = zoom.Filter();
            var extent = zoom.Extent();
            var wheelDelta = zoom.WheelDelta();
            var constrain = zoom.Constrain();
            zoom.Filter((that, e, d) =>
            {
                bool r = filter(that, e, d);
                log.Add($"F{kk} this={Name(that)} ev={e.Type} d={DName(d)} -> {Bool(r)}");
                return r;
            });
            zoom.Extent((that, d, i, nodes) =>
            {
                var r = extent(that, d, i, nodes);
                log.Add($"X{kk} this={Name(that)} d={DName(d)} args={(i == null ? 1 : 3)} -> {EStr(r)}");
                return r;
            });
            zoom.WheelDelta((that, e, d) =>
            {
                double r = wheelDelta(that, e, d);
                log.Add($"W{kk} this={Name(that)} d={DName(d)} -> {Str(r)}");
                return r;
            });
            zoom.Constrain((t, e, te2) =>
            {
                var r = constrain(t, e, te2);
                log.Add($"C{kk} {TStr(t)} e={EStr(e)} te={EStr(te2)} -> {TStr(r)}");
                return r;
            });
            var listen = cfg.TryGetProperty("listen", out var l) ? l.EnumerateArray().Select(x => x.GetString()!).ToHashSet() : [];
            JsonElement? link = cfg.TryGetProperty("link", out var lk) ? lk : null;
            zoom.On("start.log zoom.log end.log", (that, e, d) =>
            {
                log.Add($"Z{kk} {e.Type} this={Name(that)} d={DName(d)} t={TStr(e.Transform)} src={SrcName(e.SourceEvent)} tgt={Bool(e.Target == zoom)} same={Bool(ReferenceEquals(e.Transform, that.GetProperty("__zoom")))} zooming={Bool(Js.Truthy(that.GetProperty("__zooming")))}");
                if (listen.Contains("pointer") && e.SourceEvent is DomEvent se2 && se2.CurrentTarget != null) log.Add($"P{kk} {PStr(D3.Pointer(e))}");
                if (link is JsonElement lnk && e.Type == "zoom" && !Js.Truthy(that.GetProperty("__linking")))
                {
                    var target = El(lnk.GetProperty("target").GetString()!);
                    target.SetProperty("__linking", true);
                    zooms[lnk.GetProperty("zoom").GetInt32()].Transform(D3.Select(target), e.Transform, null, e);
                    target.DeleteProperty("__linking");
                }
            });
        }
        var applied = new List<string>();
        foreach (var a in sc.GetProperty("apply").EnumerateArray())
        {
            string id = a[0].GetString()!;
            if (!applied.Contains(id)) applied.Add(id);
            D3.Select(El(id)).Call(zooms[a[1].GetInt32()]);
        }

        // probes (registered after the behaviours)
        var reached = new List<string>();
        var targets = new List<(string, DomEventTarget)> { ("window", window) };
        targets.AddRange(Ids.Select(id => (id, (DomEventTarget)El(id))));
        foreach (var (id, t) in targets)
            foreach (var type in Types)
                t.AddEventListener(type, _ => reached.Add(id));

        string WinOn() => window.GetProperty("__on") is List<SelectionOnEntry> on
            ? string.Join(",", on.Select(o => $"{o.Type}.{o.Name}{(o.Options?.Capture == true ? "!" : "")}"))
            : "";
        string ZState() => string.Join(" ", applied.Select(id =>
        {
            var e = El(id);
            var schedules = TransitionSchedules.Of(e);
            return $"{id}={TStr(e.GetProperty("__zoom") as ZoomTransform)}{(Js.Truthy(e.GetProperty("__zooming")) ? "*" : "")}{(schedules != null ? "~" + schedules.Count : "")}";
        }));
        string State() => $"{ZState()} | moz={root.Style["MozUserSelect"]} win=[{WinOn()}] timers={host.PendingCount}";

        var init = new DomEventInit { Bubbles = true, Cancelable = true };
        int i = 0;
        foreach (var step in sc.GetProperty("steps").EnumerateArray())
        {
            reached.Clear();
            DomEvent? ev = null;
            string head = "";
            string op = step.GetProperty("op").GetString()!;
            string type = OptString(step, "type") ?? "";
            switch (op)
            {
                case "mouse":
                    ev = new DomMouseEvent(type, init)
                    {
                        View = window,
                        ClientX = step.GetProperty("x").GetDouble(),
                        ClientY = step.GetProperty("y").GetDouble(),
                        Button = step.TryGetProperty("button", out var b) ? b.GetInt32() : 0,
                        CtrlKey = OptBool(step, "ctrl") ?? false,
                        ShiftKey = OptBool(step, "shift") ?? false,
                    };
                    break;
                case "wheel":
                    type = "wheel";
                    ev = new DomWheelEvent("wheel", init)
                    {
                        View = window,
                        ClientX = step.GetProperty("x").GetDouble(),
                        ClientY = step.GetProperty("y").GetDouble(),
                        DeltaY = step.GetProperty("deltaY").GetDouble(),
                        DeltaMode = step.TryGetProperty("deltaMode", out var dm) ? dm.GetInt32() : 0,
                        CtrlKey = OptBool(step, "ctrl") ?? false,
                    };
                    break;
                case "touch":
                    static DomTouch[] Touches(JsonElement list) => list.EnumerateArray().Select(t =>
                    {
                        double x = t[1].GetDouble(), y = t[2].GetDouble();
                        return new DomTouch { Identifier = t[0].GetDouble(), ClientX = x, ClientY = y, PageX = x + 1000, PageY = y + 1000 };
                    }).ToArray();
                    var changed = Touches(step.GetProperty("changed"));
                    var all = step.TryGetProperty("touches", out var tl) ? Touches(tl) : changed;
                    ev = new DomTouchEvent(type, init)
                    {
                        View = window,
                        ShiftKey = OptBool(step, "shift") ?? false,
                        ChangedTouches = new DomTouchList(changed),
                        Touches = new DomTouchList(all),
                    };
                    break;
                case "advance":
                    double ms = step.GetProperty("ms").GetDouble();
                    host.Advance(ms);
                    head = $"advance {Str(ms)}";
                    break;
                case "interrupt":
                    D3.Select(El(step.GetProperty("target").GetString()!)).Interrupt();
                    head = $"interrupt {step.GetProperty("target").GetString()}";
                    break;
                case "nodbl":
                    D3.Select(El(step.GetProperty("target").GetString()!)).On("dblclick.zoom", (SelectionListener?)null);
                    head = $"nodbl {step.GetProperty("target").GetString()}";
                    break;
                case "zt":
                    head = "zt " + string.Join(" ", step.GetProperty("targets").EnumerateArray()
                        .Select(t => $"{t.GetString()}={TStr(D3.ZoomTransform(El(t.GetString()!)))}"));
                    break;
                case "set":
                {
                    var z = zooms[step.GetProperty("zoom").GetInt32()];
                    if (step.TryGetProperty("duration", out var sd)) z.Duration(sd.GetDouble());
                    if (step.TryGetProperty("scaleExtent", out var sse)) z.ScaleExtent(Doubles(sse));
                    head = $"set {step.GetProperty("zoom").GetInt32()}";
                    break;
                }
                case "call":
                {
                    var z = zooms[step.TryGetProperty("zoom", out var zi) ? zi.GetInt32() : 0];
                    var ids = step.TryGetProperty("targets", out var ts) ? ts.EnumerateArray().Select(t => t.GetString()!).ToArray() : [step.GetProperty("target").GetString()!];
                    var selection = D3.SelectAll(ids.Select(id => (DomEventTarget?)El(id)));
                    ISelectionSource c = selection;
                    string on = step.GetProperty("on").GetString()!;
                    if (on == "transition")
                    {
                        var transition = selection.Transition();
                        if (step.TryGetProperty("duration", out var tdu)) transition.Duration(tdu.GetDouble());
                        c = transition;
                    }
                    object? @event = OptBool(step, "event") == true ? new DomEvent("custom") : null;
                    string fn = step.GetProperty("fn").GetString()!;
                    switch (fn)
                    {
                        case "transform": z.Transform(c, TVal(step.GetProperty("transform")), PVal(step, "point"), @event); break;
                        case "scaleBy": z.ScaleBy(c, NVal("k", step.GetProperty("k")), PVal(step, "p"), @event); break;
                        case "scaleTo": z.ScaleTo(c, NVal("k", step.GetProperty("k")), PVal(step, "p"), @event); break;
                        case "translateBy": z.TranslateBy(c, NVal("x", step.GetProperty("x")), NVal("y", step.GetProperty("y")), @event); break;
                        case "translateTo": z.TranslateTo(c, NVal("x", step.GetProperty("x")), NVal("y", step.GetProperty("y")), PVal(step, "p"), @event); break;
                    }
                    head = $"call {fn} {on}";
                    break;
                }
            }
            if (ev != null)
            {
                log.Add($"#{i} {type}@{step.GetProperty("target").GetString()}");
                El(step.GetProperty("target").GetString()!).DispatchEvent(ev);
                head = $"prevented={Bool(ev.DefaultPrevented)} reached=[{string.Join(",", reached)}]";
            }
            else
            {
                head = $"#{i} {head}";
            }
            log.Add($"{head} {State()}");
            i++;
        }
    }
}
