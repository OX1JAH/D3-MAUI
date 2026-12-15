// Port of d3-format/test/formatPrefix-test.js
namespace D3Net.Tests;

public class FormatPrefixTest
{
    // it("formatPrefix(\",.0s\", value)(number) formats with the SI prefix appropriate to the specified value")
    [Fact]
    public void FormatPrefix0sValueNumberFormatsWithTheSIPrefixAppropriateToTheSpecifiedValue()
    {
        Assert.Equal("420\u00b5", D3.FormatPrefix(",.0s", 1e-6).Invoke(.00042));
        Assert.Equal("4,200\u00b5", D3.FormatPrefix(",.0s", 1e-6).Invoke(.0042));
    }

    // it("formatPrefix(\",.3s\", value)(number) formats with the SI prefix appropriate to the specified value")
    [Fact]
    public void FormatPrefix3sValueNumberFormatsWithTheSIPrefixAppropriateToTheSpecifiedValue()
    {
        Assert.Equal("0.420m", D3.FormatPrefix(",.3s", 1e-3).Invoke(.00042));
    }

    // it("formatPrefix(\",.0s\", value)(number) uses yocto for very small reference values")
    [Fact]
    public void FormatPrefix0sValueNumberUsesYoctoForVerySmallReferenceValues()
    {
        Assert.Equal("1y", D3.FormatPrefix(",.0s", 1e-27).Invoke(1e-24));
    }

    // it("formatPrefix(\",.0s\", value)(number) uses yotta for very small reference values")
    [Fact]
    public void FormatPrefix0sValueNumberUsesYottaForVerySmallReferenceValues()
    {
        Assert.Equal("1Y", D3.FormatPrefix(",.0s", 1e27).Invoke(1e24));
    }

    // it("formatPrefix(\" $12,.1s\", value)(number) formats with the specified SI prefix")
    [Fact]
    public void FormatPrefix121sValueNumberFormatsWithTheSpecifiedSIPrefix()
    {
  // The fixed length of 12 is inclusive of the unit 'M'
        var f = D3.FormatPrefix(" $12,.1s", 1e6);
        Assert.Equal("     \u2212$42.0M", f.Invoke(-42e6));
        Assert.Equal("       $4.2M", f.Invoke(+4.2e6));
    }

    // it("formatPrefix(\" $12,.1s\", value)(number) matches format(\" $12,.2s\")(number) when the units are the same")
    [Fact]
    public void FormatPrefix121sValueNumberMatchesFormat122sNumberWhenTheUnitsAreTheSame()
    {
  // The fixed length of 12 is inclusive of the unit 'M'
        var fp = D3.FormatPrefix(" $12,.1s", 1e6);
        var f = D3.Format(" $12,.2s");
        Assert.Equal("       $4.2M", fp.Invoke(+4.2e6));
        Assert.Equal("       $4.2M", f.Invoke(+4.2e6));
    }

    // it("formatPrefix(\"($~s\", value)(number) formats with the SI prefix inside parentheses")
    [Fact]
    public void FormatPrefixSValueNumberFormatsWithTheSIPrefixInsideParentheses()
    {
        Assert.Equal("$1k", D3.FormatPrefix("($~s", 1e3).Invoke(1e3));
        Assert.Equal("($1k)", D3.FormatPrefix("($~s", 1e3).Invoke(-1e3));
    }
}
