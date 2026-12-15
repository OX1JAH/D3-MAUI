namespace D3Net.Maui.Tests;

public class RenderLayoutTest
{
    private const string Markup =
        "<svg width='200' height='100'>" +
        "<g id='g' transform='translate(10,20)'>" +
        "<rect id='r' x='0' y='0' width='50' height='30' fill='red'/>" +
        "<circle id='c' cx='40' cy='15' r='10' fill='blue'/>" +
        "<path id='line' d='M0,60L100,60' fill='none' stroke='black' stroke-width='6'/>" +
        "<rect id='ghost' x='100' y='0' width='20' height='20' fill='none'/>" +
        "<rect id='hollow' x='130' y='0' width='20' height='20' fill='none' pointer-events='all'/>" +
        "<rect id='nope' x='160' y='0' width='20' height='20' pointer-events='none'/>" +
        "</g>" +
        "<g transform='translate(150,50) scale(2)'><rect id='scaled' width='10' height='10'/></g>" +
        "<clipPath id='clip'><rect width='5' height='100'/></clipPath>" +
        "<rect id='clipped' x='0' y='80' width='20' height='20' clip-path='url(#clip)'/>" +
        "<text id='t' x='10' y='95' font-size='10'>Hello</text>" +
        "</svg>";

    [Fact]
    public void BoundingClientRectAndBBox()
    {
        var s = new TestScene(Markup).Layout();
        var r = s["r"].GetBoundingClientRect();
        Assert.Equal((10, 20, 50, 30), (r.X, r.Y, r.Width, r.Height));
        var g = s["g"].GetBoundingClientRect();
        Assert.Equal(10, g.Left, 3);
        Assert.Equal(20, g.Top, 3);
        var scaled = s["scaled"].GetBoundingClientRect();
        Assert.Equal((150, 50, 20, 20), (scaled.X, scaled.Y, scaled.Width, scaled.Height));
        var bbox = ((DomSvgElement)s["scaled"]).GetBBox();
        Assert.Equal((0, 0, 10, 10), (bbox.X, bbox.Y, bbox.Width, bbox.Height));
        var text = ((DomSvgElement)s["t"]).GetBBox();
        Assert.Equal(10, text.X, 3);
        Assert.Equal(87, text.Y, 3); // ascent 0.8em above the baseline
        Assert.Equal(10, text.Height, 3);
        Assert.True(text.Width > 15);
        var root = s.Root.GetBoundingClientRect();
        Assert.Equal((0, 0, 200, 100), (root.X, root.Y, root.Width, root.Height));
        Assert.Equal(200, s.Root.ClientWidth);
        Assert.Equal(100, s.Root.ClientHeight);
    }

    [Fact]
    public void ScreenCtm()
    {
        var s = new TestScene(Markup).Layout();
        var m = ((DomSvgElement)s["scaled"]).GetScreenCTM()!;
        Assert.Equal((2, 0, 0, 2, 150, 50), (m.A, m.B, m.C, m.D, m.E, m.F));
    }

    [Fact]
    public void LayoutFollowsMutations()
    {
        var s = new TestScene(Markup).Layout();
        s["r"].SetAttribute("width", "70");
        Assert.Equal(70, s["r"].GetBoundingClientRect().Width);
    }

    [Theory]
    [InlineData(15, 25, "r")]
    [InlineData(48, 35, "c")]          // circle drawn after rect wins
    [InlineData(55, 80, "line")]       // within half the stroke width of the line
    [InlineData(55, 84, "svg")]        // just outside the stroke: empty space hits the root
    [InlineData(115, 25, "svg")]       // fill none + visiblePainted: no hit
    [InlineData(145, 25, "hollow")]    // pointer-events all
    [InlineData(175, 25, "svg")]       // pointer-events none
    [InlineData(165, 65, "scaled")]
    [InlineData(2, 90, "clipped")]
    [InlineData(8, 99, "svg")]         // clipped away (below the text box)
    [InlineData(12, 92, "t")]
    [InlineData(250, 50, null)]        // outside the view
    public void ElementFromPoint(double x, double y, string? expected)
    {
        var s = new TestScene(Markup).Layout();
        var hit = s.Renderer.Layout.ElementFromPoint(x, y);
        string? id = hit is null ? null : hit == s.Root ? "svg" : hit.Id;
        Assert.Equal(expected, id);
    }

    [Fact]
    public void ElementsFromPointTopmostFirst()
    {
        var s = new TestScene(Markup).Layout();
        var ids = s.Renderer.Layout.ElementsFromPoint(48, 35).Select(e => e == s.Root ? "svg" : e.Id).ToList();
        Assert.Equal(["c", "r", "svg"], ids.Where(i => i is "c" or "r" or "svg"));
    }
}
