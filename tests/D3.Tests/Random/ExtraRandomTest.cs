// Extra tests for d3-random (not in upstream): bit-exact sequences against node, argument handling and errors.
using System.Text.Json;

namespace D3Net.Tests;

public class ExtraRandomTest
{
    private static readonly Lazy<JsonElement> Data = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Random", "data", "sequences.json"))).RootElement);

    private static double FromHex(string h) => BitConverter.Int64BitsToDouble(unchecked((long)Convert.ToUInt64(h, 16)));

    // NaN payload/sign bits are not observable in JS (DataView writes may canonicalize them): all NaNs compare equal.
    private static bool SameBits(string expected, string actual) =>
        expected == actual || (double.IsNaN(FromHex(expected)) && double.IsNaN(FromHex(actual)));

    private static string ToHex(double x) => unchecked((ulong)BitConverter.DoubleToInt64Bits(x)).ToString("x16");

    private static double? Arg(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Null => null,
        JsonValueKind.Number => e.GetDouble(),
        JsonValueKind.String => e.GetString() switch
        {
            "NaN" => double.NaN,
            "Infinity" => double.PositiveInfinity,
            "-Infinity" => double.NegativeInfinity,
            var s => throw new InvalidOperationException("bad arg " + s),
        },
        _ => throw new InvalidOperationException("bad arg kind " + e.ValueKind),
    };

    private static double N(double? a) => a ?? throw new InvalidOperationException("required argument is null");

    // Builds d3[fn].source(source) and returns a function mapping an argument list (its length = JS arguments.length)
    // to a generator, exactly as `factory(...args)` in the node script.
    private static Func<double?[], Func<double>> Factory(string fn, Func<double> source)
    {
        switch (fn)
        {
            case "randomUniform":
            {
                var f = D3.RandomUniform.Source(source);
                return a => a.Length switch { 0 => f.Invoke(), 1 => f.Invoke(a[0]), _ => f.Invoke(a[0], a[1]) };
            }
            case "randomInt":
            {
                var f = D3.RandomInt.Source(source);
                return a => a.Length switch { 0 => f.Invoke(), 1 => f.Invoke(N(a[0])), _ => f.Invoke(N(a[0]), N(a[1])) };
            }
            case "randomNormal":
            {
                var f = D3.RandomNormal.Source(source);
                return a => f.Invoke(a.ElementAtOrDefault(0), a.ElementAtOrDefault(1));
            }
            case "randomLogNormal":
            {
                var f = D3.RandomLogNormal.Source(source);
                return a => f.Invoke(a.ElementAtOrDefault(0), a.ElementAtOrDefault(1));
            }
            case "randomBates":
            {
                var f = D3.RandomBates.Source(source);
                return a => f.Invoke(N(a[0]));
            }
            case "randomIrwinHall":
            {
                var f = D3.RandomIrwinHall.Source(source);
                return a => f.Invoke(N(a[0]));
            }
            case "randomExponential":
            {
                var f = D3.RandomExponential.Source(source);
                return a => f.Invoke(N(a[0]));
            }
            case "randomPareto":
            {
                var f = D3.RandomPareto.Source(source);
                return a => f.Invoke(N(a[0]));
            }
            case "randomBernoulli":
            {
                var f = D3.RandomBernoulli.Source(source);
                return a => f.Invoke(N(a[0]));
            }
            case "randomGeometric":
            {
                var f = D3.RandomGeometric.Source(source);
                return a => f.Invoke(N(a[0]));
            }
            case "randomBinomial":
            {
                var f = D3.RandomBinomial.Source(source);
                return a => f.Invoke(N(a[0]), N(a[1]));
            }
            case "randomGamma":
            {
                var f = D3.RandomGamma.Source(source);
                return a => f.Invoke(N(a[0]), a.ElementAtOrDefault(1));
            }
            case "randomBeta":
            {
                var f = D3.RandomBeta.Source(source);
                return a => f.Invoke(N(a[0]), N(a[1]));
            }
            case "randomWeibull":
            {
                var f = D3.RandomWeibull.Source(source);
                return a => f.Invoke(N(a[0]), a.ElementAtOrDefault(1), a.ElementAtOrDefault(2));
            }
            case "randomCauchy":
            {
                var f = D3.RandomCauchy.Source(source);
                return a => f.Invoke(a.ElementAtOrDefault(0), a.ElementAtOrDefault(1));
            }
            case "randomLogistic":
            {
                var f = D3.RandomLogistic.Source(source);
                return a => f.Invoke(a.ElementAtOrDefault(0), a.ElementAtOrDefault(1));
            }
            case "randomPoisson":
            {
                var f = D3.RandomPoisson.Source(source);
                return a => f.Invoke(N(a[0]));
            }
            default:
                throw new InvalidOperationException("unknown distribution " + fn);
        }
    }

