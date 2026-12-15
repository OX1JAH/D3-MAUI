using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>The paint pass over a laid-out scene.</summary>
internal static class ScenePainter
{
    public static void Paint(DomCanvasRenderer r, ICanvas canvas, SceneNode node)
    {
        if (node.PaintedByParent) return;
        canvas.SaveState();
        try
        {
            if (!node.Local.IsIdentity) canvas.ConcatenateTransform(node.Local);
            if (node.ViewportClip is { } vc) canvas.ClipRectangle(vc.X, vc.Y, vc.Width, vc.Height);
            if (node.ClipPath is { } cp) canvas.ClipPath(cp, node.ClipRule);
            if (node.Style.Visible || node.Kind == SceneKind.Container)
            {
                switch (node.Kind)
                {
                    case SceneKind.Shape:
                        if (node.Style.Visible) Shape(r, canvas, node);
                        break;
                    case SceneKind.Text:
                        Text(canvas, node);
                        break;
                    case SceneKind.Image when node.Image is { } img:
                        canvas.Alpha = (float)node.Style.EffectiveOpacity;
                        canvas.DrawImage(img.Image, img.Dest.X, img.Dest.Y, img.Dest.Width, img.Dest.Height);
                        break;
                    case SceneKind.Custom when node.Custom is { } custom:
                        custom.Renderer.Paint(canvas, custom.Context);
                        break;
                }
            }
            foreach (var child in node.Children) Paint(r, canvas, child);
        }
        finally
        {
            canvas.RestoreState();
        }
    }

    private static void Shape(DomCanvasRenderer r, ICanvas canvas, SceneNode node)
    {
        var s = node.Style;
        var path = node.Geometry!;
        var box = node.BBox ?? RectF.Zero;
        if (s.Fill.IsVisible && node.Element.LocalName != "line")
        {
            if (s.Fill.Kind == SvgPaintKind.Color)
            {
                canvas.FillColor = s.FillColor!;
                canvas.FillPath(path, s.FillRule);
            }
            else
            {
                var paint = PaintServers.Create(r, node.Element, s.Fill.Id!, box, s.FillOpacity * s.EffectiveOpacity, out _);
                if (paint is not null)
                {
                    canvas.SetFillPaint(paint, box);
                    canvas.FillPath(path, s.FillRule);
                }
                else if (s.Fill.Color is { } fb)
                {
                    canvas.FillColor = fb.WithOpacity(s.FillOpacity * s.EffectiveOpacity);
                    canvas.FillPath(path, s.FillRule);
                }
            }
        }
        if (s.Stroke.IsVisible && s.StrokeWidth > 0)
        {
            var color = s.StrokeColor;
            if (s.Stroke.Kind == SvgPaintKind.Url)
            {
                PaintServers.Create(r, node.Element, s.Stroke.Id!, box, s.StrokeOpacity * s.EffectiveOpacity, out var first);
                color = first ?? s.Stroke.Color?.WithOpacity(s.StrokeOpacity * s.EffectiveOpacity);
            }
            if (color is null) return;
            canvas.StrokeColor = color;
            canvas.StrokeSize = (float)s.StrokeWidth;
            canvas.StrokeLineCap = s.LineCap;
            canvas.StrokeLineJoin = s.LineJoin;
            canvas.MiterLimit = (float)s.MiterLimit;
            canvas.StrokeDashPattern = null;
            canvas.DrawPath(s.DashArray is { } dashes ? PathDasher.Dash(path, dashes, s.DashOffset) : path);
        }
    }

    private static void Text(ICanvas canvas, SceneNode node)
    {
        if (node.Runs is null) return;
        foreach (var run in node.Runs)
        {
            var s = run.Style;
            if (!s.Visible) continue;
            if (s.StrokeFirst && s.Stroke is { Kind: SvgPaintKind.Color, Color: { } halo } && s.StrokeWidth > 0)
                Halo(canvas, run, halo.WithOpacity(s.StrokeOpacity * s.EffectiveOpacity), (float)s.StrokeWidth / 2);
            if (s.FillColor is not { } color) continue;
            CanvasText.Draw(canvas, run.Text, run.X, run.Y, HorizontalAlignment.Left, run.Font, run.FontSize, color);
        }
    }

    /// <summary>
    /// A text stroke painted under the fill (<c>paint-order: stroke</c>). MAUI canvases cannot stroke glyph outlines,
    /// so the halo is the text drawn in the stroke colour at offsets on two rings around each glyph (16 copies),
    /// which looks like a round-joined stroke of the given half width.
    /// </summary>
    internal static void Halo(ICanvas canvas, TextRun run, Microsoft.Maui.Graphics.Color color, float radius, HorizontalAlignment align = HorizontalAlignment.Left) =>
        CanvasText.Halo(canvas, run.Text, run.X, run.Y, align, run.Font, run.FontSize, color, radius);
}
