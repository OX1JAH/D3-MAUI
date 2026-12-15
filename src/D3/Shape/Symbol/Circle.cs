// Port of d3-shape/src/symbol/circle.js
namespace D3Net;

internal sealed class SymbolCircleType : ISymbolType
{
    internal static readonly SymbolCircleType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double r = Math.Sqrt(size / ShapeMath.Pi);
        context.MoveTo(r, 0);
        context.Arc(0, 0, r, 0, ShapeMath.Tau);
    }
}

public static partial class D3
{
    /// <summary>The circle symbol type.</summary>
    public static ISymbolType SymbolCircle => SymbolCircleType.Instance;
}
