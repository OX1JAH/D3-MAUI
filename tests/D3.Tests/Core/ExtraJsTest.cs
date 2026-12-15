// Hand-written tests for src/D3/Core. Every expected value is from node (V8) — see the comment on each test.
using System.Numerics;

namespace D3Net.Tests;

public class ExtraJsTest
{
    // expected value from node d3@7.9.2's runtime (node v24, V8): RangeError messages
    [Fact]
    public void RangeErrorsUseV8Messages()
    {
        Assert.Equal("toFixed() digits argument must be between 0 and 100", Assert.Throws<ArgumentOutOfRangeException>(() => Js.ToFixed(1, 101)).Message);
        Assert.Equal("toFixed() digits argument must be between 0 and 100", Assert.Throws<ArgumentOutOfRangeException>(() => Js.ToFixed(1, -1)).Message);
        Assert.Equal("toFixed() digits argument must be between 0 and 100", Assert.Throws<ArgumentOutOfRangeException>(() => Js.ToFixed(double.NaN, 1000)).Message);
        Assert.Equal("toExponential() argument must be between 0 and 100", Assert.Throws<ArgumentOutOfRangeException>(() => Js.ToExponential(1, 101)).Message);
        Assert.Equal("toPrecision() argument must be between 1 and 100", Assert.Throws<ArgumentOutOfRangeException>(() => Js.ToPrecision(1, 0)).Message);
        Assert.Equal("toString() radix argument must be between 2 and 36", Assert.Throws<ArgumentOutOfRangeException>(() => Js.ToStringRadix(1, 1)).Message);
        Assert.Equal("Invalid count value: -1", Assert.Throws<ArgumentOutOfRangeException>(() => Js.Repeat("a", -1)).Message);
    }

    // expected value from node: NaN.toExponential(1000) === "NaN", Infinity.toPrecision(0) === "Infinity"
    [Fact]
    public void NonFiniteValuesSkipTheRangeCheckOfToExponentialAndToPrecision()
    {
        Assert.Equal("NaN", Js.ToExponential(double.NaN, 1000));
        Assert.Equal("Infinity", Js.ToPrecision(double.PositiveInfinity, 0));
        Assert.Equal("1", Js.ToPrecision(1, null));
    }

    // expected value from node: Number([]) 0, Number([5]) 5, Number([1,2]) NaN, Number(true) 1, Number(null) 0
    [Fact]
    public void ToNumberOfRuntimeTypedValues()
    {
        Assert.Equal(0, Js.ToNumber(new List<double>()));
        Assert.Equal(5, Js.ToNumber(new[] { 5.0 }));
        Assert.True(double.IsNaN(Js.ToNumber(new[] { 1.0, 2.0 })));
        Assert.Equal(1, Js.ToNumber((object)true));
        Assert.Equal(0, Js.ToNumber((object?)null));
        Assert.Equal(0, Js.ToNumber((string?)null));
        Assert.Equal(42, Js.ToNumber((object)42));
        Assert.Equal(2.5, Js.ToNumber((object)2.5f));
        Assert.Equal(7, Js.ToNumber((object)7m));
        Assert.Equal(1e20, Js.ToNumber((object)new BigInteger(1e20)));
        Assert.Equal(3, Js.ToNumber((object)'3'));
        Assert.Equal(3, Js.ToNumber((object)"  0b11 "));
        // +new Date(Date.UTC(2020, 0, 2, 3, 4, 5, 678)) === 1577934245678
        Assert.Equal(1577934245678, Js.ToNumber((object)new DateTimeOffset(2020, 1, 2, 3, 4, 5, 678, TimeSpan.Zero)));
        Assert.Equal(1577934245678, Js.ToNumber((object)new DateTime(2020, 1, 2, 3, 4, 5, 678, DateTimeKind.Utc)));
        Assert.Equal(-1, Js.ToNumber((object)new DateTimeOffset(1969, 12, 31, 23, 59, 59, 999, TimeSpan.Zero)));
    }

    // expected value from node: String([1,null,[2,3]]) "1,,2,3"; String([0.1,-0,1e21]) "0.1,0,1e+21"
    [Fact]
    public void ToJsStringOfRuntimeTypedValues()
    {
        Assert.Equal("1,,2,3", Js.ToJsString(new object?[] { 1, null, new[] { 2, 3 } }));
        Assert.Equal("0.1,0,1e+21", Js.ToJsString(new[] { 0.1, -0.0, 1e21 }));
        Assert.Equal("null", Js.ToJsString(null));
        Assert.Equal("true", Js.ToJsString(true));
        Assert.Equal("1e+21", Js.ToJsString(1e21));
        Assert.Equal("0.10000000149011612", Js.ToJsString(0.1f)); // String(Math.fround(0.1))
        Assert.Equal("x", Js.ToJsString('x'));
        Assert.Equal("1,2", Js.Join(new[] { 1.0, 2.0 }));
    }

    // expected value from node: !!x for each
    [Fact]
    public void TruthyFollowsJsToBoolean()
    {
        Assert.False(Js.Truthy(null));
        Assert.False(Js.Truthy(0.0));
        Assert.False(Js.Truthy(-0.0));
        Assert.False(Js.Truthy(double.NaN));
        Assert.False(Js.Truthy(""));
        Assert.False(Js.Truthy((object)0));
        Assert.False(Js.Truthy((object)false));
        Assert.True(Js.Truthy("0"));
        Assert.True(Js.Truthy("false"));
        Assert.True(Js.Truthy(new List<int>()));
        Assert.True(Js.Truthy((object)double.NegativeInfinity));
    }

