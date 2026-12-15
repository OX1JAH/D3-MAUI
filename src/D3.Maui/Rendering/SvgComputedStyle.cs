using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui;

/// <summary>What a fill or stroke paints with.</summary>
public enum SvgPaintKind
{
    /// <summary><c>none</c>.</summary>
    None,
    /// <summary>A solid colour (<c>currentColor</c> already resolved).</summary>
    Color,
    /// <summary>A paint server reference such as <c>url(#gradient)</c>.</summary>
    Url,
}

/// <summary>A resolved SVG paint (fill or stroke).</summary>
/// <param name="Kind">What kind of paint it is.</param>
/// <param name="Color">The colour (for <see cref="SvgPaintKind.Color"/>), or the fallback colour of a reference.</param>
/// <param name="Id">The referenced element id (for <see cref="SvgPaintKind.Url"/>).</param>
public readonly record struct SvgPaint(SvgPaintKind Kind, MColor? Color = null, string? Id = null)
{
    /// <summary>The <c>none</c> paint.</summary>
    public static SvgPaint None => default;

    /// <summary>Whether anything is painted.</summary>
    public bool IsVisible => Kind != SvgPaintKind.None;
}

/// <summary>
/// The resolved style of one element as the renderer paints it (lengths in user units, colours parsed, tokens
/// substituted). Available to custom element renderers through <see cref="SvgElementRenderContext.Style"/>.
/// </summary>
public sealed class SvgComputedStyle
{
    /// <summary>False for <c>display: none</c> (the element and its subtree are not rendered).</summary>
    public bool Displayed { get; internal set; } = true;
    /// <summary>False for <c>visibility: hidden|collapse</c> (inherited; children may override).</summary>
    public bool Visible { get; internal set; } = true;
    /// <summary>The element's own <c>opacity</c>.</summary>
    public double Opacity { get; internal set; } = 1;
    /// <summary>The product of this element's and its ancestors' <c>opacity</c>.</summary>
    public double EffectiveOpacity { get; internal set; } = 1;
    /// <summary>The resolved <c>color</c> (what <c>currentColor</c> means).</summary>
    public MColor Color { get; internal set; } = Colors.Black;
    /// <summary>The fill paint.</summary>
    public SvgPaint Fill { get; internal set; } = new(SvgPaintKind.Color, Colors.Black);
    /// <summary><c>fill-opacity</c>.</summary>
    public double FillOpacity { get; internal set; } = 1;
    /// <summary><c>fill-rule</c> as a winding mode.</summary>
    public WindingMode FillRule { get; internal set; } = WindingMode.NonZero;
    /// <summary>The stroke paint.</summary>
    public SvgPaint Stroke { get; internal set; } = SvgPaint.None;
    /// <summary><c>stroke-opacity</c>.</summary>
    public double StrokeOpacity { get; internal set; } = 1;
    /// <summary><c>stroke-width</c> in user units.</summary>
    public double StrokeWidth { get; internal set; } = 1;
    /// <summary><c>stroke-linecap</c>.</summary>
    public LineCap LineCap { get; internal set; } = LineCap.Butt;
    /// <summary><c>stroke-linejoin</c>.</summary>
    public LineJoin LineJoin { get; internal set; } = LineJoin.Miter;
    /// <summary><c>stroke-miterlimit</c>.</summary>
    public double MiterLimit { get; internal set; } = 4;
    /// <summary><c>stroke-dasharray</c> in user units (null for <c>none</c>; odd lists are already doubled).</summary>
    public double[]? DashArray { get; internal set; }
    /// <summary><c>stroke-dashoffset</c> in user units.</summary>
    public double DashOffset { get; internal set; }
    /// <summary>The first family of <c>font-family</c>, unquoted.</summary>
    public string FontFamily { get; internal set; } = "sans-serif";
    /// <summary><c>font-size</c> in px.</summary>
    public double FontSize { get; internal set; } = 16;
    /// <summary><c>font-weight</c> (100–900).</summary>
    public int FontWeight { get; internal set; } = 400;
    /// <summary>Whether <c>paint-order</c> paints the stroke first (e.g. <c>paint-order: stroke</c>): text then gets a
    /// halo in its stroke colour under the fill, which keeps labels readable over marks.</summary>
    public bool StrokeFirst { get; internal set; }
    /// <summary>Whether <c>font-style</c> is italic or oblique.</summary>
    public bool Italic { get; internal set; }
    /// <summary><c>text-anchor</c>: <c>start</c>, <c>middle</c> or <c>end</c>.</summary>
    public string TextAnchor { get; internal set; } = "start";
    /// <summary><c>dominant-baseline</c> (or <c>alignment-baseline</c> when set on the element).</summary>
    public string Baseline { get; internal set; } = "auto";
    /// <summary><c>pointer-events</c>.</summary>
    public string PointerEvents { get; internal set; } = "visiblePainted";
    /// <summary><c>cursor</c>.</summary>
    public string Cursor { get; internal set; } = "auto";
    /// <summary>The id referenced by <c>clip-path: url(#id)</c>, or null.</summary>
    public string? ClipPathId { get; internal set; }

