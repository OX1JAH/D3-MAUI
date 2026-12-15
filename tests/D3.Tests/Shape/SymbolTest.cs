// Port of d3-shape/test/symbol-test.js
namespace D3Net.Tests;

public class ShapeSymbolTest
{
    // JS {z: …}
    private sealed record ZDatum(double Z);

    // it("symbol() returns a default symbol shape")
    [Fact]
    public void symbol_returns_a_default_symbol_shape()
    {
        var s = D3.Symbol();
        Assert.Same(D3.SymbolCircle, s.Type()(null, 0));
        Assert.Equal(64, s.Size()(null, 0));
        Assert.Null(s.Context());
        ShapeAssert.AssertPathEqual(s.Invoke(), "M4.513517,0A4.513517,4.513517,0,1,1,-4.513517,0A4.513517,4.513517,0,1,1,4.513517,0");
    }

    // it("symbol().size(f)(…) propagates the context and arguments to the specified function")
    [Fact]
    public void symbol_size_f_etc_propagates_the_context_and_arguments_to_the_specified_function()
    {
        // JS checks `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
        (double d, int i)? actual = null;
        D3.Symbol<double>().Size((double d, int i) => { actual = (d, i); return 64; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("symbol().type(f)(…) propagates the context and arguments to the specified function")
    [Fact]
    public void symbol_type_f_etc_propagates_the_context_and_arguments_to_the_specified_function()
    {
        // JS checks `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
        (double d, int i)? actual = null;
        D3.Symbol<double>().Type((double d, int i) => { actual = (d, i); return D3.SymbolCircle; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("symbol.size(size) observes the specified size function")
    [Fact]
    public void symbol_size_size_observes_the_specified_size_function()
    {
        Func<ZDatum, int, double> size = (d, i) => d.Z * 2 + i;
        var s = D3.Symbol<ZDatum>().Size(size);
        Assert.Same(size, s.Size());
        ShapeAssert.AssertPathEqual(s.Invoke(new ZDatum(0), 0), "M0,0");
        ShapeAssert.AssertPathEqual(s.Invoke(new ZDatum(Math.PI / 2), 0), "M1,0A1,1,0,1,1,-1,0A1,1,0,1,1,1,0");
        ShapeAssert.AssertPathEqual(s.Invoke(new ZDatum(2 * Math.PI), 0), "M2,0A2,2,0,1,1,-2,0A2,2,0,1,1,2,0");
        ShapeAssert.AssertPathEqual(s.Invoke(new ZDatum(Math.PI), 1), "M1.522600,0A1.522600,1.522600,0,1,1,-1.522600,0A1.522600,1.522600,0,1,1,1.522600,0");
        ShapeAssert.AssertPathEqual(s.Invoke(new ZDatum(4 * Math.PI), 2), "M2.938813,0A2.938813,2.938813,0,1,1,-2.938813,0A2.938813,2.938813,0,1,1,2.938813,0");
    }

    // it("symbol.size(size) observes the specified size constant")
    [Fact]
    public void symbol_size_size_observes_the_specified_size_constant()
    {
        var s = D3.Symbol();
        Assert.Equal(42, s.Size(42).Size()(null, 0));
        ShapeAssert.AssertPathEqual(s.Size(0).Invoke(), "M0,0");
        ShapeAssert.AssertPathEqual(s.Size(Math.PI).Invoke(), "M1,0A1,1,0,1,1,-1,0A1,1,0,1,1,1,0");
        ShapeAssert.AssertPathEqual(s.Size(4 * Math.PI).Invoke(), "M2,0A2,2,0,1,1,-2,0A2,2,0,1,1,2,0");
    }

    // it("symbol.type(symbolAsterisk) generates the expected path")
    [Fact]
    public void symbol_type_symbolAsterisk_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolAsterisk).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0M0,0L0,0M0,0L0,0");
        ShapeAssert.AssertPathEqual(s.Invoke(20), "M0,2.705108L0,-2.705108M-2.342692,-1.352554L2.342692,1.352554M-2.342692,1.352554L2.342692,-1.352554");
    }

    // it("symbol.type(symbolCircle) generates the expected path")
    [Fact]
    public void symbol_type_symbolCircle_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolCircle).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0");
        ShapeAssert.AssertPathEqual(s.Invoke(20), "M2.523133,0A2.523133,2.523133,0,1,1,-2.523133,0A2.523133,2.523133,0,1,1,2.523133,0");
    }

    // it("symbol.type(symbolCross) generates a polygon with the specified size")
#if HAS_POLYGON
    [Fact]
    public void symbol_type_symbolCross_generates_a_polygon_with_the_specified_size()
    {
        var p = new ShapePolygonContext();
        var s = D3.Symbol().Type(D3.SymbolCross).Context(p);
        s.Size(1).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 1);
        s.Size(240).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 240);
    }
#endif

    // it("symbol.type(symbolCross) generates the expected path")
    [Fact]
    public void symbol_type_symbolCross_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolCross).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(20), "M-3,-1L-1,-1L-1,-3L1,-3L1,-1L3,-1L3,1L1,1L1,3L-1,3L-1,1L-3,1Z");
    }

    // it("symbol.type(symbolDiamond) generates a polygon with the specified size")
#if HAS_POLYGON
    [Fact]
    public void symbol_type_symbolDiamond_generates_a_polygon_with_the_specified_size()
    {
        var p = new ShapePolygonContext();
        var s = D3.Symbol().Type(D3.SymbolDiamond).Context(p);
        s.Size(1).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 1);
        s.Size(240).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 240);
    }
