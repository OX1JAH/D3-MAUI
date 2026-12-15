// Extra tests: full node state after 0, 1, 10, 100 and 300 ticks for many scenarios, compared bit for bit.
// expected value from node d3@7.9.2 (generator: data/gen-scenarios.mjs, run from d3-main with node --input-type=module)
using System.Text.Json;

namespace D3Net.Tests;

public class ExtraForceScenarioTest
{
    private sealed class Node : ForceNode
    {
        public string Id = "";
        public double Group;
    }

    private static readonly Lazy<JsonElement[]> Scenarios = new(() =>
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Force", "data", "scenarios.json")));
        return doc.RootElement.EnumerateArray().Select(e => e.Clone()).ToArray();
    });

    public static TheoryData<string> Names()
    {
        var data = new TheoryData<string>();
        foreach (var s in Scenarios.Value) data.Add(s.GetProperty("spec").GetProperty("name").GetString()!);
        return data;
    }

    // Accessor table; mirrors `fns` in gen.mjs.
    private static Func<Node, int, IReadOnlyList<Node>, double> NodeFn(string name) => name switch
    {
        "radiusMod7" => (d, i, _) => 3 + (i % 7) * 2,
        "xGroup" => (d, i, _) => d.Group * 100,
        "yGroup" => (d, i, _) => (d.Group % 2) * 80 - 40,
        "strengthGroup" => (d, i, _) => 0.05 + d.Group * 0.02,
        "radiusAlt" => (d, i, _) => i % 2 != 0 ? 100 : 200,
        "radiusNaNEvery5" => (d, i, _) => i % 5 == 0 ? double.NaN : 150,
        "chargeIndex" => (d, i, _) => -10 - (i % 5) * 8,
        "chargeMixed" => (d, i, _) => i % 4 == 0 ? 20 : -25,
        "chargeZeroSome" => (d, i, _) => i % 3 == 0 ? 0 : -30,
        "xNaNOdd" => (d, i, _) => i % 2 != 0 ? double.NaN : 50,
        _ => throw new ArgumentException(name),
    };

    private static Func<ForceLinkDatum, int, IReadOnlyList<ForceLinkDatum>, double> LinkFn(string name) => name switch
    {
        "linkDist" => (l, i, _) => 20 + (i % 4) * 15,
        "linkStrength" => (l, i, _) => 0.3 + (((Node)l.Source!).Index % 3) * 0.2,
        _ => throw new ArgumentException(name),
    };

    private static Func<double> RandomSource(string name)
    {
        Assert.Equal("lcg2", name);
        double s = 12345;
        return () => (s = (s * 69069 + 1) % 4294967296) / 4294967296;
    }

    private static bool Has(JsonElement e, string p, out JsonElement v) => e.TryGetProperty(p, out v) && v.ValueKind != JsonValueKind.Null;

    private static IForce<Node> MakeForce(JsonElement f)
    {
        JsonElement v;
        switch (f.GetProperty("type").GetString())
        {
            case "manyBody":
            {
                var m = D3.ForceManyBody<Node>();
                if (Has(f, "strength", out v)) { if (v.ValueKind == JsonValueKind.String) m.Strength(NodeFn(v.GetString()!)); else m.Strength(v.GetDouble()); }
                if (Has(f, "theta", out v)) m.Theta(v.GetDouble());
                if (Has(f, "distanceMin", out v)) m.DistanceMin(v.GetDouble());
                if (Has(f, "distanceMax", out v)) m.DistanceMax(v.GetDouble());
                return m;
            }
            case "link":
            {
                var l = D3.ForceLink<Node>();
                bool byId = Has(f, "id", out _);
                if (byId) l.Id(d => d.Id);
                l.Links(f.GetProperty("links").EnumerateArray().Select(p =>
                {
                    int s = p[0].GetInt32(), t = p[1].GetInt32();
                    return byId ? new ForceLinkDatum("n" + s, "n" + t) : new ForceLinkDatum(s, t);
                }).ToList());
                if (Has(f, "distance", out v)) { if (v.ValueKind == JsonValueKind.String) l.Distance(LinkFn(v.GetString()!)); else l.Distance(v.GetDouble()); }
                if (Has(f, "strength", out v)) { if (v.ValueKind == JsonValueKind.String) l.Strength(LinkFn(v.GetString()!)); else l.Strength(v.GetDouble()); }
                if (Has(f, "iterations", out v)) l.Iterations(v.GetDouble());
                return l;
            }
            case "center":
            {
                var c = D3.ForceCenter<Node>(Has(f, "x", out v) ? v.GetDouble() : null, Has(f, "y", out v) ? v.GetDouble() : null);
                if (Has(f, "strength", out v)) c.Strength(v.GetDouble());
                return c;
            }
            case "collide":
            {
                var c = D3.ForceCollide<Node>();
                if (Has(f, "radius", out v)) { if (v.ValueKind == JsonValueKind.String) c.Radius(NodeFn(v.GetString()!)); else c.Radius(v.GetDouble()); }
                if (Has(f, "strength", out v)) c.Strength(v.GetDouble());
                if (Has(f, "iterations", out v)) c.Iterations(v.GetDouble());
                return c;
            }
            case "x":
            {
                var x = D3.ForceX<Node>();
                if (Has(f, "x", out v)) { if (v.ValueKind == JsonValueKind.String) x.X(NodeFn(v.GetString()!)); else x.X(v.GetDouble()); }
                if (Has(f, "strength", out v)) { if (v.ValueKind == JsonValueKind.String) x.Strength(NodeFn(v.GetString()!)); else x.Strength(v.GetDouble()); }
                return x;
            }
            case "y":
            {
                var y = D3.ForceY<Node>();
                if (Has(f, "y", out v)) { if (v.ValueKind == JsonValueKind.String) y.Y(NodeFn(v.GetString()!)); else y.Y(v.GetDouble()); }
                if (Has(f, "strength", out v)) { if (v.ValueKind == JsonValueKind.String) y.Strength(NodeFn(v.GetString()!)); else y.Strength(v.GetDouble()); }
                return y;
            }
            case "radial":
            {
                double? cx = Has(f, "x", out v) ? v.GetDouble() : null, cy = Has(f, "y", out v) ? v.GetDouble() : null;
                var rv = f.GetProperty("radius");
                var r = rv.ValueKind == JsonValueKind.String ? D3.ForceRadial<Node>(NodeFn(rv.GetString()!), cx, cy) : D3.ForceRadial<Node>(rv.GetDouble(), cx, cy);
                if (Has(f, "strength", out v)) { if (v.ValueKind == JsonValueKind.String) r.Strength(NodeFn(v.GetString()!)); else r.Strength(v.GetDouble()); }
                return r;
            }
        }
        throw new ArgumentException(f.ToString());
    }

    // NaN payloads are not observable in JS (V8 writes the canonical 7ff8… NaN); every NaN compares as that one.
    private static string Hex(double x) => double.IsNaN(x) ? "7ff8000000000000" : BitConverter.DoubleToUInt64Bits(x).ToString("x16");

    private static void AssertSnapshot(string name, JsonElement cp, ForceSimulation<Node> sim, List<Node> nodes)
    {
        int ticks = cp.GetProperty("ticks").GetInt32();
        Assert.True(cp.GetProperty("alpha").GetString() == Hex(sim.Alpha()), $"{name} @{ticks}: alpha");
        var expected = cp.GetProperty("nodes");
        Assert.Equal(expected.GetArrayLength(), nodes.Count);
        int i = 0;
        foreach (var e in expected.EnumerateArray())
        {
            var d = nodes[i];
            string actual = $"[{d.Index},{Hex(d.X)},{Hex(d.Y)},{Hex(d.Vx)},{Hex(d.Vy)}]";
            string exp = $"[{e[0].GetInt32()},{e[1].GetString()},{e[2].GetString()},{e[3].GetString()},{e[4].GetString()}]";
            Assert.True(exp == actual, $"{name} @{ticks} node {i}: expected {exp}, got {actual}");
            ++i;
        }
    }

    // A private scheduler: the simulation's timer never touches the global timer queue, so these tests are
    // deterministic and need no D3TimerCollection.
    private static TimerScheduler NewScheduler() => new(new ManualTimerHost());

    [Theory]
    [MemberData(nameof(Names))]
    public void ScenarioMatchesNodeBitForBit(string name)
    {
        var sc = Scenarios.Value.Single(s => s.GetProperty("spec").GetProperty("name").GetString() == name);
        var spec = sc.GetProperty("spec");
        var result = sc.GetProperty("result");
        JsonElement v;

        int n = spec.GetProperty("n").GetInt32();
        var nodes = new List<Node>();
        for (var i = 0; i < n; ++i)
        {
            var d = new Node { Id = "n" + i, Group = i % 4 };
            if (Has(spec, "positions", out _)) { d.X = ((i * 37) % 101) - 50 + 0.25 * i; d.Y = ((i * 53) % 97) - 48 - 0.5 * i; }
            if (Has(spec, "coincident", out _)) { d.X = 0; d.Y = 0; }
            nodes.Add(d);
        }
        if (Has(spec, "fixed", out v))
        {
            foreach (var fx in v.EnumerateArray())
            {
                int i = fx[0].GetInt32();
                if (fx[1].ValueKind != JsonValueKind.Null) nodes[i].Fx = fx[1].GetDouble();
                if (fx[2].ValueKind != JsonValueKind.Null) nodes[i].Fy = fx[2].GetDouble();
            }
        }

        var sim = D3.ForceSimulation(nodes, NewScheduler()).Stop();
        if (Has(spec, "random", out v)) sim.RandomSource(RandomSource(v.GetString()!));
        if (Has(spec, "alphaDecay", out v)) sim.AlphaDecay(v.GetDouble());
        if (Has(spec, "velocityDecay", out v)) sim.VelocityDecay(v.GetDouble());
        if (Has(spec, "alphaTarget", out v)) sim.AlphaTarget(v.GetDouble());
        if (Has(spec, "alphaMin", out v)) sim.AlphaMin(v.GetDouble());
        var forceNames = new List<string>();
        int k = 0;
        foreach (var f in spec.GetProperty("forces").EnumerateArray())
        {
            string fname = f.GetProperty("type").GetString() + k++;
            forceNames.Add(fname);
            sim.Force(fname, MakeForce(f));
        }

        var cps = result.GetProperty("checkpoints").EnumerateArray().ToArray();
        AssertSnapshot(name, cps[0], sim, nodes);
        int done = 0, c = 1;
        foreach (var t in new[] { 1, 10, 100, 300 })
        {
            sim.Tick(t - done); done = t;
            if (t == 100 && Has(spec, "after100", out v))
            {
                foreach (var a in v.EnumerateArray())
                {
                    switch (a.GetProperty("op").GetString())
                    {
                        case "alpha": sim.Alpha(a.GetProperty("value").GetDouble()); break;
                        case "velocityDecay": sim.VelocityDecay(a.GetProperty("value").GetDouble()); break;
                        case "collideRadius": sim.Force<ForceCollide<Node>>(a.GetProperty("name").GetString()!)!.Radius(a.GetProperty("value").GetDouble()); break;
                        case "removeForce": sim.Force(a.GetProperty("name").GetString()!, null); break;
                        case "fix": nodes[a.GetProperty("i").GetInt32()].Fx = a.GetProperty("fx").GetDouble(); nodes[a.GetProperty("i").GetInt32()].Fy = a.GetProperty("fy").GetDouble(); break;
                        case "unfix": nodes[a.GetProperty("i").GetInt32()].Fx = null; nodes[a.GetProperty("i").GetInt32()].Fy = null; break;
                        default: throw new ArgumentException(a.ToString());
                    }
                }
            }
            AssertSnapshot(name, cps[c++], sim, nodes);
        }

        foreach (var q in result.GetProperty("finds").EnumerateArray())
        {
            double x = q[0].GetDouble(), y = q[1].GetDouble();
            double? r = q[2].ValueKind == JsonValueKind.Null ? null : q[2].GetDouble();
            var found = sim.Find(x, y, r);
            Assert.True(q[3].GetInt32() == (found?.Index ?? -1), $"{name}: find({x}, {y}, {r})");
        }

        var expectedLinks = result.GetProperty("links").EnumerateArray().ToArray();
        var actualLinks = forceNames.Select(fn => (fn, force: sim.Force<ForceLink<Node, ForceLinkDatum>>(fn))).Where(p => p.force != null).ToArray();
        Assert.Equal(expectedLinks.Length, actualLinks.Length);
        for (var j = 0; j < expectedLinks.Length; ++j)
        {
            Assert.Equal(expectedLinks[j].GetProperty("name").GetString(), actualLinks[j].fn);
            var links = actualLinks[j].force!.Links();
            var ends = expectedLinks[j].GetProperty("endpoints").EnumerateArray().ToArray();
            Assert.Equal(ends.Length, links.Count);
            for (var i = 0; i < ends.Length; ++i)
            {
                Assert.Equal(ends[i][0].GetInt32(), links[i].Index);
                Assert.Equal(ends[i][1].GetInt32(), ((Node)links[i].Source!).Index);
                Assert.Equal(ends[i][2].GetInt32(), ((Node)links[i].Target!).Index);
            }
        }
    }
}
