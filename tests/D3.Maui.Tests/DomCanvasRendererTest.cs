using System.Numerics;
using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui.Tests;

public class DomCanvasRendererTest
{
    private static Vector2 Origin(DrawCall call) => call.ToView(call.Path!.Points.First().X, call.Path!.Points.First().Y);

    [Fact]
    public void SvgDefaultsFillBlackNoStroke()
    {
        var calls = new TestScene("<svg><rect x='10' y='20' width='30' height='40'/></svg>").Paint().Calls;
        var fill = Assert.Single(calls);
        Assert.Equal("FillPath", fill.Op);
        Assert.Equal(Colors.Black, fill.Fill);
        Assert.Equal("M10,20L40,20L40,60L10,60Z", PathAssert.Describe(fill.Path!));
    }

    [Fact]
    public void FillThenStrokeWithPaintProperties()
    {
        var calls = new TestScene("<svg><path d='M0,0L10,10' fill='none' stroke='red' stroke-width='3' stroke-linecap='round' stroke-linejoin='bevel'/>" +
                                  "<circle cx='50' cy='50' r='5' fill='#00ff00' stroke='blue'/></svg>").Paint().Calls;
        Assert.Equal(["DrawPath", "FillPath", "DrawPath"], calls.Select(c => c.Op));
        Assert.Equal(Colors.Red, calls[0].Stroke);
        Assert.Equal(3, calls[0].StrokeSize);
        Assert.Equal(LineCap.Round, calls[0].Cap);
        Assert.Equal(LineJoin.Bevel, calls[0].Join);
        Assert.Equal(MColor.FromRgb(0, 255, 0), calls[1].Fill);
        Assert.Equal(Colors.Blue, calls[2].Stroke);
        Assert.Equal(1, calls[2].StrokeSize);
    }

    [Fact]
    public void TransformsCompose()
    {
        var calls = new TestScene("<svg><g transform='translate(10,20)'><g transform='scale(2)'><rect x='1' y='1' width='1' height='1' transform='rotate(90)'/></g></g></svg>").Paint().Calls;
        var p = Origin(calls[0]);
        // rotate(90) maps (1,1) → (-1,1); scale(2) → (-2,2); translate → (8,22).
        Assert.Equal(8, p.X, 3);
        Assert.Equal(22, p.Y, 3);
    }

    [Fact]
    public void StylesInheritAndInlineStyleWins()
    {
        var s = new TestScene("<svg><g fill='red' stroke='blue' stroke-width='4' style='fill-opacity:0.5'>" +
                              "<rect id='a' width='1' height='1'/><rect id='b' width='1' height='1' fill='green' style='fill:yellow'/></g></svg>");
        var calls = s.Paint().Calls;
        var fills = calls.Where(c => c.Op == "FillPath").ToList();
        Assert.Equal(Colors.Red.WithAlpha(0.5f), fills[0].Fill);
        Assert.Equal(Colors.Yellow.WithAlpha(0.5f), fills[1].Fill);
        Assert.All(calls.Where(c => c.Op == "DrawPath"), c => Assert.Equal(4, c.StrokeSize));
        var window = s.Document.DefaultView!;
        Assert.Equal("rgb(255, 255, 0)", window.GetComputedStyle(s["b"]).GetPropertyValue("fill"));
        Assert.Equal("4", window.GetComputedStyle(s["a"]).GetPropertyValue("stroke-width").Replace("px", "", StringComparison.Ordinal));
    }

    [Fact]
    public void OpacityMultipliesDownTheTree()
    {
        var calls = new TestScene("<svg><g opacity='0.5'><rect width='1' height='1' fill='black' fill-opacity='0.5' opacity='0.5'/></g></svg>").Paint().Calls;
        Assert.Equal(0.125f, calls[0].Fill!.Alpha, 3);
    }

    [Fact]
    public void DisplayNoneAndVisibilityHidden()
    {
        var calls = new TestScene("<svg><g display='none'><rect width='1' height='1'/></g><g visibility='hidden'><rect width='2' height='2'/>" +
                                  "<rect width='3' height='3' visibility='visible'/></g></svg>").Paint().Calls;
        var only = Assert.Single(calls);
        Assert.Equal("M0,0L3,0L3,3L0,3Z", PathAssert.Describe(only.Path!));
    }

