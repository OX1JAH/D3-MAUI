// Port of d3-scale/test/log-test.js
namespace D3Net.Tests;

public class ScaleLogTest
{
    /// <summary>JS <c>new Number(x)</c>: an object whose valueOf returns the number.</summary>
    private sealed class NumberObject(double value) : IValueOf
    {
        public object? ValueOf() => value;
    }

    private static readonly Func<object?, object?, Func<double, object?>> Interpolate = D3.Interpolate;
    private static readonly Func<object?, object?, Func<double, object?>> InterpolateHsl = D3.InterpolateHsl;

    private static double Round(double x) => Js.Round(x * 1e12) / 1e12;

    private static string[] Map(double[] ticks, Func<double, string> f) => ticks.Select(f).ToArray();

    // it("scaleLog() has the expected defaults", () => {
    [Fact]
    public void ScaleLogHasTheExpectedDefaults()
    {
        var x = D3.ScaleLog();
        ScaleAssert.DeepEqual([1, 10], x.Domain());
        ScaleAssert.DeepEqual([0, 1], x.Range());
        Assert.False(x.Clamp());
        ScaleAssert.StrictEqual(10, x.Base());
        // The default interpolator of a numeric scale is d3.interpolate (the number overload); of a
        // dynamically typed scale, d3.interpolate itself.
        Assert.Equal((Func<double, double, Func<double, double>>)D3.Interpolate, x.Interpolate());
        var o = D3.ScaleLog<object?>();
        Assert.Equal(Interpolate, o.Interpolate());
        ArrayAssert.DeepStrictEqual(
            new Dictionary<string, object?> { ["array"] = new object?[] { "rgb(128, 0, 128)" } },
            o.Interpolate()(new Dictionary<string, object?> { ["array"] = new object?[] { "red" } }, new Dictionary<string, object?> { ["array"] = new object?[] { "blue" } })(0.5));
        ScaleAssert.InDelta(x.Invoke(5), 0.69897);
        ScaleAssert.InDelta(x.Invert(0.69897), 5);
        ScaleAssert.InDelta(x.Invoke(3.162278), 0.5);
        ScaleAssert.InDelta(x.Invert(0.5), 3.162278);
    }

    // it("log.domain(…) coerces values to numbers", () => {
    [Fact]
    public void LogDomainCoercesValuesToNumbers()
    {
        var x = D3.ScaleLog().Domain(new object?[] { TimeTestDate.Local(1990, 0, 1), TimeTestDate.Local(1991, 0, 1) });
        Assert.IsType<double>(x.Domain()[0]);
        Assert.IsType<double>(x.Domain()[1]);
        ScaleAssert.InDelta(x.Invoke(TimeTestDate.Local(1989, 9, 20)), -0.2061048);
        ScaleAssert.InDelta(x.Invoke(TimeTestDate.Local(1990, 0, 1)), 0.0000000);
        ScaleAssert.InDelta(x.Invoke(TimeTestDate.Local(1990, 2, 15)), 0.2039385);
        ScaleAssert.InDelta(x.Invoke(TimeTestDate.Local(1990, 4, 27)), 0.4057544);
        ScaleAssert.InDelta(x.Invoke(TimeTestDate.Local(1991, 0, 1)), 1.0000000);
        ScaleAssert.InDelta(x.Invoke(TimeTestDate.Local(1991, 2, 15)), 1.1942797);
        x.Domain(new object?[] { "1", "10" });
        Assert.IsType<double>(x.Domain()[0]);
        Assert.IsType<double>(x.Domain()[1]);
        ScaleAssert.InDelta(x.Invoke(5), 0.69897);
        x.Domain(new object?[] { new NumberObject(1), new NumberObject(10) });
        Assert.IsType<double>(x.Domain()[0]);
        Assert.IsType<double>(x.Domain()[1]);
        ScaleAssert.InDelta(x.Invoke(5), 0.69897);
    }

    // it("log.domain(…) can take negative values", () => {
    [Fact]
    public void LogDomainCanTakeNegativeValues()
    {
        var x = D3.ScaleLog().Domain([-100, -1]);
        Assert.Equal([
            "−100",
            "−90", "−80", "−70", "−60", "−50", "−40", "−30", "−20", "−10",
            "−9", "−8", "−7", "−6", "−5", "−4", "−3", "−2", "−1"
        ], Map(x.Ticks(), x.TickFormat(double.PositiveInfinity)));
        ScaleAssert.InDelta(x.Invoke(-50), 0.150515);
    }

