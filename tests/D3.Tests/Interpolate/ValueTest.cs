// Port of d3-interpolate/test/value-test.js
using System.Text;
using static D3Net.Tests.InterpolateAsserts;

namespace D3Net.Tests;

// Every case goes through the runtime-typed dispatcher D3.Interpolate(object?, object?) (JS d3.interpolate).
public class InterpolateValueTest
{
    private static Func<double, object?> Interpolate(object? a, object? b) => D3.Interpolate(a, b);

    // it("interpolate(a, b) interpolates strings if b is a string and not a color")
    [Fact]
    public void InterpolateInterpolatesStringsIfBIsAStringAndNotAColor()
    {
        Assert.Equal("bar", Interpolate("foo", "bar")(0.5));
    }

    // it("interpolate(a, b) interpolates strings if b is a string and not a color, even if b is coercible to a number")
    [Fact]
    public void InterpolateInterpolatesStringsIfBIsAStringAndNotAColorEvenIfBIsCoercibleToANumber()
    {
        Assert.Equal("1.5", Interpolate("1", "2")(0.5));
        Assert.Equal(" 1.5", Interpolate(" 1", " 2")(0.5));
    }

    // it("interpolate(a, b) interpolates RGB colors if b is a string and a color")
    [Fact]
    public void InterpolateInterpolatesRGBColorsIfBIsAStringAndAColor()
    {
        Assert.Equal("rgb(128, 0, 128)", Interpolate("red", "blue")(0.5));
        Assert.Equal("rgb(128, 0, 128)", Interpolate("#ff0000", "#0000ff")(0.5));
        Assert.Equal("rgb(128, 0, 128)", Interpolate("#f00", "#00f")(0.5));
        Assert.Equal("rgb(128, 0, 128)", Interpolate("rgb(255, 0, 0)", "rgb(0, 0, 255)")(0.5));
        Assert.Equal("rgb(128, 0, 128)", Interpolate("rgba(255, 0, 0, 1.0)", "rgba(0, 0, 255, 1.0)")(0.5));
        Assert.Equal("rgb(128, 0, 128)", Interpolate("rgb(100%, 0%, 0%)", "rgb(0%, 0%, 100%)")(0.5));
        Assert.Equal("rgb(128, 0, 128)", Interpolate("rgba(100%, 0%, 0%, 1.0)", "rgba(0%, 0%, 100%, 1.0)")(0.5));
        Assert.Equal("rgba(128, 0, 128, 0.6)", Interpolate("rgba(100%, 0%, 0%, 0.5)", "rgba(0%, 0%, 100%, 0.7)")(0.5));
    }

    // it("interpolate(a, b) interpolates RGB colors if b is a color")
    [Fact]
    public void InterpolateInterpolatesRGBColorsIfBIsAColor()
    {
        Assert.Equal("rgb(128, 0, 128)", Interpolate("red", D3.Rgb("blue"))(0.5));
        Assert.Equal("rgb(128, 0, 128)", Interpolate("red", D3.Hsl("blue"))(0.5));
    }

    // it("interpolate(a, b) interpolates arrays if b is an array")
    [Fact]
    public void InterpolateInterpolatesArraysIfBIsAnArray()
    {
        DeepStrictEqual(new object[] { "rgb(128, 0, 128)" }, Interpolate(new object[] { "red" }, new object[] { "blue" })(0.5));
    }

    // it("interpolate(a, b) interpolates arrays if b is an array, even if b is coercible to a number")
    [Fact]
    public void InterpolateInterpolatesArraysIfBIsAnArrayEvenIfBIsCoercibleToANumber()
    {
        DeepStrictEqual(new object[] { 1.5 }, Interpolate(new object[] { 1.0 }, new object[] { 2.0 })(0.5));
    }

