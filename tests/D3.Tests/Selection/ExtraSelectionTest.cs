// Extra tests for the d3-selection port (no JS source file): data join, sort/order, on/dispatch, html/text/clone.
// jsdom is not installed in d3-main/node_modules, so DOM-dependent expected values are derived from the d3-selection
// source; pure-JS values (string conversion, comparator order) were checked with node and are marked so.
using static D3Net.Tests.SelectionAsserts;

namespace D3Net.Tests;

public class SelectionExtraTest : SelectionJsdomTest
{
    private sealed record Item(string Name, int Value);

    private static string Ids(DomElement parent) =>
        string.Join(",", parent.Children.Select(c => c.Id));

    // ---- data join ---------------------------------------------------------------------------------------------

    [Fact]
    public void DataKeyedJoinKeepsNodeIdentityAndRebindsData()
    {
        document.DocumentElement!.InnerHTML = "<p id='a'></p><p id='b'></p><p id='c'></p>";
        var p = D3.Select(document.Body).SelectAll("p").Data(["a", "b", "c"]);
        var a = document.QuerySelector("#a")!;
        var c = document.QuerySelector("#c")!;
        var update = D3.Select(document.Body).SelectAll("p").Data(["c", "x", "a"], (object? d) => d);
        // expected value derived from d3-selection source (jsdom not installed)
        AssertSelection(update, [[c, null, a]], [document.Body],
            enter: [[null, EnterNode(document.Body!, "x", a), null]],
            exit: [[null, document.QuerySelector("#b"), null]]);
        Assert.Equal(["c", "a"], update.Data());
        Assert.Equal(3, p.Size());
    }

    [Fact]
    public void DataKeyOfANodeWithoutDatumIsTheStringUndefined()
    {
        document.DocumentElement!.InnerHTML = "<p id='one'></p>";
        var one = document.QuerySelector("#one")!;
        // JS: key(undefined) + "" === "undefined", which matches the datum "undefined".
        var update = D3.Select(document.Body).SelectAll("p").Data(["undefined"], (object? d) => d);
        // expected value derived from d3-selection source (jsdom not installed)
        AssertSelection(update, [[one]], [document.Body], enter: [[null]], exit: [[null]]);
        Assert.Equal("undefined", one.Datum);
    }

    [Fact]
    public void DataKeysAreComparedAsStrings()
    {
        document.DocumentElement!.InnerHTML = "<p id='one'></p><p id='two'></p>";
        D3.Select(document.Body).SelectAll("p").Data(new object?[] { 1, "2" });
        // 1 + "" === "1" and "2" + "" === 2 + "": numbers and strings with the same text join.
        var update = D3.Select(document.Body).SelectAll("p").Data(new object?[] { "1", 2 }, (object? d) => d);
        // expected value derived from d3-selection source (jsdom not installed)
        AssertSelection(update, [[document.QuerySelector("#one"), document.QuerySelector("#two")]], [document.Body],
            enter: [[null, null]], exit: [[null, null]]);
        Assert.Equal(new object?[] { "1", 2 }, update.Data());
    }

    [Fact]
    public void DataWithDuplicateKeysEntersTheDuplicatesAndExitsDuplicateNodes()
    {
        document.DocumentElement!.InnerHTML = "<p>a</p><p>a</p>";
        var p = D3.Select(document.Body).SelectAll("p").Datum((n, d, i, g) => ((DomNode)n).TextContent);
        var update = p.Data(["a", "a"], (object? d) => d);
        var nodes = document.Body!.Children;
        // expected value derived from d3-selection source (jsdom not installed)
        AssertSelection(update, [[nodes[0], null]], [document.Body],
            enter: [[null, EnterNode(document.Body!, "a")]],
            exit: [[null, nodes[1]]]);
    }

    [Fact]
    public void DataStringIsSplitIntoCharacters()
    {
        // JS: Array.from("abc") → ["a", "b", "c"]
        var p = D3.Select(document.Body).SelectAll("p").Data("abc").Enter().Append("p").Text(d => d);
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal(["a", "b", "c"], p.Data());
        Assert.Equal("<p>a</p><p>b</p><p>c</p>", document.Body!.InnerHTML);
    }