    // it("log.domain(…).range(…) can take more than two values", () => {
    [Fact]
    public void LogDomainRangeCanTakeMoreThanTwoValues()
    {
        var x = D3.ScaleLog<string>().Domain([0.1, 1, 100]).Range(["red", "white", "green"]);
        Assert.Equal("rgb(255, 178, 178)", x.Invoke(0.5));
        Assert.Equal("rgb(38, 147, 38)", x.Invoke(50));
        Assert.Equal("rgb(16, 136, 16)", x.Invoke(75));
    }

    // it("log.domain(…) preserves specified domain exactly, with no floating point error", () => {
    [Fact]
    public void LogDomainPreservesSpecifiedDomainExactlyWithNoFloatingPointError()
    {
        var x = D3.ScaleLog().Domain([0.1, 1000]);
        ScaleAssert.DeepEqual([0.1, 1000], x.Domain());
    }

    // it("log.ticks(…) returns exact ticks, with no floating point error", () => {
    [Fact]
    public void LogTicksReturnsExactTicksWithNoFloatingPointError()
    {
        ScaleAssert.DeepEqual([0.2, 0.3, 0.4, 0.5, 0.6], D3.ScaleLog().Domain([0.15, 0.68]).Ticks());
        ScaleAssert.DeepEqual([0.6, 0.5, 0.4, 0.3, 0.2], D3.ScaleLog().Domain([0.68, 0.15]).Ticks());
        ScaleAssert.DeepEqual([-0.2, -0.3, -0.4, -0.5, -0.6], D3.ScaleLog().Domain([-0.15, -0.68]).Ticks());
        ScaleAssert.DeepEqual([-0.6, -0.5, -0.4, -0.3, -0.2], D3.ScaleLog().Domain([-0.68, -0.15]).Ticks());
    }

    // it("log.range(…) does not coerce values to numbers", () => {
    [Fact]
    public void LogRangeDoesNotCoerceValuesToNumbers()
    {
        var x = D3.ScaleLog<object?>().Range(["0", "2"]);
        Assert.IsType<string>(x.Range()[0]);
        Assert.IsType<string>(x.Range()[1]);
    }

    // it("log.range(…) can take colors", () => {
    [Fact]
    public void LogRangeCanTakeColors()
    {
        var x = D3.ScaleLog<object?>().Range(["red", "blue"]);
        Assert.Equal("rgb(77, 0, 178)", x.Invoke(5));
        x.Range(["#ff0000", "#0000ff"]);
        Assert.Equal("rgb(77, 0, 178)", x.Invoke(5));
        x.Range(["#f00", "#00f"]);
        Assert.Equal("rgb(77, 0, 178)", x.Invoke(5));
        x.Range([D3.Rgb(255, 0, 0), D3.Hsl(240, 1, 0.5)]);
        Assert.Equal("rgb(77, 0, 178)", x.Invoke(5));
        x.Range(["hsl(0,100%,50%)", "hsl(240,100%,50%)"]);
        Assert.Equal("rgb(77, 0, 178)", x.Invoke(5));
    }

    // it("log.range(…) can take arrays or objects", () => {
    [Fact]
    public void LogRangeCanTakeArraysOrObjects()
    {
        var x = D3.ScaleLog<object?>().Range([
            new Dictionary<string, object?> { ["color"] = "red" },
            new Dictionary<string, object?> { ["color"] = "blue" },
        ]);
        ArrayAssert.DeepStrictEqual(new Dictionary<string, object?> { ["color"] = "rgb(77, 0, 178)" }, x.Invoke(5));
        x.Range([new object?[] { "red" }, new object?[] { "blue" }]);
        ArrayAssert.DeepStrictEqual(new object?[] { "rgb(77, 0, 178)" }, x.Invoke(5));
    }

    // it("log.interpolate(f) sets the interpolator", () => {
    [Fact]
    public void LogInterpolateFSetsTheInterpolator()
    {
        var x = D3.ScaleLog<object?>().Range(["red", "blue"]);
        Assert.Equal(Interpolate, x.Interpolate());
        Assert.Equal("rgb(77, 0, 178)", x.Invoke(5));
        x.Interpolate(InterpolateHsl);
        Assert.Equal("rgb(154, 0, 255)", x.Invoke(5));
    }

