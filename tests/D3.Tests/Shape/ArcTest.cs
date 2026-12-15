// Port of d3-shape/test/arc-test.js
namespace D3Net.Tests;

public class ShapeArcTest
{
    // it("arc().innerRadius(f)(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_innerRadius_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().InnerRadius((double d, int i) => { actual = (d, i); return double.NaN; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().outerRadius(f)(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_outerRadius_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().OuterRadius((double d, int i) => { actual = (d, i); return double.NaN; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().cornerRadius(f)(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_cornerRadius_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().OuterRadius(100).CornerRadius((double d, int i) => { actual = (d, i); return double.NaN; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().startAngle(f)(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_startAngle_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().StartAngle((double d, int i) => { actual = (d, i); return double.NaN; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().endAngle(f)(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_endAngle_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().EndAngle((double d, int i) => { actual = (d, i); return double.NaN; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().padAngle(f)(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_padAngle_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().OuterRadius(100).StartAngle(Math.PI / 2).PadAngle((double d, int i) => { actual = (d, i); return double.NaN; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().padRadius(f)(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_padRadius_f_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().OuterRadius(100).StartAngle(Math.PI / 2).PadAngle(0.1).PadRadius((double d, int i) => { actual = (d, i); return double.NaN; }).Invoke(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().centroid(…) computes the midpoint of the center line of the arc")
    [Fact]
    public void arc_centroid_etc_computes_the_midpoint_of_the_center_line_of_the_arc()
    {
        var a = D3.Arc();
        static void Equal(double[] expected, double[] actual)
        {
            double[] rounded = actual.Select(ShapeAssert.Round6).ToArray();
            Assert.Equal(expected.Length, rounded.Length);
            for (int i = 0; i < expected.Length; ++i) Assert.True(Js.ObjectIs(expected[i], rounded[i]), $"[{i}] {Js.NumberToString(rounded[i])}");
        }
        Equal([50, 0], a.Centroid(new ArcDatum { InnerRadius = 0, OuterRadius = 100, StartAngle = 0, EndAngle = Math.PI }));
        Equal([35.355339, -35.355339], a.Centroid(new ArcDatum { InnerRadius = 0, OuterRadius = 100, StartAngle = 0, EndAngle = Math.PI / 2 }));
        Equal([-75, -0.0], a.Centroid(new ArcDatum { InnerRadius = 50, OuterRadius = 100, StartAngle = 0, EndAngle = -Math.PI }));
        Equal([-53.033009, -53.033009], a.Centroid(new ArcDatum { InnerRadius = 50, OuterRadius = 100, StartAngle = 0, EndAngle = -Math.PI / 2 }));
    }

    // it("arc().innerRadius(f).centroid(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_innerRadius_f_centroid_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().InnerRadius((double d, int i) => { actual = (d, i); return double.NaN; }).Centroid(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().outerRadius(f).centroid(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_outerRadius_f_centroid_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().OuterRadius((double d, int i) => { actual = (d, i); return double.NaN; }).Centroid(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().startAngle(f).centroid(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_startAngle_f_centroid_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().StartAngle((double d, int i) => { actual = (d, i); return double.NaN; }).Centroid(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().endAngle(f).centroid(…) propagates the context and arguments to the specified function f")
    // JS checks both `this` and the arguments; C# accessors have no `this` and receive (d, i), i defaulting to 0.
    [Fact]
    public void arc_endAngle_f_centroid_etc_propagates_the_context_and_arguments_to_the_specified_function_f()
    {
        (double d, int i)? actual = null;
        D3.Arc<double>().EndAngle((double d, int i) => { actual = (d, i); return double.NaN; }).Centroid(42);
        Assert.Equal((42.0, 0), actual);
    }

