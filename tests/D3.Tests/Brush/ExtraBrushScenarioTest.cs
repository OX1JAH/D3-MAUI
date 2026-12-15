// Extra tests (no JS file): replays the brush scenarios of data/scenarios.json against the C# element tree and
// compares the complete log with the log real d3-brush 3.0.1 (d3@7.9.2) produced in jsdom 21 (data/brush-logs.json,
// written by data/gen-brush-logs.mjs: cd .work/jsref && node ../../tests/D3.Tests/Brush/data/gen-brush-logs.mjs).
// Every line of the expected logs comes from node. This file is the C# twin of gen-brush-logs.mjs's run(): same
// document, geometry stubs, data, probes, wrappers, virtual clock and log format.
using System.Text.Json;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class BrushExtraScenarioTest
{
    private static readonly Lazy<Dictionary<string, JsonElement>> Scenarios = new(() =>
        Load("scenarios.json").EnumerateArray().ToDictionary(s => s.GetProperty("name").GetString()!));

    private static readonly Lazy<Dictionary<string, string[]>> Logs = new(() =>
        Load("brush-logs.json").EnumerateArray().ToDictionary(
            s => s.GetProperty("name").GetString()!,
            s => s.GetProperty("log").EnumerateArray().Select(l => l.GetString()!).ToArray()));

    private static JsonElement Load(string file) =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Brush", "data", file))).RootElement;

    public static TheoryData<string> Names()
    {
        var data = new TheoryData<string>();
        foreach (var name in Scenarios.Value.Keys) data.Add(name);
        return data;
    }

    // expected value from node d3@7.9.2 (d3-brush 3.0.1) + jsdom 21
    [Theory]
    [MemberData(nameof(Names))]
    public void ScenarioMatchesJs(string name)
    {
        var expected = Logs.Value[name];
        List<string> actual = [];
        TransitionTestLoop.Run(() => actual = BrushScenario.Run(Scenarios.Value[name]));
        for (int i = 0; i < Math.Min(expected.Length, actual.Count); i++)
            Assert.True(expected[i] == actual[i], $"line {i}:\nexpected: {expected[i]}\nactual:   {actual[i]}");
        Assert.Equal(expected.Length, actual.Count);
    }

    [Fact]
    public void EveryScenarioHasALog()
    {
        Assert.Equal(Scenarios.Value.Keys.Order(), Logs.Value.Keys.Order());
        Assert.True(Scenarios.Value.Count >= 60);
    }
}

/// <summary>The C# twin of gen-brush-logs.mjs's run(scenario). Must run inside <see cref="TransitionTestLoop.Run(Action)"/>.</summary>
internal static class BrushScenario
{
    private const string Html = "<head></head><body><svg id=\"svg\" width=\"400\" height=\"300\"><g id=\"gx\"></g><g id=\"gy\"></g><g id=\"gxy\"></g><g id=\"gm1\"></g><g id=\"gm2\"></g></svg><svg id=\"svg2\" viewBox=\"10 20 200 100\" width=\"400\" height=\"200\"><g id=\"gv\"></g><g id=\"gv2\"></g></svg><div id=\"div\"></div></body>";
    private static readonly string[] Gids = ["gx", "gy", "gxy", "gm1", "gm2", "gv", "gv2"];
    private static readonly string[] Probes = ["body", "svg", "svg2", .. Gids];
    private static readonly string[] Types = ["mousedown", "mousemove", "mouseup", "click", "touchstart", "touchmove", "touchend", "touchcancel", "keydown", "keyup", "dragstart", "selectstart"];
    private static readonly Dictionary<string, double[]> Ctms = new()
    {
        ["gx"] = [1, 0, 0, 1, 10, 5], ["gy"] = [1, 0, 0, 1, 0, 0], ["gxy"] = [2, 0, 0, 2, 30, 40], ["gm1"] = [1, 0, 0, 1, 0, 0],
        ["gm2"] = [1, 0, 0, 1, 0, 200], ["gv"] = [0.5, 0, 0, 0.5, 3, 7], ["gv2"] = [3, 0, 0, 3, 1, 1],
    };
    private static readonly Dictionary<string, string> Data = new() { ["gxy"] = "dxy", ["gm1"] = "m1", ["gm2"] = "m2", ["gv2"] = "v2" };

    /// <summary>A data object (JS <c>{name}</c>).</summary>
    public sealed class Item(string name)
    {
        public string Name { get; } = name;
    }

    /// <summary>The html element of jsdom, which (unlike browsers) has no <c>onselectstart</c> property.</summary>
    private sealed class JsdomRootElement(DomDocument doc, string? ns, string? prefix, string local) : DomElement(doc, ns, prefix, local)
    {
        public override bool HasProperty(string name) => name != "onselectstart" && base.HasProperty(name);
    }