    // it("log(x) does not clamp by default", () => {
    [Fact]
    public void LogXDoesNotClampByDefault()
    {
        var x = D3.ScaleLog();
        Assert.False(x.Clamp());
        ScaleAssert.InDelta(x.Invoke(0.5), -0.3010299);
        ScaleAssert.InDelta(x.Invoke(15), 1.1760913);
    }

    // it("log.clamp(true)(x) clamps to the domain", () => {
    [Fact]
    public void LogClampTrueXClampsToTheDomain()
    {
        var x = D3.ScaleLog().Clamp(true);
        ScaleAssert.InDelta(x.Invoke(-1), 0);
        ScaleAssert.InDelta(x.Invoke(5), 0.69897);
        ScaleAssert.InDelta(x.Invoke(15), 1);
        x.Domain([10, 1]);
        ScaleAssert.InDelta(x.Invoke(-1), 1);
        ScaleAssert.InDelta(x.Invoke(5), 0.30103);
        ScaleAssert.InDelta(x.Invoke(15), 0);
    }

    // it("log.clamp(true).invert(y) clamps to the range", () => {
    [Fact]
    public void LogClampTrueInvertYClampsToTheRange()
    {
        var x = D3.ScaleLog().Clamp(true);
        ScaleAssert.InDelta(x.Invert(-0.1), 1);
        ScaleAssert.InDelta(x.Invert(0.69897), 5);
        ScaleAssert.InDelta(x.Invert(1.5), 10);
        x.Domain([10, 1]);
        ScaleAssert.InDelta(x.Invert(-0.1), 10);
        ScaleAssert.InDelta(x.Invert(0.30103), 5);
        ScaleAssert.InDelta(x.Invert(1.5), 1);
    }

    // it("log(x) maps a number x to a number y", () => {
    [Fact]
    public void LogXMapsANumberXToANumberY()
    {
        var x = D3.ScaleLog().Domain([1, 2]);
        ScaleAssert.InDelta(x.Invoke(0.5), -1.0000000);
        ScaleAssert.InDelta(x.Invoke(1.0), 0.0000000);
        ScaleAssert.InDelta(x.Invoke(1.5), 0.5849625);
        ScaleAssert.InDelta(x.Invoke(2.0), 1.0000000);
        ScaleAssert.InDelta(x.Invoke(2.5), 1.3219281);
    }

    // it("log.invert(y) maps a number y to a number x", () => {
    [Fact]
    public void LogInvertYMapsANumberYToANumberX()
    {
        var x = D3.ScaleLog().Domain([1, 2]);
        ScaleAssert.InDelta(x.Invert(-1.0000000), 0.5);
        ScaleAssert.InDelta(x.Invert(0.0000000), 1.0);
        ScaleAssert.InDelta(x.Invert(0.5849625), 1.5);
        ScaleAssert.InDelta(x.Invert(1.0000000), 2.0);
        ScaleAssert.InDelta(x.Invert(1.3219281), 2.5);
    }

    // it("log.invert(y) coerces y to number", () => {
    [Fact]
    public void LogInvertYCoercesYToNumber()
    {
        var x = D3.ScaleLog<object?>().Range(["0", "2"]);
        ScaleAssert.InDelta(x.Invert("1"), 3.1622777);
        x.Range([TimeTestDate.Local(1990, 0, 1), TimeTestDate.Local(1991, 0, 1)]);
        ScaleAssert.InDelta(x.Invert(TimeTestDate.Local(1990, 6, 2, 13)), 3.1622777);
        x.Range(["#000", "#fff"]);
        Assert.True(double.IsNaN(x.Invert("#999")));
    }

    // it("log.base(b) sets the log base, changing the ticks", () => {
    [Fact]
    public void LogBaseBSetsTheLogBaseChangingTheTicks()
    {
        var x = D3.ScaleLog().Domain([1, 32]);
        Assert.Equal(["1", "2", "4", "8", "16", "32"], Map(x.Base(2).Ticks(), x.TickFormat()));
        Assert.Equal(["1", "2.71828182846", "7.38905609893", "20.0855369232"], Map(x.Base(Math.E).Ticks(), x.TickFormat()));
    }

