// Port of d3-shape/src/symbol/times.js
namespace D3Net;

internal sealed class SymbolTimesType : ISymbolType
{
    internal static readonly SymbolTimesType Instance = new();

    public void Draw(IPathContext context, double size)
    {
        double r = Math.Sqrt(size - Js.Min(size / 6, 1.7)) * 0.6189;
        context.MoveTo(-r, -r);
        context.LineTo(r, r);
        context.MoveTo(-r, r);
        context.LineTo(r, -r);
    }
}

public static partial class D3
{
    /// <summary>The X-shape symbol type; intended for stroking.</summary>
    public static ISymbolType SymbolTimes => SymbolTimesType.Instance;

    /// <summary>Alias of <see cref="SymbolTimes"/>.</summary>
    public static ISymbolType SymbolX => SymbolTimesType.Instance;
}
