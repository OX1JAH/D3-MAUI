// Port of d3-shape/src/symbol/plus.js
namespace D3Net;

internal sealed class SymbolPlusType : ISymbolType
{
    internal static readonly SymbolPlusType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double r = Math.Sqrt(size - Js.Min(size / 7, 2)) * 0.87559;
        context.MoveTo(-r, 0);
        context.LineTo(r, 0);
        context.MoveTo(0, r);
        context.LineTo(0, -r);
    }
}

public static partial class D3
{
    /// <summary>The plus symbol type; intended for stroking.</summary>
    public static ISymbolType SymbolPlus => SymbolPlusType.Instance;
}