    private sealed class StubLayout(Dictionary<DomElement, double[]> ctms) : DomLayout
    {
        public override DomMatrix? GetScreenCTM(DomSvgElement element) =>
            ctms.TryGetValue(element, out var m) ? new DomMatrix(m[0], m[1], m[2], m[3], m[4], m[5]) : base.GetScreenCTM(element);
    }

    // ---- formatting (the twin of gen-brush-logs.mjs's) ----
    private static string Num(double v) => BrushJs.IsUndefined(v) ? "undefined" : Js.IsNegativeZero(v) ? "-0" : Js.NumberToString(v);
    private static string Num(string? v) => v ?? "undefined";
    private static string Bool(bool v) => v ? "true" : "false";

    private static string Fmt(object? v) => v switch
    {
        null => "null",
        double d => Num(d),
        double[] a => "[" + string.Join(",", a.Select(Num)) + "]",
        double[][] a => "[" + string.Join(",", a.Select(Fmt)) + "]",
        _ => "?",
    };

    private static string Name(object? n) => n switch
    {
        null => "null",
        DomWindow => "window",
        DomElement e when e.Id.Length > 0 => e.Id,
        DomNode node => node.NodeName,
        _ => "?",
    };

    private static string DName(object? d) => d switch
    {
        null => "undefined",
        Item i => i.Name,
        BrushPart p => "{" + p.Type + "}",
        _ => "?",
    };

    private static string Src(object? s) => s switch
    {
        null => "undefined",
        DomEvent e => "ev:" + e.Type,
        _ => DName(s),
    };

