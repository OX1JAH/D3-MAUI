// Port of d3-shape/src/symbol/cross.js
namespace D3Net;

internal sealed class SymbolCrossType : ISymbolType
{
    internal static readonly SymbolCrossType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double r = Math.Sqrt(size / 5) / 2;
        context.MoveTo(-3 * r, -r);
        context.LineTo(-r, -r);
        context.LineTo(-r, -3 * r);
        context.LineTo(r, -3 * r);
        context.LineTo(r, -r);
        context.LineTo(3 * r, -r);
        context.LineTo(3 * r, r);
        context.LineTo(r, r);
        context.LineTo(r, 3 * r);
        context.LineTo(-r, 3 * r);
        context.LineTo(-r, r);
        context.LineTo(-3 * r, r);
        context.ClosePath();
    }
}

public static partial class D3
{
    /// <summary>The Greek cross symbol type, with arms of equal length; intended for filling.</summary>
    public static ISymbolType SymbolCross => SymbolCrossType.Instance;
}