    // it("log.nice() nices the domain, extending it to powers of ten", () => {
    [Fact]
    public void LogNiceNicesTheDomainExtendingItToPowersOfTen()
    {
        var x = D3.ScaleLog().Domain([1.1, 10.9]).Nice();
        ScaleAssert.DeepEqual([1, 100], x.Domain());
        x.Domain([10.9, 1.1]).Nice();
        ScaleAssert.DeepEqual([100, 1], x.Domain());
        x.Domain([0.7, 11.001]).Nice();
        ScaleAssert.DeepEqual([0.1, 100], x.Domain());
        x.Domain([123.1, 6.7]).Nice();
        ScaleAssert.DeepEqual([1000, 1], x.Domain());
        x.Domain([0.01, 0.49]).Nice();
        ScaleAssert.DeepEqual([0.01, 1], x.Domain());
        x.Domain([1.5, 50]).Nice();
        ScaleAssert.DeepEqual([1, 100], x.Domain());
        ScaleAssert.InDelta(x.Invoke(1), 0);
        ScaleAssert.InDelta(x.Invoke(100), 1);
    }

    // it("log.nice() works on degenerate domains", () => {
    [Fact]
    public void LogNiceWorksOnDegenerateDomains()
    {
        var x = D3.ScaleLog().Domain([0, 0]).Nice();
        ScaleAssert.DeepEqual([0, 0], x.Domain());
        x.Domain([0.5, 0.5]).Nice();
        ScaleAssert.DeepEqual([0.1, 1], x.Domain());
    }

    // it("log.nice() on a polylog domain only affects the extent", () => {
    [Fact]
    public void LogNiceOnAPolylogDomainOnlyAffectsTheExtent()
    {
        var x = D3.ScaleLog().Domain([1.1, 1.5, 10.9]).Nice();
        ScaleAssert.DeepEqual([1, 1.5, 100], x.Domain());
        x.Domain([-123.1, -1.5, -0.5]).Nice();
        ScaleAssert.DeepEqual([-1000, -1.5, -0.1], x.Domain());
    }

    // it("log.copy() isolates changes to the domain", () => {
    [Fact]
    public void LogCopyIsolatesChangesToTheDomain()
    {
        var x = D3.ScaleLog();
        var y = x.Copy();
        x.Domain([10, 100]);
        ScaleAssert.DeepEqual([1, 10], y.Domain());
        ScaleAssert.InDelta(x.Invoke(10), 0);
        ScaleAssert.InDelta(y.Invoke(1), 0);
        y.Domain([100, 1000]);
        ScaleAssert.InDelta(x.Invoke(100), 1);
        ScaleAssert.InDelta(y.Invoke(100), 0);
        ScaleAssert.DeepEqual([10, 100], x.Domain());
        ScaleAssert.DeepEqual([100, 1000], y.Domain());
    }

    // it("log.copy() isolates changes to the domain via nice", () => {
    [Fact]
    public void LogCopyIsolatesChangesToTheDomainViaNice()
    {
        var x = D3.ScaleLog().Domain([1.5, 50]);
        var y = x.Copy().Nice();
        ScaleAssert.DeepEqual([1.5, 50], x.Domain());
        ScaleAssert.InDelta(x.Invoke(1.5), 0);
        ScaleAssert.InDelta(x.Invoke(50), 1);
        ScaleAssert.InDelta(x.Invert(0), 1.5);
        ScaleAssert.InDelta(x.Invert(1), 50);
        ScaleAssert.DeepEqual([1, 100], y.Domain());
        ScaleAssert.InDelta(y.Invoke(1), 0);
        ScaleAssert.InDelta(y.Invoke(100), 1);
        ScaleAssert.InDelta(y.Invert(0), 1);
        ScaleAssert.InDelta(y.Invert(1), 100);
    }

    // it("log.copy() isolates changes to the range", () => {
    [Fact]
    public void LogCopyIsolatesChangesToTheRange()
    {
        var x = D3.ScaleLog();
        var y = x.Copy();
        x.Range([1, 2]);
        ScaleAssert.InDelta(x.Invert(1), 1);
        ScaleAssert.InDelta(y.Invert(1), 10);
        ScaleAssert.DeepEqual([0, 1], y.Range());
        y.Range([2, 3]);
        ScaleAssert.InDelta(x.Invert(2), 10);
        ScaleAssert.InDelta(y.Invert(2), 1);
        ScaleAssert.DeepEqual([1, 2], x.Range());
        ScaleAssert.DeepEqual([2, 3], y.Range());
    }

