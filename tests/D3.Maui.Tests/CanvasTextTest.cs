using System.Text.RegularExpressions;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Skia;

namespace D3Net.Maui.Tests;

/// <summary>
/// Text goes through <see cref="CanvasText"/> only: the point overload of <c>ICanvas.DrawString</c> draws nothing on
/// the Apple platform canvas, and <c>GetStringSize</c> throws on a recording <c>PictureCanvas</c>.
/// </summary>
public class CanvasTextTest
{
    private static IEnumerable<string> Sources(params string[] roots) =>
        roots.SelectMany(r => Directory.EnumerateFiles(System.IO.Path.Combine(PngRenderer.RepoRoot, r), "*.cs", SearchOption.AllDirectories))
            .Where(f => !f.Contains($"{System.IO.Path.DirectorySeparatorChar}obj{System.IO.Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                && !f.Contains($"{System.IO.Path.DirectorySeparatorChar}bin{System.IO.Path.DirectorySeparatorChar}", StringComparison.Ordinal));

    // A DrawString call with exactly four arguments (text, x, y, alignment) — the point overload.
    private static readonly Regex PointOverload = new(@"\.DrawString\(\s*[^;]*?,[^;]*?,[^;]*?,\s*HorizontalAlignment\.\w+\s*\)", RegexOptions.Compiled);

    [Fact]
    public void NoPointOverloadDrawStringAndNoCanvasMeasuringInTheLibraryOrGallery()
    {
        var offenders = new List<string>();
        foreach (var file in Sources("src/D3.Maui", "samples/D3.Gallery"))
        {
            string name = System.IO.Path.GetFileName(file);
            // The probe in the snapshot mode demonstrates the platform bug on purpose; DeferredCanvas implements ICanvas.
            if (name is "SnapshotMode.cs" or "DeferredCanvas.cs") continue;
            var lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
                string l = lines[i].TrimStart();
                if (l.StartsWith("//", StringComparison.Ordinal)) continue;
                if (PointOverload.IsMatch(l)) offenders.Add($"{name}:{i + 1}: {l}");
                if (l.Contains(".GetStringSize(", StringComparison.Ordinal) && name != "ITextMeasurer.cs") offenders.Add($"{name}:{i + 1}: {l}");
                if (l.Contains("new PictureCanvas(", StringComparison.Ordinal)) offenders.Add($"{name}:{i + 1}: {l}");
                if (l.Contains(".DrawString(", StringComparison.Ordinal) && name is not ("CanvasText.cs" or "AppleText.cs"))
                    offenders.Add($"{name}:{i + 1}: {l}");
            }
        }
        Assert.True(offenders.Count == 0, "Direct text calls outside CanvasText:\n" + string.Join("\n", offenders));
    }

    private static (int Top, int Bottom, int Left, int Right) Ink(Action<ICanvas> draw)
    {
        using var ctx = new SkiaBitmapExportContext(400, 200, 1);
        var c = ctx.Canvas;
        c.FillColor = Colors.White;
        c.FillRectangle(0, 0, 400, 200);
        draw(c);
        var b = ctx.Bitmap;
        int top = -1, bottom = -1, left = int.MaxValue, right = -1;
        for (int y = 0; y < 200; y++)
            for (int x = 0; x < 400; x++)
                if (b.GetPixel(x, y).Red < 128)
                {
                    if (top < 0) top = y;
                    bottom = y;
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                }
        return (top, bottom, left, right);
    }

    [Theory]
    [InlineData(9f, 400)]
    [InlineData(11f, 600)]
    [InlineData(12f, 400)]
    [InlineData(20f, 700)]
    [InlineData(40f, 400)]
    public void SkiaPathLandsWhereThePointOverloadWould(float size, int weight)
    {
        var font = new Microsoft.Maui.Graphics.Font("Helvetica", weight);
        foreach (var align in new[] { HorizontalAlignment.Left, HorizontalAlignment.Center, HorizontalAlignment.Right })
        {
            var expected = Ink(c =>
            {
                c.Font = font;
                c.FontSize = size;
                c.FontColor = Colors.Black;
                c.DrawString("Hxg 42%", 200, 100, align);
            });
            var actual = Ink(c => CanvasText.Draw(c, "Hxg 42%", 200, 100, align, font, size, Colors.Black));
            Assert.InRange(actual.Top, expected.Top - 1, expected.Top + 1);
            Assert.InRange(actual.Bottom, expected.Bottom - 1, expected.Bottom + 1);
            Assert.InRange(actual.Left, expected.Left - 1, expected.Left + 1);
            Assert.InRange(actual.Right, expected.Right - 1, expected.Right + 1);
        }
    }

    [Fact]
    public void DeferredCanvasReplaysTextAndMeasuresWithoutTheCanvas()
    {
        var deferred = new DeferredCanvas(ApproximateTextMeasurer.Instance);
        CanvasText.Draw(deferred, "Replay", 10, 30, HorizontalAlignment.Left, Microsoft.Maui.Graphics.Font.Default, 12, Colors.Black);
        Assert.True(CanvasText.MeasurerFor(deferred).Measure("Replay", Microsoft.Maui.Graphics.Font.Default, 12).Width > 0);
        var target = new RecordingCanvas();
        deferred.Replay(target);
        var call = Assert.Single(target.Calls, c => c.Op == "DrawString");
        Assert.Equal("Replay", call.Text);
        Assert.Equal(30, call.Y);
    }
}
