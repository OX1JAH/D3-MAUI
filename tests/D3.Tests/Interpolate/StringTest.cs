// Port of d3-interpolate/test/string-test.js
namespace D3Net.Tests;

public class InterpolateStringTest
{
    // it("interpolateString(a, b) interpolates matching numbers in a and b")
    [Fact]
    public void InterpolateStringInterpolatesMatchingNumbersInAAndB()
    {
        Assert.Equal("18/18 44 ", D3.InterpolateString(" 10/20 30", "50/10 100 ")(0.2));
        Assert.Equal("26/16 58 ", D3.InterpolateString(" 10/20 30", "50/10 100 ")(0.4));
    }

    // it("interpolateString(a, b) coerces a and b to strings")
    [Fact]
    public void InterpolateStringCoercesAAndBToStrings()
    {
        Assert.Equal("4.5px", D3.InterpolateString(new InterpolateToStringObject("2px"), new InterpolateToStringObject("12px"))(0.25));
    }

    // it("interpolateString(a, b) preserves non-numbers in string b")
    [Fact]
    public void InterpolateStringPreservesNonNumbersInStringB()
    {
        Assert.Equal("18/18 foo ", D3.InterpolateString(" 10/20 30", "50/10 foo ")(0.2));
        Assert.Equal("26/16 foo ", D3.InterpolateString(" 10/20 30", "50/10 foo ")(0.4));
    }

    // it("interpolateString(a, b) preserves non-matching numbers in string b")
    [Fact]
    public void InterpolateStringPreservesNonMatchingNumbersInStringB()
    {
        Assert.Equal("18/18 100 ", D3.InterpolateString(" 10/20 foo", "50/10 100 ")(0.2));
        Assert.Equal("26/16 100 ", D3.InterpolateString(" 10/20 bar", "50/10 100 ")(0.4));
    }

    // it("interpolateString(a, b) preserves equal-value numbers in both strings")
    [Fact]
    public void InterpolateStringPreservesEqualValueNumbersInBothStrings()
    {
        Assert.Equal("18/18 100, 20 ", D3.InterpolateString(" 10/20 100 20", "50/10 100, 20 ")(0.2));
        Assert.Equal("26/16 100, 20 ", D3.InterpolateString(" 10/20 100 20", "50/10 100, 20 ")(0.4));
    }

    // it("interpolateString(a, b) interpolates decimal notation correctly")
    [Fact]
    public void InterpolateStringInterpolatesDecimalNotationCorrectly()
    {
        Assert.Equal("1.5", D3.InterpolateString("1.", "2.")(0.5));
    }

    // it("interpolateString(a, b) interpolates exponent notation correctly")
    [Fact]
    public void InterpolateStringInterpolatesExponentNotationCorrectly()
    {
        Assert.Equal("5500", D3.InterpolateString("1e+3", "1e+4")(0.5));
        Assert.Equal("0.00055", D3.InterpolateString("1e-3", "1e-4")(0.5));
        Assert.Equal("0.00055", D3.InterpolateString("1.e-3", "1.e-4")(0.5));
        Assert.Equal("-0.00055", D3.InterpolateString("-1.e-3", "-1.e-4")(0.5));
        Assert.Equal("0.00055", D3.InterpolateString("+1.e-3", "+1.e-4")(0.5));
        Assert.Equal("0.00055", D3.InterpolateString(".1e-2", ".1e-3")(0.5));
    }

    // it("interpolateString(a, b) with no numbers, returns the target string")
    [Fact]
    public void InterpolateStringWithNoNumbersReturnsTheTargetString()
    {
        Assert.Equal("bar", D3.InterpolateString("foo", "bar")(0.5));
        Assert.Equal("", D3.InterpolateString("foo", "")(0.5));
        Assert.Equal("bar", D3.InterpolateString("", "bar")(0.5));
        Assert.Equal("", D3.InterpolateString("", "")(0.5));
    }

    // it("interpolateString(a, b) with two numerically-equivalent numbers, returns the default format")
    [Fact]
    public void InterpolateStringWithTwoNumericallyEquivalentNumbersReturnsTheDefaultFormat()
    {
        Assert.Equal("top: 1000px;", D3.InterpolateString("top: 1000px;", "top: 1e3px;")(0.5));
        Assert.Equal("top: 1000px;", D3.InterpolateString("top: 1e3px;", "top: 1000px;")(0.5));
    }
}
