// Extra tests (no JS file): replays the gesture scenarios of data/scenarios.json against the C# element tree and
// compares the complete event log with the log real d3-drag 3.0.1 produced in jsdom (data/drag-logs.json, written by
// .work/Drag/gen.mjs: cd .work/jsref && node ../Drag/gen.mjs). Every line of the expected logs comes from node.
// This file is the C# twin of gen.mjs's run(): same document, geometry stubs, data, probes, wrappers and log format.
using System.Text.Json;

namespace D3Net.Tests;

public class DragExtraScenarioTest
{
    private static readonly Lazy<Dictionary<string, JsonElement>> Scenarios = new(() =>
        Load("scenarios.json").EnumerateArray().ToDictionary(s => s.GetProperty("name").GetString()!));

    private static readonly Lazy<Dictionary<string, string[]>> Logs = new(() =>
        Load("drag-logs.json").EnumerateArray().ToDictionary(
            s => s.GetProperty("name").GetString()!,
            s => s.GetProperty("log").EnumerateArray().Select(l => l.GetString()!).ToArray()));

    private static JsonElement Load(string file) =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Drag", "data", file))).RootElement;

    public static TheoryData<string> Names()
    {
        var data = new TheoryData<string>();
        foreach (var name in Scenarios.Value.Keys) data.Add(name);
        return data;
    }

    // expected value from node d3@7.9.2 (d3-drag 3.0.1) + jsdom 21
    [Theory]
    [MemberData(nameof(Names))]
    public void ScenarioMatchesJs(string name)
    {
        var expected = Logs.Value[name];
        var actual = DragScenario.Run(Scenarios.Value[name]);
        for (int i = 0; i < Math.Min(expected.Length, actual.Count); i++)
            Assert.True(expected[i] == actual[i], $"line {i}:\nexpected: {expected[i]}\nactual:   {actual[i]}");
        Assert.Equal(expected.Length, actual.Count);
    }

    [Fact]
    public void EveryScenarioHasALog()
    {
        Assert.Equal(Scenarios.Value.Keys.Order(), Logs.Value.Keys.Order());
        Assert.True(Scenarios.Value.Count >= 30);
    }
}

/// <summary>The C# twin of gen.mjs's run(scenario).</summary>
internal static class DragScenario
{
    private const string Html = "<head></head><body><div id=\"box\"><div id=\"a\"></div><div id=\"b\"></div><div id=\"outer\"><div id=\"inner\"></div></div></div><svg id=\"svg\"><g id=\"g\"><circle id=\"c\"></circle></g></svg></body>";
    private static readonly string[] Ids = ["body", "box", "a", "b", "outer", "inner", "svg", "g", "c"];
    private static readonly string[] Types = ["mousedown", "mousemove", "mouseup", "click", "touchstart", "touchmove", "touchend", "touchcancel", "dragstart", "selectstart"];

    /// <summary>A data object implementing <see cref="IDragSubject"/> (JS <c>{name, x, y}</c>).</summary>
    public sealed class Item(string name, double x, double y) : IDragSubject
    {
        public string Name { get; } = name;
        public double X { get; set; } = x;
        public double Y { get; set; } = y;
    }

    /// <summary>A data object WITHOUT the interface: read through its public X/Y properties (like d3-force's ForceNode).</summary>
    public sealed class PlainItem(string name, double x, double y)
    {
        public string Name { get; } = name;
        public double X { get; set; } = x;
        public double Y { get; set; } = y;
    }