    private static string? OptString(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static bool OptBool(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

    private static double[]? Array1(JsonElement e) =>
        e.ValueKind == JsonValueKind.Null ? null : e.EnumerateArray().Select(x => x.GetDouble()).ToArray();

    private static double[][]? Array2(JsonElement e) =>
        e.ValueKind == JsonValueKind.Null ? null : e.EnumerateArray().Select(x => Array1(x)!).ToArray();

    /// <summary>The scenario-facing operations of a brush, whatever its selection type.</summary>
    private interface IBrushOps
    {
        ISelectionCallable Callable { get; }
        void Move(Selection group, JsonElement value, object? @event);
        void Clear(Selection group, object? @event);
        void Move(Transition group, JsonElement value);
        void Clear(Transition group);
        void Extent(double[][]? value);
        void HandleSize(double value);
    }

    private sealed class Ctx
    {
        public required List<string> Log;
    }

    private sealed class BrushOps<T>(BrushBehavior<T> brush, Func<JsonElement, T?> parse, Ctx ctx) : IBrushOps where T : class
    {
        public ISelectionCallable Callable => brush;

        private SelectionFn<T?> Fn(string name) => (that, d, i, nodes) =>
        {
            object? r = name switch
            {
                "x" => new double[] { 10 + i * 5, 80 + i * 5 },
                "xy" => new double[][] { [10 + i, 20], [90, 70 - i] },
                "nul" => null,
                _ => throw new InvalidOperationException(name),
            };
            ctx.Log.Add($"V this={Name(that)} d={DName(d)} i={i} n={nodes.Count} -> {Fmt(r)}");
            return (T?)r;
        };

        private bool IsFn(JsonElement value, out string name)
        {
            name = value.ValueKind == JsonValueKind.String ? value.GetString()! : "";
            if (!name.StartsWith("fn:", StringComparison.Ordinal)) return false;
            name = name[3..];
            return true;
        }

        public void Move(Selection group, JsonElement value, object? @event)
        {
            if (IsFn(value, out var name))
            {
                if (@event != null) brush.Move(group, Fn(name), @event); else brush.Move(group, Fn(name));
            }
            else
            {
                if (@event != null) brush.Move(group, parse(value), @event); else brush.Move(group, parse(value));
            }
        }

        public void Clear(Selection group, object? @event)
        {
            if (@event != null) brush.Clear(group, @event); else brush.Clear(group);
        }

        public void Move(Transition group, JsonElement value)
        {
            if (IsFn(value, out var name)) brush.Move(group, Fn(name));
            else brush.Move(group, parse(value));
        }

        public void Clear(Transition group) => brush.Clear(group);

        public void Extent(double[][]? value) => brush.Extent(value);

        public void HandleSize(double value) => brush.HandleSize(value);
    }

    private static IBrushOps Setup<T>(BrushBehavior<T> brush, int k, JsonElement cfg, Func<JsonElement, T?> parse, Ctx ctx) where T : class
    {
        var log = ctx.Log;
        if (cfg.TryGetProperty("extent", out var ext))
        {
            if (ext.ValueKind == JsonValueKind.String)
            {
                switch (ext.GetString())
                {
                    case "fn:byIndex": brush.Extent((node, d, i, nodes) => new double[][] { [i * 10, 5], [300 - i, 200 + i / 4.0] }); break;
                    case "fn:third": brush.Extent((node, d, i, nodes) => new double[][] { [1 / 3.0, 2 / 3.0], [100 / 3.0, 200 / 3.0] }); break;
                    default: throw new InvalidOperationException(ext.GetString());
                }
            }
            else brush.Extent(Array2(ext));
        }
        switch (OptString(cfg, "filter"))
        {
            case "false": brush.Filter(false); break;
            case "true": brush.Filter(true); break;
            case "noShift": brush.Filter(e => !BrushJs.ShiftKey(e)); break;
        }
        if (cfg.TryGetProperty("touchable", out var tc)) brush.Touchable(tc.GetBoolean());
        if (cfg.TryGetProperty("handleSize", out var hs)) brush.HandleSize(hs.GetDouble());
        if (cfg.TryGetProperty("keyModifiers", out var km)) brush.KeyModifiers(km.GetBoolean());

        // logging wrappers
        var extent = brush.Extent();
        var filter = brush.Filter();
        var touchable = brush.Touchable();
        brush.Extent((node, d, i, nodes) =>
        {
            var r = extent(node, d, i, nodes);
            log.Add($"X{k} this={Name(node)} d={DName(d)} i={i} n={nodes.Count} -> {Fmt(r)}");
            return r;
        });
        brush.Filter((BrushFilter)((that, e, d) =>
        {
            var r = filter(that, e, d);
            log.Add($"F{k} this={Name(that)} ev={e.Type} d={DName(d)} -> {Bool(r)}");
            return r;
        }));
        brush.Touchable((SelectionFn<bool>)((node, d, i, nodes) =>
        {
            var r = touchable(node, d, i, nodes);
            log.Add($"T{k} this={Name(node)} d={DName(d)} i={i} -> {Bool(r)}");
            return r;
        }));
        var listen = cfg.TryGetProperty("listen", out var l) ? l.EnumerateArray().Select(x => x.GetString()!).ToHashSet() : [];
        T? moveValue = cfg.TryGetProperty("moveValue", out var mv) ? parse(mv) : null;
        bool movedInBrush = false, movedInStart = false;
        BrushListener<T> listener = (that, e, d) =>
        {
            log.Add($"B{k} {e.Type} this={Name(that)} d={DName(d)} mode={Num(e.Mode)} sel={Fmt(e.Selection)} same={Bool(ReferenceEquals(e.Selection, D3.BrushSelection(that)))} src={Src(e.SourceEvent)} tgt={Bool(e.Target == brush)} keys=type|sourceEvent|target|selection|mode");
            if (listen.Contains("pointer") && e.SourceEvent is IDomClientPoint) { var p = D3.Pointer(e); log.Add($"P{k} {Num(p[0])},{Num(p[1])}"); }
            if (listen.Contains("pointerThis") && e.SourceEvent is IDomClientPoint) { var p = D3.Pointer(e, that); log.Add($"Q{k} {Num(p[0])},{Num(p[1])}"); }
            if (listen.Contains("moveInBrush") && e.Type == "brush" && e.Mode != null && !movedInBrush) { movedInBrush = true; brush.Move(D3.Select(that), moveValue); log.Add($"M{k} moved"); }
            if (listen.Contains("moveInStart") && e.Type == "start" && e.Mode != null && !movedInStart) { movedInStart = true; brush.Move(D3.Select(that), moveValue, e.SourceEvent); log.Add($"M{k} moved"); }
        };
        brush.On("start.log brush.log end.log", listener);
        return new BrushOps<T>(brush, parse, ctx);
    }

    public static List<string> Run(JsonElement sc)
    {
        var host = TransitionTestLoop.Host;
        using var timeoutScope = DragTimeouts.Use(new DelegateTimeoutHost(host.SetTimeout, host.ClearTimeout));
        var document = new DomDocument();
        if (!OptBool(sc, "selectstart"))
            document.ElementFactory = (doc, ns, prefix, local) =>
                ns == DomNamespaces.Xhtml && local == "html" ? new JsdomRootElement(doc, ns, prefix, local) : null;
        var root = document.CreateElement("html");
        document.AppendChild(root);
        root.InnerHTML = Html;
        using var globalScope = DomDocument.UseGlobal(document);
        var window = document.DefaultView!;
        DomEventTarget Sel(string s) => s == "window" ? window : (DomEventTarget?)document.QuerySelector(s) ?? throw new InvalidOperationException("no target " + s);
        var log = new List<string>();
        var ctx = new Ctx { Log = log };
        window.ListenerError = (ex, ev) => log.Add("ERR " + ex.Message);

        string? touch = OptString(sc, "touch");
        if (touch == "navigator") window.Navigator.MaxTouchPoints = 2;
        if (touch == "element") foreach (var id in Gids) Sel("#" + id).SetProperty("ontouchstart", null);

        // geometry stubs (same values as gen-brush-logs.mjs)
        document.Layout = new StubLayout(Gids.ToDictionary(id => (DomElement)Sel("#" + id), id => Ctms[id]));
        foreach (var (id, name) in Data) Sel("#" + id).Datum = new Item(name);

        var brushes = new List<IBrushOps>();
        int k = 0;
        foreach (var cfg in sc.GetProperty("brushes").EnumerateArray())
        {
            switch (cfg.GetProperty("kind").GetString())
            {
                case "x": brushes.Add(Setup(D3.BrushX(), k, cfg, Array1, ctx)); break;
                case "y": brushes.Add(Setup(D3.BrushY(), k, cfg, Array1, ctx)); break;
                default: brushes.Add(Setup(D3.Brush(), k, cfg, Array2, ctx)); break;
            }
            k++;
        }

        string Markup() => document.Body!.InnerHTML;
        string WinOn() => window.GetProperty("__on") is List<SelectionOnEntry> on
            ? string.Join(",", on.Select(o => $"{o.Type}.{o.Name}{(o.Options?.Capture == true ? "!" : "")}"))
            : "";
        string State()
        {
            var parts = new List<string>();
            foreach (var id in Gids)
            {
                var n = Sel("#" + id);
                var s = BrushState.Of(n);
                if (s != null) parts.Add($"{id}:{s.Dim.Name} sel={Fmt(s.Selection)} ext={Fmt(s.Extent)} em={(s.Emitter != null ? 1 : 0)} bs={Fmt(D3.BrushSelection(n))}");
            }
            return $"{string.Join(" ", parts)} moz={root.Style["MozUserSelect"]} noselect={root.GetProperty("__noselect") as string ?? ""} win=[{WinOn()}] timers={host.PendingCount} now={Num(host.Time)}";
        }
        string lastMarkup = "";
        void Snapshot()
        {
            var m = Markup();
            if (m != lastMarkup) { log.Add($"html {m}"); lastMarkup = m; }
            log.Add($"state {State()}");
        }
        void Attempt(Action f)
        {
            try { f(); }
            catch (Exception e) when (e is ArgumentException or InvalidOperationException) { log.Add($"THROW {e.Message}"); }
        }

        if (sc.TryGetProperty("apply", out var apply))
            foreach (var a in apply.EnumerateArray())
                Attempt(() => D3.SelectAll(a[0].GetString()!).Call(brushes[a[1].GetInt32()].Callable));
        Snapshot();

        // probes (registered after the brushes)
        var reached = new List<string>();
        var targets = new List<(string, DomEventTarget)> { ("window", window) };
        targets.AddRange(Probes.Select(id => (id, Sel(id == "body" ? "body" : "#" + id))));
        foreach (var (id, t) in targets)
            foreach (var type in Types)
                t.AddEventListener(type, _ => reached.Add(id));

        int i = 0;
        foreach (var step in sc.GetProperty("steps").EnumerateArray())
        {
            reached.Clear();
            DomEvent? ev = null;
            string head = "";
            string op = step.GetProperty("op").GetString()!;
            string type = OptString(step, "type") ?? "";
            string target = OptString(step, "target") ?? "";
            var init = new DomEventInit { Bubbles = true, Cancelable = true };
            bool alt = OptBool(step, "alt"), shift = OptBool(step, "shift"), meta = OptBool(step, "meta"), ctrl = OptBool(step, "ctrl");
            switch (op)
            {
                case "mouse":
                    ev = new DomMouseEvent(type, init)
                    {
                        View = window,
                        ClientX = step.GetProperty("x").GetDouble(),
                        ClientY = step.GetProperty("y").GetDouble(),
                        Button = step.TryGetProperty("button", out var b) ? b.GetInt32() : 0,
                        AltKey = alt, ShiftKey = shift, MetaKey = meta, CtrlKey = ctrl,
                    };
                    break;
                case "key":
                    ev = new DomKeyboardEvent(type, init) { View = window, KeyCode = step.GetProperty("keyCode").GetInt32(), AltKey = alt, ShiftKey = shift, MetaKey = meta, CtrlKey = ctrl };
                    break;
                case "touch":
                {
                    static DomTouch[] Touches(JsonElement list) => list.EnumerateArray().Select(t =>
                    {
                        double x = t[1].GetDouble(), y = t[2].GetDouble();
                        return new DomTouch { Identifier = t[0].GetDouble(), ClientX = x, ClientY = y, PageX = x + 1000, PageY = y + 1000 };
                    }).ToArray();
                    ev = new DomTouchEvent(type, init)
                    {
                        View = window, AltKey = alt, ShiftKey = shift, MetaKey = meta, CtrlKey = ctrl,
                        Touches = new DomTouchList(Touches(step.GetProperty("touches"))),
                        ChangedTouches = new DomTouchList(Touches(step.GetProperty("changed"))),
                    };
                    break;
                }
                case "event":
                    ev = new DomEvent(type, init);
                    break;
                case "advance":
                {
                    double ms = step.GetProperty("ms").GetDouble();
                    host.Advance(ms);
                    head = $"advance {Num(ms)}";
                    break;
                }
                case "call":
                {
                    int bk = step.GetProperty("brush").GetInt32();
                    Attempt(() => D3.SelectAll(target).Call(brushes[bk].Callable));
                    head = $"call {target} {bk}";
                    break;
                }
                case "extent":
                {
                    var value = Array2(step.GetProperty("value"));
                    Attempt(() => brushes[step.GetProperty("brush").GetInt32()].Extent(value));
                    head = $"extent {Fmt(value)}";
                    break;
                }
                case "handleSize":
                {
                    double value = step.GetProperty("value").GetDouble();
                    brushes[step.GetProperty("brush").GetInt32()].HandleSize(value);
                    head = $"handleSize {Num(value)}";
                    break;
                }
                case "attr":
                {
                    string name = step.GetProperty("name").GetString()!, value = step.GetProperty("value").GetString()!;
                    D3.Select(target).Attr(name, value);
                    head = $"attr {target} {name}={value}";
                    break;
                }
                case "move":
                case "clear":
                {
                    var brush = brushes[step.GetProperty("brush").GetInt32()];
                    var custom = OptString(step, "event") is { } evName ? new Item(evName) : null;
                    if (op == "move")
                    {
                        var value = step.GetProperty("value");
                        Attempt(() => brush.Move(D3.SelectAll(target), value, custom));
                        head = $"move {target} {FmtJson(value)}";
                    }
                    else
                    {
                        Attempt(() => brush.Clear(D3.SelectAll(target), custom));
                        head = $"clear {target}";
                    }
                    break;
                }
                case "tmove":
                case "tclear":
                {
                    var brush = brushes[step.GetProperty("brush").GetInt32()];
                    JsonElement value = step.TryGetProperty("value", out var v) ? v : default;
                    Attempt(() =>
                    {
                        var t = D3.SelectAll(target).Transition();
                        if (step.TryGetProperty("duration", out var du)) t = t.Duration(du.GetDouble());
                        if (step.TryGetProperty("delay", out var de)) t = t.Delay(de.GetDouble());
                        if (OptBool(step, "linear")) t = t.Ease(D3.EaseLinear);
                        if (op == "tmove") brush.Move(t, value); else brush.Clear(t);
                    });
                    head = $"{op} {target} {(value.ValueKind == JsonValueKind.Undefined ? "undefined" : FmtJson(value))}";
                    break;
                }
                case "interrupt":
                    D3.Interrupt(Sel(target));
                    head = $"interrupt {target}";
                    break;
                case "bsel":
                    head = $"bsel {target} = {Fmt(D3.BrushSelection(Sel(target)))}";
                    break;
                default:
                    throw new InvalidOperationException("unknown op " + op);
            }
            if (ev != null)
            {
                log.Add($"#{i} {type}@{target}");
                Sel(target).DispatchEvent(ev);
                head = $"prevented={Bool(ev.DefaultPrevented)} reached=[{string.Join(",", reached)}]";
            }
            else
            {
                head = $"#{i} {head}";
            }
            log.Add(head);
            Snapshot();
            i++;
        }
        return log;
    }

    // fmt(step.value) for the raw JSON value of a move step (numbers, nested arrays, null, or a "fn:" string, which
    // JS's fmt prints as "?").
    private static string FmtJson(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Null => "null",
        JsonValueKind.Number => Num(e.GetDouble()),
        JsonValueKind.Array => "[" + string.Join(",", e.EnumerateArray().Select(FmtJson)) + "]",
        _ => "?",
    };
}