    // it("arc().innerRadius(0).outerRadius(0) renders a point")
    [Fact]
    public void arc_innerRadius_0_outerRadius_0_renders_a_point()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(0);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(2 * Math.PI).Invoke(), "M0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(0).Invoke(), "M0,0Z");
    }

    // it("a negative angle span proceeds anticlockwise")
    [Fact]
    public void a_negative_angle_span_proceeds_anticlockwise()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-Math.PI/2).Invoke(), "M0,-100A100,100,0,0,0,-100,0L0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁) renders a clockwise circle if r > 0 and θ₁ - θ₀ ≥ τ")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_renders_a_clockwise_circle_if_r_0_and_theta1_theta0_ge_tau()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(2 * Math.PI).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(3 * Math.PI).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(0).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(Math.PI).Invoke(), "M0,100A100,100,0,1,1,0,-100A100,100,0,1,1,0,100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-3 * Math.PI).EndAngle(0).Invoke(), "M0,100A100,100,0,1,1,0,-100A100,100,0,1,1,0,100Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁) renders an anticlockwise circle if r > 0 and θ₀ - θ₁ ≥ τ")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_renders_an_anticlockwise_circle_if_r_0_and_theta0_theta1_ge_tau()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-2 * Math.PI).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-3 * Math.PI).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(0).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(-Math.PI).Invoke(), "M0,100A100,100,0,1,0,0,-100A100,100,0,1,0,0,100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(3 * Math.PI).EndAngle(0).Invoke(), "M0,100A100,100,0,1,0,0,-100A100,100,0,1,0,0,100Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁) renders a clockwise annulus if r₀ > 0, r₁ > 0 and θ₀ - θ₁ ≥ τ")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_renders_a_clockwise_annulus_if_r0_0_r1_0_and_theta0_theta1_ge_tau()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(2 * Math.PI).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100M0,-50A50,50,0,1,0,0,50A50,50,0,1,0,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(3 * Math.PI).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100M0,50A50,50,0,1,0,0,-50A50,50,0,1,0,0,50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(0).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100M0,-50A50,50,0,1,0,0,50A50,50,0,1,0,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(Math.PI).Invoke(), "M0,100A100,100,0,1,1,0,-100A100,100,0,1,1,0,100M0,50A50,50,0,1,0,0,-50A50,50,0,1,0,0,50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-3 * Math.PI).EndAngle(0).Invoke(), "M0,100A100,100,0,1,1,0,-100A100,100,0,1,1,0,100M0,-50A50,50,0,1,0,0,50A50,50,0,1,0,0,-50Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁) renders an anticlockwise annulus if r₀ > 0, r₁ > 0 and θ₁ - θ₀ ≥ τ")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_renders_an_anticlockwise_annulus_if_r0_0_r1_0_and_theta1_theta0_ge_tau()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-2 * Math.PI).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100M0,-50A50,50,0,1,1,0,50A50,50,0,1,1,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-3 * Math.PI).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100M0,50A50,50,0,1,1,0,-50A50,50,0,1,1,0,50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(0).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100M0,-50A50,50,0,1,1,0,50A50,50,0,1,1,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(-Math.PI).Invoke(), "M0,100A100,100,0,1,0,0,-100A100,100,0,1,0,0,100M0,50A50,50,0,1,1,0,-50A50,50,0,1,1,0,50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(3 * Math.PI).EndAngle(0).Invoke(), "M0,100A100,100,0,1,0,0,-100A100,100,0,1,0,0,100M0,-50A50,50,0,1,1,0,50A50,50,0,1,1,0,-50Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁) renders a small clockwise sector if r > 0 and π > θ₁ - θ₀ ≥ 0")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_renders_a_small_clockwise_sector_if_r_0_and_pi_theta1_theta0_ge_0()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(Math.PI / 2).Invoke(), "M0,-100A100,100,0,0,1,100,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(5 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,0,1,100,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(-Math.PI / 2).Invoke(), "M0,100A100,100,0,0,1,-100,0L0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁) renders a small anticlockwise sector if r > 0 and π > θ₀ - θ₁ ≥ 0")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_renders_a_small_anticlockwise_sector_if_r_0_and_pi_theta0_theta1_ge_0()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-Math.PI / 2).Invoke(), "M0,-100A100,100,0,0,0,-100,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(-5 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,0,0,-100,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(Math.PI / 2).Invoke(), "M0,100A100,100,0,0,0,100,0L0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁) renders a large clockwise sector if r > 0 and τ > θ₁ - θ₀ ≥ π")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_renders_a_large_clockwise_sector_if_r_0_and_tau_theta1_theta0_ge_pi()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(3 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,1,1,-100,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(7 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,1,1,-100,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(Math.PI / 2).Invoke(), "M0,100A100,100,0,1,1,100,0L0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁) renders a large anticlockwise sector if r > 0 and τ > θ₀ - θ₁ ≥ π")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_renders_a_large_anticlockwise_sector_if_r_0_and_tau_theta0_theta1_ge_pi()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-3 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,1,0,100,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(-7 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,1,0,100,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(-Math.PI / 2).Invoke(), "M0,100A100,100,0,1,0,-100,0L0,0Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁) renders a small clockwise annular sector if r₀ > 0, r₁ > 0 and π > θ₁ - θ₀ ≥ 0")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_renders_a_small_clockwise_annular_sector_if_r0_0_r1_0_and_pi_theta1_theta0_ge_0()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(Math.PI / 2).Invoke(), "M0,-100A100,100,0,0,1,100,0L50,0A50,50,0,0,0,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(5 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,0,1,100,0L50,0A50,50,0,0,0,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(-Math.PI / 2).Invoke(), "M0,100A100,100,0,0,1,-100,0L-50,0A50,50,0,0,0,0,50Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁) renders a small anticlockwise annular sector if r₀ > 0, r₁ > 0 and π > θ₀ - θ₁ ≥ 0")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_renders_a_small_anticlockwise_annular_sector_if_r0_0_r1_0_and_pi_theta0_theta1_ge_0()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-Math.PI / 2).Invoke(), "M0,-100A100,100,0,0,0,-100,0L-50,0A50,50,0,0,1,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(-5 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,0,0,-100,0L-50,0A50,50,0,0,1,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(Math.PI / 2).Invoke(), "M0,100A100,100,0,0,0,100,0L50,0A50,50,0,0,1,0,50Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁) renders a large clockwise annular sector if r₀ > 0, r₁ > 0 and τ > θ₁ - θ₀ ≥ π")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_renders_a_large_clockwise_annular_sector_if_r0_0_r1_0_and_tau_theta1_theta0_ge_pi()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(3 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,1,1,-100,0L-50,0A50,50,0,1,0,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(7 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,1,1,-100,0L-50,0A50,50,0,1,0,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(Math.PI / 2).Invoke(), "M0,100A100,100,0,1,1,100,0L50,0A50,50,0,1,0,0,50Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁) renders a large anticlockwise annular sector if r₀ > 0, r₁ > 0 and τ > θ₀ - θ₁ ≥ π")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_renders_a_large_anticlockwise_annular_sector_if_r0_0_r1_0_and_tau_theta0_theta1_ge_pi()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-3 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,1,0,100,0L50,0A50,50,0,1,1,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(-7 * Math.PI / 2).Invoke(), "M0,-100A100,100,0,1,0,100,0L50,0A50,50,0,1,1,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(-Math.PI / 2).Invoke(), "M0,100A100,100,0,1,0,-100,0L-50,0A50,50,0,1,1,0,50Z");
    }

    // it("arc().innerRadius(0).outerRadius(0).cornerRadius(r) renders a point")
    [Fact]
    public void arc_innerRadius_0_outerRadius_0_cornerRadius_r_renders_a_point()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(0).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(2 * Math.PI).Invoke(), "M0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(0).Invoke(), "M0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a clockwise circle if r > 0 and θ₁ - θ₀ ≥ τ")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_clockwise_circle_if_r_0_and_theta1_theta0_ge_tau()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(2 * Math.PI).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(3 * Math.PI).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(0).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(Math.PI).Invoke(), "M0,100A100,100,0,1,1,0,-100A100,100,0,1,1,0,100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-3 * Math.PI).EndAngle(0).Invoke(), "M0,100A100,100,0,1,1,0,-100A100,100,0,1,1,0,100Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders an anticlockwise circle if r > 0 and θ₀ - θ₁ ≥ τ")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_an_anticlockwise_circle_if_r_0_and_theta0_theta1_ge_tau()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-2 * Math.PI).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-3 * Math.PI).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(0).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(-Math.PI).Invoke(), "M0,100A100,100,0,1,0,0,-100A100,100,0,1,0,0,100Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(3 * Math.PI).EndAngle(0).Invoke(), "M0,100A100,100,0,1,0,0,-100A100,100,0,1,0,0,100Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a clockwise annulus if r₀ > 0, r₁ > 0 and θ₀ - θ₁ ≥ τ")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_clockwise_annulus_if_r0_0_r1_0_and_theta0_theta1_ge_tau()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(2 * Math.PI).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100M0,-50A50,50,0,1,0,0,50A50,50,0,1,0,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(3 * Math.PI).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100M0,50A50,50,0,1,0,0,-50A50,50,0,1,0,0,50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(0).Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100M0,-50A50,50,0,1,0,0,50A50,50,0,1,0,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(Math.PI).Invoke(), "M0,100A100,100,0,1,1,0,-100A100,100,0,1,1,0,100M0,50A50,50,0,1,0,0,-50A50,50,0,1,0,0,50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-3 * Math.PI).EndAngle(0).Invoke(), "M0,100A100,100,0,1,1,0,-100A100,100,0,1,1,0,100M0,-50A50,50,0,1,0,0,50A50,50,0,1,0,0,-50Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders an anticlockwise annulus if r₀ > 0, r₁ > 0 and θ₁ - θ₀ ≥ τ")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_an_anticlockwise_annulus_if_r0_0_r1_0_and_theta1_theta0_ge_tau()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-2 * Math.PI).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100M0,-50A50,50,0,1,1,0,50A50,50,0,1,1,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-3 * Math.PI).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100M0,50A50,50,0,1,1,0,-50A50,50,0,1,1,0,50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(0).Invoke(), "M0,-100A100,100,0,1,0,0,100A100,100,0,1,0,0,-100M0,-50A50,50,0,1,1,0,50A50,50,0,1,1,0,-50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(-Math.PI).Invoke(), "M0,100A100,100,0,1,0,0,-100A100,100,0,1,0,0,100M0,50A50,50,0,1,1,0,-50A50,50,0,1,1,0,50Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(3 * Math.PI).EndAngle(0).Invoke(), "M0,100A100,100,0,1,0,0,-100A100,100,0,1,0,0,100M0,-50A50,50,0,1,1,0,50A50,50,0,1,1,0,-50Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a small clockwise sector if r > 0 and π > θ₁ - θ₀ ≥ 0")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_small_clockwise_sector_if_r_0_and_pi_theta1_theta0_ge_0()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,0,1,99.861400,-5.263158A5,5,0,0,1,94.868330,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(5 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,0,1,99.861400,-5.263158A5,5,0,0,1,94.868330,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(-Math.PI / 2).Invoke(), "M0,94.868330A5,5,0,0,1,-5.263158,99.861400A100,100,0,0,1,-99.861400,5.263158A5,5,0,0,1,-94.868330,0L0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a small anticlockwise sector if r > 0 and π > θ₀ - θ₁ ≥ 0")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_small_anticlockwise_sector_if_r_0_and_pi_theta0_theta1_ge_0()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,0,-5.263158,-99.861400A100,100,0,0,0,-99.861400,-5.263158A5,5,0,0,0,-94.868330,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(-5 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,0,-5.263158,-99.861400A100,100,0,0,0,-99.861400,-5.263158A5,5,0,0,0,-94.868330,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(Math.PI / 2).Invoke(), "M0,94.868330A5,5,0,0,0,5.263158,99.861400A100,100,0,0,0,99.861400,5.263158A5,5,0,0,0,94.868330,0L0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a large clockwise sector if r > 0 and τ > θ₁ - θ₀ ≥ π")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_large_clockwise_sector_if_r_0_and_tau_theta1_theta0_ge_pi()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(3 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,1,1,-99.861400,5.263158A5,5,0,0,1,-94.868330,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(7 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,1,1,-99.861400,5.263158A5,5,0,0,1,-94.868330,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(Math.PI / 2).Invoke(), "M0,94.868330A5,5,0,0,1,-5.263158,99.861400A100,100,0,1,1,99.861400,-5.263158A5,5,0,0,1,94.868330,0L0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a large anticlockwise sector if r > 0 and τ > θ₀ - θ₁ ≥ π")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_large_anticlockwise_sector_if_r_0_and_tau_theta0_theta1_ge_pi()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-3 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,0,-5.263158,-99.861400A100,100,0,1,0,99.861400,5.263158A5,5,0,0,0,94.868330,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(-7 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,0,-5.263158,-99.861400A100,100,0,1,0,99.861400,5.263158A5,5,0,0,0,94.868330,0L0,0Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(-Math.PI / 2).Invoke(), "M0,94.868330A5,5,0,0,0,5.263158,99.861400A100,100,0,1,0,-99.861400,-5.263158A5,5,0,0,0,-94.868330,0L0,0Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a small clockwise annular sector if r₀ > 0, r₁ > 0 and π > θ₁ - θ₀ ≥ 0")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_small_clockwise_annular_sector_if_r0_0_r1_0_and_pi_theta1_theta0_ge_0()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,0,1,99.861400,-5.263158A5,5,0,0,1,94.868330,0L54.772256,0A5,5,0,0,1,49.792960,-4.545455A50,50,0,0,0,4.545455,-49.792960A5,5,0,0,1,0,-54.772256Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(5 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,0,1,99.861400,-5.263158A5,5,0,0,1,94.868330,0L54.772256,0A5,5,0,0,1,49.792960,-4.545455A50,50,0,0,0,4.545455,-49.792960A5,5,0,0,1,0,-54.772256Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(-Math.PI / 2).Invoke(), "M0,94.868330A5,5,0,0,1,-5.263158,99.861400A100,100,0,0,1,-99.861400,5.263158A5,5,0,0,1,-94.868330,0L-54.772256,0A5,5,0,0,1,-49.792960,4.545455A50,50,0,0,0,-4.545455,49.792960A5,5,0,0,1,0,54.772256Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a small anticlockwise annular sector if r₀ > 0, r₁ > 0 and π > θ₀ - θ₁ ≥ 0")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_small_anticlockwise_annular_sector_if_r0_0_r1_0_and_pi_theta0_theta1_ge_0()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,0,-5.263158,-99.861400A100,100,0,0,0,-99.861400,-5.263158A5,5,0,0,0,-94.868330,0L-54.772256,0A5,5,0,0,0,-49.792960,-4.545455A50,50,0,0,1,-4.545455,-49.792960A5,5,0,0,0,0,-54.772256Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(-5 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,0,-5.263158,-99.861400A100,100,0,0,0,-99.861400,-5.263158A5,5,0,0,0,-94.868330,0L-54.772256,0A5,5,0,0,0,-49.792960,-4.545455A50,50,0,0,1,-4.545455,-49.792960A5,5,0,0,0,0,-54.772256Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(Math.PI / 2).Invoke(), "M0,94.868330A5,5,0,0,0,5.263158,99.861400A100,100,0,0,0,99.861400,5.263158A5,5,0,0,0,94.868330,0L54.772256,0A5,5,0,0,0,49.792960,4.545455A50,50,0,0,1,4.545455,49.792960A5,5,0,0,0,0,54.772256Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a large clockwise annular sector if r₀ > 0, r₁ > 0 and τ > θ₁ - θ₀ ≥ π")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_large_clockwise_annular_sector_if_r0_0_r1_0_and_tau_theta1_theta0_ge_pi()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(3 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,1,1,-99.861400,5.263158A5,5,0,0,1,-94.868330,0L-54.772256,0A5,5,0,0,1,-49.792960,4.545455A50,50,0,1,0,4.545455,-49.792960A5,5,0,0,1,0,-54.772256Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(2 * Math.PI).EndAngle(7 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,1,1,-99.861400,5.263158A5,5,0,0,1,-94.868330,0L-54.772256,0A5,5,0,0,1,-49.792960,4.545455A50,50,0,1,0,4.545455,-49.792960A5,5,0,0,1,0,-54.772256Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-Math.PI).EndAngle(Math.PI / 2).Invoke(), "M0,94.868330A5,5,0,0,1,-5.263158,99.861400A100,100,0,1,1,99.861400,-5.263158A5,5,0,0,1,94.868330,0L54.772256,0A5,5,0,0,1,49.792960,-4.545455A50,50,0,1,0,-4.545455,49.792960A5,5,0,0,1,0,54.772256Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).cornerRadius(rᵧ) renders a large anticlockwise annular sector if r₀ > 0, r₁ > 0 and τ > θ₀ - θ₁ ≥ π")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_cornerRadius_rc_renders_a_large_anticlockwise_annular_sector_if_r0_0_r1_0_and_tau_theta0_theta1_ge_pi()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).CornerRadius(5);
        ShapeAssert.AssertPathEqual(a.StartAngle(0).EndAngle(-3 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,0,-5.263158,-99.861400A100,100,0,1,0,99.861400,5.263158A5,5,0,0,0,94.868330,0L54.772256,0A5,5,0,0,0,49.792960,4.545455A50,50,0,1,1,-4.545455,-49.792960A5,5,0,0,0,0,-54.772256Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(-2 * Math.PI).EndAngle(-7 * Math.PI / 2).Invoke(), "M0,-94.868330A5,5,0,0,0,-5.263158,-99.861400A100,100,0,1,0,99.861400,5.263158A5,5,0,0,0,94.868330,0L54.772256,0A5,5,0,0,0,49.792960,4.545455A50,50,0,1,1,-4.545455,-49.792960A5,5,0,0,0,0,-54.772256Z");
        ShapeAssert.AssertPathEqual(a.StartAngle(Math.PI).EndAngle(-Math.PI / 2).Invoke(), "M0,94.868330A5,5,0,0,0,5.263158,99.861400A100,100,0,1,0,-99.861400,-5.263158A5,5,0,0,0,-94.868330,0L-54.772256,0A5,5,0,0,0,-49.792960,-4.545455A50,50,0,1,1,4.545455,49.792960A5,5,0,0,0,0,54.772256Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).cornerRadius(rᵧ) restricts rᵧ to |r₁ - r₀| / 2")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_cornerRadius_rc_restricts_rc_to_absr1_r0abs_2()
    {
        var a = D3.Arc().CornerRadius(double.PositiveInfinity).StartAngle(0).EndAngle(Math.PI / 2);
        ShapeAssert.AssertPathEqual(a.InnerRadius(90).OuterRadius(100).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,0,1,99.861400,-5.263158A5,5,0,0,1,94.868330,0L94.868330,0A5,5,0,0,1,89.875260,-4.736842A90,90,0,0,0,4.736842,-89.875260A5,5,0,0,1,0,-94.868330Z");
        ShapeAssert.AssertPathEqual(a.InnerRadius(100).OuterRadius(90).Invoke(), "M0,-94.868330A5,5,0,0,1,5.263158,-99.861400A100,100,0,0,1,99.861400,-5.263158A5,5,0,0,1,94.868330,0L94.868330,0A5,5,0,0,1,89.875260,-4.736842A90,90,0,0,0,4.736842,-89.875260A5,5,0,0,1,0,-94.868330Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).cornerRadius(rᵧ) merges adjacent corners when rᵧ is relatively large")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_cornerRadius_rc_merges_adjacent_corners_when_rc_is_relatively_large()
    {
        var a = D3.Arc().CornerRadius(double.PositiveInfinity).StartAngle(0).EndAngle(Math.PI / 2);
        ShapeAssert.AssertPathEqual(a.InnerRadius(10).OuterRadius(100).Invoke(), "M0,-41.421356A41.421356,41.421356,0,1,1,41.421356,0L24.142136,0A24.142136,24.142136,0,0,1,0,-24.142136Z");
        ShapeAssert.AssertPathEqual(a.InnerRadius(100).OuterRadius(10).Invoke(), "M0,-41.421356A41.421356,41.421356,0,1,1,41.421356,0L24.142136,0A24.142136,24.142136,0,0,1,0,-24.142136Z");
    }

    // it("arc().innerRadius(0).outerRadius(0).startAngle(0).endAngle(τ).padAngle(δ) does not pad a point")
    [Fact]
    public void arc_innerRadius_0_outerRadius_0_startAngle_0_endAngle_tau_padAngle_delta_does_not_pad_a_point()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(0).StartAngle(0).EndAngle(2 * Math.PI).PadAngle(0.1);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M0,0Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(0).endAngle(τ).padAngle(δ) does not pad a circle")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_0_endAngle_tau_padAngle_delta_does_not_pad_a_circle()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).StartAngle(0).EndAngle(2 * Math.PI).PadAngle(0.1);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(0).endAngle(τ).padAngle(δ) does not pad an annulus")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_0_endAngle_tau_padAngle_delta_does_not_pad_an_annulus()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).StartAngle(0).EndAngle(2 * Math.PI).PadAngle(0.1);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M0,-100A100,100,0,1,1,0,100A100,100,0,1,1,0,-100M0,-50A50,50,0,1,0,0,50A50,50,0,1,0,0,-50Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁).padAngle(δ) pads the outside of a circular sector")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_padAngle_delta_pads_the_outside_of_a_circular_sector()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).StartAngle(0).EndAngle(Math.PI / 2).PadAngle(0.1);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M4.997917,-99.875026A100,100,0,0,1,99.875026,-4.997917L0,0Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).padAngle(δ) pads an annular sector")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_padAngle_delta_pads_an_annular_sector()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).StartAngle(0).EndAngle(Math.PI / 2).PadAngle(0.1);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M5.587841,-99.843758A100,100,0,0,1,99.843758,-5.587841L49.686779,-5.587841A50,50,0,0,0,5.587841,-49.686779Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).padAngle(δ) may collapse the inside of an annular sector")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_padAngle_delta_may_collapse_the_inside_of_an_annular_sector()
    {
        var a = D3.Arc().InnerRadius(10).OuterRadius(100).StartAngle(0).EndAngle(Math.PI / 2).PadAngle(0.2);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M10.033134,-99.495408A100,100,0,0,1,99.495408,-10.033134L7.071068,-7.071068Z");
    }

    // it("arc().innerRadius(0).outerRadius(r).startAngle(θ₀).endAngle(θ₁).padAngle(δ).cornerRadius(rᵧ) rounds and pads a circular sector")
    [Fact]
    public void arc_innerRadius_0_outerRadius_r_startAngle_theta0_endAngle_theta1_padAngle_delta_cornerRadius_rc_rounds_and_pads_a_circular_sector()
    {
        var a = D3.Arc().InnerRadius(0).OuterRadius(100).StartAngle(0).EndAngle(Math.PI / 2).PadAngle(0.1).CornerRadius(10);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M4.470273,-89.330939A10,10,0,0,1,16.064195,-98.701275A100,100,0,0,1,98.701275,-16.064195A10,10,0,0,1,89.330939,-4.470273L0,0Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).padAngle(δ).cornerRadius(rᵧ) rounds and pads an annular sector")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_padAngle_delta_cornerRadius_rc_rounds_and_pads_an_annular_sector()
    {
        var a = D3.Arc().InnerRadius(50).OuterRadius(100).StartAngle(0).EndAngle(Math.PI / 2).PadAngle(0.1).CornerRadius(10);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M5.587841,-88.639829A10,10,0,0,1,17.319823,-98.488698A100,100,0,0,1,98.488698,-17.319823A10,10,0,0,1,88.639829,-5.587841L57.939790,-5.587841A10,10,0,0,1,48.283158,-12.989867A50,50,0,0,0,12.989867,-48.283158A10,10,0,0,1,5.587841,-57.939790Z");
    }

    // it("arc().innerRadius(r₀).outerRadius(r₁).startAngle(θ₀).endAngle(θ₁).padAngle(δ).cornerRadius(rᵧ) rounds and pads a collapsed annular sector")
    [Fact]
    public void arc_innerRadius_r0_outerRadius_r1_startAngle_theta0_endAngle_theta1_padAngle_delta_cornerRadius_rc_rounds_and_pads_a_collapsed_annular_sector()
    {
        var a = D3.Arc().InnerRadius(10).OuterRadius(100).StartAngle(0).EndAngle(Math.PI / 2).PadAngle(0.2).CornerRadius(10);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M9.669396,-88.145811A10,10,0,0,1,21.849183,-97.583878A100,100,0,0,1,97.583878,-21.849183A10,10,0,0,1,88.145811,-9.669396L7.071068,-7.071068Z");
    }

    // it("arc() handles a very small arc with rounded corners")
    [Fact]
    public void arc_handles_a_very_small_arc_with_rounded_corners()
    {
        var a = D3.Arc().InnerRadius(15).OuterRadius(24).PadAngle(0).StartAngle(1.2 - 1e-8).EndAngle(1.2).CornerRadius(4);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M22.369,-8.697L13.981,-5.435Z");
    }

    // it("arc() edge case with endAngle close to tau")
    [Fact]
    public void arc_edge_case_with_endAngle_close_to_tau()
    {
        var a = D3.Arc().InnerRadius(55).OuterRadius(75).StartAngle(0).EndAngle(6.283179980513967);
        ShapeAssert.AssertPathEqual(a.Invoke(), "M0,-75A75,75,0,0,1,0,75A75,75,0,0,1,0,-75L0,-55A55,55,0,0,0,0,55A55,55,0,0,0,0,-55Z");
    }
}
