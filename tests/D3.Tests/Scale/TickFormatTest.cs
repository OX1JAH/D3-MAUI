// Port of d3-scale/test/tickFormat-test.js
namespace D3Net.Tests;

public class ScaleTickFormatTest
{
    // it("tickFormat(start, stop, count) returns a format suitable for the ticks", () => {
    [Fact]
    public void TickFormatStartStopCountReturnsAFormatSuitableForTheTicks()
    {
        Assert.Equal("0.2", D3.TickFormat(0, 1, 10).Invoke(0.2));
        Assert.Equal("0.20", D3.TickFormat(0, 1, 20).Invoke(0.2));
        Assert.Equal("−20", D3.TickFormat(-100, 100, 10).Invoke(-20));
    }

    // it("tickFormat(start, stop, count, specifier) sets the appropriate fixed precision if not specified", () => {
    [Fact]
    public void TickFormatStartStopCountSpecifierSetsTheAppropriateFixedPrecisionIfNotSpecified()
    {
        Assert.Equal("+0.2", D3.TickFormat(0, 1, 10, "+f").Invoke(0.2));
        Assert.Equal("+0.20", D3.TickFormat(0, 1, 20, "+f").Invoke(0.2));
        Assert.Equal("+20%", D3.TickFormat(0, 1, 10, "+%").Invoke(0.2));
        Assert.Equal("+20.0%", D3.TickFormat(0.19, 0.21, 10, "+%").Invoke(0.2));
    }

    // it("tickFormat(start, stop, count, specifier) sets the appropriate round precision if not specified", () => {
    [Fact]
    public void TickFormatStartStopCountSpecifierSetsTheAppropriateRoundPrecisionIfNotSpecified()
    {
        Assert.Equal("2", D3.TickFormat(0, 9, 10, "").Invoke(2.10));
        Assert.Equal("2", D3.TickFormat(0, 9, 100, "").Invoke(2.01));
        Assert.Equal("2.1", D3.TickFormat(0, 9, 100, "").Invoke(2.11));
        Assert.Equal("2e+0", D3.TickFormat(0, 9, 10, "e").Invoke(2.10));
        Assert.Equal("2.0e+0", D3.TickFormat(0, 9, 100, "e").Invoke(2.01));
        Assert.Equal("2.1e+0", D3.TickFormat(0, 9, 100, "e").Invoke(2.11));
        Assert.Equal("2", D3.TickFormat(0, 9, 10, "g").Invoke(2.10));
        Assert.Equal("2.0", D3.TickFormat(0, 9, 100, "g").Invoke(2.01));
        Assert.Equal("2.1", D3.TickFormat(0, 9, 100, "g").Invoke(2.11));
        Assert.Equal("2000000", D3.TickFormat(0, 9, 10, "r").Invoke(2.10e6));
        Assert.Equal("2000000", D3.TickFormat(0, 9, 100, "r").Invoke(2.01e6));
        Assert.Equal("2100000", D3.TickFormat(0, 9, 100, "r").Invoke(2.11e6));
        Assert.Equal("20%", D3.TickFormat(0, 0.9, 10, "p").Invoke(0.210));
        Assert.Equal("20.1%", D3.TickFormat(0.19, 0.21, 10, "p").Invoke(0.201));
    }

    // it("tickFormat(start, stop, count, specifier) sets the appropriate prefix precision if not specified", () => {
    [Fact]
    public void TickFormatStartStopCountSpecifierSetsTheAppropriatePrefixPrecisionIfNotSpecified()
    {
        Assert.Equal("$0.5M", D3.TickFormat(0, 1e6, 10, "$s").Invoke(0.51e6));
        Assert.Equal("$0.50M", D3.TickFormat(0, 1e6, 100, "$s").Invoke(0.501e6));
    }

    // it("tickFormat(start, stop, count) uses the default precision when the domain is invalid", () => {
    [Fact]
    public void TickFormatStartStopCountUsesTheDefaultPrecisionWhenTheDomainIsInvalid()
    {
        var f = D3.TickFormat(0, double.NaN, 10);
        Assert.Equal(" >-,f", f.ToString());
        Assert.Equal("0.120000", f.Invoke(0.12));
    }
}
