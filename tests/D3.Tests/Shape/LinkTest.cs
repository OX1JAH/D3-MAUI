// Port of d3-shape/test/link-test.js
namespace D3Net.Tests;

public class ShapeLinkTest
{
    // JS {x: …, source: …, target: …} objects
    private sealed class XLink(double[]? x, double[]? source, double[]? target) : ILinkDatum<double[]>
    {
        public double[] X { get; } = x!;
        public double[] Source { get; } = source!;
        public double[] Target { get; } = target!;
    }

    // JS {name: "…"}
    private sealed record Named(string Name);

    // it("link(curve) returns a default link with the given curve")
    [Fact]
    public void link_curve_returns_a_default_link_with_the_given_curve()
    {
        var l = D3.Link<ILinkDatum<object>, object>(D3.CurveLinear);
        Assert.Equal(42.0, l.Source()(new LinkDatum<object>(42.0, null!), 0));
        Assert.Equal(34.0, l.Target()(new LinkDatum<object>(null!, 34.0), 0));
        Assert.Equal(42, l.X()(new double[] { 42, 34 }, 0));
        Assert.Equal(34, l.Y()(new double[] { 42, 34 }, 0));
        Assert.Null(l.Context());
        ShapeAssert.AssertPathEqual(l.Invoke(new LinkDatum<object>(new double[] { 0, 1 }, new double[] { 2, 3 })), "M0,1L2,3");
    }

    // it("link.source(source) sets source")
    [Fact]
    public void link_source_source_sets_source()
    {
        var l = D3.Link<XLink, double[]>(D3.CurveLinear);
        Func<XLink, int, double[]> x = (d, _) => d.X;
        Assert.Same(l, l.Source(x));
        Assert.Same(x, l.Source());
        ShapeAssert.AssertPathEqual(l.Invoke(new XLink([0, 1], null, [2, 3])), "M0,1L2,3");
    }

    // it("link.target(target) sets target")
    [Fact]
    public void link_target_target_sets_target()
    {
        var l = D3.Link<XLink, double[]>(D3.CurveLinear);
        Func<XLink, int, double[]> x = (d, _) => d.X;
        Assert.Same(l, l.Target(x));
        Assert.Same(x, l.Target());
        ShapeAssert.AssertPathEqual(l.Invoke(new XLink([2, 3], [0, 1], null)), "M0,1L2,3");
    }

    // it("link.source(f)(..args) passes arguments to the specified function f")
    // JS passes any extra arguments; in C# the extra argument is the index i.
    [Fact]
    public void link_source_f_args_passes_arguments_to_the_specified_function_f()
    {
        var source = new Named("source");
        var target = new Named("target");
        var data = new LinkDatum<object>(source, target);
        const int extra = 7;
        var actual = new List<(object, int)>();
        D3.Link<LinkDatum<object>, object>(D3.CurveLinear)
            .Source((d, i) => { actual.Add((d, i)); return d; }).Invoke(data, extra);
        Assert.Equal([((object)data, extra)], actual);
    }

    // it("link.target(f)(..args) passes source and arguments to the specified function f")
    [Fact]
    public void link_target_f_args_passes_source_and_arguments_to_the_specified_function_f()
    {
        var source = new Named("source");
        var target = new Named("target");
        var data = new LinkDatum<object>(source, target);
        const int extra = 7;
        var actual = new List<(object, int)>();
        D3.Link<LinkDatum<object>, object>(D3.CurveLinear)
            .Target((d, i) => { actual.Add((d, i)); return d; }).Invoke(data, extra);
        Assert.Equal([((object)data, extra)], actual);
    }

    // it("link.x(x) sets x")
    [Fact]
    public void link_x_x_sets_x()
    {
        var l = D3.Link<LinkDatum<Dictionary<string, double>>, Dictionary<string, double>>(D3.CurveLinear);
        Func<Dictionary<string, double>, int, double> x = (d, _) => d["x"];
        Assert.Same(l, l.X(x));
        Assert.Same(x, l.X());
        ShapeAssert.AssertPathEqual(l.Invoke(new(new() { ["x"] = 0, ["1"] = 1 }, new() { ["x"] = 2, ["1"] = 3 })), "M0,1L2,3");
    }

