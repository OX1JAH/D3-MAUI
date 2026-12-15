using System.Numerics;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Text;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// A recording canvas for cached drawings (<see cref="D3CanvasView.CacheDrawing"/>): every call is kept and replayed
/// on the real canvas later. Unlike MAUI's <c>PictureCanvas</c> it measures text (through the view's measurer) and
/// lets <see cref="CanvasText"/> defer text to replay time, so cached text is drawn by the platform's own text path.
/// </summary>
internal sealed class DeferredCanvas(ITextMeasurer measurer) : ICanvas, ITextCanvas
{
    /// <summary>The host's measurer (what text is measured with while recording).</summary>
    public ITextMeasurer Measurer => measurer;

    private readonly List<Action<ICanvas>> _ops = [];

    /// <summary>Text is drawn at replay, by <see cref="CanvasText"/> on the target canvas.</summary>
    public void DrawText(string text, float x, float baseline, HorizontalAlignment align, IFont? font, float size, Color color) =>
        Defer(c => CanvasText.Draw(c, text, x, baseline, align, font, size, color));

    /// <summary>Records an arbitrary operation.</summary>
    public void Defer(Action<ICanvas> op) => _ops.Add(op);

    /// <summary>Replays everything onto <paramref name="target"/>.</summary>
    public void Replay(ICanvas target)
    {
        foreach (var op in _ops) op(target);
    }

    public float DisplayScale { get; set; } = 1;

    public float StrokeSize { set => Defer(c => c.StrokeSize = value); }
    public float MiterLimit { set => Defer(c => c.MiterLimit = value); }
    public Color StrokeColor { set => Defer(c => c.StrokeColor = value); }
    public LineCap StrokeLineCap { set => Defer(c => c.StrokeLineCap = value); }
    public LineJoin StrokeLineJoin { set => Defer(c => c.StrokeLineJoin = value); }
    public float[] StrokeDashPattern { set { var v = value?.ToArray(); Defer(c => c.StrokeDashPattern = v!); } }
    public float StrokeDashOffset { set => Defer(c => c.StrokeDashOffset = value); }
    public Color FillColor { set => Defer(c => c.FillColor = value); }
    public Color FontColor { set { _text = _text with { Color = value }; Defer(c => c.FontColor = value); } }
    public IFont Font { set { _text = _text with { Font = value }; Defer(c => c.Font = value); } }
    public float FontSize { set { _text = _text with { Size = value }; Defer(c => c.FontSize = value); } }

    // The text state, tracked so a direct point-overload DrawString can be drawn through CanvasText.
    private readonly record struct TextState(IFont? Font, float Size, Color Color);
    private TextState _text = new(null, 12, Colors.Black);
    private readonly Stack<TextState> _textStack = new();
    public float Alpha { set => Defer(c => c.Alpha = value); }
    public bool Antialias { set => Defer(c => c.Antialias = value); }
    public BlendMode BlendMode { set => Defer(c => c.BlendMode = value); }

    public void DrawPath(PathF path) => Defer(c => c.DrawPath(path));
    public void FillPath(PathF path, WindingMode windingMode) => Defer(c => c.FillPath(path, windingMode));
    public void SubtractFromClip(float x, float y, float width, float height) => Defer(c => c.SubtractFromClip(x, y, width, height));
    public void ClipPath(PathF path, WindingMode windingMode = WindingMode.NonZero) => Defer(c => c.ClipPath(path, windingMode));
    public void ClipRectangle(float x, float y, float width, float height) => Defer(c => c.ClipRectangle(x, y, width, height));
    public void DrawLine(float x1, float y1, float x2, float y2) => Defer(c => c.DrawLine(x1, y1, x2, y2));
    public void DrawArc(float x, float y, float width, float height, float startAngle, float endAngle, bool clockwise, bool closed) =>
        Defer(c => c.DrawArc(x, y, width, height, startAngle, endAngle, clockwise, closed));
    public void FillArc(float x, float y, float width, float height, float startAngle, float endAngle, bool clockwise) =>
        Defer(c => c.FillArc(x, y, width, height, startAngle, endAngle, clockwise));
    public void DrawRectangle(float x, float y, float width, float height) => Defer(c => c.DrawRectangle(x, y, width, height));
    public void FillRectangle(float x, float y, float width, float height) => Defer(c => c.FillRectangle(x, y, width, height));
    public void DrawRoundedRectangle(float x, float y, float width, float height, float cornerRadius) => Defer(c => c.DrawRoundedRectangle(x, y, width, height, cornerRadius));
    public void FillRoundedRectangle(float x, float y, float width, float height, float cornerRadius) => Defer(c => c.FillRoundedRectangle(x, y, width, height, cornerRadius));
    public void DrawEllipse(float x, float y, float width, float height) => Defer(c => c.DrawEllipse(x, y, width, height));
    public void FillEllipse(float x, float y, float width, float height) => Defer(c => c.FillEllipse(x, y, width, height));

    // Direct text calls from user drawings (the library itself goes through CanvasText).
    public void DrawString(string value, float x, float y, HorizontalAlignment horizontalAlignment)
    {
        var t = _text;
        CanvasText.Draw(this, value, x, y, horizontalAlignment, t.Font, t.Size, t.Color);
    }
    public void DrawString(string value, float x, float y, float width, float height, HorizontalAlignment horizontalAlignment,
        VerticalAlignment verticalAlignment, TextFlow textFlow = TextFlow.ClipBounds, float lineSpacingAdjustment = 0) =>
        Defer(c => c.DrawString(value, x, y, width, height, horizontalAlignment, verticalAlignment, textFlow, lineSpacingAdjustment));
    public void DrawText(IAttributedText value, float x, float y, float width, float height) => Defer(c => c.DrawText(value, x, y, width, height));

    public void Rotate(float degrees, float x, float y) => Defer(c => c.Rotate(degrees, x, y));
    public void Rotate(float degrees) => Defer(c => c.Rotate(degrees));
    public void Scale(float sx, float sy) => Defer(c => c.Scale(sx, sy));
    public void Translate(float tx, float ty) => Defer(c => c.Translate(tx, ty));
    public void ConcatenateTransform(Matrix3x2 transform) => Defer(c => c.ConcatenateTransform(transform));
    public void SaveState()
    {
        _textStack.Push(_text);
        Defer(c => c.SaveState());
    }
    public bool RestoreState()
    {
        if (_textStack.Count > 0) _text = _textStack.Pop();
        Defer(c => c.RestoreState());
        return true;
    }
    public void ResetState()
    {
        _text = new(null, 12, Colors.Black);
        _textStack.Clear();
        Defer(c => c.ResetState());
    }
    public void SetShadow(SizeF offset, float blur, Color color) => Defer(c => c.SetShadow(offset, blur, color));
    public void SetFillPaint(Paint paint, RectF rectangle) => Defer(c => c.SetFillPaint(paint, rectangle));
    public void DrawImage(IImage image, float x, float y, float width, float height) => Defer(c => c.DrawImage(image, x, y, width, height));
    public SizeF GetStringSize(string value, IFont font, float fontSize) => measurer.Measure(value, font, fontSize);
    public SizeF GetStringSize(string value, IFont font, float fontSize, HorizontalAlignment horizontalAlignment, VerticalAlignment verticalAlignment) =>
        measurer.Measure(value, font, fontSize);
}
