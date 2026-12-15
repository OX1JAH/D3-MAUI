// Port of d3-shape/src/symbol/wye.js
namespace D3Net;

internal sealed class SymbolWyeType : ISymbolType
{
    private const double C = -0.5;
    private static readonly double S = Math.Sqrt(3) / 2;
    private static readonly double K = 1 / Math.Sqrt(12);
    private static readonly double A = (K / 2 + 1) * 3;

    internal static readonly SymbolWyeType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double c = C, s = S, k = K;
        double r = Math.Sqrt(size / A);
        double x0 = r / 2, y0 = r * k;
        double x1 = x0, y1 = r * k + r;
        double x2 = -x1, y2 = y1;
        context.MoveTo(x0, y0);
        context.LineTo(x1, y1);
        context.LineTo(x2, y2);
        context.LineTo(c * x0 - s * y0, s * x0 + c * y0);
        context.LineTo(c * x1 - s * y1, s * x1 + c * y1);
        context.LineTo(c * x2 - s * y2, s * x2 + c * y2);
        context.LineTo(c * x0 + s * y0, c * y0 - s * x0);
        context.LineTo(c * x1 + s * y1, c * y1 - s * x1);
        context.LineTo(c * x2 + s * y2, c * y2 - s * x2);
        context.ClosePath();
    }
}

public static partial class D3
{
    /// <summary>The Y-shape symbol type; intended for filling.</summary>
    public static ISymbolType SymbolWye => SymbolWyeType.Instance;
}
