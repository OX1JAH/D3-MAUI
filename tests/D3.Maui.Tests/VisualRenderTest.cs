using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

/// <summary>Renders SVG produced by real d3 (see .work/Maui/jsref-charts.mjs) to PNG for inspection. Skipped quietly
/// when the markup has not been generated.</summary>
public class VisualRenderTest
{
    public static TheoryData<string> Files => new(Directory.Exists(Dir)
        ? Directory.GetFiles(Dir, "*.svg").Select(f => System.IO.Path.GetFileNameWithoutExtension(f)!).Order().ToArray()
        : ["(none)"]);

    private static string Dir => System.IO.Path.Combine(PngRenderer.RepoRoot, ".work", "Maui", "jsref-svg");

    [Theory]
    [MemberData(nameof(Files))]
    public void RendersD3Markup(string name)
    {
        if (name == "(none)") return;
        var scene = new TestScene(File.ReadAllText(System.IO.Path.Combine(Dir, name + ".svg")));
        scene.Renderer.TextMeasurer = DomCanvasRenderer.CreatePlatformTextMeasurer();
        scene.Renderer.MeasureWithCanvas = true;
        PngRenderer.UseSkiaFonts(scene.Renderer.Fonts);
        float w = float.Parse(scene.Root.GetAttribute("width")!, System.Globalization.CultureInfo.InvariantCulture);
        float h = float.Parse(scene.Root.GetAttribute("height")!, System.Globalization.CultureInfo.InvariantCulture);
        var (_, colors) = PngRenderer.Render("jsref-" + name, w, h, (canvas, rect) => scene.Renderer.Render(canvas, scene.Root, rect));
        Assert.True(colors > 10, "rendered image looks empty");
    }
}