    /// <summary>The fill colour with fill-opacity and opacity applied, or null when nothing is filled with a colour.</summary>
    public MColor? FillColor => Fill.Kind == SvgPaintKind.Color && Fill.Color is { } c ? c.WithOpacity(FillOpacity * EffectiveOpacity) : null;

    /// <summary>The stroke colour with stroke-opacity and opacity applied, or null when not stroked with a colour.</summary>
    public MColor? StrokeColor => Stroke.Kind == SvgPaintKind.Color && Stroke.Color is { } c ? c.WithOpacity(StrokeOpacity * EffectiveOpacity) : null;

    /// <summary>Computes the style of <paramref name="element"/> from its declarations and its parent's style.</summary>
    internal static SvgComputedStyle Compute(SvgStyleResolver r, DomElement element, SvgComputedStyle? parent, double viewportDiagonal)
    {
        var s = new SvgComputedStyle();
        var p = parent;
        string? Get(string name)
        {
            string? v = r.Specified(element, name);
            if (v is null) return null;
            v = r.SubstituteVariables(element, v);
            return v is null || v == "inherit" ? null : v.Trim();
        }
        string Initial(string name) => r.SubstituteVariables(null, r.InitialValue(name) ?? "") ?? "";

        // font-size first: em units elsewhere depend on it.
        double parentFont = p?.FontSize ?? CssValues.Length(Initial("font-size")) ?? 16;
        s.FontSize = Get("font-size") is { } fs ? FontSizeValue(fs, parentFont) : parentFont;

        s.Color = Get("color") is { } col && MauiColors.TryParseCss(col, out var cc) ? cc
            : p?.Color ?? MauiColors.ParseCss(Initial("color")) ?? Colors.Black;

        string? display = Get("display");
        s.Displayed = display != "none";
        string? vis = Get("visibility");
        s.Visible = vis is null ? p?.Visible ?? true : vis == "visible";
        s.Opacity = CssValues.Opacity(Get("opacity")) ?? 1;
        s.EffectiveOpacity = s.Opacity * (p?.EffectiveOpacity ?? 1);

        s.Fill = Get("fill") is { } f ? Paint(r, element, f, s.Color, p?.Fill ?? new SvgPaint(SvgPaintKind.Color, Colors.Black))
            : p?.Fill ?? new SvgPaint(SvgPaintKind.Color, Colors.Black);
        // currentColor inherits as the keyword: a child with another color repaints with it.
        if (IsCurrentColor(r, element, "fill", p?.FillIsCurrentColor ?? false, out bool fillCc)) s.Fill = new SvgPaint(SvgPaintKind.Color, s.Color);
        s.FillIsCurrentColor = fillCc;
        s.FillOpacity = CssValues.Opacity(Get("fill-opacity")) ?? p?.FillOpacity ?? 1;
        s.FillRule = Get("fill-rule") is { } fr ? (fr == "evenodd" ? WindingMode.EvenOdd : WindingMode.NonZero) : p?.FillRule ?? WindingMode.NonZero;

        s.Stroke = Get("stroke") is { } st ? Paint(r, element, st, s.Color, p?.Stroke ?? SvgPaint.None) : p?.Stroke ?? SvgPaint.None;
        if (IsCurrentColor(r, element, "stroke", p?.StrokeIsCurrentColor ?? false, out bool strokeCc)) s.Stroke = new SvgPaint(SvgPaintKind.Color, s.Color);
        s.StrokeIsCurrentColor = strokeCc;
        s.StrokeOpacity = CssValues.Opacity(Get("stroke-opacity")) ?? p?.StrokeOpacity ?? 1;
        s.StrokeWidth = Get("stroke-width") is { } sw && CssValues.Length(sw, s.FontSize, viewportDiagonal) is { } swv && swv >= 0 ? swv : p?.StrokeWidth ?? 1;
        s.LineCap = Get("stroke-linecap") switch { "round" => LineCap.Round, "square" => LineCap.Square, "butt" => LineCap.Butt, _ => p?.LineCap ?? LineCap.Butt };
        s.LineJoin = Get("stroke-linejoin") switch { "round" => LineJoin.Round, "bevel" => LineJoin.Bevel, "miter" or "miter-clip" or "arcs" => LineJoin.Miter, _ => p?.LineJoin ?? LineJoin.Miter };
        s.MiterLimit = CssValues.Number(Get("stroke-miterlimit")) is { } ml && ml >= 1 ? ml : p?.MiterLimit ?? 4;
        string? da = Get("stroke-dasharray");
        s.DashArray = da is null ? p?.DashArray : DashArrayValue(da, s.FontSize, viewportDiagonal);
        s.DashOffset = Get("stroke-dashoffset") is { } dof && CssValues.Length(dof, s.FontSize, viewportDiagonal) is { } dov ? dov : p?.DashOffset ?? 0;

        s.FontFamily = Get("font-family") is { } ff ? FirstFamily(ff) : p?.FontFamily ?? FirstFamily(Initial("font-family"));
        s.FontWeight = Get("font-weight") is { } fw ? WeightValue(fw, p?.FontWeight ?? 400) : p?.FontWeight ?? 400;
        s.Italic = Get("font-style") is { } fst ? fst is "italic" or "oblique" || fst.StartsWith("oblique", StringComparison.Ordinal) : p?.Italic ?? false;
        s.TextAnchor = Get("text-anchor") is { } ta && ta is "start" or "middle" or "end" ? ta : p?.TextAnchor ?? "start";
        s.Baseline = Get("alignment-baseline") is { } ab && ab != "auto" ? ab
            : Get("dominant-baseline") is { } db ? db : p?.Baseline ?? "auto";
        s.PointerEvents = Get("pointer-events") is { } pe ? pe : p?.PointerEvents ?? "visiblePainted";
        s.Cursor = Get("cursor") is { } cu ? cu : p?.Cursor ?? "auto";
        s.ClipPathId = CssValues.UrlId(Get("clip-path"));
        s.StrokeFirst = Get("paint-order") is { } po ? po.TrimStart().StartsWith("stroke", StringComparison.Ordinal) : p?.StrokeFirst ?? false;
        return s;
    }

