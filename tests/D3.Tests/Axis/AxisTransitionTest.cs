// Extra tests (no upstream counterpart): axis(transition), i.e. JS transition.call(axis), against node d3@7.9.2 + jsdom 21
// run on the same virtual clock as TransitionTestLoop (start 1000, priming wake, frames = setTimeout(f, 17)).
// Generators: .work/Axis/gen-special.mjs (mid/end states) and .work/Cleanup3/axis/oracle.mjs (every frame).
// jsdom lacks SVGGraphicsElement.transform, so both generators shim transform.baseVal.consolidate() for
// translate(x,y) values as a browser computes them (oracle.mjs also stores the arguments as floats, like SVGTransform).
using System.Text.Json.Nodes;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class AxisTransitionTest : TransitionJsdomTest
{
    private static readonly Lazy<JsonObject> Expected = new(() =>
        JsonNode.Parse(File.ReadAllText(TestPaths.Data("Axis", "data", "extra-axis-special.json")))!.AsObject());

    private static readonly Lazy<JsonObject> Frames = new(() =>
        JsonNode.Parse(File.ReadAllText(TestPaths.Data("Axis", "data", "extra-axis-transition.json")))!.AsObject());

    private static string Html(Selection svg) => ((DomElement)svg.Node()!).OuterHTML;

    // axis(transition): the state right after transition.call(axis) (entering ticks at the old scale's positions with
    // opacity 1e-6; everything else is set by the transition's tweens) and the state when the transition has ended
    // (exiting ticks removed; transforms written by interpolateTransformSvg, hence "translate(50.5, 0)" with a space).
    // expected value from node d3@7.9.2 (+ jsdom 21)
    [Theory]
    [InlineData("bottom")]
    [InlineData("left")]
    public void AxisCalledWithATransitionAnimatesLikeJs(string orient) => Run(async () =>
    {
        var expected = Expected.Value["transition-" + orient]!;
        var scale = D3.ScaleLinear().Range([0, 500]);
        var axis = orient == "bottom" ? D3.AxisBottom(scale) : D3.AxisLeft(scale);
        var svg = D3.Create("svg");
        var g = svg.Append("g").Call(axis);
        scale.Domain([0, 2]);
        var t = g.Transition().Duration(50);
        t.Call(axis);
        Assert.Equal((string)expected["mid"]!, Html(svg));
        await t.End();
        Assert.Equal((string)expected["end"]!, Html(svg));
    });

    // Every frame of the animation for entering, updating and exiting ticks: the markup right after
    // transition.call(axis) (t = 0), the markup seen by a d3.timer created after the call at each frame (mid
    // states, with the default cubic easing or linear easing, a delay, finite and non-finite exit positions),
    // and the markup when transition.end() resolves.
    // expected value from node d3@7.9.2 (+ jsdom 21)
    [Theory]
    [InlineData("linear-bottom")]
    [InlineData("linear-left")]
    [InlineData("linear-top-shrink")]
    [InlineData("band-right")]
    public void AxisTransitionFramesMatchJs(string name) => Run(async () =>
    {
        var spec = Frames.Value["cases"]!.AsArray().Single(c => (string)c!["name"]! == name)!;
        var expected = Frames.Value["result"]![name]!;
        string orient = (string)spec["orient"]!;
        bool band = (string)spec["scale"]! == "band";

        Axis axis;
        Action setDomain1;
        if (band)
        {
            var scale = D3.ScaleBand<string>().Domain(spec["d0"]!.AsArray().Select(v => (string)v!)).Range([0, 300]);
            axis = Make(orient, AxisScale.From(scale));
            setDomain1 = () => scale.Domain(spec["d1"]!.AsArray().Select(v => (string)v!));
        }
        else
        {
            var scale = D3.ScaleLinear().Domain(spec["d0"]!.AsArray().Select(v => (double)v!)).Range([0, 300]);
            axis = Make(orient, AxisScale.From(scale));
            setDomain1 = () => scale.Domain(spec["d1"]!.AsArray().Select(v => (double)v!));
        }

        var svg = D3.Create("svg");
        var g = svg.Append("g").Call(axis);
        Assert.Equal((string)expected["before"]!, Html(svg));
        setDomain1();
        var t = g.Transition().Duration((double)spec["duration"]!);
        if (spec["delay"] is JsonNode delay) t = t.Delay((double)delay);
        if (spec["linear"] is JsonNode linear && (bool)linear) t = t.Ease(D3.EaseLinear);
        t.Call(axis);
        Assert.Equal((string)expected["start"]!, Html(svg));

        var frames = new List<string>();
        double t0 = D3.Now();
        var probe = D3.Timer(_ => frames.Add("+" + Js.NumberToString(D3.Now() - t0) + " " + Html(svg)));
        await t.End();
        probe.Stop();
        Assert.Equal(expected["frames"]!.AsArray().Select(f => (string)f!), frames);
        Assert.Equal((string)expected["end"]!, Html(svg));
    });

    private static Axis Make(string orient, IAxisScale scale) => orient switch
    {
        "top" => D3.AxisTop(scale),
        "right" => D3.AxisRight(scale),
        "bottom" => D3.AxisBottom(scale),
        _ => D3.AxisLeft(scale),
    };
}
