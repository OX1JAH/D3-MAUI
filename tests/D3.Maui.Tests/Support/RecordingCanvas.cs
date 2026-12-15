using System.Numerics;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Text;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui.Tests;

/// <summary>One recorded draw call with the state it was made in.</summary>
public sealed record DrawCall(string Op, PathF? Path, MColor? Fill, MColor? Stroke, float StrokeSize, Matrix3x2 Transform,
    string? Text = null, float X = 0, float Y = 0, float FontSize = 0, IFont? Font = null, Paint? Paint = null,
    WindingMode Winding = WindingMode.NonZero, LineCap Cap = LineCap.Butt, LineJoin Join = LineJoin.Miter, float Alpha = 1,
    int ClipCount = 0, HorizontalAlignment Align = HorizontalAlignment.Left)
{
    /// <summary>A point of the call's path (or the text origin) mapped to view coordinates.</summary>
    public Vector2 ToView(float x, float y) => Vector2.Transform(new Vector2(x, y), Transform);
}

/// <summary>An <see cref="ICanvas"/> that records what is drawn (for draw-call sequence tests).</summary>
public sealed class RecordingCanvas : ICanvas, ITextCanvas
{
    private sealed class State
    {
        public Matrix3x2 Transform = Matrix3x2.Identity;
        public MColor Fill = Colors.White, Stroke = Colors.Black, FontColor = Colors.Black;
        public float StrokeSize = 1, FontSize = 12, Alpha = 1, Miter = 10;
        public LineCap Cap = LineCap.Butt;
        public LineJoin Join = LineJoin.Miter;
        public IFont? Font;
        public Paint? Paint;
        public float[]? Dash;
        public int Clips;
        public State Copy() => (State)MemberwiseClone();
    }

    private readonly Stack<State> _stack = new();
    private State _s = new();

    public List<DrawCall> Calls { get; } = [];
    public List<(PathF Path, Matrix3x2 Transform)> ClipPaths { get; } = [];
    public List<(RectF Rect, Matrix3x2 Transform)> ClipRects { get; } = [];
    public Func<string, IFont, float, SizeF> Measure { get; set; } = (t, f, s) => ApproximateTextMeasurer.Instance.Measure(t, f, s);

    public Matrix3x2 Transform => _s.Transform;
    public float DisplayScale { get; set; } = 1;
    public float StrokeSize { set => _s.StrokeSize = value; }
    public float MiterLimit { set => _s.Miter = value; }
    public MColor StrokeColor { set => _s.Stroke = value; }
    public LineCap StrokeLineCap { set => _s.Cap = value; }
    public LineJoin StrokeLineJoin { set => _s.Join = value; }
    public float[] StrokeDashPattern { set => _s.Dash = value; }
    public float StrokeDashOffset { set { } }
    public MColor FillColor { set { _s.Fill = value; _s.Paint = null; } }
    public MColor FontColor { set => _s.FontColor = value; }
    public IFont Font { set => _s.Font = value; }
    public float FontSize { set => _s.FontSize = value; }
    public float Alpha { set => _s.Alpha = value; }
    public bool Antialias { set { } }
    public BlendMode BlendMode { set { } }

    private void Add(string op, PathF? path, WindingMode w = WindingMode.NonZero) =>
        Calls.Add(new DrawCall(op, path, op.StartsWith("Fill", StringComparison.Ordinal) ? _s.Fill : null,
            op.StartsWith("Draw", StringComparison.Ordinal) ? _s.Stroke : null, _s.StrokeSize, _s.Transform,
            Paint: op == "FillPath" ? _s.Paint : null, Winding: w, Cap: _s.Cap, Join: _s.Join, Alpha: _s.Alpha, ClipCount: _s.Clips));

    public void DrawPath(PathF path) => Add("DrawPath", path);
    public void FillPath(PathF path, WindingMode windingMode) => Add("FillPath", path, windingMode);
    public void SubtractFromClip(float x, float y, float width, float height) { }
    public void ClipPath(PathF path, WindingMode windingMode = WindingMode.NonZero) { ClipPaths.Add((path, _s.Transform)); _s.Clips++; }
    public void ClipRectangle(float x, float y, float width, float height) { ClipRects.Add((new RectF(x, y, width, height), _s.Transform)); _s.Clips++; }
    public void DrawLine(float x1, float y1, float x2, float y2) { var p = new PathF(); p.MoveTo(x1, y1); p.LineTo(x2, y2); Add("DrawPath", p); }
    public void DrawArc(float x, float y, float width, float height, float startAngle, float endAngle, bool clockwise, bool closed) => Add("DrawArc", ArcPath(x, y, width, height, startAngle, endAngle, clockwise));
    public void FillArc(float x, float y, float width, float height, float startAngle, float endAngle, bool clockwise) => Add("FillArc", ArcPath(x, y, width, height, startAngle, endAngle, clockwise));

