// Port of d3-chord/test/ribbon-test.js
namespace D3Net.Tests;

public class ChordRibbonTest
{
    // it("ribbon() has the expected defaults", ...)
    [Fact]
    public void Ribbon_has_the_expected_defaults()
    {
        var r = D3.Ribbon();
        Assert.Equal(42, r.Radius()(new RibbonSubgroup { Radius = 42 }, 0));
        Assert.Equal(42, r.StartAngle()(new RibbonSubgroup { StartAngle = 42 }, 0));
        Assert.Equal(42, r.EndAngle()(new RibbonSubgroup { EndAngle = 42 }, 0));
        // JS: {source: {name: "foo"}} — deepStrictEqual on the returned subgroup: the accessor returns the same object.
        var foo = new RibbonSubgroup { StartAngle = 1, EndAngle = 2, Radius = 3 };
        Assert.Same(foo, r.Source()(new Ribbon { Source = foo }, 0));
        Assert.Same(foo, r.Target()(new Ribbon { Target = foo }, 0));
        Assert.Null(r.Context());
    }

    // it("ribbon.radius(radius) sets the radius accessor", ...)
    [Fact]
    public void Ribbon_radius_sets_the_radius_accessor()
    {
        Func<IRibbonSubgroup, int, double> foo = (d, i) => ((RibbonSubgroup)d).Radius * 2;
        var r = D3.Ribbon();
        Assert.Same(r, r.Radius(foo));
        Assert.Same(foo, r.Radius());
        Assert.Same(r, r.Radius(42));
        Assert.Equal(42, r.Radius()(null!, 0));
    }

    // it("ribbon.startAngle(startAngle) sets the startAngle accessor", ...)
    [Fact]
    public void Ribbon_startAngle_sets_the_startAngle_accessor()
    {
        Func<IRibbonSubgroup, int, double> foo = (d, i) => d.StartAngle;
        var r = D3.Ribbon();
        Assert.Same(r, r.StartAngle(foo));
        Assert.Same(foo, r.StartAngle());
        Assert.Same(r, r.StartAngle(1.2));
        Assert.Equal(1.2, r.StartAngle()(null!, 0));
    }

    // it("ribbon.endAngle(endAngle) sets the endAngle accessor", ...)
    [Fact]
    public void Ribbon_endAngle_sets_the_endAngle_accessor()
    {
        Func<IRibbonSubgroup, int, double> foo = (d, i) => d.EndAngle;
        var r = D3.Ribbon();
        Assert.Same(r, r.EndAngle(foo));
        Assert.Same(foo, r.EndAngle());
        Assert.Same(r, r.EndAngle(1.2));
        Assert.Equal(1.2, r.EndAngle()(null!, 0));
    }

    // it("ribbon.source(source) sets the source accessor", ...)
    [Fact]
    public void Ribbon_source_sets_the_source_accessor()
    {
        Func<IRibbon<IRibbonSubgroup>, int, IRibbonSubgroup> foo = (d, i) => d.Target;
        var r = D3.Ribbon();
        Assert.Same(r, r.Source(foo));
        Assert.Same(foo, r.Source());
    }

    // it("ribbon.target(target) sets the target accessor", ...)
    [Fact]
    public void Ribbon_target_sets_the_target_accessor()
    {
        Func<IRibbon<IRibbonSubgroup>, int, IRibbonSubgroup> foo = (d, i) => d.Source;
        var r = D3.Ribbon();
        Assert.Same(r, r.Target(foo));
        Assert.Same(foo, r.Target());
    }
}