    [Fact]
    public void DashesAreSplitIntoSegments()
    {
        var calls = new TestScene("<svg><path d='M0,0L20,0' stroke='black' stroke-dasharray='5,5'/></svg>").Paint().Calls;
        var draw = Assert.Single(calls, c => c.Op == "DrawPath");
        Assert.Equal("M0,0L5,0M10,0L15,0", PathAssert.Describe(draw.Path!));
        var offset = new TestScene("<svg><path d='M0,0L20,0' stroke='black' stroke-dasharray='5 5' stroke-dashoffset='2' fill='none'/></svg>").Paint().Calls;
        Assert.Equal("M0,0L3,0M8,0L13,0M18,0L20,0", PathAssert.Describe(offset[0].Path!));
        var odd = new TestScene("<svg><path d='M0,0L20,0' stroke='black' stroke-dasharray='2' fill='none'/></svg>").Paint().Calls;
        Assert.Equal("M0,0L2,0M4,0L6,0M8,0L10,0M12,0L14,0M16,0L18,0", PathAssert.Describe(odd[0].Path!));
    }

    [Fact]
    public void ViewBoxScalesAndCentres()
    {
        var s = new TestScene("<svg width='200' height='100' viewBox='0 0 10 10'><rect width='10' height='10'/></svg>");
        var call = s.Paint().Calls[0];
        var a = call.ToView(0, 0);
        var b = call.ToView(10, 10);
        // xMidYMid meet: scale 10, centred horizontally.
        Assert.Equal(new Vector2(50, 0), a);
        Assert.Equal(new Vector2(150, 100), b);
        var slice = new TestScene("<svg width='200' height='100' viewBox='0 0 10 10' preserveAspectRatio='none'><rect width='10' height='10'/></svg>").Paint().Calls[0];
        Assert.Equal(new Vector2(200, 100), slice.ToView(10, 10));
    }

    [Fact]
    public void TextAnchorAndBaseline()
    {
        var s = new TestScene("<svg><text x='100' y='50' font-size='10' text-anchor='middle'>abcd</text>" +
                              "<text x='100' y='50' font-size='10' text-anchor='end' dominant-baseline='middle'>abcd</text>" +
                              "<text x='100' y='50' font-size='10' dy='1em' dx='2'>a<tspan fill='red'>b</tspan></text></svg>");
        var texts = s.Paint().Calls.Where(c => c.Op == "DrawString").ToList();
        float w = ApproximateTextMeasurer.Instance.Measure("abcd", Microsoft.Maui.Graphics.Font.Default, 10).Width;
        Assert.Equal(100 - w / 2, texts[0].X, 3);
        Assert.Equal(50, texts[0].Y, 3);
        Assert.Equal(100 - w, texts[1].X, 3);
        Assert.Equal(50 + 3.2f, texts[1].Y, 3);
        Assert.Equal("a", texts[2].Text);
        Assert.Equal(102, texts[2].X, 3);
        Assert.Equal(60, texts[2].Y, 3);
        Assert.Equal("b", texts[3].Text);
        Assert.Equal(Colors.Red, texts[3].Fill);
        Assert.True(texts[3].X > texts[2].X);
        Assert.All(texts, t => Assert.Equal(10, t.FontSize));
    }

    [Fact]
    public void TokensResolveAtPaintTime()
    {
        var s = new TestScene("<svg><rect width='1' height='1' fill='var(--accent)' style='stroke: var(--missing, green)'/></svg>");
        s.Renderer.Tokens.Set("accent", Colors.Orange);
        var calls = s.Paint().Calls;
        Assert.Equal(Colors.Orange, calls[0].Fill);
        Assert.Equal(Colors.Green, calls[1].Stroke);
        Assert.False(s.Renderer.IsStale(s.Root, s.Viewport));
        s.Renderer.Tokens.Set("accent", Colors.Purple);
        Assert.True(s.Renderer.IsStale(s.Root, s.Viewport));
        Assert.Equal(Colors.Purple, s.Paint().Calls[0].Fill);
        Assert.Equal("rgb(128, 0, 128)", s.Document.DefaultView!.GetComputedStyle(s.Root.FirstElementChild!).GetPropertyValue("fill"));
    }

    [Fact]
    public void CurrentColorFollowsColorProperty()
    {
        var s = new TestScene("<svg><g color='red'><line x2='10' stroke='currentColor'/><g color='blue'><rect width='1' height='1' fill='currentColor'/></g></g></svg>");
        var calls = s.Paint().Calls;
        Assert.Equal(Colors.Red, calls.Single(c => c.Op == "DrawPath").Stroke);
        Assert.Equal(Colors.Blue, calls.Single(c => c.Op == "FillPath").Fill);
    }

