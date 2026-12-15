// Port of d3-array/test/bin-test.js
namespace D3Net.Tests;

public class BinTest
{
    private sealed record Obj(double Value);

    // function box(bin, x0, x1) { bin.x0 = x0; bin.x1 = x1; return bin; }
    private static Bin<T> BoxOf<T>(IEnumerable<T> bin, double x0, double x1)
    {
        var b = new Bin<T> { X0 = x0, X1 = x1 };
        b.AddRange(bin);
        return b;
    }

    private static Bin<double> Box(double[] bin, double x0, double x1) => BoxOf<double>(bin, x0, x1);

    private static IEnumerable<T> Iterable<T>(IEnumerable<T> array)
    {
        foreach (var x in array) yield return x;
    }

    // it("histogram is a deprecated alias for bin")
    [Fact]
    public void HistogramIsADeprecatedAliasForBin()
    {
        // JS: assert.strictEqual(histogram, bin). C# methods are not values: D3.Histogram() is declared as a direct
        // alias of D3.Bin(); check that it builds the same default generator.
        var data = new double[] { 0, 0, 0, 10, 20, 20 };
        ArrayAssert.DeepStrictEqual(D3.Bin().Invoke(data), D3.Histogram().Invoke(data));
        Assert.Equal(D3.Bin().Domain(), D3.Histogram().Domain());
    }

    // it("bin() returns a default bin generator")
    [Fact]
    public void BinReturnsADefaultBinGenerator()
    {
        var h = D3.Bin();
        ArrayAssert.StrictEqual(42, h.Value()(42, 0, new double[] { 42 }));
        Assert.Equal((Func<double[], double?[]>)D3.Extent, h.Domain());
        // JS: assert.deepStrictEqual(h.thresholds(), thresholdSturges). The C# getter returns a normalized delegate
        // (returning BinThresholds), so check it computes Sturges' formula instead of comparing function identity.
        foreach (var values in new[] { System.Array.Empty<double>(), new double[] { 1 }, new double[] { 4, 3, 2, 1, double.NaN }, D3.Range(1000) })
        {
            var t = h.Thresholds()(values, double.NaN, double.NaN);
            Assert.Null(t.Values);
            ArrayAssert.StrictEqual(D3.ThresholdSturges(values), t.Count);
        }
    }