    // expected value from node: new Map([[NaN,1],[-0,2]]).set(0,3).set(NaN,4) entries → [[NaN,4],[0,3]]
    [Fact]
    public void JsMapUsesSameValueZeroAndInsertionOrder()
    {
        var m = new JsMap<double, int>([new(double.NaN, 1), new(-0.0, 2)]);
        m.Set(0, 3).Set(double.NaN, 4);
        var entries = m.ToList();
        Assert.Equal(2, m.Size);
        Assert.True(double.IsNaN(entries[0].Key));
        Assert.Equal(4, entries[0].Value);
        Assert.False(double.IsNegative(entries[1].Key)); // -0 stored as +0
        Assert.Equal(3, entries[1].Value);
        Assert.True(m.Has(-0.0));
        Assert.Equal(3, m.Get(-0.0));
        Assert.Equal(0, m.Get(5)); // undefined → default
        Assert.False(m.TryGet(5, out _));
        Assert.True(m.Delete(double.NaN));
        Assert.False(m.Delete(double.NaN));
        m.Set(double.NaN, 9);
        Assert.Equal([0.0, double.NaN], m.Keys().ToArray());
        Assert.Equal([3, 9], m.Values().ToArray());
        m.Clear();
        Assert.Equal(0, m.Size);
    }

    // expected value from node: const s = new Set([3,1,3,2]); s.delete(3); s.add(3); [...s] → [1,2,3]
    [Fact]
    public void JsSetUsesInsertionOrder()
    {
        var s = new JsSet<int>([3, 1, 3, 2]);
        Assert.Equal(3, s.Size);
        s.Delete(3);
        s.Add(3);
        Assert.Equal([1, 2, 3], s.ToArray());
        Assert.True(s.Has(2));
        var d = new JsSet<double>([-0.0, 0.0, double.NaN, double.NaN]);
        Assert.Equal(2, d.Size);
        Assert.False(double.IsNegative(d.First()));
    }

    // expected value from node: ["b", undefined, "a", null].sort() → ["a","b",null,undefined];
    // [10, 9, 1, -1, -0, 0.5, NaN].sort() → [-1, 0, 0.5, 1, 10, 9, NaN] (as strings)
    [Fact]
    public void DefaultSortOfObjectsAndNumbers()
    {
        var o = new List<object?> { "b", null, "a", 1.5 };
        Js.DefaultSort(o);
        Assert.Equal(new object?[] { 1.5, "a", "b", null }, o);
        var n = new List<double> { 10, 9, 1, -1, -0.0, 0.5, double.NaN };
        Js.DefaultSort(n);
        Assert.Equal(["-1", "0", "0.5", "1", "10", "9", "NaN"], n.Select(Js.NumberToString).ToArray());
    }

    // expected value from node: Math.round(-0.5) is -0, Math.round(2.5) 3, Math.round(-2.5) -2, Math.max() -Infinity,
    // Math.min() Infinity, Object.is(Math.max(-0, 0), 0), Object.is(Math.min(0, -0), -0)
    [Fact]
    public void MathEdgeCases()
    {
        Assert.True(Js.IsNegativeZero(Js.Round(-0.5)));
        Assert.Equal(3, Js.Round(2.5));
        Assert.Equal(-2, Js.Round(-2.5));
        Assert.Equal(double.NegativeInfinity, Js.Max());
        Assert.Equal(double.PositiveInfinity, Js.Min());
        Assert.False(double.IsNegative(Js.Max(-0.0, 0.0)));
        Assert.True(double.IsNegative(Js.Min(0.0, -0.0)));
        Assert.Equal(0.0, Js.Hypot());
        Assert.Equal(double.PositiveInfinity, Js.Hypot(double.NaN, double.NegativeInfinity));
        Assert.Equal(-1, Js.Or0(4294967295.0));
        Assert.Equal(4294967295.0, Js.Ushr0(-1));
        Assert.Equal(2.220446049250313e-16, Js.Epsilon);
        Assert.Equal(Js.Epsilon, Math.Pow(2, -52));
        Assert.Equal(5e-324, Js.MinValue);
        Assert.True(Js.IsInteger(-0.0));
        Assert.False(Js.IsSafeInteger(9007199254740992));
        Assert.True(Js.ObjectIs(double.NaN, double.NaN));
        Assert.False(Js.ObjectIs(0.0, -0.0));
        Assert.True(Js.SameValueZero(0.0, -0.0));
        // Math.pow(-0, 0.5) is +0 (not sqrt(-0) = -0); Math.pow(-Infinity, 0.5) is Infinity
        Assert.False(double.IsNegative(Js.Pow(-0.0, 0.5)));
        Assert.Equal(double.PositiveInfinity, Js.Pow(double.NegativeInfinity, 0.5));
        Assert.Equal(1, Js.Pow(double.NaN, 0));
        Assert.True(double.IsNaN(Js.Pow(1, double.NaN)));
        Assert.True(double.IsNaN(Js.Pow(-1, double.PositiveInfinity)));
    }

    // expected value from node: parseInt(null, 36) 1112745; parseInt("0x") NaN; parseInt("-0") -0;
    // parseFloat("-.5e-3x") -0.0005
    [Fact]
    public void ParseEdgeCases()
    {
        Assert.Equal(1112745, Js.ParseInt(null, 36));
        Assert.True(double.IsNaN(Js.ParseInt("0x")));
        Assert.True(Js.IsNegativeZero(Js.ParseInt("-0")));
        Assert.Equal(-0.0005, Js.ParseFloat("-.5e-3x"));
        Assert.Equal(31, Js.ParseInt("1f", 16.9)); // radix goes through ToInt32
        Assert.Equal(17, Js.ParseInt("17", double.NaN)); // NaN radix → 0 → auto
    }
}
