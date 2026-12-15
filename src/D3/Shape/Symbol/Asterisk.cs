// Port of d3-shape/src/symbol/asterisk.js
namespace D3Net;

internal sealed class SymbolAsteriskType : ISymbolType
{
    private static readonly double Sqrt3 = Math.Sqrt(3);

    internal static readonly SymbolAsteriskType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double r = Math.Sqrt(size + Js.Min(size / 28, 0.75)) * 0.59436;
        double t = r / 2;
        double u = t * Sqrt3;
        context.MoveTo(0, r);
        context.LineTo(0, -r);
        context.MoveTo(-u, -t);
        context.LineTo(u, t);
        context.MoveTo(-u, t);
        context.LineTo(u, -t);
    }
}

public static partial class D3
{
    /// <summary>The asterisk symbol type; intended for stroking.</summary>
    public static ISymbolType SymbolAsterisk => SymbolAsteriskType.Instance;
}
