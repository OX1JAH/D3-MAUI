// Port of d3-selection/test/selection/selectChildren-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionSelectChildrenTest : SelectionJsdomTest
{
    // it("select.selectChild(…) selects the first (matching) child")
    [Fact]
    public void SelectSelectChildSelectsTheFirstMatchingChild()
    {
        document.DocumentElement!.InnerHTML = "<h1><span>hello</span>, <span>world<span>!</span></span></h1>";
        var s = D3.Select(document).Select("h1");
        Assert.IsType<Selection>(s.SelectChild(_ => true));
        AssertSelection(s.SelectChild(_ => true), s.Select("*"));
        Assert.IsType<Selection>(s.SelectChild());
        Assert.IsType<Selection>(s.SelectChild("*"));
        AssertSelection(s.SelectChild("*"), s.Select("*"));
        AssertSelection(s.SelectChild(), s.Select("*"));
        AssertSelection(s.SelectChild("div"), s.Select("div"));
        Assert.Equal("hello", s.SelectChild("span").Text());
    }

    // it("selectAll.selectChild(…) selects the first (matching) child")
    [Fact]
    public void SelectAllSelectChildSelectsTheFirstMatchingChild()
    {
        document.DocumentElement!.InnerHTML = "<div><span>hello</span>, <span>world<span>!</span></span></div><div><span>hello2</span>, <span>world2<span>!2</span></span></div>";
        var s = D3.Select(document).SelectAll("div");
        Assert.IsType<Selection>(s.SelectChild(_ => true));
        AssertSelection(s.SelectChild(_ => true), s.Select("*"));
        Assert.IsType<Selection>(s.SelectChild());
        Assert.IsType<Selection>(s.SelectChild("*"));
        AssertSelection(s.SelectChild("*"), s.Select("*"));
        AssertSelection(s.SelectChild(), s.Select("*"));
        AssertSelection(s.SelectChild("div"), s.Select("div"));
        Assert.Equal("hello", s.SelectChild("span").Text());
    }

    // it("select.selectChildren(…) selects the matching children")
    [Fact]
    public void SelectSelectChildrenSelectsTheMatchingChildren()
    {
        document.DocumentElement!.InnerHTML = "<h1><span>hello</span>, <span>world<span>!</span></span></h1>";
        var s = D3.Select(document).Select("h1");
        Assert.IsType<Selection>(s.SelectChildren("*"));
        Assert.Equal("hello", s.SelectChildren("*").Text());
        Assert.Equal(2, s.SelectChildren().Size());
        Assert.Equal(2, s.SelectChildren("*").Size());
        AssertSelection(s.SelectChildren(), s.SelectChildren("*"));
        Assert.Equal(2, s.SelectChildren("span").Size());
        Assert.Equal(0, s.SelectChildren("div").Size());
    }

    // it("selectAll.selectChildren(…) selects the matching children")
    [Fact]
    public void SelectAllSelectChildrenSelectsTheMatchingChildren()
    {
        document.DocumentElement!.InnerHTML = "<div><span>hello</span>, <span>world<span>!</span></span></div><div><span>hello2</span>, <span>world2<span>!2</span></span></div>";
        var s = D3.Select(document).SelectAll("div");
        Assert.IsType<Selection>(s.SelectChildren("*"));
        Assert.Equal("hello", s.SelectChildren("*").Text());
        Assert.Equal(4, s.SelectChildren().Size());
        Assert.Equal(4, s.SelectChildren("*").Size());
        AssertSelection(s.SelectChildren(), s.SelectChildren("*"));
        Assert.Equal(4, s.SelectChildren("span").Size());
        Assert.Equal(0, s.SelectChildren("div").Size());
    }
}
