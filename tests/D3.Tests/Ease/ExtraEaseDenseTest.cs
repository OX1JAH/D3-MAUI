// Extra tests (not in upstream, added in Cleanup 2): every easing, bit-exact, on 754 inputs each
// (a 1/400 grid of [0, 1], points outside [0, 1], 300 pseudo-random points and special values).
// expected value from node d3@7.9.2 (generator: .work/Cleanup2/ease-dense.mjs, run with cwd d3-main;
// data: tests/D3.Tests/Ease/data/dense.json, doubles stored as 16-hex-digit bit patterns).
using System.Text.Json;

namespace D3Net.Tests;

public class EaseExtraDenseTest
{
    private static readonly Dictionary<string, Func<double, double>> Easings = new()
    {
        ["easeBack"] = D3.EaseBack.Invoke,
        ["easeBackIn"] = D3.EaseBackIn.Invoke,
        ["easeBackInOut"] = D3.EaseBackInOut.Invoke,
        ["easeBackOut"] = D3.EaseBackOut.Invoke,
        ["easeBounce"] = D3.EaseBounce,
        ["easeBounceIn"] = D3.EaseBounceIn,
        ["easeBounceInOut"] = D3.EaseBounceInOut,
        ["easeBounceOut"] = D3.EaseBounceOut,
        ["easeCircle"] = D3.EaseCircle,
        ["easeCircleIn"] = D3.EaseCircleIn,
        ["easeCircleInOut"] = D3.EaseCircleInOut,
        ["easeCircleOut"] = D3.EaseCircleOut,
        ["easeCubic"] = D3.EaseCubic,
        ["easeCubicIn"] = D3.EaseCubicIn,
        ["easeCubicInOut"] = D3.EaseCubicInOut,
        ["easeCubicOut"] = D3.EaseCubicOut,
        ["easeElastic"] = D3.EaseElastic.Invoke,
        ["easeElasticIn"] = D3.EaseElasticIn.Invoke,
        ["easeElasticInOut"] = D3.EaseElasticInOut.Invoke,
        ["easeElasticOut"] = D3.EaseElasticOut.Invoke,
        ["easeExp"] = D3.EaseExp,
        ["easeExpIn"] = D3.EaseExpIn,
        ["easeExpInOut"] = D3.EaseExpInOut,
        ["easeExpOut"] = D3.EaseExpOut,
        ["easeLinear"] = D3.EaseLinear,
        ["easePoly"] = D3.EasePoly.Invoke,
        ["easePolyIn"] = D3.EasePolyIn.Invoke,
        ["easePolyInOut"] = D3.EasePolyInOut.Invoke,
        ["easePolyOut"] = D3.EasePolyOut.Invoke,
        ["easeQuad"] = D3.EaseQuad,
        ["easeQuadIn"] = D3.EaseQuadIn,
        ["easeQuadInOut"] = D3.EaseQuadInOut,
        ["easeQuadOut"] = D3.EaseQuadOut,
        ["easeSin"] = D3.EaseSin,
        ["easeSinIn"] = D3.EaseSinIn,
        ["easeSinInOut"] = D3.EaseSinInOut,
        ["easeSinOut"] = D3.EaseSinOut,
        ["easePolyIn.exponent(2.5)"] = D3.EasePolyIn.Exponent(2.5).Invoke,
        ["easePolyOut.exponent(0.5)"] = D3.EasePolyOut.Exponent(0.5).Invoke,
        ["easePolyInOut.exponent(4)"] = D3.EasePolyInOut.Exponent(4).Invoke,
        ["easePolyIn.exponent(0.3)"] = D3.EasePolyIn.Exponent(0.3).Invoke,
        ["easeBackIn.overshoot(3)"] = D3.EaseBackIn.Overshoot(3).Invoke,
        ["easeBackOut.overshoot(0.5)"] = D3.EaseBackOut.Overshoot(0.5).Invoke,
        ["easeBackInOut.overshoot(2)"] = D3.EaseBackInOut.Overshoot(2).Invoke,
        ["easeElasticIn.amplitude(1.3).period(0.45)"] = D3.EaseElasticIn.Amplitude(1.3).Period(0.45).Invoke,
        ["easeElasticOut.amplitude(2)"] = D3.EaseElasticOut.Amplitude(2).Invoke,
        ["easeElasticInOut.period(0.6)"] = D3.EaseElasticInOut.Period(0.6).Invoke,
        ["easeElasticIn.amplitude(0.5).period(0.1)"] = D3.EaseElasticIn.Amplitude(0.5).Period(0.1).Invoke,
        ["easeElasticOut.amplitude(3.7).period(1.9)"] = D3.EaseElasticOut.Amplitude(3.7).Period(1.9).Invoke,
        ["easeElasticInOut.amplitude(1.01).period(0.07)"] = D3.EaseElasticInOut.Amplitude(1.01).Period(0.07).Invoke,
    };

    private static double FromHex(string hex) => BitConverter.Int64BitsToDouble(unchecked((long)Convert.ToUInt64(hex, 16)));

    public static TheoryData<string> Names()
    {
        var data = new TheoryData<string>();
        foreach (var name in Easings.Keys) data.Add(name);
        return data;
    }

    // expected value from node d3@7.9.2
    [Theory]
    [MemberData(nameof(Names))]
    public void EasingMatchesNodeBitExactly(string name)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Ease", "data", "dense.json")));
        var ts = doc.RootElement.GetProperty("t").EnumerateArray().Select(e => FromHex(e.GetString()!)).ToArray();
        var expected = doc.RootElement.GetProperty("cases").GetProperty(name).EnumerateArray().Select(e => FromHex(e.GetString()!)).ToArray();
        Assert.Equal(ts.Length, expected.Length);
        var f = Easings[name];
        var mismatches = new List<string>();
        for (int i = 0; i < ts.Length; i++)
        {
            double actual = f(ts[i]);
            bool same = double.IsNaN(expected[i]) ? double.IsNaN(actual)
                : BitConverter.DoubleToInt64Bits(expected[i]) == BitConverter.DoubleToInt64Bits(actual);
            if (!same) mismatches.Add($"t={ts[i]:R}: expected {expected[i]:R}, actual {actual:R}");
        }
        Assert.True(mismatches.Count == 0, $"{name}: {mismatches.Count} mismatches\n" + string.Join("\n", mismatches.Take(10)));
    }

    [Fact]
    public void EveryEasingIsCovered()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Ease", "data", "dense.json")));
        var names = doc.RootElement.GetProperty("cases").EnumerateObject().Select(p => p.Name).ToList();
        Assert.Equal(names, Easings.Keys.ToList());
    }
}