    // it("log.copy() isolates changes to the interpolator", () => {
    [Fact]
    public void LogCopyIsolatesChangesToTheInterpolator()
    {
        var x = D3.ScaleLog<object?>().Range(["red", "blue"]);
        var y = x.Copy();
        x.Interpolate(InterpolateHsl);
        Assert.Equal("rgb(154, 0, 255)", x.Invoke(5));
        Assert.Equal("rgb(77, 0, 178)", y.Invoke(5));
        Assert.Equal(Interpolate, y.Interpolate());
    }

    // it("log.copy() isolates changes to clamping", () => {
    [Fact]
    public void LogCopyIsolatesChangesToClamping()
    {
        var x = D3.ScaleLog().Clamp(true);
        var y = x.Copy();
        x.Clamp(false);
        ScaleAssert.InDelta(x.Invoke(0.5), -0.30103);
        ScaleAssert.InDelta(y.Invoke(0.5), 0);
        Assert.True(y.Clamp());
        y.Clamp(false);
        ScaleAssert.InDelta(x.Invoke(20), 1.30103);
        ScaleAssert.InDelta(y.Invoke(20), 1.30103);
        Assert.False(x.Clamp());
    }

    // it("log.ticks() generates the expected power-of-ten for ascending ticks", () => {
    [Fact]
    public void LogTicksGeneratesTheExpectedPowerOfTenForAscendingTicks()
    {
        var s = D3.ScaleLog();
        ScaleAssert.DeepEqual([0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10], s.Domain([1e-1, 1e1]).Ticks().Select(Round).ToArray());
        ScaleAssert.DeepEqual([0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1], s.Domain([1e-1, 1e0]).Ticks().Select(Round).ToArray());
        ScaleAssert.DeepEqual([-1, -0.9, -0.8, -0.7, -0.6, -0.5, -0.4, -0.3, -0.2, -0.1], s.Domain([-1e0, -1e-1]).Ticks().Select(Round).ToArray());
    }

    // it("log.ticks() generates the expected power-of-ten ticks for descending domains", () => {
    [Fact]
    public void LogTicksGeneratesTheExpectedPowerOfTenTicksForDescendingDomains()
    {
        var s = D3.ScaleLog();
        ScaleAssert.DeepEqual(new double[] { -10, -9, -8, -7, -6, -5, -4, -3, -2, -1, -0.9, -0.8, -0.7, -0.6, -0.5, -0.4, -0.3, -0.2, -0.1 }.Reverse().ToArray(), s.Domain([-1e-1, -1e1]).Ticks().Select(Round).ToArray());
        ScaleAssert.DeepEqual(new double[] { -1, -0.9, -0.8, -0.7, -0.6, -0.5, -0.4, -0.3, -0.2, -0.1 }.Reverse().ToArray(), s.Domain([-1e-1, -1e0]).Ticks().Select(Round).ToArray());
        ScaleAssert.DeepEqual(new double[] { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1 }.Reverse().ToArray(), s.Domain([1e0, 1e-1]).Ticks().Select(Round).ToArray());
    }

    // it("log.ticks() generates the expected power-of-ten ticks for small domains", () => {
    [Fact]
    public void LogTicksGeneratesTheExpectedPowerOfTenTicksForSmallDomains()
    {
        var s = D3.ScaleLog();
        ScaleAssert.DeepEqual([1, 2, 3, 4, 5], s.Domain([1, 5]).Ticks());
        ScaleAssert.DeepEqual([5, 4, 3, 2, 1], s.Domain([5, 1]).Ticks());
        ScaleAssert.DeepEqual([-1, -2, -3, -4, -5], s.Domain([-1, -5]).Ticks());
        ScaleAssert.DeepEqual([-5, -4, -3, -2, -1], s.Domain([-5, -1]).Ticks());
        ScaleAssert.DeepEqual([300], s.Domain([286.9252014, 329.4978332]).Ticks(1));
        ScaleAssert.DeepEqual([300], s.Domain([286.9252014, 329.4978332]).Ticks(2));
        ScaleAssert.DeepEqual([300, 320], s.Domain([286.9252014, 329.4978332]).Ticks(3));
        ScaleAssert.DeepEqual([290, 300, 310, 320], s.Domain([286.9252014, 329.4978332]).Ticks(4));
        ScaleAssert.DeepEqual([290, 295, 300, 305, 310, 315, 320, 325], s.Domain([286.9252014, 329.4978332]).Ticks());
    }