    // it("bin(data) computes bins of the specified array of data")
    [Fact]
    public void BinDataComputesBinsOfTheSpecifiedArrayOfData()
    {
        var h = D3.Bin();
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([0, 0, 0], 0, 5),
            Box([], 5, 10),
            Box([10], 10, 15),
            Box([], 15, 20),
            Box([20, 20], 20, 25)
        }, h.Invoke(new double[] { 0, 0, 0, 10, 20, 20 }));
    }

    // it("bin(iterable) is equivalent to bin(array)")
    [Fact]
    public void BinIterableIsEquivalentToBinArray()
    {
        var h = D3.Bin();
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([0, 0, 0], 0, 5),
            Box([], 5, 10),
            Box([10], 10, 15),
            Box([], 15, 20),
            Box([20, 20], 20, 25)
        }, h.Invoke(Iterable(new double[] { 0, 0, 0, 10, 20, 20 })));
    }

    // it("bin.value(number) sets the constant value")
    [Fact]
    public void BinValueNumberSetsTheConstantValue()
    {
        var h = D3.Bin().Value(12); // Pointless, but for consistency.
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([0, 0, 0, 1, 2, 2], 12, 12),
        }, h.Invoke(new double[] { 0, 0, 0, 1, 2, 2 }));
    }

    // it("bin(data) does not bin null, undefined, or NaN")
    [Fact]
    public void BinDataDoesNotBinNullUndefinedOrNaN()
    {
        var h = D3.Bin<double?>();
        ArrayAssert.DeepStrictEqual(new[]
        {
            BoxOf<double?>([0], 0, 5),
            BoxOf<double?>([], 5, 10),
            BoxOf<double?>([10], 10, 15),
            BoxOf<double?>([], 15, 20),
            BoxOf<double?>([20, 20], 20, 25)
        }, h.Invoke(new double?[] { 0, null, null /* undefined */, double.NaN, 10, 20, 20 }));
    }

    // it("bin.value(function) sets the value accessor")
    [Fact]
    public void BinValueFunctionSetsTheValueAccessor()
    {
        var h = D3.Bin<Obj>().Value(d => d.Value);
        var a = new Obj(0);
        var b = new Obj(10);
        var c = new Obj(20);
        ArrayAssert.DeepStrictEqual(new[]
        {
            BoxOf<Obj>([a, a, a], 0, 5),
            BoxOf<Obj>([], 5, 10),
            BoxOf<Obj>([b], 10, 15),
            BoxOf<Obj>([], 15, 20),
            BoxOf<Obj>([c, c], 20, 25)
        }, h.Invoke(new[] { a, a, a, b, c, c }));
    }

    // it("bin.domain(array) sets the domain")
    [Fact]
    public void BinDomainArraySetsTheDomain()
    {
        var h = D3.Bin().Domain(new double[] { 0, 20 });
        ArrayAssert.DeepStrictEqual(new double[] { 0, 20 }, h.Domain()(System.Array.Empty<double>()));
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([1, 2, 2], 0, 5),
            Box([], 5, 10),
            Box([10], 10, 15),
            Box([18, 18], 15, 20)
        }, h.Invoke(new double[] { 1, 2, 2, 10, 18, 18 }));
    }

    // it("bin.domain(function) sets the domain accessor")
    [Fact]
    public void BinDomainFunctionSetsTheDomainAccessor()
    {
        double[]? actual = null;
        var values = new double[] { 1, 2, 2, 10, 18, 18 };
        Func<double[], double?[]> domain = values => { actual = values; return [0, 20]; };
        var h = D3.Bin().Domain(domain);
        Assert.Same(domain, h.Domain());
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([1, 2, 2], 0, 5),
            Box([], 5, 10),
            Box([10], 10, 15),
            Box([18, 18], 15, 20)
        }, h.Invoke(values));
        ArrayAssert.DeepStrictEqual(values, actual);
    }

    // it("bin.thresholds(number) sets the approximate number of bin thresholds")
    [Fact]
    public void BinThresholdsNumberSetsTheApproximateNumberOfBinThresholds()
    {
        var h = D3.Bin().Thresholds(3);
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([0, 0, 0], 0, 10),
            Box([10], 10, 20),
            Box([], 20, 30),
            Box([30, 30], 30, 40)
        }, h.Invoke(new double[] { 0, 0, 0, 10, 30, 30 }));
    }

    // it("bin.thresholds(array) sets the bin thresholds")
    [Fact]
    public void BinThresholdsArraySetsTheBinThresholds()
    {
        var h = D3.Bin().Thresholds(new double[] { 10, 20 });
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([0, 0, 0], 0, 10),
            Box([10], 10, 20),
            Box([30, 30], 20, 30)
        }, h.Invoke(new double[] { 0, 0, 0, 10, 30, 30 }));
    }

    // it("bin.thresholds(array) ignores thresholds outside the domain")
    [Fact]
    public void BinThresholdsArrayIgnoresThresholdsOutsideTheDomain()
    {
        var h = D3.Bin().Thresholds(new double[] { 0, 1, 2, 3, 4 });
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([0], 0, 1),
            Box([1], 1, 2),
            Box([2], 2, 3),
            Box([3], 3, 3)
        }, h.Invoke(new double[] { 0, 1, 2, 3 }));
    }

    // it("bin.thresholds(function) sets the bin thresholds accessor")
    [Fact]
    public void BinThresholdsFunctionSetsTheBinThresholdsAccessor()
    {
        object?[]? actual = null;
        var values = new double[] { 0, 0, 0, 10, 30, 30 };
        var h = D3.Bin().Thresholds((values, x0, x1) => { actual = [values, x0, x1]; return new double[] { 10, 20 }; });
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([0, 0, 0], 0, 10),
            Box([10], 10, 20),
            Box([30, 30], 20, 30)
        }, h.Invoke(values));
        ArrayAssert.DeepStrictEqual(new object?[] { values, 0, 30 }, actual);
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([0, 0, 0], 0, 5),
            Box([], 5, 10),
            Box([10], 10, 15),
            Box([], 15, 20),
            Box([], 20, 25),
            Box([], 25, 30),
            Box([30, 30], 30, 35)
        }, h.Thresholds((_, _, _) => 5).Invoke(values));
    }

    // it("bin(data) uses nice thresholds")
    [Fact]
    public void BinDataUsesNiceThresholds()
    {
        var h = D3.Bin().Domain(new double[] { 0, 1 }).Thresholds(5);
        ArrayAssert.DeepStrictEqual(new[]
        {
            new[] { 0.0, 0.2 },
            new[] { 0.2, 0.4 },
            new[] { 0.4, 0.6 },
            new[] { 0.6, 0.8 },
            new[] { 0.8, 1.0 }
        }, h.Invoke(System.Array.Empty<double>()).Select(b => new[] { b.X0, b.X1 }));
    }

    // it("bin()() returns bins whose rightmost bin is not too wide")
    [Fact]
    public void BinReturnsBinsWhoseRightmostBinIsNotTooWide()
    {
        var h = D3.Bin();
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([9.8], 9, 10),
            Box([10], 10, 11),
            Box([11], 11, 12),
            Box([12], 12, 13),
            Box([13, 13.2], 13, 14)
        }, h.Invoke(new[] { 9.8, 10, 11, 12, 13, 13.2 }));
    }

    // it("bin(data) handles fractional step correctly")
    [Fact]
    public void BinDataHandlesFractionalStepCorrectly()
    {
        var h = D3.Bin().Thresholds(10);
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([9.8], 9.5, 10),
            Box([10], 10, 10.5),
            Box([], 10.5, 11),
            Box([11], 11, 11.5),
            Box([], 11.5, 12),
            Box([12], 12, 12.5),
            Box([], 12.5, 13),
            Box([13, 13.2], 13, 13.5)
        }, h.Invoke(new[] { 9.8, 10, 11, 12, 13, 13.2 }));
    }

    // it("bin(data) handles fractional step correctly with a custom, non-aligned domain")
    [Fact]
    public void BinDataHandlesFractionalStepCorrectlyWithACustomNonAlignedDomain()
    {
        var h = D3.Bin().Thresholds(10).Domain(new[] { 9.7, 13.3 });
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([9.8], 9.7, 10),
            Box([10], 10, 10.5),
            Box([], 10.5, 11),
            Box([11], 11, 11.5),
            Box([], 11.5, 12),
            Box([12], 12, 12.5),
            Box([], 12.5, 13),
            Box([13, 13.2], 13, 13.3)
        }, h.Invoke(new[] { 9.8, 10, 11, 12, 13, 13.2 }));
    }

    // it("bin(data) handles fractional step correctly with a custom, aligned domain")
    [Fact]
    public void BinDataHandlesFractionalStepCorrectlyWithACustomAlignedDomain()
    {
        var h = D3.Bin().Thresholds(10).Domain(new[] { 9.5, 13.5 });
        ArrayAssert.DeepStrictEqual(new[]
        {
            Box([9.8], 9.5, 10),
            Box([10], 10, 10.5),
            Box([], 10.5, 11),
            Box([11], 11, 11.5),
            Box([], 11.5, 12),
            Box([12], 12, 12.5),
            Box([], 12.5, 13),
            Box([13, 13.2], 13, 13.5)
        }, h.Invoke(new[] { 9.8, 10, 11, 12, 13, 13.2 }));
    }

    // it("bin(data) coerces values to numbers as expected")
    [Fact]
    public void BinDataCoercesValuesToNumbersAsExpected()
    {
        // The default value accessor of D3.Bin<string>() coerces each datum like JS +d.
        var h = D3.Bin<string>().Thresholds(10);
        ArrayAssert.DeepStrictEqual(new[]
        {
            BoxOf<string>(["1"], 1, 1.5),
            BoxOf<string>([], 1.5, 2),
            BoxOf<string>(["2"], 2, 2.5),
            BoxOf<string>([], 2.5, 3),
            BoxOf<string>(["3"], 3, 3.5),
            BoxOf<string>([], 3.5, 4),
            BoxOf<string>(["4"], 4, 4.5),
            BoxOf<string>([], 4.5, 5),
            BoxOf<string>(["5"], 5, 5.5)
        }, h.Invoke(new[] { "1", "2", "3", "4", "5" }));
    }