    /// <summary>Whether the fill/stroke resolves to <c>currentColor</c> here (directly, or inherited as the keyword).</summary>
    internal bool FillIsCurrentColor { get; private set; }

    internal bool StrokeIsCurrentColor { get; private set; }

    private static bool IsCurrentColor(SvgStyleResolver r, DomElement element, string name, bool parentIs, out bool result)
    {
        string? v = r.Specified(element, name);
        if (v is not null) v = r.SubstituteVariables(element, v)?.Trim();
        result = v is null || v == "inherit" ? parentIs : v.Equals("currentColor", StringComparison.OrdinalIgnoreCase);
        return result;
    }

    private static SvgPaint Paint(SvgStyleResolver r, DomElement element, string value, MColor currentColor, SvgPaint inherited)
    {
        if (value == "none") return SvgPaint.None;
        if (value.Equals("currentColor", StringComparison.OrdinalIgnoreCase)) return new SvgPaint(SvgPaintKind.Color, currentColor);
        if (CssValues.UrlId(value) is { } id)
        {
            var fb = CssValues.UrlFallback(value);
            MColor? fallback = fb is null ? null : fb == "none" ? null : fb.Equals("currentColor", StringComparison.OrdinalIgnoreCase) ? currentColor : MauiColors.ParseCss(fb);
            return new SvgPaint(SvgPaintKind.Url, fallback, id);
        }
        if (value.StartsWith("contrast-color(", StringComparison.OrdinalIgnoreCase) && value.EndsWith(')'))
        {
            // CSS Color 5 contrast-color(<color>): the light or the dark label colour (--on-dark / --on-light, white
            // and near-black by default), whichever contrasts more with the colour.
            string inner = value[15..^1].Trim();
            var bg = inner.Equals("currentColor", StringComparison.OrdinalIgnoreCase) ? currentColor : MauiColors.ParseCss(inner);
            if (bg is null) return inherited;
            var onDark = MauiColors.ParseCss(r.SubstituteVariables(element, "var(--" + ChartTokens.OnDark + ")") ?? "") ?? Colors.White;
            var onLight = MauiColors.ParseCss(r.SubstituteVariables(element, "var(--" + ChartTokens.OnLight + ")") ?? "") ?? LabelColors.Dark;
            return new SvgPaint(SvgPaintKind.Color, LabelColors.Contrast(bg, onDark, onLight));
        }
        return MauiColors.TryParseCss(value, out var c) ? new SvgPaint(SvgPaintKind.Color, c) : inherited;
    }

