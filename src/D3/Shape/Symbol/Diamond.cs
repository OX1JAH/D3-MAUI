// Port of d3-shape/src/symbol/diamond.js
namespace D3Net;

internal sealed class SymbolDiamondType : ISymbolType
{
    private static readonly double Tan30 = Math.Sqrt(1.0 / 3);
    private static readonly double Tan30_2 = Tan30 * 2;

    internal static readonly SymbolDiamondType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double y = Math.Sqrt(size / Tan30_2);
        double x = y * Tan30;
        context.MoveTo(0, -y);
        context.LineTo(x, 0);
        context.LineTo(0, y);
        context.LineTo(-x, 0);
        context.ClosePath();
    }
}

public static partial class D3
{
    /// <summary>The rhombus symbol type; intended for filling.</summary>
    public static ISymbolType SymbolDiamond => SymbolDiamondType.Instance;
}
