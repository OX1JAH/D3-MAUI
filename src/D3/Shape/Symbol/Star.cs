// Port of d3-shape/src/symbol/star.js
namespace D3Net;

internal sealed class SymbolStarType : ISymbolType
{
    private const double Ka = 0.89081309152928522810;
    private static readonly double Kr = Js.Sin(ShapeMath.Pi / 10) / Js.Sin(7 * ShapeMath.Pi / 10);
    private static readonly double Kx = Js.Sin(ShapeMath.Tau / 10) * Kr;
    private static readonly double Ky = -Js.Cos(ShapeMath.Tau / 10) * Kr;

    internal static readonly SymbolStarType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double r = Math.Sqrt(size * Ka);
        double x = Kx * r;
        double y = Ky * r;
        context.MoveTo(0, -r);
        context.LineTo(x, y);
        for (int i = 1; i < 5; ++i)
        {
            double a = ShapeMath.Tau * i / 5;
            double c = Js.Cos(a);
            double s = Js.Sin(a);
            context.LineTo(s * r, -c * r);
            context.LineTo(c * x - s * y, s * x + c * y);
        }
        context.ClosePath();
    }
}

public static partial class D3
{
    /// <summary>The pentagonal star (pentagram) symbol type; intended for filling.</summary>
    public static ISymbolType SymbolStar => SymbolStarType.Instance;
}