    // it("interpolate(a, b) interpolates numbers if b is a number")
    [Fact]
    public void InterpolateInterpolatesNumbersIfBIsANumber()
    {
        Assert.Equal(1.5, Interpolate(1, 2)(0.5));
        Assert.True(double.IsNaN((double)Interpolate(1, double.NaN)(0.5)!));
    }

    // it("interpolate(a, b) interpolates objects if b is an object that is not coercible to a number")
    [Fact]
    public void InterpolateInterpolatesObjectsIfBIsAnObjectThatIsNotCoercibleToANumber()
    {
        DeepStrictEqual(new Dictionary<string, object?> { ["color"] = "rgb(128, 0, 128)" },
            Interpolate(new Dictionary<string, object?> { ["color"] = "red" }, new Dictionary<string, object?> { ["color"] = "blue" })(0.5));
    }

    // it("interpolate(a, b) interpolates numbers if b is an object that is coercible to a number")
    // JS: new Number(2) and new String("2") are objects whose valueOf gives 2 and "2". A boxed C# double is a plain
    // number and a C# string a plain string, so the wrapper objects are modelled with IValueOf (and, for the
    // String wrapper, also as an object whose ToString() is "2").
    [Fact]
    public void InterpolateInterpolatesNumbersIfBIsAnObjectThatIsCoercibleToANumber()
    {
        Assert.Equal(1.5, Interpolate(1, new InterpolateValueOfObject(2.0))(0.5));
        Assert.Equal(1.5, Interpolate(1, new InterpolateValueOfObject("2"))(0.5));
        Assert.Equal(1.5, Interpolate(1, new StringBuilder("2"))(0.5));
    }

    // it("interpolate(a, b) interpolates dates if b is a date")
    [Fact]
    public void InterpolateInterpolatesDatesIfBIsADate()
    {
        var i = Interpolate(new JsDate(2000, 0, 1), new JsDate(2000, 0, 2));
        var d = i(0.5);
        Assert.IsType<JsDate>(d);
        Assert.Equal(+new JsDate(2000, 0, 1, 12), +(JsDate)i(0.5)!);
    }

    // it("interpolate(a, b) returns the constant b if b is null, undefined or a boolean")
    [Fact]
    public void InterpolateReturnsTheConstantBIfBIsNullUndefinedOrABoolean()
    {
        Assert.Null(Interpolate(0, null)(0.5));
        Assert.Null(Interpolate(0, null)(0.5)); // undefined: C# null stands for both
        Assert.Equal(true, Interpolate(0, true)(0.5));
        Assert.Equal(false, Interpolate(0, false)(0.5));
    }

    // it("interpolate(a, b) interpolates objects without prototype")
    [Fact]
    public void InterpolateInterpolatesObjectsWithoutPrototype()
    {
        DeepStrictEqual(new Dictionary<string, object?> { ["foo"] = 1.0 },
            Interpolate(new Dictionary<string, object?> { ["foo"] = 0.0 }, new Dictionary<string, object?> { ["foo"] = 2.0 })(0.5));
    }

    // function noproto(properties, proto = null) { return Object.assign(Object.create(proto), properties); }
    // for…in sees the own properties, then the prototype's enumerable ones (here the valueOf/toString functions).
    private static InterpolateJsObject Noproto(object? foo, string protoKey, Func<InterpolateJsObject, object?> protoFn) =>
        new() { ["foo"] = foo, [protoKey] = protoFn };

    // function foo() { return this.foo; }
    private static object? Foo(InterpolateJsObject self) => self["foo"];

    // function fooString() { return String(this.foo); }
    private static object? FooString(InterpolateJsObject self) => self["foo"] switch
    {
        double d => Js.NumberToString(d),
        var v => v?.ToString(),
    };

    // it("interpolate(a, b) interpolates objects with numeric valueOf as numbers")
    [Fact]
    public void InterpolateInterpolatesObjectsWithNumericValueOfAsNumbers()
    {
        DeepStrictEqual(1.0, Interpolate(Noproto(0.0, "valueOf", Foo), Noproto(2.0, "valueOf", Foo))(0.5));
    }