    private static double FontSizeValue(string value, double parentSize) => value switch
    {
        "xx-small" => 9, "x-small" => 10, "small" => 13, "medium" => 16, "large" => 18, "x-large" => 24, "xx-large" => 32,
        "smaller" => parentSize / 1.2, "larger" => parentSize * 1.2,
        _ => CssValues.Length(value, parentSize, parentSize) is { } v && v >= 0 ? v : parentSize,
    };

    private static int WeightValue(string value, int parent) => value switch
    {
        "normal" => 400,
        "bold" => 700,
        "bolder" => parent < 400 ? 400 : parent < 600 ? 700 : 900,
        "lighter" => parent < 600 ? 100 : parent < 800 ? 400 : 700,
        _ => CssValues.Number(value) is { } n && n >= 1 && n <= 1000 ? (int)n : parent,
    };

    private static double[]? DashArrayValue(string value, double fontSize, double diagonal)
    {
        if (value == "none") return null;
        var parts = CssValues.SplitList(value);
        var list = new List<double>();
        foreach (var part in parts)
        {
            if (CssValues.Length(part, fontSize, diagonal) is not { } v || v < 0) return null;
            list.Add(v);
        }
        if (list.Count == 0 || list.Sum() <= 0) return null;
        if (list.Count % 2 == 1) list.AddRange(list);
        return [.. list];
    }

    private static string FirstFamily(string value)
    {
        int depth = 0;
        for (int k = 0; k < value.Length; k++)
        {
            if (value[k] is '"' or '\'') depth ^= 1;
            else if (value[k] == ',' && depth == 0) return Unquote(value[..k]);
        }
        return Unquote(value);
    }

    private static string Unquote(string s) => s.Trim().Trim('"', '\'').Trim();
}
