// Extra tests (no JS counterpart): bit-exact agreement with the real JS robust-predicates 3.0.3.
// Every expected value from node robust-predicates@3.0.3 (d3-main/node_modules), dumped as IEEE-754 bit patterns by
// .work/RobustPredicates/gen-data.mjs.
using static D3Net.RobustPredicates;
using static D3Net.Tests.RobustPredicatesTestData;

namespace D3Net.Tests;

public class ExtraRobustPredicatesTest
{
    private static double Eval(string name, bool fast, double[] a) => (name, fast) switch
    {
        ("orient2d", false) => Orient2D(a[0], a[1], a[2], a[3], a[4], a[5]),
        ("orient2d", true) => Orient2DFast(a[0], a[1], a[2], a[3], a[4], a[5]),
        ("orient3d", false) => Orient3D(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10], a[11]),
        ("orient3d", true) => Orient3DFast(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10], a[11]),
        ("incircle", false) => InCircle(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7]),
        ("incircle", true) => InCircleFast(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7]),
        ("insphere", false) => InSphere(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10], a[11], a[12], a[13], a[14]),
        ("insphere", true) => InSphereFast(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[8], a[9], a[10], a[11], a[12], a[13], a[14]),
        _ => throw new ArgumentException(name),
    };

    private static int Arity(string name) => name switch
    {
        "orient2d" => 6, "orient3d" => 12, "incircle" => 8, "insphere" => 15, _ => throw new ArgumentException(name),
    };

    private static void AssertExact(string name, string file)
    {
        var n = Arity(name);
        var rows = Hex(file);
        Assert.NotEmpty(rows);
        var line = 0;
        foreach (var row in rows)
        {
            line++;
            var args = row.Take(n).ToArray();
            var robust = Eval(name, false, args);
            var fast = Eval(name, true, args);
            Assert.True(SameBits(robust, row[n]), $"{file}:{line} {name}");
            Assert.True(SameBits(fast, row[n + 1]), $"{file}:{line} {name}fast");
        }
    }

    // expected value from node robust-predicates@3.0.3
    [Theory]
    [InlineData("orient2d")]
    [InlineData("orient3d")]
    [InlineData("incircle")]
    [InlineData("insphere")]
    public void FixtureValuesAreBitIdenticalToJs(string name) => AssertExact(name, $"{name}-fixtures-values.txt");

    // expected value from node robust-predicates@3.0.3
    [Theory]
    [InlineData("orient2d")]
    [InlineData("orient3d")]
    [InlineData("incircle")]
    [InlineData("insphere")]
    public void NearDegenerateStressValuesAreBitIdenticalToJs(string name) => AssertExact(name, $"{name}-stress-values.txt");

    // expected value from node robust-predicates@3.0.3. Inputs that reach the final, most precise stage of the adaptive
    // algorithm (orient2dadapt's last expansion sum, orient3dadapt's final tail additions, insphereexact).
    [Theory]
    [InlineData("orient2d")]
    [InlineData("orient3d")]
    [InlineData("insphere")]
    public void FinalAdaptiveStageValuesAreBitIdenticalToJs(string name) => AssertExact(name, $"{name}-deep-values.txt");

    // The fixture decimal strings parse (double.Parse, invariant) to exactly the doubles JS Number() produces.
    [Theory]
    [InlineData("orient2d")]
    [InlineData("orient3d")]
    [InlineData("incircle")]
    [InlineData("insphere")]
    public void FixtureParsingMatchesJsNumber(string name)
    {
        var n = Arity(name);
        var parsed = Fixture(name);
        var dumped = Hex($"{name}-fixtures-values.txt");
        Assert.Equal(dumped.Count, parsed.Count);
        for (var i = 0; i < parsed.Count; i++)
            for (var k = 0; k < n; k++)
                Assert.True(SameBits(parsed[i].Values[k + 1], dumped[i][k]), $"{name} line {i + 1} arg {k}");
    }

    // The JS module-level scratch buffers are per-thread in C#: concurrent callers get the same results.
    [Fact]
    public void ConcurrentCallsGiveSameResults()
    {
        var names = new[] { "orient2d", "orient3d", "incircle", "insphere" };
        var data = names.ToDictionary(nm => nm, nm => Hex($"{nm}-stress-values.txt"));
        var failures = 0;
        Parallel.For(0, 16, t =>
        {
            foreach (var nm in names)
            {
                var n = Arity(nm);
                foreach (var row in data[nm])
                    if (!SameBits(Eval(nm, false, row.Take(n).ToArray()), row[n])) Interlocked.Increment(ref failures);
            }
        });
        Assert.Equal(0, failures);
    }

    // Edge cases of IEEE semantics (NaN/Infinity propagate as in JS). Expected values from node robust-predicates@3.0.3:
    // orient2d(NaN,0,1,1,0,1) = NaN; orient2d(Infinity,0,1,1,0,1) = NaN; incircle(0,0,1,0,0,1,Infinity,0) = NaN;
    // orient2d(0,0,0,0,0,0) = 0; insphere(0,0,0, 0,0,0, 0,0,0, 0,0,0, 0,0,0) = -0 (JS negates the adaptive result).
    [Fact]
    public void NonFiniteAndDegenerateInputs()
    {
        Assert.True(double.IsNaN(Orient2D(double.NaN, 0, 1, 1, 0, 1)));
        Assert.True(double.IsNaN(Orient2D(double.PositiveInfinity, 0, 1, 1, 0, 1)));
        Assert.True(double.IsNaN(InCircle(0, 0, 1, 0, 0, 1, double.PositiveInfinity, 0)));
        Assert.True(SameBits(Orient2D(0, 0, 0, 0, 0, 0), 0.0));
        Assert.True(SameBits(InSphere(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0), -0.0));
    }
}
