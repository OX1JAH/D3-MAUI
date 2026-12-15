// Port of d3-shape/src/symbol/square.js
namespace D3Net;

internal sealed class SymbolSquareType : ISymbolType
{
    internal static readonly SymbolSquareType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double w = Math.Sqrt(size);
        double x = -w / 2;
        context.Rect(x, x, w, w);
    }
}

public static partial class D3
{
    /// <summary>The square symbol type; intended for filling.</summary>
    public static ISymbolType SymbolSquare => SymbolSquareType.Instance;
}