    [Fact]
    public void DataTypedValuesAndTypedKey()
    {
        Item[] items = [new("a", 1), new("b", 2), new("c", 3)];
        D3.Select(document.Body).SelectAll("p").Data(items, (Item d) => d.Name).Join("p").Attr("id", (Item d) => d.Name).Text((Item d) => d.Value);
        Assert.Equal("<p id=\"a\">1</p><p id=\"b\">2</p><p id=\"c\">3</p>", document.Body!.InnerHTML);

        Item[] next = [new("c", 30), new("a", 10), new("d", 40)];
        var a = document.QuerySelector("#a");
        var c = document.QuerySelector("#c");
        var joined = D3.Select(document.Body).SelectAll("p").Data(next, (Item d) => d.Name)
            .Join("p", update => update.Attr("class", "update")).Attr("id", (Item d) => d.Name).Text((Item d) => d.Value);
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("<p id=\"c\" class=\"update\">30</p><p id=\"a\" class=\"update\">10</p><p id=\"d\">40</p>", document.Body!.InnerHTML);
        Assert.Same(c, joined.Nodes()[0]);
        Assert.Same(a, joined.Nodes()[1]);
        Assert.Equal(next, joined.Data().Cast<Item>());
    }

    [Fact]
    public void DataTypedParentDatumFunction()
    {
        int[][] matrix = [[1, 2], [3, 4, 5]];
        var rows = D3.Select(document.Body).SelectAll("div").Data(matrix).Join("div");
        var cells = rows.SelectAll("span").Data((int[] row) => row).Join("span").Text((int d, int i) => d * 10 + i);
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("<div><span>10</span><span>21</span></div><div><span>30</span><span>41</span><span>52</span></div>", document.Body!.InnerHTML);
        Assert.Equal(2, cells.Groups.Count);
        Assert.Same(rows.Nodes()[1], cells.Parents[1]);
    }

    [Fact]
    public void JoinWithExitCallbackKeepsExitingNodesAndPassesThem()
    {
        document.DocumentElement!.InnerHTML = "<p>1</p><p>2</p><p>3</p>";
        Selection? exited = null;
        var p = D3.Select(document.Body).SelectAll("p").Data([1]).Join("p", null, exit => exited = exit);
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal(1, p.Size());
        Assert.Equal(2, exited!.Size());
        Assert.Equal(3, document.Body!.Children.Count);
        exited.Remove();
        Assert.Equal("<p>1</p>", document.Body.InnerHTML);
    }

    [Fact]
    public void JoinInSvgCreatesSvgElements()
    {
        var svg = D3.Select(document.Body).Append("svg");
        var circles = svg.SelectAll("circle").Data([1, 2]).Join("circle").Attr("r", d => d);
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.All(circles.Nodes(), n => Assert.Equal(DomNamespaces.Svg, ((DomElement)n).NamespaceURI));
        Assert.Equal("<svg><circle r=\"1\"></circle><circle r=\"2\"></circle></svg>", document.Body!.InnerHTML);
    }

    [Fact]
    public void EnterAppendWithoutUpdateNodesAppendsAtTheEnd()
    {
        document.DocumentElement!.InnerHTML = "<hr>";
        D3.Select(document.Body).SelectAll("p").Data(["a", "b"]).Enter().Append("p").Text(d => d);
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("<hr><p>a</p><p>b</p>", document.Body!.InnerHTML);
    }

    // ---- sort / order ------------------------------------------------------------------------------------------

    [Fact]
    public void SortIsStable()
    {
        var p = D3.Select(document.Body).SelectAll("p")
            .Data(new Item[] { new("b", 1), new("a", 2), new("b", 3), new("a", 4) })
            .Join("p").Text((Item d) => d.Value);
        p.Sort((Item x, Item y) => string.CompareOrdinal(x.Name, y.Name));
        // expected value from node d3@7.9.2 (the same comparator with Array.prototype.sort: 2,4,1,3)
        Assert.Equal("<p>2</p><p>4</p><p>1</p><p>3</p>", document.Body!.InnerHTML);
    }

    [Fact]
    public void SortDefaultComparesStringsAsStringsAndOthersAsNumbers()
    {
        var s = D3.Select(document.Body).SelectAll("p").Data(["10", "9", "x"]).Join("p").Text(d => d);
        Assert.Equal(new object?[] { "10", "9", "x" }, s.Sort().Data());
        // expected value from node d3@7.9.2 (["10","9","x"].sort(ascending) → 10,9,x)
        Assert.Equal("<p>10</p><p>9</p><p>x</p>", document.Body!.InnerHTML);

        var t = D3.Select(document.Body).SelectAll("p").Data(new object?[] { 10, 9, "10" }).Text(d => d);
        // expected value from node d3@7.9.2 ([10,9,"10"].sort(ascending) → 9,10,10)
        Assert.Equal(new object?[] { 9, 10, "10" }, t.Sort().Data());
    }

