using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// Paints an SVG subtree of the C# element tree (<see cref="DomDocument"/>) on a MAUI <see cref="ICanvas"/>.
/// <para>Each render runs a layout pass (styles, transforms, geometry, text runs) when the document, tokens, style
/// sheet or viewport changed, then paints it. The same layout answers geometry queries through
/// <see cref="Layout"/> (<c>getBBox</c>, <c>getScreenCTM</c>, <c>getBoundingClientRect</c>, hit testing), so d3-drag,
/// d3-zoom, d3-brush and <c>d3.pointer</c> see exactly what was painted.</para>
/// <code>
/// var renderer = new DomCanvasRenderer();
/// renderer.Attach(document);                       // geometry + computed styles for the document
/// renderer.Render(canvas, svgElement, dirtyRect);  // inside IDrawable.Draw
/// </code>
/// Supported: svg (viewBox, preserveAspectRatio, nested viewports), g, a, switch, use/symbol, path, rect (rx/ry),
/// circle, ellipse, line, polyline, polygon, text/tspan, image, clipPath, linear/radial gradients; presentation
/// attributes, inline style, <see cref="StyleSheet"/> rules, inheritance, <c>var()</c> tokens, <c>currentColor</c>.
/// Unknown elements are skipped. See docs/port/reports/Maui.md for the full coverage table.
/// </summary>
public sealed class DomCanvasRenderer
{
    private readonly Dictionary<DomElement, SceneNode> _map = [];
    private SceneNode? _scene;
    private DomElement? _root;
    private RectF _viewport;
    private long _docVersion = -1, _tokenVersion = -1, _sheetVersion = -1;
    private bool _measuredWithCanvas;

    /// <summary>Creates a renderer whose tokens fall back to <see cref="DesignTokens.Global"/> (or uses
    /// <paramref name="tokens"/>).</summary>
    public DomCanvasRenderer(DesignTokens? tokens = null)
    {
        Styles = new SvgStyleResolver(tokens);
        Layout = new RenderLayout(this);
    }

    /// <summary>Style resolution (tokens, style sheet, default colour/font).</summary>
    public SvgStyleResolver Styles { get; }

    /// <summary>The design tokens <c>var(--name)</c> resolves against.</summary>
    public DesignTokens Tokens => Styles.Tokens;

    /// <summary>Author style rules (between inline style and presentation attributes).</summary>
    public SvgStyleSheet StyleSheet => Styles.StyleSheet;

    /// <summary>Font family → MAUI font mapping (falls back to <see cref="SvgFontRegistry.Global"/>).</summary>
    public SvgFontRegistry Fonts { get; } = new(SvgFontRegistry.Global);

    /// <summary>Resolves <c>&lt;image href&gt;</c>.</summary>
    public ISvgImageResolver? ImageResolver { get; set; } = new SvgImageResolver();

    /// <summary>Measures text when no canvas is at hand (layout queries before the first paint). Default: the
    /// platform string-size service on iOS/Mac Catalyst/Android/Windows, an approximation on plain net10.0.</summary>
    public ITextMeasurer TextMeasurer { get; set; } = CreatePlatformTextMeasurer();

    /// <summary>When true (default), text is measured with the painting canvas during a render, so layout matches
    /// what is drawn exactly. Turn off to make layout independent of the canvas (e.g. deterministic tests).</summary>
    public bool MeasureWithCanvas { get; set; } = true;

    /// <summary>Renderers for custom (or overridden) element names.</summary>
    public IDictionary<string, SvgElementRenderer> ElementRenderers { get; } = new Dictionary<string, SvgElementRenderer>(StringComparer.Ordinal);

    /// <summary>Whether the outermost svg clips to its viewport (default true, like <c>overflow: hidden</c>).</summary>
    public bool ClipToViewport { get; set; } = true;

    /// <summary>The geometry provider fed by the last layout pass (install with <see cref="Attach"/>).</summary>
    public RenderLayout Layout { get; }