    private static PathF ArcPath(float x, float y, float width, float height, float startAngle, float endAngle, bool clockwise)
    {
        var p = new PathF();
        p.AddArc(x, y, x + width, y + height, startAngle, endAngle, clockwise);
        return p;
    }
    public void DrawRectangle(float x, float y, float width, float height) { var p = new PathF(); p.AppendRectangle(x, y, width, height); Add("DrawPath", p); }
    public void FillRectangle(float x, float y, float width, float height) { var p = new PathF(); p.AppendRectangle(x, y, width, height); Add("FillPath", p); }
    public void DrawRoundedRectangle(float x, float y, float width, float height, float cornerRadius) => DrawRectangle(x, y, width, height);
    public void FillRoundedRectangle(float x, float y, float width, float height, float cornerRadius) => FillRectangle(x, y, width, height);
    public void DrawEllipse(float x, float y, float width, float height) { var p = new PathF(); p.AppendEllipse(x, y, width, height); Add("DrawPath", p); }
    public void FillEllipse(float x, float y, float width, float height) { var p = new PathF(); p.AppendEllipse(x, y, width, height); Add("FillPath", p); }

    public void DrawString(string value, float x, float y, HorizontalAlignment horizontalAlignment) =>
        Calls.Add(new DrawCall("DrawString", null, _s.FontColor, null, 0, _s.Transform, value, x, y, _s.FontSize, _s.Font, Alpha: _s.Alpha, Align: horizontalAlignment));

    public void DrawString(string value, float x, float y, float width, float height, HorizontalAlignment horizontalAlignment,
        VerticalAlignment verticalAlignment, TextFlow textFlow = TextFlow.ClipBounds, float lineSpacingAdjustment = 0) =>
        Calls.Add(new DrawCall("DrawStringBox", null, _s.FontColor, null, 0, _s.Transform, value, x, y, _s.FontSize, _s.Font));

    public void DrawText(IAttributedText value, float x, float y, float width, float height) { }

    // CanvasText hands the logical run over (what the platform path draws), recorded like the point overload.
    void ITextCanvas.DrawText(string text, float x, float baseline, HorizontalAlignment align, IFont? font, float size, MColor color) =>
        Calls.Add(new DrawCall("DrawString", null, color, null, 0, _s.Transform, text, x, baseline, size, font, Alpha: _s.Alpha, Align: align));
    public void Rotate(float degrees, float x, float y) => ConcatenateTransform(Matrix3x2.CreateRotation(degrees * MathF.PI / 180, new Vector2(x, y)));
    public void Rotate(float degrees) => ConcatenateTransform(Matrix3x2.CreateRotation(degrees * MathF.PI / 180));
    public void Scale(float sx, float sy) => ConcatenateTransform(Matrix3x2.CreateScale(sx, sy));
    public void Translate(float tx, float ty) => ConcatenateTransform(Matrix3x2.CreateTranslation(tx, ty));
    public void ConcatenateTransform(Matrix3x2 transform) => _s.Transform = transform * _s.Transform;
    public void SaveState() => _stack.Push(_s.Copy());
    public bool RestoreState()
    {
        if (_stack.Count == 0) return false;
        _s = _stack.Pop();
        return true;
    }
    public void ResetState() { _s = new State(); _stack.Clear(); }
    public void SetShadow(SizeF offset, float blur, MColor color) { }
    public void SetFillPaint(Paint paint, RectF rectangle) => _s.Paint = paint;
    public void DrawImage(IImage image, float x, float y, float width, float height) => Calls.Add(new DrawCall("DrawImage", null, null, null, 0, _s.Transform, X: x, Y: y));
    public SizeF GetStringSize(string value, IFont font, float fontSize) => Measure(value, font, fontSize);
    public SizeF GetStringSize(string value, IFont font, float fontSize, HorizontalAlignment horizontalAlignment, VerticalAlignment verticalAlignment) => Measure(value, font, fontSize);

    public int SaveDepth => _stack.Count;
}