    // it("interpolate(a, b) interpolates objects with string valueOf as numbers if valueOf result is coercible to number")
    [Fact]
    public void InterpolateInterpolatesObjectsWithStringValueOfAsNumbersIfValueOfResultIsCoercibleToNumber()
    {
        DeepStrictEqual(1.0, Interpolate(Noproto(0.0, "valueOf", FooString), Noproto(2.0, "valueOf", FooString))(0.5));
    }

    // valueOf appears here as object because:
    // - we use for-in loop and it will ignore only fields coming from built-in prototypes;
    // - we replace functions with objects.
    // it("interpolate(a, b) interpolates objects with string valueOf as objects if valueOf result is not coercible to number")
    [Fact]
    public void InterpolateInterpolatesObjectsWithStringValueOfAsObjectsIfValueOfResultIsNotCoercibleToNumber()
    {
        DeepStrictEqual(new Dictionary<string, object?> { ["foo"] = "baz", ["valueOf"] = new Dictionary<string, object?>() },
            Interpolate(Noproto("bar", "valueOf", FooString), Noproto("baz", "valueOf", FooString))(0.5));
    }

    // it("interpolate(a, b) interpolates objects with toString as numbers if toString result is coercible to number")
    [Fact]
    public void InterpolateInterpolatesObjectsWithToStringAsNumbersIfToStringResultIsCoercibleToNumber()
    {
        DeepStrictEqual(1.0, Interpolate(Noproto(0.0, "toString", FooString), Noproto(2.0, "toString", FooString))(0.5));
    }

    // toString appears here as object because:
    // - we use for-in loop and it will ignore only fields coming from built-in prototypes;
    // - we replace functions with objects.
    // it("interpolate(a, b) interpolates objects with toString as objects if toString result is not coercible to number")
    [Fact]
    public void InterpolateInterpolatesObjectsWithToStringAsObjectsIfToStringResultIsNotCoercibleToNumber()
    {
        DeepStrictEqual(new Dictionary<string, object?> { ["foo"] = "baz", ["toString"] = new Dictionary<string, object?>() },
            Interpolate(Noproto("bar", "toString", FooString), Noproto("baz", "toString", FooString))(0.5));
    }

    // it("interpolate(a, b) interpolates number arrays if b is a typed array")
    [Fact]
    public void InterpolateInterpolatesNumberArraysIfBIsATypedArray()
    {
        DeepStrictEqual(new double[] { -0.5, 0.5 }, Interpolate(new object[] { 0.0, 0.0 }, new double[] { -1, 1 })(0.5));
        Assert.IsType<double[]>(Interpolate(new object[] { 0.0, 0.0 }, new double[] { -1, 1 })(0.5));
        DeepStrictEqual(new float[] { -0.5f, 0.5f }, Interpolate(new object[] { 0.0, 0.0 }, new float[] { -1, 1 })(0.5));
        Assert.IsType<float[]>(Interpolate(new object[] { 0.0, 0.0 }, new float[] { -1, 1 })(0.5));
        DeepStrictEqual(new uint[] { (uint)(Math.Pow(2, 31) - 1), 1 }, Interpolate(new object[] { 0.0, 0.0 }, new uint[] { unchecked((uint)-2), 2 })(0.5));
        Assert.IsType<uint[]>(Interpolate(new object[] { 0.0, 0.0 }, new uint[] { unchecked((uint)-1), 1 })(0.5));
        DeepStrictEqual(new byte[] { (byte)(Math.Pow(2, 7) - 1), 1 }, Interpolate(new object[] { 0.0, 0.0 }, new byte[] { unchecked((byte)-2), 2 })(0.5));
        Assert.IsType<byte[]>(Interpolate(new object[] { 0.0, 0.0 }, new byte[] { unchecked((byte)-1), 1 })(0.5));
    }
}