    // it("log.ticks() generates linear ticks when the domain extent is small", () => {
    [Fact]
    public void LogTicksGeneratesLinearTicksWhenTheDomainExtentIsSmall()
    {
        var s = D3.ScaleLog();
        ScaleAssert.DeepEqual([41, 41.1, 41.2, 41.3, 41.4, 41.5, 41.6, 41.7, 41.8, 41.9, 42], s.Domain([41, 42]).Ticks());
        ScaleAssert.DeepEqual([42, 41.9, 41.8, 41.7, 41.6, 41.5, 41.4, 41.3, 41.2, 41.1, 41], s.Domain([42, 41]).Ticks());
        ScaleAssert.DeepEqual([1600, 1580, 1560, 1540, 1520, 1500, 1480, 1460, 1440, 1420, 1400], s.Domain([1600, 1400]).Ticks());
    }

    // it("log.base(base).ticks() generates the expected power-of-base ticks", () => {
    [Fact]
    public void LogBaseBaseTicksGeneratesTheExpectedPowerOfBaseTicks()
    {
        var s = D3.ScaleLog().Base(Math.E);
        ScaleAssert.DeepEqual([0.135335283237, 0.367879441171, 1, 2.718281828459, 7.389056098931, 20.085536923188, 54.598150033144], s.Domain([0.1, 100]).Ticks().Select(Round).ToArray());
    }

    // it("log.tickFormat() is equivalent to log.tickFormat(10)", () => {
    [Fact]
    public void LogTickFormatIsEquivalentToLogTickFormat10()
    {
        var s = D3.ScaleLog();
        Assert.Equal(["100m", "200m", "300m", "400m", "500m", "", "", "", "", "1", "2", "3", "4", "5", "", "", "", "", "10"], Map(s.Domain([1e-1, 1e1]).Ticks(), s.TickFormat()));
    }

    // it("log.tickFormat(count) returns a filtered \"s\" format", () => {
    [Fact]
    public void LogTickFormatCountReturnsAFilteredSFormat()
    {
        var s = D3.ScaleLog();
        var t = s.Domain([1e-1, 1e1]).Ticks();
        Assert.Equal(["100m", "200m", "300m", "400m", "500m", "", "", "", "", "1", "2", "3", "4", "5", "", "", "", "", "10"], Map(t, s.TickFormat(10)));
        Assert.Equal(["100m", "200m", "", "", "", "", "", "", "", "1", "2", "", "", "", "", "", "", "", "10"], Map(t, s.TickFormat(5)));
        Assert.Equal(["100m", "", "", "", "", "", "", "", "", "1", "", "", "", "", "", "", "", "", "10"], Map(t, s.TickFormat(1)));
        Assert.Equal(["100m", "", "", "", "", "", "", "", "", "1", "", "", "", "", "", "", "", "", "10"], Map(t, s.TickFormat(0)));
    }

    // it("log.tickFormat(count, format) returns the specified format, filtered", () => {
    [Fact]
    public void LogTickFormatCountFormatReturnsTheSpecifiedFormatFiltered()
    {
        var s = D3.ScaleLog();
        var t = s.Domain([1e-1, 1e1]).Ticks();
        Assert.Equal(["+0.1", "+0.2", "+0.3", "+0.4", "+0.5", "", "", "", "", "+1", "+2", "+3", "+4", "+5", "", "", "", "", "+10"], Map(t, s.TickFormat(10, "+")));
    }

    // it("log.base(base).tickFormat() returns the \",\" format", () => {
    [Fact]
    public void LogBaseBaseTickFormatReturnsTheFormat()
    {
        var s = D3.ScaleLog().Base(Math.E);
        Assert.Equal(["0.135335283237", "0.367879441171", "1", "2.71828182846", "7.38905609893"], Map(s.Domain([1e-1, 1e1]).Ticks(), s.TickFormat()));
    }

