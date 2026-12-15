// Port of d3-scale/test/sqrt-test.js
namespace D3Net.Tests;

public class ScaleSqrtTest
{
    private static Dictionary<string, object?> O(string key, object? value) => new() { [key] = value };

    // it("scaleSqrt() has the expected defaults", () => {
    [Fact]
    public void ScaleSqrtHasTheExpectedDefaults()
    {
        var s = D3.ScaleSqrt();
        ScaleAssert.DeepEqual([0, 1], s.Domain());
        ScaleAssert.DeepEqual([0, 1], s.Range());
        Assert.False(s.Clamp());
        ScaleAssert.StrictEqual(0.5, s.Exponent());
        // The numeric scale's default interpolator is d3.interpolate itself (numeric overload); an untyped scale's
        // default interpolator is d3.interpolate for arbitrary values:
        Assert.Equal((Func<double, double, Func<double, double>>)D3.Interpolate, s.Interpolate());
        ArrayAssert.DeepStrictEqual(O("array", new object?[] { "rgb(128, 0, 128)" }),
            D3.ScaleSqrt<object?>().Interpolate()(O("array", new object?[] { "red" }), O("array", new object?[] { "blue" }))(0.5));
    }

    // it("sqrt(x) maps a domain value x to a range value y", () => {
    [Fact]
    public void SqrtXMapsADomainValueXToARangeValueY()
    {
        ScaleAssert.StrictEqual(0.7071067811865476, D3.ScaleSqrt().Invoke(0.5)); // Math.SQRT1_2
    }
}
