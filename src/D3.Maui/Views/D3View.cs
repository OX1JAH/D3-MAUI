using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// A <see cref="GraphicsView"/> that hosts a D3 element tree: a <see cref="DomDocument"/> with an <c>&lt;svg&gt;</c>
/// root sized to the view. Build and update the scene with ordinary D3 code on <see cref="Svg"/>; the view repaints
/// by itself whenever the tree changes (one invalidate per frame however many attributes change, so transitions
/// animate), when <see cref="Tokens"/> change, and re-runs <see cref="RenderScene"/> / <see cref="OnRender"/> when its
/// size changes. Pointer, touch, hover, wheel and pinch input is dispatched into the tree
/// (see <see cref="DomInputRouter"/>), so <c>selection.On("click", …)</c>, d3-drag, d3-zoom and d3-brush work.
/// <code>
/// var view = new D3View { HeightRequest = 240 };
/// view.RenderScene = (svg, bounds) =>
/// {
///     svg.SelectAll("*").Remove();
///     svg.Append("circle").Attr("cx", bounds.Center.X).Attr("cy", bounds.Center.Y).Attr("r", 40)
///        .Attr("fill", "var(--accent)");
/// };
/// view.Tokens.Set("accent", Colors.Teal);
/// </code>
/// </summary>
public partial class D3View : GraphicsView, ITokenHost, ITooltipHost
{
    private readonly D3ViewDrawable _drawable;
    private bool _invalidatePending;
    private RectF _bounds;
    private Action<Selection, RectF>? _render;
    private bool _platformInput;

    /// <summary>Creates the view with an empty <c>svg</c> root.</summary>
    public D3View()
    {
        Document = DomDocument.CreateHtmlDocument();
        var body = Document.Body ?? throw new InvalidOperationException("The document has no body.");
        SvgElement = (DomSvgSvgElement)Document.CreateElementNS(DomNamespaces.Svg, "svg");
        body.AppendChild(SvgElement);
        Renderer = new DomCanvasRenderer();
        Renderer.Attach(Document);
        Input = new DomInputRouter(Document, HitTest);
        ConfigureWindow();
        Document.Mutated += _ => RequestRedraw();
        Tokens.Changed += (_, _) => RequestRedraw();
        Renderer.StyleSheet.Changed += (_, _) => RequestRedraw();
        _drawable = new D3ViewDrawable(this);
        Drawable = _drawable;
        StartInteraction += OnStartInteraction;
        DragInteraction += OnDragInteraction;
        EndInteraction += OnEndInteraction;
        CancelInteraction += OnCancelInteraction;
        StartHoverInteraction += (_, e) => Hover(e);
        MoveHoverInteraction += (_, e) => Hover(e);
        EndHoverInteraction += (_, _) => Input.HoverExit();
        InitTooltips();
    }

    /// <summary>The document holding the scene (an HTML document whose body contains <see cref="SvgElement"/>).</summary>
    public DomDocument Document { get; }

    /// <summary>The root <c>svg</c> element; its <c>width</c>/<c>height</c> follow the view size.</summary>
    public DomSvgSvgElement SvgElement { get; }

    /// <summary>A selection of the root <c>svg</c> (a new selection object per call; cheap).</summary>
    public Selection Svg => D3.Select(SvgElement);

    /// <summary>The renderer (style sheet, fonts, image resolver, custom element renderers, layout).</summary>
    public DomCanvasRenderer Renderer { get; }

    /// <summary>The view's design tokens (<c>var(--name)</c>), falling back to <see cref="DesignTokens.Global"/>.</summary>
    public DesignTokens Tokens => Renderer.Tokens;

    /// <summary>Routes MAUI input into the document (exposed for custom gesture handling and tests).</summary>
    public DomInputRouter Input { get; }

    /// <summary>The view's content rectangle (0, 0, width, height) from the last size change.</summary>
    public RectF Viewport => _bounds;

    /// <summary>Builds or rebuilds the scene; called when the view gets a size and on every size change.</summary>
    public Action<Selection, RectF>? RenderScene
    {
        get => _render;
        set
        {
            _render = value;
            if (_bounds.Width > 0 && _bounds.Height > 0) RunRender();
        }
    }

    /// <summary>The element under a view point; lays the scene out first if it was never painted (input can arrive
    /// before the first frame).</summary>
    private DomElement? HitTest(double x, double y)
    {
        if (_bounds.Width > 0 && _bounds.Height > 0 && Renderer.IsStale(SvgElement, _bounds)) Renderer.Update(SvgElement, _bounds);
        return Renderer.Layout.ElementFromPoint(x, y);
    }

    /// <summary>Raised after the view's size changed and the scene was re-rendered.</summary>
    public event EventHandler<RectF>? Resized;

    /// <summary>Raised each time the view actually invalidates (at most once per dispatcher turn).</summary>
    public event EventHandler? Redrawing;

