// Extra tests (no JS counterpart): the C# triangulation must be identical to the JS one, array for array.
// expected value from node: upstream/delaunator/index.js 5.1.0 with robust-predicates 3.0.3 from d3-main/node_modules,
// dumped to data/expected.json by .work/Delaunator/gen-data.mjs (coords as IEEE-754 hex bit patterns).
using System.Globalization;
using System.Text.Json;

namespace D3Net.Tests;

public class ExtraDelaunatorTest
{
    private sealed class Expected
    {
        public string[] coords { get; set; } = [];
        public uint[] triangles { get; set; } = [];
        public int[] halfedges { get; set; } = [];
        public uint[] hull { get; set; } = [];
        public int trianglesLen { get; set; }

        public double[] Coords() => coords.Select(h => BitConverter.UInt64BitsToDouble(ulong.Parse(h, NumberStyles.HexNumber, CultureInfo.InvariantCulture))).ToArray();
    }

    private static readonly Lazy<Dictionary<string, Expected>> all = new(() =>
        JsonSerializer.Deserialize<Dictionary<string, Expected>>(File.ReadAllText(TestPaths.Data("Delaunator", "data", "expected.json")))!);

    private static Expected E(string name) => all.Value[name];

    private static void AssertSame(Expected e, Delaunator d)
    {
        Assert.Equal(e.coords.Length, d.Coords.Length);
        var coords = e.Coords();
        for (var i = 0; i < coords.Length; i++)
            Assert.Equal(BitConverter.DoubleToInt64Bits(coords[i]), BitConverter.DoubleToInt64Bits(d.Coords[i]));
        Assert.Equal(e.triangles, d.Triangles);
        Assert.Equal(e.halfedges, d.Halfedges);
        Assert.Equal(e.hull, d.Hull);
        Assert.Equal(e.trianglesLen, d.trianglesLen);
    }

    public static TheoryData<string> Cases => new(
        "ukraine", "issue11", "issue13", "issue24", "issue43", "issue44", "issue98", "robustness1",
        "robustness1-div1e9", "robustness1-div100", "robustness1-mul100", "robustness1-mul1e9",
        "robustness2-first100", "robustness2", "robustness3", "robustness4", "empty", "one", "two", "collinear",
        "custom", "nan1", "nan2", "nan3", "inf1", "dups", "collinear-vertical", "grid", "random5000",
        "random-int-dups", "random-with-nan");

    // expected value from node delaunator@5.1.0 (upstream)
    [Theory]
    [MemberData(nameof(Cases))]
    public void OutputIsIdenticalToJs(string name)
    {
        var e = E(name);
        AssertSame(e, new Delaunator(e.Coords()));
    }

    // expected value from node delaunator@5.1.0 (upstream)
    [Fact]
    public void InputsMatchJs()
    {
        // JSON fixture parsing, the JS-side arithmetic on fixture points and the issue #98 point generation produce
        // the same doubles as in JS.
        static void Same(string name, double[][] pts) =>
            Assert.Equal(E(name).Coords().Select(BitConverter.DoubleToInt64Bits), pts.SelectMany(p => p).Select(BitConverter.DoubleToInt64Bits));
        Same("ukraine", DelaunatorTest.LoadJSON("ukraine"));
        Same("issue44", DelaunatorTest.LoadJSON("issue44"));
        Same("robustness2", DelaunatorTest.LoadJSON("robustness2"));
        var r1 = DelaunatorTest.LoadJSON("robustness1");
        Same("robustness1-div1e9", r1.Select(p => new[] { p[0] / 1e9, p[1] / 1e9 }).ToArray());
        Same("robustness1-mul1e9", r1.Select(p => new[] { p[0] * 1e9, p[1] * 1e9 }).ToArray());
        Same("issue98", DelaunatorTest.Issue98Points());
    }

    // expected value from node delaunator@5.1.0 (upstream)
    [Fact]
    public void UpdateAfterModifyingCoordsInPlaceIsIdenticalToJs()
    {
        var d = Delaunator.From(DelaunatorTest.LoadJSON("ukraine"));
        d.Coords[0] = 80;
        d.Coords[1] = 220;
        d.Update();
        AssertSame(E("ukraine-updated"), d);

        d = new Delaunator(E("issue98").Coords());
        d.Update();
        AssertSame(E("issue98-updated"), d);

        d = new Delaunator(E("random5000").Coords());
        AssertSame(E("random5000"), d);
        var moved = E("random5000-updated").Coords();
        System.Array.Copy(moved, d.Coords, moved.Length);
        d.Update();
        AssertSame(E("random5000-updated"), d);
    }

    // The JS EDGE_STACK is module-level; here it is per thread. Concurrent triangulations must not interfere.
    [Fact]
    public void ConcurrentTriangulationsGiveSameResults()
    {
        var e = E("random5000");
        var coords = e.Coords();
        var failures = 0;
        Parallel.For(0, 8, _ =>
        {
            var d = new Delaunator((double[])coords.Clone());
            if (!d.Triangles.SequenceEqual(e.triangles) || !d.Halfedges.SequenceEqual(e.halfedges)) Interlocked.Increment(ref failures);
        });
        Assert.Equal(0, failures);
    }
}
