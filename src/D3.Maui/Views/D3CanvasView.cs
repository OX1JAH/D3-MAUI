using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// A light <see cref="GraphicsView"/> for drawing D3 output straight onto the canvas, without an element tree —
/// the cheapest way to draw a static chart. Override <see cref="Draw"/> (or set <see cref="Drawing"/>) and use D3
/// scales and shape generators with <see cref="MauiPaths"/> / <see cref="MauiPathContext"/>:
/// <code>
/// protected override void Draw(ICanvas canvas, RectF bounds)
/// {
///     var x = D3.ScaleLinear().Domain([0, values.Count - 1]).Range([bounds.Left, bounds.Right]);
///     var y = D3.ScaleLinear().Domain([0, values.Max()]).Range([bounds.Bottom, bounds.Top]);
///     canvas.StrokeColor = Color("accent");
///     canvas.DrawPath(D3.Line&lt;double&gt;((d, i) => x.Invoke(i), d => y.Invoke(d)).ToPathF(values));
/// }
/// </code>
/// Redraws are coalesced (<see cref="Redraw"/>) and happen when <see cref="Tokens"/> change.
/// </summary>
public partial class D3CanvasView : GraphicsView, IDrawable, ITokenHost, ITooltipHost
{
    private bool _pending;
    private DeferredCanvas? _picture;
    private RectF _pictureBounds;

    /// <summary>Creates the view (it is its own drawable).</summary>
    public D3CanvasView()
    {
        Drawable = this;
        Tokens.Changed += (_, _) => Redraw();
        InitTooltips();
    }

    /// <summary>When true (default), what <see cref="Draw"/> paints is recorded once and replayed, so repaints for
    /// the tooltip overlay do not run <see cref="Draw"/> again; <see cref="Redraw"/>, a size change and token changes
    /// record it again.</summary>
    public bool CacheDrawing { get; set; } = true;

    /// <summary>Measures text without a canvas (labels while recording; the platform string-size service on
    /// Apple/Android/Windows, an approximation on plain net10.0).</summary>
    public ITextMeasurer TextMeasurer { get; set; } = DomCanvasRenderer.CreatePlatformTextMeasurer();

    /// <summary>How many times <see cref="Draw"/> ran (diagnostics and tests).</summary>
    public int DrawCount { get; private set; }

    /// <summary>Design tokens for colours/fonts (falling back to <see cref="DesignTokens.Global"/>).</summary>
    public DesignTokens Tokens { get; } = new(DesignTokens.Global);

    /// <summary>Font family → MAUI font mapping for <see cref="Font"/>.</summary>
    public SvgFontRegistry Fonts { get; } = new(SvgFontRegistry.Global);

    /// <summary>A drawing callback used by the default <see cref="Draw"/>.</summary>
    public Action<ICanvas, RectF>? Drawing { get; set; }

    /// <summary>Raised each time the view actually invalidates.</summary>
    public event EventHandler? Redrawing;

    /// <summary>The token <paramref name="name"/> as a colour, or <paramref name="fallback"/> (default gray).</summary>
    public Color Color(string name, Color? fallback = null) => Tokens.GetColor(name) ?? fallback ?? Colors.Gray;

    /// <summary>The font for a CSS family name (registered fonts first; see <see cref="SvgFontRegistry"/>).</summary>
    public IFont Font(string family, int weight = 400, bool italic = false) => Fonts.Resolve(family, weight, italic);

    /// <summary>Asks for a repaint; requests before it happens are coalesced into one.</summary>
    public void Redraw()
    {
        _picture = null;
        RequestOverlayRedraw();
    }

    /// <summary>Repaints without re-running <see cref="Draw"/> (the cached drawing is replayed; the overlay is
    /// painted again).</summary>
    public void RequestOverlayRedraw()
    {
        if (_pending) return;
        if (Dispatcher is not { } d)
        {
            DoInvalidate();
            return;
        }
        _pending = true;
        if (!d.Dispatch(DoInvalidate)) DoInvalidate();
    }

    private void DoInvalidate()
    {
        _pending = false;
        Redrawing?.Invoke(this, EventArgs.Empty);
        Invalidate();
    }

    /// <summary>Draws the content in <paramref name="bounds"/> (the view's rectangle); default calls
    /// <see cref="Drawing"/>.</summary>
    protected virtual void Draw(ICanvas canvas, RectF bounds) => Drawing?.Invoke(canvas, bounds);

    void IDrawable.Draw(ICanvas canvas, RectF dirtyRect)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        var bounds = Width > 0 && Height > 0 ? new RectF(0, 0, (float)Width, (float)Height) : dirtyRect;
        if (CacheDrawing)
        {
            if (_picture is null || _pictureBounds != bounds)
            {
                // Recorded with text deferred to replay (see DeferredCanvas): the platform draws it natively.
                var recorder = new DeferredCanvas(TextMeasurer) { DisplayScale = canvas.DisplayScale };
                DrawContent(recorder, bounds);
                _picture = recorder;
                _pictureBounds = bounds;
            }
            canvas.SaveState();
            _picture.Replay(canvas);
            canvas.RestoreState();
        }
        else
        {
            DrawContent(canvas, bounds);
        }
        PaintOverlay(canvas, bounds);
    }

    private void DrawContent(ICanvas canvas, RectF bounds)
    {
        DrawCount++;
        canvas.SaveState();
        Draw(canvas, bounds);
        canvas.RestoreState();
    }

    /// <summary>Draws the view on any canvas (off-screen rendering, printing, tests): the content, then the
    /// tooltip overlay.</summary>
    public void Paint(ICanvas canvas, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        DrawContent(canvas, bounds);
        PaintOverlay(canvas, bounds);
    }
}