    // it("log.base(base).tickFormat(count) returns a filtered \",\" format", () => {
    [Fact]
    public void LogBaseBaseTickFormatCountReturnsAFilteredFormat()
    {
        var s = D3.ScaleLog().Base(16);
        var t = s.Domain([1e-1, 1e1]).Ticks();
        Assert.Equal(["0.125", "0.1875", "0.25", "0.3125", "0.375", "", "", "", "", "", "", "", "", "", "1", "2", "3", "4", "5", "6", "", "", "", ""], Map(t, s.TickFormat(10)));
        Assert.Equal(["0.125", "0.1875", "", "", "", "", "", "", "", "", "", "", "", "", "1", "2", "3", "", "", "", "", "", "", ""], Map(t, s.TickFormat(5)));
        Assert.Equal(["", "", "", "", "", "", "", "", "", "", "", "", "", "", "1", "", "", "", "", "", "", "", "", ""], Map(t, s.TickFormat(1)));
    }

    // it("log.ticks() generates log ticks", () => {
    [Fact]
    public void LogTicksGeneratesLogTicks()
    {
        var x = D3.ScaleLog();
        Assert.Equal([
            "1", "2", "3", "4", "5", "6", "7", "8", "9",
            "10"
        ], Map(x.Ticks(), x.TickFormat(double.PositiveInfinity)));
        x.Domain([100, 1]);
        Assert.Equal([
            "100",
            "90", "80", "70", "60", "50", "40", "30", "20", "10",
            "9", "8", "7", "6", "5", "4", "3", "2", "1"
        ], Map(x.Ticks(), x.TickFormat(double.PositiveInfinity)));
        x.Domain([0.49999, 0.006029505943610648]);
        Assert.Equal([
            "400m", "300m", "200m", "100m",
            "90m", "80m", "70m", "60m", "50m", "40m", "30m", "20m", "10m",
            "9m", "8m", "7m"
        ], Map(x.Ticks(), x.TickFormat(double.PositiveInfinity)));
        x.Domain([0.95, 1.05e8]);
        Assert.Equal([
            "1", "10", "100", "1k", "10k", "100k", "1M", "10M", "100M"
        ], Map(x.Ticks(), x.TickFormat(8)).Where(s => s.Length > 0).ToArray()); // .filter(String)
    }

    // it("log.tickFormat(count) filters ticks to about count", () => {
    [Fact]
    public void LogTickFormatCountFiltersTicksToAboutCount()
    {
        var x = D3.ScaleLog();
        Assert.Equal([
            "1", "2", "3", "4", "5", "", "", "", "",
            "10"
        ], Map(x.Ticks(), x.TickFormat(5)));
        x.Domain([100, 1]);
        Assert.Equal([
            "100",
            "", "", "", "", "50", "40", "30", "20", "10",
            "", "", "", "", "5", "4", "3", "2", "1"
        ], Map(x.Ticks(), x.TickFormat(10)));
    }

    // it("log.ticks(count) filters powers-of-ten ticks for huge domains", () => {
    [Fact]
    public void LogTicksCountFiltersPowersOfTenTicksForHugeDomains()
    {
        var x = D3.ScaleLog().Domain([1e10, 1]);
        Assert.Equal(["10G", "1G", "100M", "10M", "1M", "100k", "10k", "1k", "100", "10", "1"], Map(x.Ticks(), x.TickFormat()));
        x.Domain([1e-29, 1e-1]);
        Assert.Equal(["0.0001y", "0.01y", "1y", "100y", "10z", "1a", "100a", "10f", "1p", "100p", "10n", "1µ", "100µ", "10m"], Map(x.Ticks(), x.TickFormat()));
    }

    // it("log.ticks() generates ticks that cover the domain", () => {
    [Fact]
    public void LogTicksGeneratesTicksThatCoverTheDomain()
    {
        var x = D3.ScaleLog().Domain([0.01, 10000]);
        Assert.Equal([
            "10m", "20m", "30m", "", "", "", "", "", "",
            "100m", "200m", "300m", "", "", "", "", "", "",
            "1", "2", "3", "", "", "", "", "", "",
            "10", "20", "30", "", "", "", "", "", "",
            "100", "200", "300", "", "", "", "", "", "",
            "1k", "2k", "3k", "", "", "", "", "", "",
            "10k"
        ], Map(x.Ticks(20), x.TickFormat(20)));
    }

