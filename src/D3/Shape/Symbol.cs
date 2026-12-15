// Port of d3-shape/src/symbol.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// A symbol type (JS: an object with a <c>draw(context, size)</c> method). The built-in types are
/// <c>D3.Symbol*</c> (<see cref="D3.SymbolCircle"/>, <see cref="D3.SymbolCross"/>…); implement this interface for a
/// custom symbol type.
/// </summary>
public interface ISymbolType
{
    /// <summary>Renders this symbol type to the specified context with the specified size in square pixels. The context implements the CanvasPathMethods interface (<see cref="IPathContext"/>).</summary>
    void Draw(IPathContext context, double size);
}

/// <summary>Holders of the symbol type arrays.</summary>
internal static class ShapeSymbols
{
    // These symbols are designed to be filled.
    internal static readonly IReadOnlyList<ISymbolType> Fill = new ISymbolType[]
    {
        SymbolCircleType.Instance,
        SymbolCrossType.Instance,
        SymbolDiamondType.Instance,
        SymbolSquareType.Instance,
        SymbolStarType.Instance,
        SymbolTriangleType.Instance,
        SymbolWyeType.Instance,
    };

    // These symbols are designed to be stroked (with a width of 1.5px and round caps).
    internal static readonly IReadOnlyList<ISymbolType> Stroke = new ISymbolType[]
    {
        SymbolCircleType.Instance,
        SymbolPlusType.Instance,
        SymbolTimesType.Instance,
        SymbolTriangle2Type.Instance,
        SymbolAsteriskType.Instance,
        SymbolSquare2Type.Instance,
        SymbolDiamond2Type.Instance,
    };
}

/// <summary>
/// A symbol generator (JS <c>d3.symbol()</c>): produces categorical shapes for scatterplots. Symbols are centered at
/// the origin. Create one with <c>D3.Symbol()</c> or <c>D3.Symbol&lt;T&gt;()</c>, then call
/// <see cref="Invoke(T, int)"/>.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
/// <remarks>
/// JS passes all the generator’s arguments (and <c>this</c>) through to the accessors; in C# the accessors receive
/// <c>(d, i)</c>, the datum and index given to <see cref="Invoke(T, int)"/> (i defaults to 0).
/// </remarks>
public sealed class Symbol<T>
{
    private Func<T, int, ISymbolType> _type;
    private Func<T, int, double> _size;
    private IPathContext? _context;
    private double? _digits = ShapePath.DefaultDigits;

    internal Symbol(Func<T, int, ISymbolType>? type, Func<T, int, double>? size)
    {
        _type = type ?? ShapeConstant.Of2<T, ISymbolType>(SymbolCircleType.Instance);
        _size = size ?? ShapeConstant.Of2<T, double>(64);
    }

    /// <summary>Generates a symbol for an absent datum (JS <c>symbol()</c>).</summary>
    public string? Invoke() => Invoke(default!, 0);

    /// <summary>
    /// Generates a symbol for the given datum and index. Returns the SVG path data string, or null if the generator
    /// has a context (the symbol is then rendered to the context).
    /// </summary>
    public string? Invoke(T d, int i = 0)
    {
        D3Net.Path? buffer = null;
        if (_context == null) _context = buffer = ShapePath.NewPath(_digits);
        _type(d, i).Draw(_context, _size(d, i));
        if (buffer != null)
        {
            _context = null;
            return ShapePath.Result(buffer);
        }
        return null;
    }

    /// <summary>Returns the current symbol type accessor, which defaults to the constant <see cref="D3.SymbolCircle"/>.</summary>
    public Func<T, int, ISymbolType> Type() => _type;

    /// <summary>Sets the symbol type accessor and returns this symbol generator.</summary>
    public Symbol<T> Type(Func<T, int, ISymbolType> type) { _type = type; return this; }

    /// <summary>Sets the symbol type accessor and returns this symbol generator.</summary>
    public Symbol<T> Type(Func<T, ISymbolType> type) => Type((d, _) => type(d));

    /// <summary>Sets the symbol type to a constant and returns this symbol generator.</summary>
    public Symbol<T> Type(ISymbolType type) => Type(ShapeConstant.Of2<T, ISymbolType>(type));

    /// <summary>Returns the current size accessor, which defaults to the constant 64.</summary>
    public Func<T, int, double> Size() => _size;

    /// <summary>Sets the size accessor (area in square pixels) and returns this symbol generator.</summary>
    public Symbol<T> Size(Func<T, int, double> size) { _size = size; return this; }

    /// <summary>Sets the size accessor (area in square pixels) and returns this symbol generator.</summary>
    public Symbol<T> Size(Func<T, double> size) => Size((d, _) => size(d));

    /// <summary>Sets the size (area in square pixels) to a constant and returns this symbol generator.</summary>
    public Symbol<T> Size(double size) => Size(ShapeConstant.Of2<T, double>(size));

    /// <summary>Returns the current rendering context, which defaults to null.</summary>
    public IPathContext? Context() => _context;

    /// <summary>Sets the rendering context (null: return path strings) and returns this symbol generator.</summary>
    [OverloadResolutionPriority(1)]
    public Symbol<T> Context(IPathContext? context) { _context = context; return this; }

    /// <summary>Returns the current maximum number of fractional digits (default 3; null = no rounding).</summary>
    public double? Digits() => _digits;

    /// <summary>Sets the maximum number of fractional digits (null disables rounding) and returns this symbol generator.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><c>invalid digits: …</c> if digits is NaN or negative.</exception>
    public Symbol<T> Digits(double? digits) { _digits = ShapePath.Digits(digits); return this; }

    /// <summary>Converts the generator to a function of the datum and index (JS: the generator is itself a function).</summary>
    public static implicit operator Func<T, int, string?>(Symbol<T> symbol) => symbol.Invoke;
}

public static partial class D3
{
    /// <summary>An array containing a set of symbol types designed for filling: circle, cross, diamond, square, star, triangle, and wye.</summary>
    public static IReadOnlyList<ISymbolType> SymbolsFill => ShapeSymbols.Fill;

    /// <summary>An array containing a set of symbol types designed for stroking: circle, plus, times, triangle2, asterisk, square2, and diamond2.</summary>
    public static IReadOnlyList<ISymbolType> SymbolsStroke => ShapeSymbols.Stroke;

    /// <summary>Deprecated alias for <see cref="SymbolsFill"/> (the same array).</summary>
    public static IReadOnlyList<ISymbolType> Symbols => ShapeSymbols.Fill;

    /// <summary>Constructs a new symbol generator of the given type (null: circle) and size (null: 64).</summary>
    public static Symbol<object?> Symbol(ISymbolType? type = null, double? size = null) => Symbol<object?>(type, size);

    /// <summary>Constructs a new symbol generator for datum type <typeparamref name="T"/> with the given type (null: circle) and size (null: 64).</summary>
    public static Symbol<T> Symbol<T>(ISymbolType? type = null, double? size = null) =>
        new(type is null ? null : ShapeConstant.Of2<T, ISymbolType>(type), size is double s ? ShapeConstant.Of2<T, double>(s) : null);

    /// <summary>Constructs a new symbol generator with the given type and size accessors (null: defaults).</summary>
    public static Symbol<T> Symbol<T>(Func<T, int, ISymbolType>? type, Func<T, int, double>? size = null) => new(type, size);

    /// <summary>Constructs a new symbol generator with the given type and size accessors (null: defaults).</summary>
    public static Symbol<T> Symbol<T>(Func<T, ISymbolType> type, Func<T, double>? size = null) =>
        new((d, _) => type(d), size is null ? null : (d, _) => size(d));
}
