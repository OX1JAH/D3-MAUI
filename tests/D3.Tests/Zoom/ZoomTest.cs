// Port of d3-zoom/test/zoom-test.js
namespace D3Net.Tests;

public class ZoomTest : SelectionJsdomTest
{
    private static object? Zoom(Selection div) => div.Node()!.GetProperty("__zoom");

    // it("zoom initiates a zooming behavior")
    [Fact]
    public void ZoomInitiatesAZoomingBehavior()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        Assert.Equal(new ZoomTransform(1, 0, 0), Zoom(div));
        div.Call(z.Transform, D3.ZoomIdentity.Scale(2).Translate(1, -3));
        Assert.Equal(new ZoomTransform(2, 2, -6), Zoom(div));
    }

    // it("zoomTransform returns the node’s current transform")
    [Fact]
    public void ZoomTransformReturnsTheNodesCurrentTransform()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        Assert.Equal(new ZoomTransform(1, 0, 0), D3.ZoomTransform(div.Node()!));
        div.Call(s => z.TranslateBy(s, 10, 10));
        Assert.Equal(new ZoomTransform(1, 10, 10), D3.ZoomTransform(div.Node()!));
        Assert.Equal(new ZoomTransform(1, 10, 10), D3.ZoomTransform(div.Append("span").Node()!)); // or an ancestor's…
        Assert.Equal(D3.ZoomIdentity, D3.ZoomTransform(document.Body!)); // or zoomIdentity
    }

    // it("zoom.scaleBy zooms")
    [Fact]
    public void ZoomScaleByZooms()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        div.Call(s => z.ScaleBy(s, 2, new double[] { 0, 0 }));
        Assert.Equal(new ZoomTransform(2, 0, 0), Zoom(div));
        div.Call(s => z.ScaleBy(s, 2, new double[] { 2, -2 }));
        Assert.Equal(new ZoomTransform(4, -2, 2), Zoom(div));
        div.Call(s => z.ScaleBy(s, 1.0 / 4, new double[] { 2, -2 }));
        Assert.Equal(new ZoomTransform(1, 1, -1), Zoom(div));
    }

    // it("zoom.scaleTo zooms")
    [Fact]
    public void ZoomScaleToZooms()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        div.Call(s => z.ScaleTo(s, 2));
        Assert.Equal(new ZoomTransform(2, 0, 0), Zoom(div));
        div.Call(s => z.ScaleTo(s, 2));
        Assert.Equal(new ZoomTransform(2, 0, 0), Zoom(div));
        div.Call(s => z.ScaleTo(s, 1));
        Assert.Equal(new ZoomTransform(1, 0, 0), Zoom(div));
    }

    // it("zoom.translateBy translates")
    [Fact]
    public void ZoomTranslateByTranslates()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        div.Call(s => z.TranslateBy(s, 10, 10));
        Assert.Equal(new ZoomTransform(1, 10, 10), Zoom(div));
        div.Call(s => z.ScaleBy(s, 2));
        div.Call(s => z.TranslateBy(s, -10, -10));
        Assert.Equal(new ZoomTransform(2, 0, 0), Zoom(div));
    }

    // it("zoom.scaleBy arguments can be functions passed (datum, index)")
    [Fact]
    public void ZoomScaleByArgumentsCanBeFunctionsPassedDatumIndex()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        object?[]? a = null, c = null;
        DomEventTarget? b = null, d = null;
        div.Call(s => z.ScaleBy(s,
            (that, dd, i, nodes) =>
            {
                a = [dd, i, nodes];
                b = that;
                return 2;
            },
            (SelectionFn<double[]>)((that, dd, i, nodes) =>
            {
                c = [dd, i, nodes];
                d = that;
                return [0, 0];
            })));
        Assert.Equal(new ZoomTransform(2, 0, 0), Zoom(div));
        Assert.Equal("hello", a![0]);
        Assert.Equal(0, a[1]);
        Assert.Same(div.Node(), b);
        Assert.Equal("hello", c![0]);
        Assert.Equal(0, c[1]);
        Assert.Same(div.Node(), d);
    }

    // it("zoom.scaleTo arguments can be functions passed (datum, index)")
    [Fact]
    public void ZoomScaleToArgumentsCanBeFunctionsPassedDatumIndex()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        object?[]? a = null, c = null;
        DomEventTarget? b = null, d = null;
        div.Call(s => z.ScaleTo(s,
            (that, dd, i, nodes) =>
            {
                a = [dd, i, nodes];
                b = that;
                return 2;
            },
            (SelectionFn<double[]>)((that, dd, i, nodes) =>
            {
                c = [dd, i, nodes];
                d = that;
                return [0, 0];
            })));
        Assert.Equal(new ZoomTransform(2, 0, 0), Zoom(div));
        Assert.Equal("hello", a![0]);
        Assert.Equal(0, a[1]);
        Assert.Same(div.Node(), b);
        Assert.Equal("hello", c![0]);
        Assert.Equal(0, c[1]);
        Assert.Same(div.Node(), d);
    }

    // it("zoom.translateBy arguments can be functions passed (datum, index)")
    [Fact]
    public void ZoomTranslateByArgumentsCanBeFunctionsPassedDatumIndex()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        object?[]? a = null, c = null;
        DomEventTarget? b = null, d = null;
        div.Call(s => z.TranslateBy(s,
            (that, dd, i, nodes) =>
            {
                a = [dd, i, nodes];
                b = that;
                return 2;
            },
            (that, dd, i, nodes) =>
            {
                c = [dd, i, nodes];
                d = that;
                return 3;
            }));
        Assert.Equal(new ZoomTransform(1, 2, 3), Zoom(div));
        Assert.Equal("hello", a![0]);
        Assert.Equal(0, a[1]);
        Assert.Same(div.Node(), b);
        Assert.Equal("hello", c![0]);
        Assert.Equal(0, c[1]);
        Assert.Same(div.Node(), d);
    }

    // it("zoom.constrain receives (transform, extent, translateExtent)")
    [Fact]
    public void ZoomConstrainReceivesTransformExtentTranslateExtent()
    {
        var div = D3.Select(document.Body).Append("div").Datum("hello");
        var z = D3.Zoom();
        div.Call(z);
        var constrain = z.Constrain();
        object?[]? a = null;
        ZoomTransform? b = null;
        z.Constrain((transform, extent, translateExtent) =>
        {
            a = [transform, extent, translateExtent];
            return b = constrain(transform, extent, translateExtent);
        });
        div.Call(s => z.TranslateBy(s, 10, 10));
        Assert.Equal(b, a![0]);
        Assert.Equal(new ZoomTransform(1, 10, 10), a[0]);
        Assert.Equal(new double[][] { [0, 0], [0, 0] }, (double[][])a[1]!);
        Assert.Equal(double.NegativeInfinity, ((double[][])a[2]!)[0][0]);
        z.Constrain(constrain);
    }
}
