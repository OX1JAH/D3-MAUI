// Tests of geometry hooks and SVG transforms (no JS counterpart: expected values follow SVG 1.1 and the DOM standard).
namespace D3Net.Tests;

public class DomLayoutTest
{
    private sealed class FixedLayout : DomLayout
    {
        public override DomRect GetBoundingClientRect(DomElement element) =>
            element.LocalName == "svg" ? new DomRect(100, 50, 200, 100) : new DomRect(10, 20, 30, 40);

        public override double GetClientLeft(DomElement element) => 1;

        public override double GetClientTop(DomElement element) => 2;
    }

    [Fact]
    public void TheDefaultLayoutHasZeroGeometry()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var rect = doc.Body!.GetBoundingClientRect();
        Assert.Equal((0d, 0d, 0d, 0d), (rect.X, rect.Y, rect.Width, rect.Height));
        Assert.Equal(0, doc.Body.ClientLeft);
    }

    [Fact]
    public void ClientSizeComesFromAbsoluteStyleOrAttributes()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var svg = (DomElement)doc.Body!.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "svg"));
        svg.SetAttribute("width", "960");
        svg.SetAttribute("height", "500");
        Assert.Equal(960, svg.ClientWidth);
        Assert.Equal(500, svg.ClientHeight);
        svg.Style.SetProperty("width", "300px");
        Assert.Equal(300, svg.ClientWidth);
    }

    [Fact]
    public void ACustomLayoutProvidesGeometry()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Layout = new FixedLayout();
        var rect = doc.Body!.GetBoundingClientRect();
        Assert.Equal(10, rect.Left);
        Assert.Equal(60, rect.Bottom);
        Assert.Equal(1, doc.Body.ClientLeft);
        Assert.Equal(2, doc.Body.ClientTop);
    }

    [Fact]
    public void ScreenCtmCombinesTheSvgPositionViewBoxAndTransforms()
    {
        var doc = DomDocument.CreateHtmlDocument();
        doc.Layout = new FixedLayout();
        var svg = (DomSvgSvgElement)doc.Body!.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "svg"));
        svg.SetAttribute("width", "200");
        svg.SetAttribute("height", "100");
        svg.SetAttribute("viewBox", "0 0 400 200");
        var g = (DomSvgElement)svg.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "g"));
        g.SetAttribute("transform", "translate(10,20)");
        var m = g.GetScreenCTM()!;
        Assert.Equal((0.5, 0d, 0d, 0.5, 105d, 60d), (m.A, m.B, m.C, m.D, m.E, m.F));
        var p = svg.CreateSVGPoint();
        p.X = 105; p.Y = 60;
        var local = p.MatrixTransform(m.Inverse());
        Assert.Equal((0d, 0d), (local.X, local.Y));
    }

    [Fact]
    public void TransformListsParse()
    {
        var m = DomSvgTransform.Parse("translate(10) scale(2, 3) rotate(90)")!;
        var p = new DomPoint(1, 0).MatrixTransform(m);
        Assert.Equal(10, p.X, 12);
        Assert.Equal(3, p.Y, 12);
        Assert.True(DomSvgTransform.Parse("")!.IsIdentity); // an empty list is the identity
        Assert.Null(DomSvgTransform.Parse("translate(")); // an invalid list is ignored
    }

    [Fact]
    public void SingularMatricesInvertToNaN()
    {
        var m = new DomMatrix(0, 0, 0, 0, 1, 1).Inverse();
        Assert.True(double.IsNaN(m.A));
    }

    [Fact]
    public void BBoxOfBasicShapes()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var svg = doc.Body!.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "svg"));
        var circle = (DomSvgElement)svg.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "circle"));
        circle.SetAttribute("cx", "10");
        circle.SetAttribute("cy", "20");
        circle.SetAttribute("r", "5");
        var b = circle.GetBBox();
        Assert.Equal((5d, 15d, 10d, 10d), (b.X, b.Y, b.Width, b.Height));
        var line = (DomSvgElement)svg.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "line"));
        line.SetAttribute("x1", "0"); line.SetAttribute("y1", "10"); line.SetAttribute("x2", "30"); line.SetAttribute("y2", "0");
        b = line.GetBBox();
        Assert.Equal((0d, 0d, 30d, 10d), (b.X, b.Y, b.Width, b.Height));
    }
}