    /// <summary>A subject without x/y (JS <c>{name: "noxy"}</c>).</summary>
    public sealed class NoXY(string name)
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
        private double[] R(DomElement e) => rects.TryGetValue(e, out var r) ? r : [0, 0, 0, 0];
        public override DomRect GetBoundingClientRect(DomElement element) => new(R(element)[0], R(element)[1], 0, 0);
        public override double GetClientLeft(DomElement element) => R(element)[2];
        public override double GetClientTop(DomElement element) => R(element)[3];
        public override DomMatrix? GetScreenCTM(DomSvgElement element) =>
            ctms.TryGetValue(element, out var m) ? new DomMatrix(m[0], m[1], m[2], m[3], m[4], m[5]) : null;
    }

    private static string Str(double v) => Js.NumberToString(v);
    private static string Bool(bool v) => v ? "true" : "false";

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
        PlainItem p => p.Name,
        _ => "?",
    };

    private static string SDesc(object? s, string ifNull) => s switch
    {
        null => ifNull,
        Item i => $"{i.Name}({Str(i.X)},{Str(i.Y)})",
        PlainItem p => $"{p.Name}({Str(p.X)},{Str(p.Y)})",
        NoXY n => $"{n.Name}(undefined,undefined)",
        DragSubject s0 => $"{{{Str(s0.X)},{Str(s0.Y)}}}",
        _ => "?",
    };

    private static void SetXY(object s, double x, double y)
    {
        switch (s)
        {
            case IDragSubject i: i.X = x; i.Y = y; break;
            case PlainItem p: p.X = x; p.Y = y; break;
            default: throw new InvalidOperationException("cannot mutate " + s);
        }
    }

    private static string? OptString(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static bool? OptBool(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind is JsonValueKind.True or JsonValueKind.False ? v.GetBoolean() : null;

    public static List<string> Run(JsonElement sc)
    {
        var timers = new DragManualTimeoutHost();
        using var timeoutScope = DragTimeouts.Use(timers);
        var document = new DomDocument();
        bool selectstart = OptBool(sc, "selectstart") ?? false;
        if (!selectstart)
            document.ElementFactory = (doc, ns, prefix, local) =>
                ns == DomNamespaces.Xhtml && local == "html" ? new JsdomRootElement(doc, ns, prefix, local) : null;
        var root = document.CreateElement("html");
        document.AppendChild(root);
        root.InnerHTML = Html;
        using var globalScope = DomDocument.UseGlobal(document);
        var window = document.DefaultView!;
        DomElement El(string id) => id == "body" ? document.Body! : document.GetElementById(id)!;
        var log = new List<string>();

        string? touch = OptString(sc, "touch");
        if (touch == "element") foreach (var id in new[] { "a", "b", "outer", "inner", "c" }) El(id).SetProperty("ontouchstart", null);
        if (touch == "navigator") window.Navigator.MaxTouchPoints = 2;

        // geometry stubs (same values as gen.mjs)
        document.Layout = new StubLayout(
            new() { [El("body")] = [8, 8, 0, 0], [El("box")] = [100, 50, 2, 3], [El("outer")] = [150, 70, 1, 1] },
            new() { [El("svg")] = [1, 0, 0, 1, 20, 10], [El("g")] = [2, 0, 0, 2, 30, 40], [El("c")] = [2, 0, 0, 2, 30, 40] });

        // data: "a" and "outer" implement IDragSubject, "c" is read by reflection
        El("a").Datum = new Item("a", 10, 20);
        El("outer").Datum = new Item("outer", 0, 0);
        El("c").Datum = new PlainItem("c", 5, 7);

        bool? scTouchable = OptBool(sc, "touchable");
        var drags = new List<DragBehavior>();
        int k = 0;
        foreach (var cfg in sc.GetProperty("drags").EnumerateArray())
        {
            int kk = k++;
            var drag = D3.Drag();
            drags.Add(drag);
            if (cfg.TryGetProperty("clickDistance", out var cd)) drag.ClickDistance(cd.GetDouble());
            if (OptString(cfg, "filter") == "false") drag.Filter(false);
            if (OptString(cfg, "filter") == "true") drag.Filter(true);
            bool? touchable = OptBool(cfg, "touchable") ?? scTouchable;
            if (touchable != null) drag.Touchable(touchable.Value);
            switch (OptString(cfg, "container"))
            {
                case "null": drag.Container((DomEventTarget?)null); break;
                case "body": drag.Container(document.Body); break;
                case "grandparent": drag.Container((that, e, d) => ((DomNode)that).ParentNode!.ParentNode); break;
            }
            switch (OptString(cfg, "subject"))
            {
                case "null": drag.Subject((object?)null); break;
                case "fixed": drag.Subject(new Item("fixed", 1000, 2000)); break;
                case "noxy": drag.Subject(new NoXY("noxy")); break;
                case "datumOrNull": drag.Subject((DragEvent e, object? d) => d == null ? null : d); break;
            }
            // logging wrappers
            var filter = drag.Filter();
            var container = drag.Container();
            var subject = drag.Subject();
            drag.Filter((that, e, d) =>
            {
                bool r = filter(that, e, d);
                log.Add($"F{kk} this={Name(that)} ev={e.Type} d={DName(d)} -> {Bool(r)}");
                return r;
            });
            drag.Container((that, e, d) =>
            {
                var r = container(that, e, d);
                log.Add($"C{kk} this={Name(that)} ev={e.Type} d={DName(d)} -> {Name(r)}");
                return r;
            });
            drag.Subject((that, e, d) =>
            {
                var r = subject(that, e, d);
                log.Add($"S{kk} this={Name(that)} type={e.Type} id={Js.ToJsString(e.Identifier)} active={e.Active} x={Str(e.X)} y={Str(e.Y)} dx={Str(e.Dx)} dy={Str(e.Dy)} s={SDesc(e.Subject, "undefined")} src={e.SourceEvent.Type} tgt={Bool(e.Target == drag)} d={DName(d)} -> {SDesc(r, "null")}");
                return r;
            });
            var listen = cfg.TryGetProperty("listen", out var l) ? l.EnumerateArray().Select(x => x.GetString()!).ToHashSet() : [];
            bool first = true;
            DragListener listener = (that, e, d) =>
            {
                log.Add($"L{kk} {e.Type} this={Name(that)} d={DName(d)} id={Js.ToJsString(e.Identifier)} active={e.Active} x={Str(e.X)} y={Str(e.Y)} dx={Str(e.Dx)} dy={Str(e.Dy)} s={SDesc(e.Subject, "undefined")} tgt={Bool(e.Target == drag)} src={e.SourceEvent.Type}");
                if (listen.Contains("pointer")) { var p = D3.Pointer(e); log.Add($"P{kk} {Str(p[0])},{Str(p[1])}"); }
                if (listen.Contains("mutate") && e.Type == "drag") SetXY(e.Subject!, e.X, e.Y);
                if (listen.Contains("eventOn") && e.Type == "start")
                {
                    var @event = e;
                    DragListener extra = (that2, e2, dd) =>
                        log.Add($"X{kk} {e2.Type} this={Name(that2)} d={DName(dd)} x={Str(e2.X)} same={Bool(e2 == @event)}");
                    var r = e.On("drag.extra end.extra", extra);
                    log.Add($"E{kk} returnsEvent={Bool(r == e)} get={Bool(ReferenceEquals(e.On("drag.extra"), extra))} getLog={(e.On("end.log") != null ? "function" : "undefined")} globalExtra={(drag.On("drag.extra") != null ? "function" : "undefined")}");
                    e.On("end.log", (DragListener?)null);
                }
                if (listen.Contains("offGlobal") && e.Type == "start" && first)
                {
                    first = false;
                    var r = drag.On("drag.log", (DragListener?)null);
                    log.Add($"O{kk} returnsDrag={Bool(r == drag)} get={(drag.On("drag.log") != null ? "function" : "undefined")}");
                }
            };
            drag.On("start.log drag.log end.log", listener);
        }
        foreach (var a in sc.GetProperty("apply").EnumerateArray())
            D3.Select(El(a[0].GetString()!)).Call(drags[a[1].GetInt32()]);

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
        string State() => $"moz={root.Style["MozUserSelect"]} noselect={root.GetProperty("__noselect") as string ?? ""} win=[{WinOn()}] timers={timers.Pending}";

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
                case "touch":
                    var touches = step.GetProperty("changed").EnumerateArray().Select(t =>
                    {
                        double x = t[1].GetDouble(), y = t[2].GetDouble();
                        return new DomTouch { Identifier = t[0].GetDouble(), ClientX = x, ClientY = y, PageX = x + 1000, PageY = y + 1000 };
                    }).ToArray();
                    ev = new DomTouchEvent(type, init) { View = window, ChangedTouches = new DomTouchList(touches), Touches = new DomTouchList(touches) };
                    break;
                case "event":
                    ev = new DomEvent(type, init);
                    break;
                case "advance":
                    double ms = step.GetProperty("ms").GetDouble();
                    timers.Advance(ms);
                    head = $"advance {Str(ms)}";
                    break;
                case "disable":
                    D3.DragDisable(window);
                    head = "dragDisable";
                    break;
                case "enable":
                    bool noclick = step.GetProperty("noclick").GetBoolean();
                    D3.DragEnable(window, noclick);
                    head = $"dragEnable {Bool(noclick)}";
                    break;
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
        return log;
    }
}
