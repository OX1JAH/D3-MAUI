// Port of d3-selection/test/selection/remove-test.js

namespace D3Net.Tests;

public class SelectionRemoveTest : SelectionJsdomTest
{
    // it("selection.remove() removes selected elements from their parent")
    [Fact]
    public void Remove_RemovesSelectedElementsFromTheirParent()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([two, one]);
        Assert.Same(s, s.Remove());
        Assert.Null(one.ParentNode);
        Assert.Null(two.ParentNode);
    }

    // it("selection.remove() skips elements that have already been detached")
    [Fact]
    public void Remove_SkipsElementsThatHaveAlreadyBeenDetached()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([two, one]);
        one.ParentNode!.RemoveChild(one);
        Assert.Same(s, s.Remove());
        Assert.Null(one.ParentNode);
        Assert.Null(two.ParentNode);
    }

    // it("selection.remove() skips missing elements")
    [Fact]
    public void Remove_SkipsMissingElements()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([null, one]);
        Assert.Same(s, s.Remove());
        Assert.Null(one.ParentNode);
        Assert.Same(document.Body, two.ParentNode);
    }

    // it("selectChildren().remove() removes all children")
    [Fact]
    public void SelectChildrenRemove_RemovesAllChildren()
    {
        document.DocumentElement!.InnerHTML = "<div><span>0</span><span>1</span><span>2</span><span>3</span><span>4</span><span>5</span><span>6</span><span>7</span><span>8</span><span>9</span></div>";
        var p = document.QuerySelector("div");
        var selection = D3.Select(p).SelectChildren();
        Assert.Equal(10, selection.Size());
        Assert.Same(selection, selection.Remove());
        Assert.Equal(0, D3.Select(p).SelectChildren().Size());
    }
}
