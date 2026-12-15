// Port of d3-shape/test/symbols-test.js
namespace D3Net.Tests;

public class ShapeSymbolsTest
{
    // it("symbols is a deprecated alias for symbolsFill")
    [Fact]
    public void symbols_is_a_deprecated_alias_for_symbolsFill()
    {
        Assert.Same(D3.SymbolsFill, D3.Symbols);
    }

    // it("symbolsFill is the array of symbol types")
    [Fact]
    public void symbolsFill_is_the_array_of_symbol_types()
    {
        Assert.Equal([
            D3.SymbolCircle,
            D3.SymbolCross,
            D3.SymbolDiamond,
            D3.SymbolSquare,
            D3.SymbolStar,
            D3.SymbolTriangle,
            D3.SymbolWye,
        ], D3.SymbolsFill);
    }

    // it("symbolsStroke is the array of symbol types")
    [Fact]
    public void symbolsStroke_is_the_array_of_symbol_types()
    {
        Assert.Equal([
            D3.SymbolCircle,
            D3.SymbolPlus,
            D3.SymbolTimes,
            D3.SymbolTriangle2,
            D3.SymbolAsterisk,
            D3.SymbolSquare2,
            D3.SymbolDiamond2,
        ], D3.SymbolsStroke);
    }
}
