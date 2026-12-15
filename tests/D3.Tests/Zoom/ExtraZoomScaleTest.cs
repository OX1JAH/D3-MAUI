// Extra tests (no JS file): transform.rescaleX(scale) / transform.rescaleY(scale) with real d3-scale scales (linear,
// pow, sqrt, log, symlog, time, utc, identity, radial), compared bit for bit with node d3@7.9.2
// (data/zoom-scale.json, written by data/gen-zoom-scale.mjs). Gated: Zoom's isolated work project does not compile
// d3-scale; the full test project and .work/Cleanup4/ZoomScale.Work.csproj define HAS_SCALE.
#if HAS_SCALE
using System.Text.Json;

namespace D3Net.Tests;

public class ZoomScaleRescaleTest
{
    private static readonly Lazy<JsonElement> Cases = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Zoom", "data", "zoom-scale.json"))).RootElement);

    private static double N(JsonElement e) => Js.ToNumber(e.GetString());
    private static double[] Ns(JsonElement e) => e.EnumerateArray().Select(N).ToArray();
    private static string[] Strs(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()!).ToArray();

    // JS num(): String(+v), with -0 kept as "-0".
    private static string S(double v) => Js.IsNegativeZero(v) ? "-0" : Js.NumberToString(v);
    private static string[] Ss(IEnumerable<double> v) => v.Select(S).ToArray();

    private static DateTime Utc(int y, int mo, int d, int h = 0, int mi = 0) => new(y, mo, d, h, mi, 0, DateTimeKind.Utc);

    private static void Check<TScale>(
        JsonElement c, TScale s,
        Func<TScale, IEnumerable<double>> domain,
        Func<TScale, IEnumerable<double>> range,
        Func<TScale, double, double> map,
        Func<TScale, IEnumerable<double>> ticks)
        where TScale : class, IZoomScale<TScale>
    {
        var name = c.GetProperty("scale").GetString();
        var tk = Ns(c.GetProperty("t"));
        var t = new ZoomTransform(tk[0], tk[1], tk[2]);
        var samples = Ns(c.GetProperty("samples"));
        Assert.Equal(Strs(c.GetProperty("before")), Ss(domain(s)));
        foreach (var (axis, r) in new[] { ("x", t.RescaleX(s)), ("y", t.RescaleY(s)) })
        {
            var e = c.GetProperty(axis);
            var where = $"{name} {t} {axis}";
            Assert.NotSame(s, r);
            Assert.True(Strs(e.GetProperty("domain")).SequenceEqual(Ss(domain(r))), where + " domain");
            Assert.True(Strs(e.GetProperty("range")).SequenceEqual(Ss(range(r))), where + " range");
            Assert.True(Strs(e.GetProperty("values")).SequenceEqual(samples.Select(v => S(map(r, v)))), where + " values");
            var et = e.GetProperty("ticks");
            if (et.ValueKind != JsonValueKind.Null)
                Assert.True(Strs(et).SequenceEqual(Ss(ticks(r))), where + " ticks");
        }
        Assert.Equal(Strs(c.GetProperty("after")), Ss(domain(s))); // the original scale is not modified
    }

    private static void Quantitative<T>(JsonElement c, T s, Func<T, double[]> ticks)
        where T : QuantitativeScale<T, double, double> =>
        Check(c, s, x => x.Domain(), x => x.Range(), (x, v) => x.Invoke(v), ticks);

    private static void Time(JsonElement c, ScaleTime<double, double> s) =>
        Check(c, s, x => x.DomainJs().Select(d => d.GetTime()), x => x.Range(), (x, v) => x.Invoke(new JsDate(v)),
            x => x.TicksJs(5).Select(d => d.GetTime()));