    /// <summary>The root element of the last layout pass.</summary>
    public DomElement? Root => _root;

    /// <summary>The viewport of the last layout pass, in view coordinates.</summary>
    public RectF Viewport => _viewport;

    /// <summary>Raised after each layout pass.</summary>
    public event EventHandler? LayoutUpdated;

    /// <summary>
    /// Connects the renderer to <paramref name="document"/>: installs <see cref="Layout"/> as its geometry provider
    /// and <see cref="Styles"/> as its window's style resolver (so computed styles match the painting).
    /// </summary>
    public void Attach(DomDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        document.Layout = Layout;
        if (document.DefaultView is { } window) window.StyleResolver = Styles;
    }

    /// <summary>Lays out (if needed) and paints <paramref name="root"/> (an <c>svg</c> element) in
    /// <paramref name="viewport"/>.</summary>
    public void Render(ICanvas canvas, DomElement root, RectF viewport)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(root);
        bool canvasMeasure = MeasureWithCanvas;
        if (IsStale(root, viewport) || (canvasMeasure && !_measuredWithCanvas))
            Update(root, viewport, canvasMeasure ? CanvasText.MeasurerFor(canvas, TextMeasurer) : null);
        if (_scene is null) return;
        ScenePainter.Paint(this, canvas, _scene);
    }

    /// <summary>Paints the document's outermost <c>svg</c> element (the document element or the first svg in it).</summary>
    public void Render(ICanvas canvas, DomDocument document, RectF viewport)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (FindSvg(document) is { } svg) Render(canvas, svg, viewport);
    }

    /// <summary>Runs the layout pass now (without painting), measuring text with <paramref name="measurer"/> or
    /// <see cref="TextMeasurer"/>.</summary>
    public void Update(DomElement root, RectF viewport, ITextMeasurer? measurer = null)
    {
        ArgumentNullException.ThrowIfNull(root);
        _map.Clear();
        _root = root;
        _viewport = viewport;
        _docVersion = root.NodeDocument.MutationVersion;
        _tokenVersion = Tokens.Version;
        _sheetVersion = StyleSheet.Version;
        _measuredWithCanvas = measurer != null;
        _scene = new SceneBuilder(this, measurer ?? TextMeasurer, _map).Build(root, viewport);
        LayoutUpdated?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Whether the last layout no longer matches the tree, tokens, style sheet or viewport.</summary>
    public bool IsStale(DomElement root, RectF viewport) =>
        !ReferenceEquals(root, _root) || viewport != _viewport || root.NodeDocument.MutationVersion != _docVersion
        || Tokens.Version != _tokenVersion || StyleSheet.Version != _sheetVersion;

    /// <summary>Re-runs the layout if the tree changed since the last pass (used by geometry queries).</summary>
    internal void EnsureCurrent()
    {
        if (_root is { } root && IsStale(root, _viewport)) Update(root, _viewport);
    }

    internal SceneNode? Scene => _scene;

    internal SceneNode? NodeOf(DomElement element) => _map.TryGetValue(element, out var n) ? n : null;

    internal static DomElement? FindSvg(DomDocument document)
    {
        if (document.DocumentElement is { LocalName: "svg" } de) return de;
        return document.QuerySelector("svg");
    }

    /// <summary>The platform's text measurer: on iOS / Mac Catalyst the UIKit measurer that matches how text is drawn
    /// (<see cref="CanvasText"/>); on Android / Windows <c>PlatformStringSizeService</c>; on plain net10.0
    /// <see cref="ApproximateTextMeasurer"/>.</summary>
    public static ITextMeasurer CreatePlatformTextMeasurer()
    {
#if IOS || MACCATALYST
        return AppleTextMeasurer.Instance;
#elif ANDROID || WINDOWS
        return new StringSizeTextMeasurer(new Microsoft.Maui.Graphics.Platform.PlatformStringSizeService());
#else
        return ApproximateTextMeasurer.Instance;
#endif
    }
}