    /// <summary>Asks for a repaint; repeated requests before the repaint happens are coalesced into one.</summary>
    public void RequestRedraw()
    {
        if (_invalidatePending) return;
        var dispatcher = Dispatcher;
        if (dispatcher is null || !DeferRedraws)
        {
            DoInvalidate();
            return;
        }
        _invalidatePending = true;
        if (!dispatcher.Dispatch(DoInvalidate)) DoInvalidate();
    }

    /// <summary>When true (default), redraws are posted to the dispatcher so a burst of changes costs one repaint.</summary>
    public bool DeferRedraws { get; set; } = true;

    private void DoInvalidate()
    {
        _invalidatePending = false;
        Redrawing?.Invoke(this, EventArgs.Empty);
        Invalidate();
    }

    /// <summary>Re-runs <see cref="OnRender"/> now (e.g. after changing something the render reads).</summary>
    public void Rerender()
    {
        if (_bounds.Width > 0 && _bounds.Height > 0) RunRender();
    }

    /// <summary>Builds the scene for <paramref name="bounds"/>; the default calls <see cref="RenderScene"/>.</summary>
    protected virtual void OnRender(Selection svg, RectF bounds) => _render?.Invoke(svg, bounds);

    /// <inheritdoc/>
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        SetViewport(new RectF(0, 0, (float)Math.Max(0, width), (float)Math.Max(0, height)));
    }

    /// <summary>Sets the viewport (normally from the layout; tests and off-screen rendering call it directly).</summary>
    public void SetViewport(RectF bounds)
    {
        if (bounds == _bounds) return;
        _bounds = bounds;
        SvgElement.SetAttribute("width", MauiColors.Css(bounds.Width));
        SvgElement.SetAttribute("height", MauiColors.Css(bounds.Height));
        if (Document.DefaultView is { } w)
        {
            w.InnerWidth = bounds.Width;
            w.InnerHeight = bounds.Height;
        }
        if (bounds.Width > 0 && bounds.Height > 0) RunRender();
        Resized?.Invoke(this, bounds);
    }

    /// <summary>Paints the scene on <paramref name="canvas"/> (what the view's drawable does; usable off-screen).</summary>
    public void Paint(ICanvas canvas, RectF dirtyRect)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        var bounds = _bounds.Width > 0 ? _bounds : dirtyRect;
        PaintBackground(canvas, bounds);
        Renderer.Render(canvas, SvgElement, bounds);
        PaintForeground(canvas, bounds);
        PaintOverlay(canvas, bounds);
    }

    /// <summary>Paints over the scene, under the tooltip overlay (chart hosts draw their axes here).</summary>
    protected virtual void PaintForeground(ICanvas canvas, RectF bounds)
    {
    }

    /// <summary>Paints under the scene (chart hosts draw titles, axis titles and the legend here).</summary>
    protected virtual void PaintBackground(ICanvas canvas, RectF bounds)
    {
    }

    private void RunRender()
    {
        using var _ = DomDocument.UseGlobal(Document);
        OnRender(Svg, _bounds);
    }

    /// <inheritdoc/>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        D3Maui.EnsureInitialized(Dispatcher);
        _platformInput = PlatformInput.Attach(this, Handler?.PlatformView);
    }

    /// <inheritdoc/>
    protected override void OnHandlerChanging(HandlerChangingEventArgs args)
    {
        ArgumentNullException.ThrowIfNull(args);
        PlatformInput.Detach(this, args.OldHandler?.PlatformView);
        _platformInput = false;
        Input.CancelAllTouches();
        base.OnHandlerChanging(args);
    }

    private void ConfigureWindow()
    {
        if (Document.DefaultView is not { } w) return;
        w.Navigator.MaxTouchPoints = PlatformInput.MaxTouchPoints;
        w.TouchEventsSupported = PlatformInput.MaxTouchPoints > 0;
        w.ListenerError = (ex, _) => System.Diagnostics.Trace.TraceError("D3 event listener failed: " + ex);
    }

    // GraphicsView interactions: used where no platform recognizer feeds input (single pointer = mouse).
    private void OnStartInteraction(object? sender, TouchEventArgs e)
    {
        if (_platformInput || e.Touches.Length == 0) return;
        Input.MouseDown(e.Touches[0].X, e.Touches[0].Y);
    }

    private void OnDragInteraction(object? sender, TouchEventArgs e)
    {
        if (_platformInput || e.Touches.Length == 0) return;
        Input.MouseMove(e.Touches[0].X, e.Touches[0].Y);
    }

    private void OnEndInteraction(object? sender, TouchEventArgs e)
    {
        if (_platformInput) return;
        var p = e.Touches.Length > 0 ? e.Touches[0] : PointF.Zero;
        Input.MouseUp(p.X, p.Y);
    }

    private void OnCancelInteraction(object? sender, EventArgs e)
    {
        if (_platformInput) return;
        Input.HoverExit();
    }

    private void Hover(TouchEventArgs e)
    {
        if (e.Touches.Length > 0) Input.Hover(e.Touches[0].X, e.Touches[0].Y);
    }

    private sealed class D3ViewDrawable(D3View view) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            using var _ = DomDocument.UseGlobal(view.Document);
            view.Paint(canvas, dirtyRect);
        }
    }
}