#endif

    // it("symbol.type(symbolDiamond) generates the expected path")
    [Fact]
    public void symbol_type_symbolDiamond_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolDiamond).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(10), "M0,-2.942831L1.699044,0L0,2.942831L-1.699044,0Z");
    }

    // it("symbol.type(symbolDiamond2) generates the expected path")
    [Fact]
    public void symbol_type_symbolDiamond2_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolDiamond2).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(20), "M0,-2.800675L2.800675,0L0,2.800675L-2.800675,0Z");
    }

    // it("symbol.type(symbolPlus) generates the expected path")
    [Fact]
    public void symbol_type_symbolPlus_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolPlus).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0M0,0L0,0");
        ShapeAssert.AssertPathEqual(s.Invoke(20), "M-3.714814,0L3.714814,0M0,3.714814L0,-3.714814");
    }

    // it("symbol.type(symbolStar) generates a polygon with the specified size")
#if HAS_POLYGON
    [Fact]
    public void symbol_type_symbolStar_generates_a_polygon_with_the_specified_size()
    {
        var p = new ShapePolygonContext();
        var s = D3.Symbol().Type(D3.SymbolStar).Context(p);
        s.Size(1).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 1);
        s.Size(240).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 240);
    }
#endif

    // it("symbol.type(symbolStar) generates the expected path")
    [Fact]
    public void symbol_type_symbolStar_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolStar).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(10), "M0,-2.984649L0.670095,-0.922307L2.838570,-0.922307L1.084237,0.352290L1.754333,2.414632L0,1.140035L-1.754333,2.414632L-1.084237,0.352290L-2.838570,-0.922307L-0.670095,-0.922307Z");
    }

    // it("symbol.type(symbolSquare) generates a polygon with the specified size")
#if HAS_POLYGON
    [Fact]
    public void symbol_type_symbolSquare_generates_a_polygon_with_the_specified_size()
    {
        var p = new ShapePolygonContext();
        var s = D3.Symbol().Type(D3.SymbolSquare).Context(p);
        s.Size(1).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 1);
        s.Size(240).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 240);
    }
#endif

    // it("symbol.type(symbolSquare) generates the expected path")
    [Fact]
    public void symbol_type_symbolSquare_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolSquare).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0h0v0h0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(4), "M-1,-1h2v2h-2Z");
        ShapeAssert.AssertPathEqual(s.Invoke(16), "M-2,-2h4v4h-4Z");
    }

    // it("symbol.type(symbolSquare2) generates the expected path")
    [Fact]
    public void symbol_type_symbolSquare2_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolSquare2).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(20), "M1.981603,1.981603L1.981603,-1.981603L-1.981603,-1.981603L-1.981603,1.981603Z");
    }

    // it("symbol.type(symbolTriangle) generates a polygon with the specified size")
#if HAS_POLYGON
    [Fact]
    public void symbol_type_symbolTriangle_generates_a_polygon_with_the_specified_size()
    {
        var p = new ShapePolygonContext();
        var s = D3.Symbol().Type(D3.SymbolTriangle).Context(p);
        s.Size(1).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 1);
        s.Size(240).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 240);
    }
#endif

    // it("symbol.type(symbolTriangle) generates the expected path")
    [Fact]
    public void symbol_type_symbolTriangle_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolTriangle).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(10), "M0,-2.774528L2.402811,1.387264L-2.402811,1.387264Z");
    }

    // it("symbol.type(symbolTriangle2) generates the expected path")
    [Fact]
    public void symbol_type_symbolTriangle2_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolTriangle2).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(20), "M0,-3.051786L2.642924,1.525893L-2.642924,1.525893Z");
    }

    // it("symbol.type(symbolWye) generates a polygon with the specified size")
#if HAS_POLYGON
    [Fact]
    public void symbol_type_symbolWye_generates_a_polygon_with_the_specified_size()
    {
        var p = new ShapePolygonContext();
        var s = D3.Symbol().Type(D3.SymbolWye).Context(p);
        s.Size(1).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 1);
        s.Size(240).Invoke(); ShapeAssert.AssertInDelta(p.Area(), 240);
    }
#endif

    // it("symbol.type(symbolWye) generates the expected path")
    [Fact]
    public void symbol_type_symbolWye_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolWye).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0L0,0Z");
        ShapeAssert.AssertPathEqual(s.Invoke(10), "M0.853360,0.492688L0.853360,2.199408L-0.853360,2.199408L-0.853360,0.492688L-2.331423,-0.360672L-1.478063,-1.838735L0,-0.985375L1.478063,-1.838735L2.331423,-0.360672Z");
    }

    // it("symbol.type(symbolTimes) generates the expected path")
    [Fact]
    public void symbol_type_symbolTimes_generates_the_expected_path()
    {
        var s = D3.Symbol<double>().Type(D3.SymbolTimes).Size(d => d);
        ShapeAssert.AssertPathEqual(s.Invoke(0), "M0,0L0,0M0,0L0,0");
        ShapeAssert.AssertPathEqual(s.Invoke(20), "M-2.647561,-2.647561L2.647561,2.647561M-2.647561,2.647561L2.647561,-2.647561");
    }

    // it("symbol(type, size) is equivalent to symbol().type(type).size(size)")
    [Fact]
    public void symbol_type_size_is_equivalent_to_symbol_type_type_size_size()
    {
        var s0 = D3.Symbol().Type(D3.SymbolCross).Size(16);
        var s1 = D3.Symbol(D3.SymbolCross, 16);
        Assert.Equal(s0.Invoke(), s1.Invoke());
    }
}