    [Fact]
    public void StyleSheetRulesApply()
    {
        var s = new TestScene("<svg><g class='axis'><path class='domain' d='M0,0L5,0'/></g></svg>");
        s.Renderer.StyleSheet.Add(".axis .domain", "stroke: magenta; fill: none");
        var call = Assert.Single(s.Paint().Calls);
        Assert.Equal(Colors.Magenta, call.Stroke);
    }

    [Fact]
    public void UseAndDefs()
    {
        var calls = new TestScene("<svg><defs><circle id='dot' r='2' fill='red'/></defs><use href='#dot' x='10' y='5'/><use xlink:href='#dot' x='20'/></svg>").Paint().Calls;
        Assert.Equal(2, calls.Count);
        Assert.Equal(new Vector2(12, 5), Origin(calls[0]));
        Assert.Equal(new Vector2(22, 0), Origin(calls[1]));
    }

    [Fact]
    public void ClipPathAndGradient()
    {
        var c = new TestScene("<svg><defs><clipPath id='c'><rect width='5' height='5'/></clipPath>" +
                              "<linearGradient id='g'><stop offset='0' stop-color='red'/><stop offset='1' stop-color='blue' stop-opacity='0.5'/></linearGradient></defs>" +
                              "<rect width='10' height='10' clip-path='url(#c)' fill='url(#g)'/></svg>").Paint();
        Assert.Single(c.ClipPaths);
        var fill = Assert.Single(c.Calls);
        Assert.Equal(2, fill.ClipCount); // root viewport + clip-path
        var paint = Assert.IsType<LinearGradientPaint>(fill.Paint);
        Assert.Equal(2, paint.GradientStops.Length);
        Assert.Equal(Colors.Red, paint.GradientStops[0].Color);
        Assert.Equal(0.5f, paint.GradientStops[1].Color.Alpha, 3);
    }

    [Fact]
    public void RoundedRectEllipseLinePolygon()
    {
        var calls = new TestScene("<svg><rect width='20' height='10' rx='2'/><ellipse cx='5' cy='5' rx='4' ry='2'/>" +
                                  "<line x1='0' y1='0' x2='5' y2='5' stroke='black' fill='red'/><polygon points='0,0 5,0 5,5'/><polyline points='0 0 1 1 2 0' fill='none' stroke='black'/></svg>").Paint().Calls;
        Assert.Equal(["FillPath", "FillPath", "DrawPath", "FillPath", "DrawPath"], calls.Select(c => c.Op));
        Assert.Contains(PathOperation.Cubic, calls[0].Path!.SegmentTypes);
        var box = calls[1].Path!.Bounds;
        Assert.Equal(1, box.Left, 1);
        Assert.Equal(9, box.Right, 1);
        Assert.Equal(3, box.Top, 1);
        Assert.Equal(7, box.Bottom, 1);
        Assert.Equal("M0,0L5,0L5,5Z", PathAssert.Describe(calls[3].Path!));
    }

    [Fact]
    public void UnknownElementsAreSkipped()
    {
        var calls = new TestScene("<svg><foo><rect width='1' height='1'/></foo><title>t</title><rect width='2' height='2'/></svg>").Paint().Calls;
        Assert.Equal("M0,0L2,0L2,2L0,2Z", PathAssert.Describe(Assert.Single(calls).Path!));
    }

    [Fact]
    public void CustomElementRenderer()
    {
        var s = new TestScene("<svg><badge x='3'/></svg>");
        s.Renderer.ElementRenderers["badge"] = new BadgeRenderer();
        var call = Assert.Single(s.Paint().Calls);
        Assert.Equal("DrawString", call.Op);
        Assert.Equal(3, call.X);
    }

    private sealed class BadgeRenderer : SvgElementRenderer
    {
        public override RectF? Measure(SvgElementRenderContext context) => new(0, 0, 10, 10);

        public override void Paint(ICanvas canvas, SvgElementRenderContext context) =>
            canvas.DrawString("!", (float)context.Length("x"), 0, HorizontalAlignment.Left);
    }

    [Fact]
    public void D3SelectionDrivesRendering()
    {
        var s = new TestScene("<svg></svg>");
        using var scope = DomDocument.UseGlobal(s.Document);
        D3.Select(s.Root).SelectAll("circle").Data([1.0, 2, 3]).Join("circle")
            .Attr<double>("cx", (d, i) => i * 10).Attr<double>("r", d => d).Attr("fill", "steelblue");
        var calls = s.Paint().Calls;
        Assert.Equal(3, calls.Count);
        Assert.All(calls, c => Assert.Equal(MColor.FromArgb("#4682b4"), c.Fill));
        Assert.Equal(20 + 3, calls[2].Path!.Bounds.Right, 2);
    }
}
