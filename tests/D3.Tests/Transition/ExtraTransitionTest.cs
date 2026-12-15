// Extra tests (no upstream counterpart): expected logs from node d3@7.9.2 + jsdom on the same fake clock
// (.work/Transition/oracle.mjs: start time 1000, priming wake, microtasks drained before every macrotask).
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class ExtraTransitionTest : TransitionJsdomTest
{
    // JS fmt(x): numbers as String(x), strings as JSON.stringify(x), null as "null".
    private static string Fmt(object? x) => x switch
    {
        null => "null",
        double d => Js.NumberToString(d),
        int n => Js.NumberToString(n),
        string s => "\"" + s + "\"",
        _ => Js.ToJsString(x),
    };

    private static async Task<string> Settle(Task task)
    {
        try { await task; return "fulfilled"; }
        catch (Exception) { return "rejected"; }
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ExtraTransitionInterpolatedValues() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var log = new List<string>();
        (string Kind, string Name, string? From, object To)[] cases =
        [
            ("attr", "a-num", "1", 10.0),
            ("attr", "a-numstr", "1", "10"),
            ("attr", "a-color", "red", "steelblue"),
            ("attr", "a-color2", "#ff000080", "rgba(0, 0, 255, 0.25)"),
            ("attr", "a-string", "10px 20px", "30px 5px"),
            ("attr", "a-nothing", null, "foo 3"),
            ("attr", "a-nan", "15px", 10.0),
            ("style", "color", "red", "steelblue"),
            ("style", "opacity", "0.5", 1.0),
            ("style", "font-size", "1px", "2px"),
        ];
        foreach (var (kind, name, from, to) in cases)
        {
            if (kind == "attr") { if (from == null) root.RemoveAttribute(name); else root.SetAttribute(name, from); }
            else { if (from == null) root.Style.RemoveProperty(name); else root.Style.SetProperty(name, from); }
            var t = kind == "attr" ? s.Transition().Attr(name, to) : s.Transition().Style(name, to);
            var i = (Func<double, object?>?)TransitionAsserts.CallFactory(kind == "attr" ? t.AttrTween(name) : t.StyleTween(name), root);
            log.Add($"{kind} {name} {Fmt(from)} -> {Fmt(to)}: " + string.Join(" | ", new[] { 0, 0.25, 0.5, 0.75, 1 }.Select(x => i == null ? "null" : Fmt(i(x)))));
            s.Interrupt();
        }
        Assert.Equal([
            "attr a-num \"1\" -> 10: 1 | 3.25 | 5.5 | 7.75 | 10",
            "attr a-numstr \"1\" -> \"10\": \"1\" | \"3.25\" | \"5.5\" | \"7.75\" | \"10\"",
            "attr a-color \"red\" -> \"steelblue\": \"rgb(255, 0, 0)\" | \"rgb(209, 33, 45)\" | \"rgb(163, 65, 90)\" | \"rgb(116, 98, 135)\" | \"rgb(70, 130, 180)\"",
            "attr a-color2 \"#ff000080\" -> \"rgba(0, 0, 255, 0.25)\": \"rgba(255, 0, 0, 0.5019607843137255)\" | \"rgba(191, 0, 64, 0.4389705882352941)\" | \"rgba(128, 0, 128, 0.37598039215686274)\" | \"rgba(64, 0, 191, 0.31299019607843137)\" | \"rgba(0, 0, 255, 0.25)\"",
            "attr a-string \"10px 20px\" -> \"30px 5px\": \"10px 20px\" | \"15px 16.25px\" | \"20px 12.5px\" | \"25px 8.75px\" | \"30px 5px\"",
            "attr a-nothing null -> \"foo 3\": \"foo 3\" | \"foo 3\" | \"foo 3\" | \"foo 3\" | \"foo 3\"",
            "attr a-nan \"15px\" -> 10: NaN | NaN | NaN | NaN | NaN",
            "style color \"red\" -> \"steelblue\": \"rgb(255, 0, 0)\" | \"rgb(209, 33, 45)\" | \"rgb(163, 65, 90)\" | \"rgb(116, 98, 135)\" | \"rgb(70, 130, 180)\"",
            "style opacity \"0.5\" -> 1: 0.5 | 0.625 | 0.75 | 0.875 | 1",
            "style font-size \"1px\" -> \"2px\": \"1px\" | \"1.25px\" | \"1.5px\" | \"1.75px\" | \"2px\"",
        ], log);
    });

    // expected value from node d3@7.9.2
    [Fact]
    public void ExtraTransitionFrames() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var log = new List<string>();
        var s = D3.Select(root).Attr("x", 0).Style("color", "red").Attr("gone", "yes");
        var t = s.Transition().Duration(100).Ease(D3.EaseLinear).Attr("x", 100).Style("color", "blue").Attr("gone", null)
            .Tween("log", () => t2 => log.Add($"frame now={Js.NumberToString(D3.Now())} t={Js.NumberToString(t2)} x={Js.ToJsString(root.GetAttribute("x"))} color={root.Style.GetPropertyValue("color")} gone={Js.ToJsString(root.GetAttribute("gone"))}"));
        t.On("start", () => log.Add($"start now={Js.NumberToString(D3.Now())} gone={Js.ToJsString(root.GetAttribute("gone"))}"));
        t.On("end", () => log.Add($"end now={Js.NumberToString(D3.Now())} x={Js.ToJsString(root.GetAttribute("x"))} color={root.Style.GetPropertyValue("color")} gone={Js.ToJsString(root.GetAttribute("gone"))}"));
        await t.End();
        log.Add($"resolved now={Js.NumberToString(D3.Now())}");
        Assert.Equal([
            "start now=1034 gone=yes",
            "frame now=1034 t=0.17 x=17 color=rgb(212, 0, 43) gone=null",
            "frame now=1051 t=0.34 x=34 color=rgb(168, 0, 87) gone=null",
            "frame now=1068 t=0.51 x=51 color=rgb(125, 0, 130) gone=null",
            "frame now=1085 t=0.68 x=68 color=rgb(82, 0, 173) gone=null",
            "frame now=1102 t=0.85 x=85 color=rgb(38, 0, 217) gone=null",
            "frame now=1119 t=1 x=100 color=rgb(0, 0, 255) gone=null",
            "end now=1119 x=100 color=rgb(0, 0, 255) gone=null",
            "resolved now=1119",
        ], log);
    });

    // expected value from node d3@7.9.2
    [Fact]
    public void ExtraTransitionEventOrder() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var log = new List<string>();
        string now() => Js.NumberToString(D3.Now());
        Transition on(Transition t, string label) => t
            .On("start", () => log.Add($"{label} start now={now()}"))
            .On("end", () => log.Add($"{label} end now={now()}"))
            .On("interrupt", () => log.Add($"{label} interrupt now={now()}"))
            .On("cancel", () => log.Add($"{label} cancel now={now()}"));
        var a = on(s.Transition().Duration(100), "a");
        var b = on(s.Transition().Delay(200).Duration(50), "b");
        var c = on(s.Transition("other").Duration(30), "c");
        D3.Timeout(_ => { log.Add($"interrupt-call now={now()}"); }, 40);
        D3.Timeout(_ => { on(s.Transition().Duration(20), "d"); log.Add($"d created now={now()}"); }, 50);
        var results = await Task.WhenAll(Settle(a.End()), Settle(b.End()), Settle(c.End()));
        log.Add($"settled {string.Join(",", results)} now={now()}");
        await Timeout(100);
        Assert.Null(TransitionSchedules.Of(root));
        log.Add("schedules=none");
        Assert.Equal([
            "a start now=1034",
            "c start now=1034",
            "c end now=1051",
            "interrupt-call now=1068",
            "d created now=1068",
            "a interrupt now=1068",
            "b cancel now=1068",
            "d start now=1068",
            "settled rejected,rejected,fulfilled now=1068",
            "d end now=1102",
            "schedules=none",
        ], log);
    });

    // expected value from node d3@7.9.2
    [Fact]
    public void ExtraTransitionChainedInheritance() => Run(async () =>
    {
        document.Body!.InnerHTML = "<p></p><p></p><p></p>";
        var log = new List<string>();
        string now() => Js.NumberToString(D3.Now());
        var ps = D3.Select(document.Body).SelectAll("p").Data([1, 2, 3]);
        var t0 = ps.Transition("chain").Delay((d, i) => i * 10).Duration<int>(d => d * 20).Ease(D3.EaseBounce);
        var t1 = t0.Transition();
        var t2 = t1.Transition().Duration(5);
        foreach (var t in new[] { t0, t1, t2 })
        {
            var id = t._id - t0._id;
            t.Each((node, d, i, g) =>
            {
                var sc = TransitionSchedules.Of(node)![t._id];
                log.Add($"t{id} p{i} name={Fmt(sc.Name)} delay={Js.NumberToString(sc.Delay)} duration={Js.NumberToString(sc.Duration)} bounce={(ReferenceEquals(sc.Ease, D3.EaseBounce) ? "true" : "false")} time={Js.NumberToString(sc.Time)}");
            });
            t.On("start", (node, d, i, g) => log.Add($"t{id} p{i} start now={now()} active={D3.Active(node, "chain")!._id - t0._id}"));
            t.On("end", (node, d, i, g) => log.Add($"t{id} p{i} end now={now()}"));
        }
        await t2.End();
        log.Add($"chain resolved now={now()}");
        Assert.Equal([
            "t0 p0 name=\"chain\" delay=0 duration=20 bounce=true time=1017",
            "t0 p1 name=\"chain\" delay=10 duration=40 bounce=true time=1017",
            "t0 p2 name=\"chain\" delay=20 duration=60 bounce=true time=1017",
            "t1 p0 name=\"chain\" delay=0 duration=20 bounce=true time=1037",
            "t1 p1 name=\"chain\" delay=0 duration=40 bounce=true time=1067",
            "t1 p2 name=\"chain\" delay=0 duration=60 bounce=true time=1097",
            "t2 p0 name=\"chain\" delay=0 duration=5 bounce=true time=1057",
            "t2 p1 name=\"chain\" delay=0 duration=5 bounce=true time=1107",
            "t2 p2 name=\"chain\" delay=0 duration=5 bounce=true time=1157",
            "t0 p0 start now=1034 active=0",
            "t0 p1 start now=1034 active=0",
            "t0 p0 end now=1051",
            "t0 p2 start now=1051 active=0",
            "t1 p0 start now=1051 active=1",
            "t0 p1 end now=1068",
            "t1 p0 end now=1068",
            "t1 p1 start now=1068 active=1",
            "t2 p0 start now=1068 active=2",
            "t2 p0 end now=1068",
            "t0 p2 end now=1102",
            "t1 p2 start now=1102 active=1",
            "t1 p1 end now=1119",
            "t2 p1 start now=1119 active=2",
            "t2 p1 end now=1119",
            "t1 p2 end now=1170",
            "t2 p2 start now=1170 active=2",
            "t2 p2 end now=1170",
            "chain resolved now=1170",
        ], log);
    });

    // expected value from node d3@7.9.2
    [Fact]
    public void ExtraTransitionEndPromise() => Run(async () =>
    {
        document.Body!.InnerHTML = "<p></p><p></p>";
        var log = new List<string>();
        string now() => Js.NumberToString(D3.Now());
        var ps = D3.Select(document.Body).SelectAll("p");
        async Task report(string label, Task p)
        {
            try
            {
                await p;
                log.Add($"{label} resolved now={now()}");
            }
            catch (TaskCanceledException)
            {
                // JS: reject() with no reason, logged as `${e}` === "undefined".
                log.Add($"{label} rejected now={now()} undefined");
            }
        }
        var r = new List<Task>();
        r.Add(report("all", ps.Transition().Duration((d, i) => (i + 1) * 30).End()));
        r.Add(report("empty", D3.SelectAll(Array.Empty<DomEventTarget?>()).Transition().End()));
        var x = ps.Transition("x").Duration(100);
        r.Add(report("interrupted", x.End()));
        D3.Timeout(_ => D3.Select(ps.Node()).Interrupt("x"), 20);
        var y = ps.Transition("y").Delay(100);
        r.Add(report("cancelled", y.End()));
        D3.Timeout(_ => ps.Transition("y"), 20);
        await Task.WhenAll(r);
        Assert.Equal([
            "empty resolved now=1017",
            "interrupted rejected now=1051 undefined",
            "cancelled rejected now=1051 undefined",
            "all resolved now=1085",
        ], log);
    });

    // expected value from node d3@7.9.2
    [Fact]
    public void ExtraTransitionTweenOrderAndReplacement() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var log = new List<string>();
        Func<Action<double>> mk(string name) => () => t => log.Add($"{name} {Js.NumberToString(t)}");
        var t = D3.Select(root).Transition().Duration(34).Ease(D3.EaseLinear)
            .Tween("a", mk("a")).Tween("b", mk("b")).Tween("c", mk("c"))
            .Tween("a", mk("a2")).Tween("b", null).Tween("d", mk("d"));
        log.Add($"names {string.Join(",", TransitionSchedules.Of(root)![t._id].Tween.Select(w => w.Name))}");
        t.Attr("x", 1).Style("color", "red").Tween("c", mk("c2")).Text("hi");
        log.Add($"names {string.Join(",", TransitionSchedules.Of(root)![t._id].Tween.Select(w => w.Name))}");
        await t.End();
        Assert.Equal([
            "names a,c,d",
            "names a,c,d,attr.x,style.color,text",
            "a2 0.5",
            "c2 0.5",
            "d 0.5",
            "a2 1",
            "c2 1",
            "d 1",
        ], log);
    });

    // expected value from node d3@7.9.2
    [Fact]
    public void ExtraTransitionNamedInterrupts() => Run(async () =>
    {
        document.Body!.InnerHTML = "<p></p><p></p>";
        var all = document.QuerySelectorAll("p");
        DomEventTarget p1 = all[0], p2 = all[1];
        var ps = D3.SelectAll([p1, p2]);
        var log = new List<string>();
        // JS Object.values(p.__transition || {}): schedules in ascending id order.
        string states(DomEventTarget p) => TransitionSchedules.Of(p) is { } m
            ? string.Join(",", m.Select(kv => $"{Js.ToJsString(kv.Value.Name)}:{kv.Value.State}"))
            : "";
        void show(string label) => log.Add($"{label} now={Js.NumberToString(D3.Now())} p1={states(p1)} p2={states(p2)} activeA={(D3.Active(p1, "a") != null ? "yes" : "no")} activeNull={(D3.Active(p1) != null ? "yes" : "no")}");
        ps.Transition("a").Duration(100);
        ps.Transition("b").Duration(100);
        ps.Transition().Duration(100);
        show("created");
        await Timeout(30);
        show("running");
        D3.Interrupt(p1, "a");
        show("p1 a interrupted");
        ps.Interrupt("b");
        show("b interrupted");
        ps.Interrupt();
        show("null interrupted");
        ps.Interrupt("a");
        show("a interrupted");
        Assert.Equal([
            "created now=1017 p1=a:0,b:0,null:0 p2=a:0,b:0,null:0 activeA=no activeNull=no",
            "running now=1051 p1=a:4,b:4,null:4 p2=a:4,b:4,null:4 activeA=yes activeNull=yes",
            "p1 a interrupted now=1051 p1=b:4,null:4 p2=a:4,b:4,null:4 activeA=no activeNull=yes",
            "b interrupted now=1051 p1=null:4 p2=a:4,null:4 activeA=no activeNull=yes",
            "null interrupted now=1051 p1= p2=a:4 activeA=no activeNull=no",
            "a interrupted now=1051 p1= p2= activeA=no activeNull=no",
        ], log);
    });
}