    // it("link.y(y) sets y")
    [Fact]
    public void link_y_y_sets_y()
    {
        var l = D3.Link<LinkDatum<Dictionary<string, double>>, Dictionary<string, double>>(D3.CurveLinear);
        Func<Dictionary<string, double>, int, double> y = (d, _) => d["y"];
        Assert.Same(l, l.Y(y));
        Assert.Same(y, l.Y());
        ShapeAssert.AssertPathEqual(l.Invoke(new(new() { ["0"] = 0, ["y"] = 1 }, new() { ["0"] = 2, ["y"] = 3 })), "M0,1L2,3");
    }

    // it("link.x(f)(..args) passes source and arguments to the specified function f")
    [Fact]
    public void link_x_f_args_passes_source_and_arguments_to_the_specified_function_f()
    {
        var source = new Named("source");
        var target = new Named("target");
        var data = new LinkDatum<Named>(source, target);
        const int extra = 7;
        var actual = new List<(Named, int)>();
        D3.Link<LinkDatum<Named>, Named>(D3.CurveLinear)
            .X((d, i) => { actual.Add((d, i)); return double.NaN; }).Invoke(data, extra);
        Assert.Equal([(source, extra), (target, extra)], actual);
    }

    // it("link.y(f)(..args) passes source and arguments to the specified function f")
    [Fact]
    public void link_y_f_args_passes_source_and_arguments_to_the_specified_function_f()
    {
        var source = new Named("source");
        var target = new Named("target");
        var data = new LinkDatum<Named>(source, target);
        const int extra = 7;
        var actual = new List<(Named, int)>();
        D3.Link<LinkDatum<Named>, Named>(D3.CurveLinear)
            .Y((d, i) => { actual.Add((d, i)); return double.NaN; }).Invoke(data, extra);
        Assert.Equal([(source, extra), (target, extra)], actual);
    }

    // it("linkHorizontal() is an alias for link(curveBumpX)")
    [Fact]
    public void linkHorizontal_is_an_alias_for_link_curveBumpX()
    {
        var l = D3.LinkHorizontal();
        var l2 = D3.Link(D3.CurveBumpX);
        Assert.Same(l.Source(), l2.Source());
        Assert.Same(l.Target(), l2.Target());
        Assert.Same(l.X(), l2.X());
        Assert.Same(l.Y(), l2.Y());
        Assert.Same(l.Context(), l2.Context());
        ShapeAssert.AssertPathEqual(l.Invoke(new LinkDatum<double[]>([0, 1], [2, 3])), l2.Invoke(new LinkDatum<double[]>([0, 1], [2, 3])));
    }

    // it("linkVertical() is an alias for link(curveBumpY)")
    [Fact]
    public void linkVertical_is_an_alias_for_link_curveBumpY()
    {
        var l = D3.LinkVertical();
        var l2 = D3.Link(D3.CurveBumpY);
        Assert.Same(l.Source(), l2.Source());
        Assert.Same(l.Target(), l2.Target());
        Assert.Same(l.X(), l2.X());
        Assert.Same(l.Y(), l2.Y());
        Assert.Same(l.Context(), l2.Context());
        ShapeAssert.AssertPathEqual(l.Invoke(new LinkDatum<double[]>([0, 1], [2, 3])), l2.Invoke(new LinkDatum<double[]>([0, 1], [2, 3])));
    }

    // it("link.context(context) sets the context")
    [Fact]
    public void link_context_context_sets_the_context()
    {
        var p = D3.PathRound(6);
        var l = D3.Link(D3.CurveLinear).Context(p);
        Assert.Null(l.Invoke(new LinkDatum<double[]>([0, Math.E], [Math.PI, 3])));
        Assert.Equal("M0,2.718282L3.141593,3", p.ToString());
    }

    // it("linkRadial() works as expected")
    // JS compares with link() (no curve); the C# link factory requires a curve, which does not affect the accessors.
    [Fact]
    public void linkRadial_works_as_expected()
    {
        var l = D3.LinkRadial();
        var l2 = D3.Link(D3.CurveLinear);
        Assert.Same(l.Source(), l2.Source());
        Assert.Same(l.Target(), l2.Target());
        Assert.Same(l.Angle(), l2.X());
        Assert.Same(l.Radius(), l2.Y());
        Assert.Same(l.Context(), l2.Context());
        ShapeAssert.AssertPathEqual(l.Invoke(new LinkDatum<double[]>([0, 1], [Math.PI / 2, 3])), "M0,-1C0,-2,2,0,3,0");
    }
}