    // it("log.ticks() generates ticks that cover the niced domain", () => {
    [Fact]
    public void LogTicksGeneratesTicksThatCoverTheNicedDomain()
    {
        var x = D3.ScaleLog().Domain([0.0124123, 1230.4]).Nice();
        Assert.Equal([
            "10m", "20m", "30m", "", "", "", "", "", "",
            "100m", "200m", "300m", "", "", "", "", "", "",
            "1", "2", "3", "", "", "", "", "", "",
            "10", "20", "30", "", "", "", "", "", "",
            "100", "200", "300", "", "", "", "", "", "",
            "1k", "2k", "3k", "", "", "", "", "", "",
            "10k"
        ], Map(x.Ticks(20), x.TickFormat(20)));
    }

    // it("log.tickFormat(count, format) returns a filtered format", () => {
    [Fact]
    public void LogTickFormatCountFormatReturnsAFilteredFormat()
    {
        var x = D3.ScaleLog().Domain([1000.1, 1]);
        Assert.Equal([
            "+1,000",
            "", "", "", "", "", "", "+300", "+200", "+100",
            "", "", "", "", "", "", "+30", "+20", "+10",
            "", "", "", "", "", "", "+3", "+2", "+1"
        ], Map(x.Ticks(), x.TickFormat(10, D3.Format("+,d"))));
    }

    // it("log.tickFormat(count, specifier) returns a filtered format", () => {
    [Fact]
    public void LogTickFormatCountSpecifierReturnsAFilteredFormat()
    {
        var x = D3.ScaleLog().Domain([1000.1, 1]);
        Assert.Equal([
            "1k",
            "", "", "", "", "", "", "300", "200", "100",
            "", "", "", "", "", "", "30", "20", "10",
            "", "", "", "", "", "", "3", "2", "1"
        ], Map(x.Ticks(), x.TickFormat(10, "s")));
    }

    // it("log.tickFormat(count, specifier) trims trailing zeroes by default", () => {
    [Fact]
    public void LogTickFormatCountSpecifierTrimsTrailingZeroesByDefault()
    {
        var x = D3.ScaleLog().Domain([100.1, 0.02]);
        Assert.Equal([
            "100",
            "", "", "", "", "", "", "", "20", "10",
            "", "", "", "", "", "", "", "2", "1",
            "", "", "", "", "", "", "", "0.2", "0.1",
            "", "", "", "", "", "", "", "0.02"
        ], Map(x.Ticks(), x.TickFormat(10, "f")));
    }

    // it("log.tickFormat(count, specifier) with base two trims trailing zeroes by default", () => {
    [Fact]
    public void LogTickFormatCountSpecifierWithBaseTwoTrimsTrailingZeroesByDefault()
    {
        var x = D3.ScaleLog().Base(2).Domain([100.1, 0.02]);
        Assert.Equal([
            "64", "32", "16", "8", "4", "2", "1", "0.5", "0.25", "0.125", "0.0625", "0.03125"
        ], Map(x.Ticks(), x.TickFormat(10, "f")));
    }

    // it("log.tickFormat(count, specifier) preserves trailing zeroes if needed", () => {
    [Fact]
    public void LogTickFormatCountSpecifierPreservesTrailingZeroesIfNeeded()
    {
        var x = D3.ScaleLog().Domain([100.1, 0.02]);
        Assert.Equal([
            "100.0",
            "", "", "", "", "", "", "", "20.0", "10.0",
            "", "", "", "", "", "", "", "2.0", "1.0",
            "", "", "", "", "", "", "", "0.2", "0.1",
            "", "", "", "", "", "", "", "0.0"
        ], Map(x.Ticks(), x.TickFormat(10, ".1f")));
    }

    // it("log.ticks() returns the empty array when the domain is degenerate", () => {
    [Fact]
    public void LogTicksReturnsTheEmptyArrayWhenTheDomainIsDegenerate()
    {
        var x = D3.ScaleLog();
        ScaleAssert.DeepEqual([], x.Domain([0, 1]).Ticks());
        ScaleAssert.DeepEqual([], x.Domain([1, 0]).Ticks());
        ScaleAssert.DeepEqual([], x.Domain([0, -1]).Ticks());
        ScaleAssert.DeepEqual([], x.Domain([-1, 0]).Ticks());
        ScaleAssert.DeepEqual([], x.Domain([-1, 1]).Ticks());
        ScaleAssert.DeepEqual([], x.Domain([0, 0]).Ticks());
    }
}
