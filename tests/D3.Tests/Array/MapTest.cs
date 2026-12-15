// Port of d3-array/test/map-test.js
namespace D3Net.Tests;

public class MapTest
{
    private static IEnumerable<double> Generate(params double[] values)
    {
        foreach (var v in values) yield return v;
    }

    // it("map(values, mapper) returns the mapped values")
    [Fact]
    public void MapValuesMapperReturnsTheMappedValues()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 2, 4, 6, 4, 2 }, D3.Map(new double[] { 1, 2, 3, 2, 1 }, x => x * 2));
    }

    // it("map(values, mapper) accepts an iterable")
    [Fact]
    public void MapValuesMapperAcceptsAnIterable()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 2, 4, 6 }, D3.Map(new InternSet<double>(new double[] { 1, 2, 3, 2, 1 }), x => x * 2));
        ArrayAssert.DeepStrictEqual(new double[] { 2, 4, 6, 4, 2 }, D3.Map(Generate(1, 2, 3, 2, 1), x => x * 2));
    }

    // it("map(values, mapper) accepts a typed array")
    [Fact]
    public void MapValuesMapperAcceptsATypedArray()
    {
        ArrayAssert.DeepStrictEqual(new double[] { 2, 4, 6, 4, 2 }, D3.Map(new byte[] { 1, 2, 3, 2, 1 }, x => x * 2));
    }

    // it("map(values, mapper) enforces that test is a function")
    [Fact]
    public void MapValuesMapperEnforcesThatTestIsAFunction()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Map(System.Array.Empty<double>(), (Func<double, double>)null!));
    }

    // it("map(values, mapper) enforces that values is iterable")
    [Fact]
    public void MapValuesMapperEnforcesThatValuesIsIterable()
    {
        Assert.ThrowsAny<ArgumentException>(() => D3.Map((IEnumerable<object>)null!, _ => true));
    }

    // it("map(values, mapper) passes test (value, index, values)")
    [Fact]
    public void MapValuesMapperPassesTestValueIndexValues()
    {
        var calls = new List<(object?, double, int, IEnumerable<double>)>();
        var values = new InternSet<double>(new double[] { 5, 4, 3, 2, 1 });
        D3.Map(values, (d, i, v) => { calls.Add((null, d, i, v)); return 0; });
        Assert.Equal(new (object?, double, int, IEnumerable<double>)[]
        {
            (null, 5, 0, values),
            (null, 4, 1, values),
            (null, 3, 2, values),
            (null, 2, 3, values),
            (null, 1, 4, values)
        }, calls);
    }

    // it("map(values, mapper) does not skip sparse elements")
    [Fact]
    public void MapValuesMapperDoesNotSkipSparseElements()
    {
        // undefined * 2 is NaN in JS
        ArrayAssert.DeepStrictEqual(new double[] { double.NaN, 2, 4, double.NaN },
            D3.Map(new double?[] { null, 1, 2, null }, x => ArrayJs.ToNumber(x) * 2));
    }
}
