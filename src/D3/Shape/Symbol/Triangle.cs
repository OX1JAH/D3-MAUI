// Port of d3-shape/src/symbol/triangle.js
namespace D3Net;

internal sealed class SymbolTriangleType : ISymbolType
{
    private static readonly double Sqrt3 = Math.Sqrt(3);

    internal static readonly SymbolTriangleType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double y = -Math.Sqrt(size / (Sqrt3 * 3));
        context.MoveTo(0, y * 2);
        context.LineTo(-Sqrt3 * y, -y);
        context.LineTo(Sqrt3 * y, -y);
        context.ClosePath();
    }
}

public static partial class D3
{
    /// <summary>The up-pointing triangle symbol type; intended for filling.</summary>
    public static ISymbolType SymbolTriangle => SymbolTriangleType.Instance;
}
