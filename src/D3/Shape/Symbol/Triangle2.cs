// Port of d3-shape/src/symbol/triangle2.js
namespace D3Net;

internal sealed class SymbolTriangle2Type : ISymbolType
{
    private static readonly double Sqrt3 = Math.Sqrt(3);

    internal static readonly SymbolTriangle2Type Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double s = Math.Sqrt(size) * 0.6824;
        double t = s / 2;
        double u = (s * Sqrt3) / 2; // cos(Math.PI / 6)
        context.MoveTo(0, -s);
        context.LineTo(u, t);
        context.LineTo(-u, t);
        context.ClosePath();
    }
}

public static partial class D3
{
    /// <summary>The up-pointing triangle symbol type; intended for stroking.</summary>
    public static ISymbolType SymbolTriangle2 => SymbolTriangle2Type.Instance;
}