    // expected value from node d3@7.9.2
    [Fact]
    public void RescaleXAndRescaleYMatchJsForEveryInvertibleContinuousScale()
    {
        var seen = new HashSet<string>();
        int n = 0;
        foreach (var c in Cases.Value.EnumerateArray())
        {
            var name = c.GetProperty("scale").GetString()!;
            seen.Add(name);
            switch (name)
            {
                case "linear": Quantitative(c, D3.ScaleLinear().Domain([0, 100]).Range([0, 960]), x => x.Ticks(5)); break;
                case "linearReversed": Quantitative(c, D3.ScaleLinear().Domain([-3.5, 17.25]).Range([500, 20]), x => x.Ticks(5)); break;
                case "linearClamped": Quantitative(c, D3.ScaleLinear().Domain([0, 10]).Range([0, 600]).Clamp(true), x => x.Ticks(5)); break;
                case "polylinear": Quantitative(c, D3.ScaleLinear().Domain([0, 50, 100]).Range([0, 300, 960]), x => x.Ticks(5)); break;
                case "linearRound": Quantitative(c, D3.ScaleLinear().Domain([0, 1]).RangeRound([0, 333]), x => x.Ticks(5)); break;
                case "pow": Quantitative(c, D3.ScalePow().Exponent(2).Domain([0, 10]).Range([0, 800]), x => x.Ticks(5)); break;
                case "powCube": Quantitative(c, D3.ScalePow().Exponent(3).Domain([-5, 5]).Range([-400, 400]), x => x.Ticks(5)); break;
                case "sqrt": Quantitative(c, D3.ScaleSqrt().Domain([0, 1e6]).Range([0, 50]), x => x.Ticks(5)); break;
                case "log": Quantitative(c, D3.ScaleLog().Domain([1, 1000]).Range([0, 600]), x => x.Ticks(5)); break;
                case "logBase2": Quantitative(c, D3.ScaleLog().Base(2).Domain([1, 1024]).Range([0, 960]), x => x.Ticks(5)); break;
                case "logNegative": Quantitative(c, D3.ScaleLog().Domain([-1000, -1]).Range([0, 600]), x => x.Ticks(5)); break;
                case "symlog": Quantitative(c, D3.ScaleSymlog().Domain([-100, 100]).Range([0, 500]), x => x.Ticks(5)); break;
                case "symlogConstant": Quantitative(c, D3.ScaleSymlog().Constant(2).Domain([0, 1e4]).Range([0, 960]), x => x.Ticks(5)); break;
                case "time": Time(c, D3.ScaleTime().Domain([Utc(2020, 1, 1, 8), Utc(2021, 1, 1, 8)]).Range([0, 960])); break;
                case "timeShort": Time(c, D3.ScaleTime().Domain([Utc(2024, 3, 10, 9), Utc(2024, 3, 10, 11)]).Range([600, 0])); break;
                case "utc": Time(c, D3.ScaleUtc().Domain([Utc(1999, 12, 31), Utc(2000, 1, 2)]).Range([0, 800])); break;
                case "identity":
                case "identityReversed":
                    Check(c, D3.ScaleIdentity(name == "identity" ? new double[] { 0, 960 } : [300, -20]),
                        x => x.Domain(), x => x.Range(), (x, v) => x.Invoke(v), x => x.Ticks(5));
                    break;
                case "radial":
                case "radialOffset":
                    Check(c, name == "radial" ? D3.ScaleRadial().Domain([0, 100]).Range([0, 200]) : D3.ScaleRadial().Domain([10, 20]).Range([30, 90]),
                        x => x.Domain(), x => x.Range(), (x, v) => x.Invoke(v), x => x.Ticks(5));
                    break;
                default: throw new InvalidOperationException("unknown scale " + name);
            }
            n++;
        }
        Assert.Equal(160, n);
        Assert.Equal(20, seen.Count);
    }

    // expected value from node d3@7.9.2:
    //   const t = d3.zoomIdentity.translate(10, 0).scale(2), x = d3.scaleLinear().domain([0, 100]).range([0, 960]);
    //   const x2 = t.rescaleX(x); x2.domain() → [-0.5208333333333333, 49.47916666666667]; x2.ticks(5) → [0, 10, 20, 30, 40]
    //   x2(25) → 489.9999999999999; x.domain() → [0, 100]
    [Fact]
    public void RescaleXReturnsTheScalesOwnTypeSoChainingWorks()
    {
        var t = D3.ZoomIdentity.Translate(10, 0).Scale(2);
        var x = D3.ScaleLinear().Domain([0, 100]).Range([0, 960]);
        ScaleLinear<double, double> x2 = t.RescaleX(x);
        Assert.Equal([-0.5208333333333333, 49.47916666666667], x2.Domain());
        Assert.Equal([0.0, 10, 20, 30, 40], x2.Ticks(5));
        Assert.Equal(489.9999999999999, x2.Invoke(25));
        Assert.Equal([0.0, 100], x.Domain());

        ScaleLog<double, double> l2 = t.RescaleY(D3.ScaleLog().Domain([1, 1000]).Range([0, 600]));
        ScaleTime<double, double> u2 = t.RescaleX(D3.ScaleUtc().Domain([Utc(2000, 1, 1), Utc(2000, 1, 2)]).Range([0, 960]));
        ScaleIdentity i2 = t.RescaleX(D3.ScaleIdentity([0, 960]));
        ScaleRadial r2 = t.RescaleY(D3.ScaleRadial().Domain([0, 100]).Range([0, 200]));
        Assert.NotNull(l2.TickFormat(5));
        Assert.Equal(DateTimeKind.Utc, u2.Domain()[0].Kind);
        Assert.Equal([0.0], i2.Ticks(1)); // JS: [0]
        Assert.False(r2.Round());
    }

    [Fact]
    public void TimeScaleInvertThroughTheInterfaceIsABoxedDateTimeOrAJsDateWhenNotRepresentable()
    {
        IZoomScale<ScaleTime<double, double>> s = D3.ScaleUtc().Domain([Utc(2000, 1, 1), Utc(2000, 1, 2)]).Range([0, 960]);
        Assert.Equal(Utc(2000, 1, 1, 12), Assert.IsType<DateTime>(s.Invert(480)));
        Assert.True(double.IsNaN(Assert.IsType<JsDate>(s.Invert(double.NaN)).GetTime()));
        Assert.Equal([0.0, 960], s.Range());
    }
}
#endif
