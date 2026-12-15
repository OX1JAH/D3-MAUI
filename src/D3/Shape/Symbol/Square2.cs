// Port of d3-shape/src/symbol/square2.js
namespace D3Net;

internal sealed class SymbolSquare2Type : ISymbolType
{
    internal static readonly SymbolSquare2Type Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double r = Math.Sqrt(size) * 0.4431;
        context.MoveTo(r, r);
        context.LineTo(r, -r);
        context.LineTo(-r, -r);
        context.LineTo(-r, r);
        context.ClosePath();
    }
}

public static partial class D3
{
    /// <summary>The square2 symbol type; intended for stroking.</summary>
    public static ISymbolType SymbolSquare2 => SymbolSquare2Type.Instance;
}