    [Fact]
    public void SortTypedComparatorPutsMissingNodesLast()
    {
        document.DocumentElement!.InnerHTML = "<p id='a'></p><p id='b'></p><p id='c'></p>";
        DomElement a = document.QuerySelector("#a")!, b = document.QuerySelector("#b")!, c = document.QuerySelector("#c")!;
        D3.SelectAll([a, b, c]).Data([3.0, 1.0, 2.0]);
        var sorted = D3.SelectAll([null, a, null, b, c]).Sort((double x, double y) => x - y);
        // expected value derived from d3-selection source (jsdom not installed)
        AssertSelection(sorted, [[b, c, a, null, null]], [null]);
        Assert.Equal("b,c,a", Ids(document.Body!));
    }

    [Fact]
    public void OrderAfterKeyedJoinMovesNodesToDataOrder()
    {
        document.DocumentElement!.InnerHTML = "<p id='a'></p><p id='b'></p><p id='c'></p>";
        var update = D3.Select(document.Body).SelectAll("p").Data(["c", "a", "b"], (n, d, i, g) => Js.Truthy(d) ? d : ((DomElement)n!).Id);
        Assert.Equal("a,b,c", Ids(document.Body!));
        Assert.Same(update, update.Order());
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("c,a,b", Ids(document.Body!));
    }

    [Fact]
    public void RaiseAndLowerMoveElements()
    {
        document.DocumentElement!.InnerHTML = "<p id='a'></p><p id='b'></p><p id='c'></p>";
        D3.Select("#a").Raise();
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("b,c,a", Ids(document.Body!));
        D3.Select("#c").Lower();
        Assert.Equal("c,b,a", Ids(document.Body!));
    }

    // ---- on / dispatch -----------------------------------------------------------------------------------------

    [Fact]
    public void OnListenerReceivesNodeEventAndCurrentDatum()
    {
        document.DocumentElement!.InnerHTML = "<p id='a'></p><p id='b'></p>";
        var calls = new List<object?[]>();
        var p = D3.Select(document.Body).SelectAll("p").Data(["x", "y"]).On("foo", (n, e, d) => calls.Add([n, e.Type, d]));
        p.Datum("z").Dispatch("foo");
        // expected value derived from d3-selection source (jsdom not installed): the datum is read at dispatch time
        Assert.True(DeepEqual(new object?[][]
        {
            [document.QuerySelector("#a"), "foo", "z"],
            [document.QuerySelector("#b"), "foo", "z"],
        }, calls));
    }

    [Fact]
    public void OnNamesAllowSeveralListenersAndDotNameRemovesThem()
    {
        var log = new List<string>();
        var s = D3.Select(document.Body)
            .On("click.a", () => log.Add("a"))
            .On("click.b", () => log.Add("b"))
            .On("click", () => log.Add("plain"))
            .On("mouseover.a", () => log.Add("over-a"));
        s.Dispatch("click").Dispatch("mouseover");
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal(["a", "b", "plain", "over-a"], log);

        log.Clear();
        s.On(".a", null); // removes click.a and mouseover.a
        s.Dispatch("click").Dispatch("mouseover");
        Assert.Equal(["b", "plain"], log);
        Assert.Null(s.On("click.a"));
        Assert.NotNull(s.On("click.b"));
    }

    [Fact]
    public void OnReplacingAListenerKeepsItsPositionAndReturnsTheOriginalDelegate()
    {
        var log = new List<string>();
        Action first = () => log.Add("first");
        Action second = () => log.Add("second");
        Action replaced = () => log.Add("replaced");
        var s = D3.Select(document.Body).On("click.one", first).On("click.two", second).On("click.one", replaced);
        Assert.Same(replaced, s.On("click.one"));
        s.Dispatch("click");
        // expected value derived from d3-selection source (jsdom not installed): the replacement listener is removed and
        // re-added to the DOM, so it now runs after "two"
        Assert.Equal(["second", "replaced"], log);
    }

    [Fact]
    public void OnTypedEventAndDatum()
    {
        string? seen = null;
        object? detail = null;
        D3.Select(document.Body).Datum("hello")
            .On<DomCustomEvent, string>("ping", (e, d) => { seen = d; detail = e.Detail; })
            .Dispatch("ping", new DomCustomEventInit { Detail = 42 });
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("hello", seen);
        Assert.Equal(42, detail);
    }

    [Fact]
    public void OnCaptureListenerRunsBeforeBubblingListener()
    {
        document.DocumentElement!.InnerHTML = "<div><p></p></div>";
        var log = new List<string>();
        D3.Select("div").On("foo.bubble", () => log.Add("div bubble")).On("foo.capture", () => log.Add("div capture"), true);
        D3.Select("p").On("foo", () => log.Add("p"));
        D3.Select("p").Dispatch("foo", new DomCustomEventInit { Bubbles = true });
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal(["div capture", "p", "div bubble"], log);
    }

