// Port of d3-shape/src/symbol/diamond2.js
namespace D3Net;

internal sealed class SymbolDiamond2Type : ISymbolType
{
    internal static readonly SymbolDiamond2Type Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double r = Math.Sqrt(size) * 0.62625;
        context.MoveTo(0, -r);
        context.LineTo(r, 0);
        context.LineTo(0, r);
        context.LineTo(-r, 0);
        context.ClosePath();
    }
}

public static partial class D3
{
    /// <summary>The rotated square symbol type; intended for stroking.</summary>
    public static ISymbolType SymbolDiamond2 => SymbolDiamond2Type.Instance;
}
