// Extra tests for d3-interpolate (not in upstream): the C# API shapes, the JS "same container" semantics, typed
// overloads, typed-array conversions and errors. Values marked "expected value from node d3@7.9.2" were obtained by
// running the real JS.
using System.Collections;
using static D3Net.Tests.InterpolateAsserts;

namespace D3Net.Tests;

public class ExtraInterpolateApiTest
{
    // expected value from node d3@7.9.2
    [Fact]
    public void CallableExportsCanBeCalledDirectlyThroughInvokeAndPassedAsValues()
    {
        Assert.Equal("rgb(128, 0, 128)", D3.InterpolateRgb("red", "blue")(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.InterpolateRgb.Invoke("red", "blue")(0.5));
        Assert.Equal("rgb(153, 121, 167)", D3.InterpolateRgb.Gamma(3).Invoke("steelblue", "#f00")(0.2));
        Assert.Equal("rgb(255, 0, 134)", D3.InterpolateCubehelix.Gamma(2)("red", "blue")(0.3));
        RgbInterpolatorFactory f = D3.InterpolateRgb;
        Assert.Equal(new[] { "rgb(255, 0, 0)", "rgb(0, 128, 0)", "rgb(0, 0, 255)" },
            D3.Quantize(D3.Piecewise(new Func<object?, object?, Func<double, string>>(f), new object?[] { "red", "green", "blue" }), 3));
        Assert.Equal("rgb(255, 0, 153)", D3.Piecewise<string, string>(D3.InterpolateHsl, ["red", "blue"])(0.3));

        var zoom = D3.InterpolateZoom([0, 0, 1], [10, 0, 8]);
        Assert.Equal(2872.479696500401, zoom.Duration);
        Func<double, double[]> asFunc = zoom;
        Assert.Equal(new[] { 1.1111111111111134, 0, 6.892472186342647 }, asFunc(0.5));
        zoom.Duration = 5; // writable, like the JS property
        Assert.Equal(5, zoom.Duration);
        Assert.Equal(D3.InterpolateZoom.Invoke([0, 0, 1], [10, 0, 8]).Invoke(0.25), D3.InterpolateZoom([0, 0, 1], [10, 0, 8]).Invoke(0.25));
        Assert.Equal(D3.InterpolateZoom.Rho(2)([0, 0, 1], [10, 0, 8]).Invoke(0.25), D3.InterpolateZoom.Rho(new InterpolateValueOfObject(2.0))([0, 0, 1], [10, 0, 8]).Invoke(0.25));
    }

    [Fact]
    public void ContainersAreReusedAcrossCallsAsInJs()
    {
        var array = D3.InterpolateArray(new object[] { 1.0 }, new object[] { 2.0 });
        Assert.Same(array(0.2), array(0.4));
        var numbers = D3.InterpolateNumberArray(new double[] { 1 }, new double[] { 2 });
        Assert.Same(numbers(0.2), numbers(0.4));
        var obj = D3.InterpolateObject(new Dictionary<string, object?> { ["a"] = 1.0 }, new Dictionary<string, object?> { ["a"] = 2.0 });
        Assert.Same(obj(0.2), obj(0.4));
        var date = D3.Interpolate((object)new JsDate(0), new JsDate(1000));
        Assert.Same(date(0.2), date(0.4));
        // The input arrays are read live by numberArray, as in JS.
        var b = new double[] { 10 };
        var live = D3.InterpolateNumberArray(new double[] { 0 }, b);
        b[0] = 20;
        Assert.Equal(new double[] { 10 }, live(0.5));
    }

    [Fact]
    public void TypedOverloadsAgreeWithTheDispatcher()
    {
        Func<double, double> n = D3.Interpolate(1, 3);
        Assert.Equal(2, n(0.5));
        Func<double, string?> s = D3.Interpolate("a1", "a3");
        Assert.Equal("a2", s(0.5));
        Assert.Equal("rgb(128, 0, 128)", D3.Interpolate("red", "blue")(0.5));
        Assert.Null(D3.Interpolate("x", (string?)null)(0.5));
        Func<double, string> c = D3.Interpolate("red", D3.Rgb("blue"));
        Assert.Equal("rgb(128, 0, 128)", c(0.5));
        Func<double, JsDate> j = D3.Interpolate(new JsDate(0), new JsDate(1000));
        Assert.Equal(500, +j(0.5));
        Func<double, DateTime> d = D3.Interpolate(new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2000, 1, 2, 0, 0, 0, DateTimeKind.Utc));
        Assert.Equal(new DateTime(2000, 1, 1, 12, 0, 0, DateTimeKind.Utc), d(0.5));
        Assert.Equal(DateTimeKind.Utc, d(0.5).Kind);
        Func<double, float[]> fa = D3.Interpolate(new double[] { 0 }, new float[] { 1 });
        Assert.Equal(new float[] { 0.5f }, fa(0.5));
        Func<double, object?[]> ga = D3.Interpolate(new object[] { "red" }, new object?[] { "blue" });
        Assert.Equal(new object?[] { "rgb(128, 0, 128)" }, ga(0.5));
        // The runtime dispatcher keeps the type of a DateTime end value.
        var dt = D3.Interpolate((object)new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), (object)new DateTime(2000, 1, 2, 0, 0, 0, DateTimeKind.Utc))(0.5);
        Assert.Equal(new DateTime(2000, 1, 1, 12, 0, 0, DateTimeKind.Utc), dt);
        // Any C# numeric type is a JS number.
        Assert.Equal(1.5, D3.Interpolate(1, (object)2)(0.5));
        Assert.Equal(1.5, D3.Interpolate(1, (object)2f)(0.5));
        Assert.Equal(1.5, D3.Interpolate(1, (object)2m)(0.5));
        // expected value from node d3@7.9.2: interpolate(1, "rgb(0,0,0)") is a color interpolation
        Assert.Equal("rgb(0, 0, 0)", D3.Interpolate(1, (object)"rgb(0,0,0)")(0.5));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void TypedArraysStoreWithJsConversions()
    {
        Assert.Equal(new sbyte[] { -2, 56 }, D3.InterpolateNumberArray(new double[] { 0, 0 }, new sbyte[] { 127, -100 })(2));
        Assert.Equal(new short[] { -25536, -2 }, D3.InterpolateNumberArray(new double[] { 0, 0 }, new short[] { 20000, -1 })(2));
        Assert.Equal(new int[] { -1294967296, 14 }, D3.InterpolateNumberArray(new double[] { 0, 0 }, new int[] { 1500000000, 7 })(2));
        Assert.Equal(new float[] { 0.1f, 1f / 3 }, D3.InterpolateNumberArray(new double[] { 0, 0 }, new float[] { 0.1f, 1f / 3 })(1));
        Assert.Equal(new ushort[] { 32766, 1 }, D3.InterpolateNumberArray(new double[] { 0, 0 }, new ushort[] { 65535, 1 })(1.5));
        Assert.Equal(new byte[] { 44, 4 }, D3.InterpolateNumberArray(new double[] { 0, 0 }, new byte[] { 200, 3 })(1.5));
        var nan = D3.InterpolateNumberArray(new double[] { 0, 0 }, new double[] { 1, 2 })(double.NaN);
        Assert.True(double.IsNaN(nan[0]) && double.IsNaN(nan[1]));
        // interpolateNumberArray([1, "x", undefined], Uint8Array.of(9, 9, 9))(0.5) → [5, 0, 0] (C# null is undefined)
        Assert.Equal(new byte[] { 5, 0, 0 }, D3.InterpolateNumberArray(new object?[] { 1.0, "x", null }, new byte[] { 9, 9, 9 })(0.5));
        // The CLR lets uint[] pass `is int[]`; the element type must still be uint.
        Assert.Equal(new uint[] { 4294967295 }, D3.InterpolateArray(new double[] { 0 }, (IList)new uint[] { 4294967295 })(1));
        Assert.IsType<uint[]>(D3.InterpolateArray(new double[] { 0 }, (IList)new uint[] { 1 })(1));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ObjectsArraysAndStringsFollowJsCoercion()
    {
        // interpolateObject([1, 2], {0: 3, length: 9})(0.5) → {"0": 2, "length": 5.5}: `"length" in array` is true.
        DeepStrictEqual(new Dictionary<string, object?> { ["0"] = 2.0, ["length"] = 5.5 },
            D3.InterpolateObject(new object[] { 1.0, 2.0 }, new Dictionary<string, object?> { ["0"] = 3.0, ["length"] = 9.0 })(0.5));
        // Keys come out in JS property order: array-index keys ascending, then constants, then interpolated keys.
        var o = D3.InterpolateObject(new Dictionary<string, object?> { ["b"] = 0.0 },
            new Dictionary<string, object?> { ["b"] = 1.0, ["x"] = "y", ["10"] = 1.0, ["2"] = 2.0 })(0.5);
        Assert.Equal(new[] { "2", "10", "x", "b" }, o.Keys.ToArray());
        // interpolateString(1, undefined)(0.5) → "undefined"; interpolateString(undefined, "5px")(0.5) → "5px"
        Assert.Equal("undefined", D3.InterpolateString(1, (object?)null)(0.5));
        Assert.Equal("undefined", D3.InterpolateString("1", null)(0.5));
        Assert.Equal("5px", D3.InterpolateString(null, "5px")(0.5));
        Assert.Equal("4.5px", D3.InterpolateString(new InterpolateValueOfObject("2px"), new InterpolateValueOfObject("12px"))(0.25));
        // interpolateDiscrete([])(0.5) → undefined
        Assert.Null(D3.InterpolateDiscrete(new double[0])(0.5));
        Assert.Null(D3.InterpolateDiscrete(new string[0])(0.5));
        Assert.Equal("b", D3.InterpolateDiscrete(new List<string> { "a", "b" })(0.75));
        // interpolate("x", null)(0.5) → null
        Assert.Null(D3.Interpolate("x", (object?)null)(0.5));
        // interpolateHue on runtime-typed values
        Assert.Equal(355, D3.InterpolateHue("350", 360.0)(0.5));
        Assert.Equal(2, D3.InterpolateNumber("1", new InterpolateValueOfObject(3.0))(0.5));
        Assert.Equal(3, D3.InterpolateRound("2.6", "3.6")(0.6));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ErrorsMatchJs()
    {
        // piecewise([1])(0.5) → TypeError "I[i] is not a function"
        Assert.Equal("I[i] is not a function", Assert.Throws<InvalidOperationException>(() => D3.Piecewise(new double[] { 1 })(0.5)).Message);
        Assert.Equal("I[i] is not a function", Assert.Throws<InvalidOperationException>(() => D3.Piecewise(new double[] { 1, 2 })(double.NaN)).Message);
        // quantize(i, -1) → RangeError "Invalid array length"
        Assert.Equal("Invalid array length", Assert.Throws<ArgumentOutOfRangeException>(() => D3.Quantize(D3.InterpolateNumber(0, 1), -1)).Message);
        // interpolateRgbBasis([]) → TypeError "Cannot set properties of undefined (setting 'opacity')"
        Assert.Equal("Cannot set properties of undefined (setting 'opacity')",
            Assert.Throws<InvalidOperationException>(() => D3.InterpolateRgbBasis(new object?[0])).Message);
        // interpolate({0: 3}, [5, 6]) → RangeError "Invalid array length" (genericArray with a non-array a)
        Assert.Equal("Invalid array length", Assert.Throws<ArgumentOutOfRangeException>(() =>
            D3.Interpolate(new Dictionary<string, object?> { ["0"] = 3.0 }, (object)new object[] { 5.0, 6.0 })).Message);
        // A DateTime result outside the DateTime range throws (use JsDate for those).
        Assert.Throws<ArgumentOutOfRangeException>(() => D3.InterpolateDate(DateTime.MinValue, DateTime.MaxValue)(-1));
        Assert.Throws<ArgumentException>(() => D3.InterpolateNumberArray(null, new long[] { 1 }));
    }
}
