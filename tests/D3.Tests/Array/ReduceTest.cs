// Port of d3-array/test/reduce-test.js
namespace D3Net.Tests;

public class ReduceTest
{
    private static IEnumerable<double> Generate(params double[] values)
    {
        foreach (var v in values) yield return v;
    }

    // it("reduce(values, reducer) returns the reduced value")
    [Fact]
    public void ReduceValuesReducerReturnsTheReducedValue()
    {
        ArrayAssert.StrictEqual(9, D3.Reduce(new double?[] { 1, 2, 3, 2, 1 }, (p, v) => p + v));
        ArrayAssert.StrictEqual(3, D3.Reduce(new double?[] { 1, 2 }, (p, v) => p + v));
        ArrayAssert.StrictEqual(1, D3.Reduce(new double?[] { 1 }, (p, v) => p + v));
        Assert.Null(D3.Reduce(System.Array.Empty<double?>(), (p, v) => p + v));
    }

    // it("reduce(values, reducer, initial) returns the reduced value")
    [Fact]
    public void ReduceValuesReducerInitialReturnsTheReducedValue()
    {
        ArrayAssert.StrictEqual(9, D3.Reduce(new double[] { 1, 2, 3, 2, 1 }, (p, v) => p + v, 0.0));
        ArrayAssert.StrictEqual(1, D3.Reduce(new double[] { 1 }, (p, v) => p + v, 0.0));
        ArrayAssert.StrictEqual(0, D3.Reduce(System.Array.Empty<double>(), (p, v) => p + v, 0.0));
        ArrayAssert.DeepStrictEqual(new double[] { 1, 2, 3, 2, 1 },
            D3.Reduce(new double[] { 1, 2, 3, 2, 1 }, (List<double> p, double v) => p.Concat(new[] { v }).ToList(), new List<double>()));
    }

    // it("reduce(values, reducer) accepts an iterable")
    [Fact]
    public void ReduceValuesReducerAcceptsAnIterable()
    {
        ArrayAssert.StrictEqual(6, D3.Reduce(new InternSet<double>(new double[] { 1, 2, 3, 2, 1 }), (p, v) => p + v));
        ArrayAssert.StrictEqual(9, D3.Reduce(Generate(1, 2, 3, 2, 1), (p, v) => p + v));
        ArrayAssert.StrictEqual(9, D3.Reduce(new byte[] { 1, 2, 3, 2, 1 }, (p, v) => (byte)(p + v)));
    }

    // it("reduce(values, reducer) enforces that test is a function")
    [Fact]
    public void ReduceValuesReducerEnforcesThatTestIsAFunction()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Reduce(System.Array.Empty<double>(), (Func<double, double, double>)null!));
    }

    // it("reduce(values, reducer) enforces that values is iterable")
    [Fact]
    public void ReduceValuesReducerEnforcesThatValuesIsIterable()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Reduce((IEnumerable<object>)null!, (_, _) => true));
    }

    // it("reduce(values, reducer) passes reducer (reduced, value, index, values)")
    [Fact]
    public void ReduceValuesReducerPassesReducerReducedValueIndexValues()
    {
        var calls = new List<(object?, double, double, int, IEnumerable<double>)>();
        var values = new InternSet<double>(new double[] { 5, 4, 3, 2, 1 });
        D3.Reduce(values, (p, v, i, vs) => { calls.Add((null, p, v, i, vs)); return p + v; });
        Assert.Equal(new (object?, double, double, int, IEnumerable<double>)[]
        {
            (null, 5, 4, 1, values),
            (null, 9, 3, 2, values),
            (null, 12, 2, 3, values),
            (null, 14, 1, 4, values)
        }, calls);
    }

    // it("reduce(values, reducer, initial) passes reducer (reduced, value, index, values)")
    [Fact]
    public void ReduceValuesReducerInitialPassesReducerReducedValueIndexValues()
    {
        var calls = new List<(object?, double, double, int, IEnumerable<double>)>();
        var values = new InternSet<double>(new double[] { 5, 4, 3, 2, 1 });
        D3.Reduce(values, (double p, double v, int i, IEnumerable<double> vs) => { calls.Add((null, p, v, i, vs)); return p + v; }, 0.0);
        Assert.Equal(new (object?, double, double, int, IEnumerable<double>)[]
        {
            (null, 0, 5, 0, values),
            (null, 5, 4, 1, values),
            (null, 9, 3, 2, values),
            (null, 12, 2, 3, values),
            (null, 14, 1, 4, values)
        }, calls);
    }

    // it("reduce(values, reducer, initial) does not skip sparse elements")
    [Fact]
    public void ReduceValuesReducerInitialDoesNotSkipSparseElements()
    {
        ArrayAssert.StrictEqual(1, D3.Reduce(new double?[] { null, 1, 2, null }, (double p, double? v) => p + (v == null ? -1 : v.Value), 0.0));
    }
}
