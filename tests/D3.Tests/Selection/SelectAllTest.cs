// Port of d3-selection/test/selectAll-test.js
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionSelectAllTest : SelectionJsdomTest
{
    // it("selectAll(…) returns an instanceof selection")
    [Fact]
    public void SelectAllReturnsAnInstanceofSelection()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        Assert.IsType<Selection>(D3.SelectAll([document]));
    }

    // it("selectAll(…) accepts an iterable")
    [Fact]
    public void SelectAllAcceptsAnIterable()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1>";
        Assert.Equal([document], D3.SelectAll(new HashSet<DomEventTarget?> { document }).Nodes());
    }

    // it("selectAll(string) selects all elements that match the selector string, in order")
    [Fact]
    public void SelectAllStringSelectsAllElementsThatMatchTheSelectorStringInOrder()
    {
        document.DocumentElement!.InnerHTML = "<h1 id='one'>foo</h1><h1 id='two'>bar</h1>";
        AssertSelection(D3.SelectAll("h1"), [[.. document.QuerySelectorAll("h1")]], [document.DocumentElement]);
    }

    // it("selectAll(nodeList) selects a NodeList of elements")
    [Fact]
    public void SelectAllNodeListSelectsANodeListOfElements()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1><h2>world</h2>";
        AssertSelection(D3.SelectAll(document.QuerySelectorAll("h1,h2")), [[.. document.QuerySelectorAll("h1,h2")]]);
    }

    // it("selectAll(array) selects an array of elements")
    [Fact]
    public void SelectAllArraySelectsAnArrayOfElements()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1><h2>world</h2>";
        var h1 = document.QuerySelector("h1");
        var h2 = document.QuerySelector("h2");
        AssertSelection(D3.SelectAll([h1, h2]), [[h1, h2]]);
    }

    // it("selectAll(array) can select an empty array")
    [Fact]
    public void SelectAllArrayCanSelectAnEmptyArray()
    {
        AssertSelection(D3.SelectAll(Array.Empty<DomEventTarget?>()), [[]]);
    }

    // it("selectAll(null) selects an empty array")
    [Fact]
    public void SelectAllNullSelectsAnEmptyArray()
    {
        AssertSelection(D3.SelectAll(), [[]]);
        AssertSelection(D3.SelectAll(null), [[]]);
        AssertSelection(D3.SelectAll((IEnumerable<DomEventTarget?>?)null), [[]]); // selectAll(undefined)
    }

    // it("selectAll(null) selects a new empty array each time")
    [Fact]
    public void SelectAllNullSelectsANewEmptyArrayEachTime()
    {
        var one = D3.SelectAll()._groups[0];
        var two = D3.SelectAll()._groups[0];
        Assert.False(ReferenceEquals(one, two));
        // JS one.push("one"): C# group arrays are fixed-length, so mutation cannot leak; the next group is still empty.
        Assert.Empty(D3.SelectAll()._groups[0]);
    }

    // it("selectAll(array) can select an array that contains null")
    [Fact]
    public void SelectAllArrayCanSelectAnArrayThatContainsNull()
    {
        document.DocumentElement!.InnerHTML = "<h1>hello</h1><h2>world</h2>";
        var h1 = document.QuerySelector("h1");
        AssertSelection(D3.SelectAll([null, h1, null]), [[null, h1, null]]);
    }

    // it("selectAll(array) can select an array that contains arbitrary objects")
    [Fact]
    public void SelectAllArrayCanSelectAnArrayThatContainsArbitraryObjects()
    {
        var @object = new DomEventTarget();
        AssertSelection(D3.SelectAll([@object]), [[@object]]);
    }
}
