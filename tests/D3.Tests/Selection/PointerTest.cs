// Port of d3-selection/test/pointer-test.js
namespace D3Net.Tests;

public class SelectionPointerTest : SelectionJsdomTest
{
    // it("pointer(mousemove) returns an array of coordinates")
    [Fact]
    public void PointerMousemoveReturnsAnArrayOfCoordinates()
    {
        document.DocumentElement!.InnerHTML = "<div>";
        var target = document.QuerySelector("div")!;
        Assert.Equal([10.0, 20.0], D3.Pointer(Mousemove(10, 20)));
        Assert.Equal([10.0, 20.0], D3.Pointer(Mousemove(10, 20, target), target));
    }

    // it("pointer(touch, target) returns an array of coordinates")
    [Fact]
    public void PointerTouchTargetReturnsAnArrayOfCoordinates()
    {
        document.DocumentElement!.InnerHTML = "<div>";
        var target = document.QuerySelector("div")!;
        Assert.Equal([10.0, 20.0], D3.Pointer(Touch(10, 20), target));
    }

    // it("pointers(mousemove) returns an array of arrays of coordinates")
    [Fact]
    public void PointersMousemoveReturnsAnArrayOfArraysOfCoordinates()
    {
        document.DocumentElement!.InnerHTML = "<div>";
        var target = document.QuerySelector("div")!;
        Assert.Equal([[10.0, 20.0]], D3.Pointers(Mousemove(10, 20)));
        Assert.Equal([[10.0, 20.0]], D3.Pointers(Mousemove(10, 20, target)));
    }

    // it("pointers(touchmove) returns an array of arrays of coordinates")
    [Fact]
    public void PointersTouchmoveReturnsAnArrayOfArraysOfCoordinates()
    {
        document.DocumentElement!.InnerHTML = "<div>";
        var target = document.QuerySelector("div")!;
        Assert.Equal([[10.0, 20.0]], D3.Pointers(Touchmove(10, 20)));
        Assert.Equal([[10.0, 20.0]], D3.Pointers(Touchmove(10, 20, target)));
    }

    // it("pointers(touches) returns an array of arrays of coordinates")
    [Fact]
    public void PointersTouchesReturnsAnArrayOfArraysOfCoordinates()
    {
        document.DocumentElement!.InnerHTML = "<div>";
        Assert.Equal([[10.0, 20.0]], D3.Pointers(new[] { Touch(10, 20) }));
    }

    private DomMouseEvent Mousemove(double x, double y, DomEventTarget? target = null)
    {
        target ??= document.Body;
        return new DomMouseEvent("mousemove") { PageX = x, PageY = y, ClientX = x, ClientY = y, Target = target, CurrentTarget = target };
    }

    private DomTouchEvent Touchmove(double x, double y, DomEventTarget? target = null)
    {
        target ??= document.Body;
        return new DomTouchEvent("touchmove") { Target = target, CurrentTarget = target, Touches = new DomTouchList(Touch(x, y)) };
    }

    private static DomTouch Touch(double x, double y) => new() { PageX = x, PageY = y, ClientX = x, ClientY = y };
}