    [Fact]
    public void OnOnceListenerRunsOnce()
    {
        int count = 0;
        var s = D3.Select(document.Body).On("foo", () => count++, new DomEventListenerOptions { Once = true });
        s.Dispatch("foo").Dispatch("foo");
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal(1, count);
    }

    [Fact]
    public void DispatchParamsFunctionReceivesDatumAndIndex()
    {
        document.DocumentElement!.InnerHTML = "<p></p><p></p>";
        var details = new List<object?>();
        D3.SelectAll("p").Data(["a", "b"]).On("foo", e => details.Add(((DomCustomEvent)e).Detail))
            .Dispatch("foo", (d, i) => new DomCustomEventInit { Detail = Js.ToJsString(d) + i });
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal(new object?[] { "a0", "b1" }, details);
    }

    [Fact]
    public void DispatchedEventDoesNotBubbleByDefault()
    {
        document.DocumentElement!.InnerHTML = "<div><p></p></div>";
        int count = 0;
        D3.Select("div").On("foo", () => count++);
        D3.Select("p").Dispatch("foo");
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal(0, count);
    }

    // ---- html / text / clone -----------------------------------------------------------------------------------

    [Fact]
    public void TextConvertsValuesLikeJsString()
    {
        var p = D3.Select(document.Body).Append("p");
        // expected value from node d3@7.9.2 (String(3.5), String(1e21), String(0.1 + 0.2), String(true))
        Assert.Equal("3.5", p.Text(3.5).Text());
        Assert.Equal("1e+21", p.Text(1e21).Text());
        Assert.Equal("0.30000000000000004", p.Text(0.1 + 0.2).Text());
        Assert.Equal("true", p.Text(true).Text());
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("", p.Text(null).Text());
    }

    [Fact]
    public void TextReplacesChildrenAndEscapesMarkup()
    {
        document.DocumentElement!.InnerHTML = "<p><b>old</b></p>";
        var p = D3.Select("p").Text("<i>&</i>");
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("<i>&</i>", p.Text());
        Assert.Equal("&lt;i&gt;&amp;&lt;/i&gt;", p.Html());
        Assert.Single(p.Node<DomElement>()!.ChildNodes);
    }

    [Fact]
    public void HtmlRoundTrips()
    {
        var p = D3.Select(document.Body).Append("div").Html("<b class=\"x\">bold</b> &amp; <i>it</i>");
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("<b class=\"x\">bold</b> &amp; <i>it</i>", p.Html());
        Assert.Equal("bold & it", p.Text());
        Assert.Equal(1, p.SelectAll("b").Size());
        Assert.Equal("", p.Html(null).Html());
    }

    [Fact]
    public void HtmlFunctionReceivesDatum()
    {
        var divs = D3.Select(document.Body).SelectAll("div").Data([1, 2]).Join("div").Html(d => "<span>" + Js.ToJsString(d) + "</span>");
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("<div><span>1</span></div><div><span>2</span></div>", document.Body!.InnerHTML);
        Assert.Equal(2, divs.SelectAll("span").Size());
    }

    [Fact]
    public void CloneShallowInsertsAfterOriginalWithData()
    {
        document.DocumentElement!.InnerHTML = "<p id='a' class='c'><b>x</b></p><hr>";
        var original = D3.Select("p").Datum("d");
        var clone = original.Clone();
        var node = clone.Node<DomElement>()!;
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("<p id=\"a\" class=\"c\"><b>x</b></p><p id=\"a\" class=\"c\"></p><hr>", document.Body!.InnerHTML);
        Assert.Same(original.Node<DomElement>()!.NextSibling, node);
        Assert.Equal("d", node.Datum);
    }

    [Fact]
    public void CloneDeepCopiesDescendants()
    {
        document.DocumentElement!.InnerHTML = "<p><b>x</b></p>";
        var clone = D3.Select("p").Clone(true);
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Equal("<p><b>x</b></p><p><b>x</b></p>", document.Body!.InnerHTML);
        Assert.NotSame(D3.Select("p").Node(), clone.Node());
        Assert.Same(document.Body.LastChild, clone.Node());
    }

    [Fact]
    public void CloneOfADetachedElementStaysDetached()
    {
        var detached = D3.Create("div");
        var clone = detached.Clone(true);
        // expected value derived from d3-selection source (jsdom not installed)
        Assert.Null(clone.Node<DomElement>()!.ParentNode);
        Assert.NotSame(detached.Node(), clone.Node());
    }
}