    public static TheoryData<string> Distributions() => new()
    {
        "randomUniform", "randomInt", "randomNormal", "randomLogNormal", "randomBates", "randomIrwinHall",
        "randomExponential", "randomPareto", "randomBernoulli", "randomGeometric", "randomBinomial", "randomGamma",
        "randomBeta", "randomWeibull", "randomCauchy", "randomLogistic", "randomPoisson",
    };

    // expected values from node d3@7.9.2 (tests/D3.Tests/Random/data/gen-data.mjs)
    [Fact]
    public void RandomLcgMatchesNodeBitForBit()
    {
        var count = 0;
        foreach (var c in Data.Value.GetProperty("lcg").EnumerateArray())
        {
            var seed = FromHex(c.GetProperty("seedBits").GetString()!);
            var lcg = D3.RandomLcg(seed);
            var i = 0;
            foreach (var v in c.GetProperty("values").EnumerateArray())
            {
                var expected = v.GetString()!;
                var actual = ToHex(lcg());
                Assert.True(SameBits(expected, actual), $"randomLcg({Js.NumberToString(seed)}) draw {i}: expected {expected}, got {actual}");
                ++i;
                ++count;
            }
        }
        Assert.Equal(23 * 100, count);
    }

    // expected values from node d3@7.9.2 (tests/D3.Tests/Random/data/gen-data.mjs)
    [Theory]
    [MemberData(nameof(Distributions))]
    public void DistributionMatchesNodeBitForBit(string fn)
    {
        var cases = Data.Value.GetProperty("cases").EnumerateArray().Where(c => c.GetProperty("fn").GetString() == fn).ToList();
        Assert.Equal(3, cases.Count);
        foreach (var c in cases)
        {
            var seed = c.GetProperty("seed").GetDouble();
            var factory = Factory(fn, D3.RandomLcg(seed));
            foreach (var call in c.GetProperty("calls").EnumerateArray())
            {
                var args = call.GetProperty("args").EnumerateArray().Select(Arg).ToArray();
                var g = factory(args);
                var i = 0;
                foreach (var v in call.GetProperty("values").EnumerateArray())
                {
                    var expected = v.GetString()!;
                    var actual = ToHex(g());
                    Assert.True(SameBits(expected, actual),
                        $"{fn}.source(randomLcg({Js.NumberToString(seed)}))({string.Join(", ", args.Select(a => a is null ? "undefined" : Js.NumberToString(a.Value)))}) draw {i}: expected {expected} ({Js.NumberToString(FromHex(expected))}), got {actual} ({Js.NumberToString(FromHex(actual))})");
                    ++i;
                }
            }
        }
    }