#if HAS_DSV
    // it("bin(athletes) produces the expected result")
    [Fact]
    public void BinAthletesProducesTheExpectedResult()
    {
        // Assumes the future d3-dsv port: D3.CsvParse(string) returning rows indexable by column name (string values).
        var rows = D3.CsvParse(File.ReadAllText(TestPaths.Data("Array", "data", "athletes.csv")));
        var height = rows.Where(d => !string.IsNullOrEmpty(d["height"])).Select(d => Js.ToNumber(d["height"])).ToArray();
        var bins = D3.Bin().Thresholds(57).Invoke(height);
        ArrayAssert.DeepStrictEqual(new double[] { 1, 0, 0, 0, 0, 0, 2, 1, 2, 1, 1, 4, 11, 7, 13, 39, 78, 93, 119, 193, 354, 393, 573, 483, 651, 834, 808, 763, 627, 648, 833, 672, 578, 498, 395, 425, 278, 235, 182, 128, 91, 69, 43, 29, 21, 23, 3, 3, 1, 1, 1 }, bins.Select(b => b.Count));
    }
#endif

    // it("bin(data) assigns floating point values to the correct bins")
    [Fact]
    public void BinDataAssignsFloatingPointValuesToTheCorrectBins()
    {
        foreach (var n in new double[] { 1, 2, 5, 10, 20, 50, 100, 200, 500, 1000, 2000, 5000, 10000, 20000, 50000 })
        {
            Assert.True(D3.Bin().Thresholds(n).Invoke(D3.Ticks(1, 2, n)).All(d => d.Count == 1));
        }
    }

    // it("bin(data) assigns integer values to the correct bins")
    [Fact]
    public void BinDataAssignsIntegerValuesToTheCorrectBins()
    {
        ArrayAssert.DeepStrictEqual(new[] { Box([5], 4, 5) }, D3.Bin().Domain(new double[] { 4, 5 }).Invoke(new double[] { 5 }));
        var eights = new double[] { 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8 };
        ArrayAssert.DeepStrictEqual(new[] { Box([], 3, 4), Box([], 4, 5), Box([], 5, 6), Box([], 6, 7), Box(eights, 7, 8) },
            D3.Bin().Domain(new double[] { 3, 8 }).Invoke(eights));
    }

    // it("bin(data) does not mutate user-supplied thresholds as an array")
    [Fact]
    public void BinDataDoesNotMutateUserSuppliedThresholdsAsAnArray()
    {
        var thresholds = new double[] { 3, 4, 5, 6 };
        var b = D3.Bin().Domain(new double[] { 4, 5 }).Thresholds(thresholds);
        ArrayAssert.DeepStrictEqual(new[] { Box([], 4, 5), Box([5], 5, 5) }, b.Invoke(new double[] { 5 }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 5, 6 }, thresholds);
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 5, 6 }, b.Thresholds()(System.Array.Empty<double>(), double.NaN, double.NaN).Values);
    }

    // it("bin(data) does not mutate user-supplied thresholds as a function")
    [Fact]
    public void BinDataDoesNotMutateUserSuppliedThresholdsAsAFunction()
    {
        var thresholds = new double[] { 3, 4, 5, 6 };
        var b = D3.Bin().Domain(new double[] { 4, 5 }).Thresholds((_, _, _) => thresholds);
        ArrayAssert.DeepStrictEqual(new[] { Box([], 4, 5), Box([5], 5, 5) }, b.Invoke(new double[] { 5 }));
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 5, 6 }, thresholds);
        ArrayAssert.DeepStrictEqual(new double[] { 3, 4, 5, 6 }, b.Thresholds()(System.Array.Empty<double>(), double.NaN, double.NaN).Values);
    }
}
