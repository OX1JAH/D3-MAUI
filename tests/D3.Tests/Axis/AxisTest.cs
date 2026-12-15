// Port of d3-axis/test/axis-test.js
namespace D3Net.Tests;

public class AxisTest
{
    // it("axisLeft(scale) has the expected defaults", () => {
    [Fact]
    public void AxisLeftScaleHasTheExpectedDefaults()
    {
        var s = D3.ScaleLinear();
        var a = D3.AxisLeft(s);
        Assert.Same(s, a.Scale());
        Assert.Equal(new object?[] { }, a.TickArguments());
        Assert.Null(a.TickValues());
        Assert.Null(a.TickFormat());
        Assert.Equal(6, a.TickSize());
        Assert.Equal(6, a.TickSizeInner());
        Assert.Equal(6, a.TickSizeOuter());
        Assert.Equal(3, a.TickPadding());
    }

    // it("axis.ticks(arguments…) sets the tick arguments", () => {
    [Fact]
    public void AxisTicksArgumentsSetsTheTickArguments()
    {
        var a = D3.AxisLeft(D3.ScaleLinear()).Ticks(20);
        Assert.Equal(new object?[] { 20 }, a.TickArguments());
        a.Ticks();
        Assert.Equal(new object?[] { }, a.TickArguments());
    }

    // it("axis.tickArguments(null) sets the tick arguments to the empty array", () => {
    [Fact]
    public void AxisTickArgumentsNullSetsTheTickArgumentsToTheEmptyArray()
    {
        var a = D3.AxisLeft(D3.ScaleLinear()).TickArguments(null);
        Assert.Equal(new object?[] { }, a.TickArguments());
    }

    // it("axis.tickArguments() makes a defensive copy of the tick arguments", () => {
    [Fact]
    public void AxisTickArgumentsMakesADefensiveCopyOfTheTickArguments()
    {
        var a = D3.AxisLeft(D3.ScaleLinear()).TickArguments(new object?[] { 20 });
        var v = a.TickArguments();
        // v.push(10): a C# array cannot grow; mutate the returned copy instead.
        v[0] = 10;
        Assert.Equal(new object?[] { 20 }, a.TickArguments());
    }

    // it("axis.tickValues(null) clears any explicitly-set tick values", () => {
    [Fact]
    public void AxisTickValuesNullClearsAnyExplicitlySetTickValues()
    {
        var a = D3.AxisLeft(D3.ScaleLinear()).TickValues(new[] { 1, 2, 3 });
        Assert.Equal(new object?[] { 1, 2, 3 }, a.TickValues());
        a.TickValues(new int[] { });
        Assert.Equal(new object?[] { }, a.TickValues());
        a.TickValues(null);
        Assert.Null(a.TickValues());
    }

    // it("axis.tickValues(values) sets the tick values explicitly", () => {
    [Fact]
    public void AxisTickValuesValuesSetsTheTickValuesExplicitly()
    {
        var a = D3.AxisLeft(D3.ScaleLinear()).TickValues(new[] { 1, 2, 3 });
        Assert.Equal(new object?[] { 1, 2, 3 }, a.TickValues());
    }

    // it("axis.tickValues(values) makes a defensive copy of the specified tick values", () => {
    [Fact]
    public void AxisTickValuesValuesMakesADefensiveCopyOfTheSpecifiedTickValues()
    {
        var v = new List<int> { 1, 2, 3 };
        var a = D3.AxisLeft(D3.ScaleLinear()).TickValues(v);
        v.Add(4);
        Assert.Equal(new object?[] { 1, 2, 3 }, a.TickValues());
    }

    // it("axis.tickValues() makes a defensive copy of the tick values", () => {
    [Fact]
    public void AxisTickValuesMakesADefensiveCopyOfTheTickValues()
    {
        var a = D3.AxisLeft(D3.ScaleLinear()).TickValues(new[] { 1, 2, 3 });
        var v = a.TickValues()!;
        // v.push(4): a C# array cannot grow; mutate the returned copy instead.
        v[0] = 4;
        Assert.Equal(new object?[] { 1, 2, 3 }, a.TickValues());
    }

    // it("axis.tickValues(values) accepts an iterable", () => {
    [Fact]
    public void AxisTickValuesValuesAcceptsAnIterable()
    {
        var a = D3.AxisLeft(D3.ScaleLinear()).TickValues(new HashSet<int> { 1, 2, 3 });
        Assert.Equal(new object?[] { 1, 2, 3 }, a.TickValues());
    }
}