    // expected values from node d3@7.9.2: RangeError messages
    [Fact]
    public void InvalidParametersThrowWithTheJsMessages()
    {
        Assert.Equal("invalid p", Assert.Throws<ArgumentOutOfRangeException>(() => D3.RandomBernoulli.Invoke(-0.1)).Message);
        Assert.Equal("invalid p", Assert.Throws<ArgumentOutOfRangeException>(() => D3.RandomBernoulli.Invoke(1.1)).Message);
        Assert.Equal("invalid p", Assert.Throws<ArgumentOutOfRangeException>(() => D3.RandomGeometric.Invoke(-1)).Message);
        Assert.Equal("invalid p", Assert.Throws<ArgumentOutOfRangeException>(() => D3.RandomGeometric.Invoke(2)).Message);
        Assert.Equal("invalid alpha", Assert.Throws<ArgumentOutOfRangeException>(() => D3.RandomPareto.Invoke(-1)).Message);
        Assert.Equal("invalid k", Assert.Throws<ArgumentOutOfRangeException>(() => D3.RandomGamma.Invoke(-1)).Message);
        Assert.Equal("invalid k", Assert.Throws<ArgumentOutOfRangeException>(() => D3.RandomBeta.Invoke(-1, 1)).Message);
        // NaN passes the checks, as in JS
        Assert.True(double.IsNaN(D3.RandomBernoulli.Invoke(double.NaN)()));
    }

    [Fact]
    public void DefaultSourceDistributionsProduceValuesInRange()
    {
        for (var i = 0; i < 1000; ++i)
        {
            var u = D3.RandomUniform.Invoke()();
            Assert.True(u >= 0 && u < 1);
            var n = D3.RandomInt.Invoke(3, 7)();
            Assert.True(n >= 3 && n < 7 && n == Math.Floor(n));
            Assert.True(D3.RandomBernoulli.Invoke(0.5)() is 0 or 1);
            Assert.True(D3.RandomExponential.Invoke(1)() >= 0);
            Assert.True(D3.RandomGamma.Invoke(2)() > 0);
            var b = D3.RandomBeta.Invoke(2, 3)();
            Assert.True(b >= 0 && b <= 1);
            Assert.True(D3.RandomPoisson.Invoke(3)() >= 0);
            Assert.True(double.IsFinite(D3.RandomNormal.Invoke()()));
            var l = D3.RandomLcg()();
            Assert.True(l >= 0 && l < 1);
        }
    }

    [Fact]
    public void RandomBates0ReturnsTheSourceItselfAndSourceReturnsANewFactory()
    {
        Func<double> source = () => 0.25;
        var bates = D3.RandomBates.Source(source);
        Assert.Same(source, bates.Invoke(0));
        Assert.NotSame(D3.RandomBates, bates);
        Assert.NotSame(bates, bates.Source(source));
        Assert.Same(D3.RandomBates, D3.RandomBates);
    }

    // expected values from node d3@7.9.2: randomUniform(undefined) has arguments.length 1, so max = min = 0
    [Fact]
    public void RandomUniformArgumentCountMatters()
    {
        var src = D3.RandomLcg(0.42);
        Assert.Equal(0, D3.RandomUniform.Source(src).Invoke((double?)null)());
        Assert.True(double.IsNaN(D3.RandomInt.Source(src).Invoke()()));
    }

    // expected values from d3-array/test/shuffle-test.js (checks the API the gated Array ShuffleTest expects)
    [Fact]
    public void ShufflerWithRandomLcgMatchesD3ArrayShuffleTest()
    {
        var numbers = new double[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        var shuffle = D3.Shuffler(D3.RandomLcg(0.9051667019185816));
        Assert.Same(numbers, shuffle.Invoke(numbers));
        Assert.Equal(new double[] { 7, 4, 5, 3, 9, 0, 6, 1, 2, 8 }, numbers);

        numbers = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
        Assert.Same(numbers, D3.Shuffler(D3.RandomLcg(0.9051667019185816)).Invoke(numbers, 4));
        Assert.Equal(new double[] { 0, 1, 2, 3, 8, 7, 6, 4, 5, 9 }, numbers);

        numbers = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
        Assert.Same(numbers, D3.Shuffler(D3.RandomLcg(0.9051667019185816)).Invoke(numbers, 3, 8));
        Assert.Equal(new double[] { 0, 1, 2, 5, 6, 3, 4, 7, 8, 9 }, numbers);
    }
}
