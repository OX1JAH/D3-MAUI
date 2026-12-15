using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// One-line helpers that run a D3 generator against a <see cref="MauiPathContext"/> and return the
/// <see cref="PathF"/> (the generator's own context is restored afterwards):
/// <code>
/// canvas.StrokeColor = accent;
/// canvas.DrawPath(line.ToPathF(points));
/// canvas.FillPath(arc.ToPathF(slice));
/// canvas.FillPath(MauiPaths.Build(ctx => D3.SymbolCircle.Draw(ctx, 64)));
/// </code>
/// </summary>
public static class MauiPaths
{
    /// <summary>Runs <paramref name="draw"/> against a fresh <see cref="MauiPathContext"/> and returns the path.</summary>
    public static PathF Build(Action<IPathContext> draw)
    {
        ArgumentNullException.ThrowIfNull(draw);
        var ctx = new MauiPathContext();
        draw(ctx);
        return ctx.Path;
    }

    /// <summary>Parses SVG path data (as D3 generators return without a context) into a path.</summary>
    public static PathF ToPathF(this string? svgPathData) => SvgPathParser.Parse(svgPathData);

    /// <summary>The line through <paramref name="data"/> as a path.</summary>
    public static PathF ToPathF<T>(this Line<T> line, IEnumerable<T> data)
    {
        ArgumentNullException.ThrowIfNull(line);
        var previous = line.Context();
        try { return Build(ctx => line.Context(ctx).Invoke(data)); }
        finally { line.Context(previous); }
    }

    /// <summary>The area over <paramref name="data"/> as a path.</summary>
    public static PathF ToPathF<T>(this Area<T> area, IEnumerable<T> data)
    {
        ArgumentNullException.ThrowIfNull(area);
        var previous = area.Context();
        try { return Build(ctx => area.Context(ctx).Invoke(data)); }
        finally { area.Context(previous); }
    }

    /// <summary>The arc for datum <paramref name="d"/> as a path.</summary>
    public static PathF ToPathF<T>(this Arc<T> arc, T d, int i = 0)
    {
        ArgumentNullException.ThrowIfNull(arc);
        var previous = arc.Context();
        try { return Build(ctx => arc.Context(ctx).Invoke(d, i)); }
        finally { arc.Context(previous); }
    }

    /// <summary>The symbol for datum <paramref name="d"/> as a path.</summary>
    public static PathF ToPathF<T>(this Symbol<T> symbol, T d, int i = 0)
    {
        ArgumentNullException.ThrowIfNull(symbol);
        var previous = symbol.Context();
        try { return Build(ctx => symbol.Context(ctx).Invoke(d, i)); }
        finally { symbol.Context(previous); }
    }

    /// <summary>The projected GeoJSON object as a path.</summary>
    public static PathF ToPathF(this GeoPath geoPath, GeoObject? geoObject)
    {
        ArgumentNullException.ThrowIfNull(geoPath);
        var previous = geoPath.Context();
        try { return Build(ctx => geoPath.Context(ctx).Invoke(geoObject)); }
        finally { geoPath.Context(previous); }
    }

    /// <summary>Fills what <paramref name="draw"/> traces.</summary>
    public static void FillPath(this ICanvas canvas, Action<IPathContext> draw, WindingMode windingMode = WindingMode.NonZero)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        canvas.FillPath(Build(draw), windingMode);
    }

    /// <summary>Strokes what <paramref name="draw"/> traces.</summary>
    public static void DrawPath(this ICanvas canvas, Action<IPathContext> draw)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        canvas.DrawPath(Build(draw));
    }

    /// <summary>Strokes <paramref name="path"/> dashed with SVG semantics (lengths in user units, exact offset), on
    /// every platform alike (MAUI's own <see cref="ICanvas.StrokeDashPattern"/> is in stroke-width units).</summary>
    public static void DrawDashedPath(this ICanvas canvas, PathF path, IReadOnlyList<double> dashArray, double dashOffset = 0)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        canvas.DrawPath(PathDasher.Dash(path, dashArray, dashOffset));
    }
}
