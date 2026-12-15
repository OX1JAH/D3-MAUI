namespace D3Net.Tests;

/// <summary>Tests of the CSS selector engine (querySelector/querySelectorAll/matches/closest).</summary>
public class DomSelectorTest
{
    // Tree (built programmatically; the HTML parser is tested elsewhere):
    // body
    //   div#d1.a.b[data-x=Foo-bar][title="hello world"]
    //     p#p1.a > span#s1, span#s2.b
    //     p#p2 (empty)
    //     ul#u1 > li#l1 … li#l5
    //   div#d2[lang=en-US]
    //     input#i1[type=checkbox][checked], input#i2[type=checkbox][disabled], a#a1[href], a#a2, b#1a.x:y
    //   svg#svg1 (SVG) > foreignObject#fo1, linearGradient#lg1[viewBox], g#g1.c1 > rect#r1
    //   p#p3 (comment only)
    private static (DomDocument Doc, DomElement Body) Build()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var body = doc.Body!;
        DomElement H(string tag, string attrs, params DomNode[] kids) => Fill(doc.CreateElement(tag), attrs, kids);
        DomElement S(string tag, string attrs, params DomNode[] kids) => Fill(doc.CreateElementNS(DomNamespaces.Svg, tag), attrs, kids);

        body.AppendChild(H("div", "id=d1;class=a b;data-x=Foo-bar;title=hello world",
            H("p", "id=p1;class=a", H("span", "id=s1", doc.CreateTextNode("one")), H("span", "id=s2;class=b")),
            H("p", "id=p2"),
            H("ul", "id=u1", H("li", "id=l1"), H("li", "id=l2"), H("li", "id=l3"), H("li", "id=l4"), H("li", "id=l5"))));
        body.AppendChild(H("div", "id=d2;lang=en-US",
            H("input", "id=i1;type=checkbox;checked="),
            H("input", "id=i2;type=checkbox;disabled="),
            H("a", "id=a1;href=x"),
            H("a", "id=a2"),
            H("b", "id=1a;class=x:y")));
        body.AppendChild(S("svg", "id=svg1",
            S("foreignObject", "id=fo1"),
            S("linearGradient", "id=lg1;viewBox=0 0 1 1"),
            S("g", "id=g1;class=c1", S("rect", "id=r1"))));
        body.AppendChild(H("p", "id=p3", doc.CreateComment("only a comment")));
        return (doc, body);
    }

    private static DomElement Fill(DomElement e, string attrs, DomNode[] kids)
    {
        foreach (var pair in attrs.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            int eq = pair.IndexOf('=');
            e.SetAttribute(pair.Substring(0, eq), pair.Substring(eq + 1));
        }
        foreach (var k in kids) e.AppendChild(k);
        return e;
    }

    private static string Ids(IEnumerable<DomElement> elements) => string.Join(" ", elements.Select(e => e.Id));

    [Theory]
    [InlineData("span", "s1 s2")]
    [InlineData("div.a.b", "d1")]
    [InlineData(".a", "d1 p1")]
    [InlineData("#p1 > span", "s1 s2")]
    [InlineData("p span.b", "s2")]
    [InlineData("#s1 + span", "s2")]
    [InlineData("#s2 + span", "")]
    [InlineData("#p1 ~ ul", "u1")]
    [InlineData("#p1 ~ *", "p2 u1")]
    [InlineData("li:first-child", "l1")]
    [InlineData("li:last-child", "l5")]
    [InlineData("li:only-child", "")]
    [InlineData("rect:only-child", "r1")]
    [InlineData("li:nth-child(odd)", "l1 l3 l5")]
    [InlineData("li:nth-child(even)", "l2 l4")]
    [InlineData("li:nth-child(2n)", "l2 l4")]
    [InlineData("li:nth-child(-n+2)", "l1 l2")]
    [InlineData("li:nth-child( 2n + 1 )", "l1 l3 l5")]
    [InlineData("li:nth-child(2n- 1)", "l1 l3 l5")]
    [InlineData("li:nth-child(3)", "l3")]
    [InlineData("li:nth-child(+5)", "l5")]
    [InlineData("li:nth-child(n+4)", "l4 l5")]
    [InlineData("li:nth-last-child(2)", "l4")]
    [InlineData("#p1 span:first-of-type", "s1")]
    [InlineData("span:last-of-type", "s2")]
    [InlineData("p:nth-of-type(2)", "p2")]
    [InlineData("p:nth-of-type(1)", "p1 p3")]
    [InlineData("p:nth-last-of-type(1)", "p2 p3")]
    [InlineData("ul:only-of-type", "u1")]
    [InlineData("p:empty", "p2 p3")]
    [InlineData("#d1 > :not(p)", "u1")]
    [InlineData("#d1 > :not(p, ul)", "")]
    [InlineData(":is(#s1, #l2)", "s1 l2")]
    [InlineData(":where(ul) > li:nth-child(1)", "l1")]
    [InlineData("[data-x]", "d1")]
    [InlineData("[data-x=Foo-bar]", "d1")]
    [InlineData("[data-x='foo-bar']", "")]
    [InlineData("[data-x='foo-bar' i]", "d1")]
    [InlineData("[data-x=\"Foo-bar\" s]", "d1")]
    [InlineData("[data-x|=Foo]", "d1")]
    [InlineData("[data-x^=Foo]", "d1")]
    [InlineData("[data-x$=bar]", "d1")]
    [InlineData("[data-x*=o-b]", "d1")]
    [InlineData("[data-x^='']", "")]
    [InlineData("[title~=world]", "d1")]
    [InlineData("[title~='hello world']", "")]
    [InlineData("[DATA-X]", "d1")]
    [InlineData("[lang|=en]", "d2")]
    [InlineData("[lang|=EN i]", "d2")]
    [InlineData("input:checked", "i1")]
    [InlineData(":disabled", "i2")]
    [InlineData("input:enabled", "i1")]
    [InlineData("a:any-link", "a1")]
    [InlineData("a:link", "a1")]
    [InlineData("a:hover", "")]
    [InlineData("foreignObject", "fo1")]
    [InlineData("foreignobject", "")]
    [InlineData("FOREIGNOBJECT", "")]
    [InlineData("linearGradient", "lg1")]
    [InlineData("[viewBox]", "lg1")]
    [InlineData("[viewbox]", "")]
    [InlineData("svg g.c1 > rect", "r1")]
    [InlineData("DIV", "d1 d2")]
    [InlineData("SVG", "")]
    [InlineData("#\\31 a", "1a")]
    [InlineData(".x\\:y", "1a")]
    [InlineData("span, #s1, .b", "d1 s1 s2")]
    [InlineData("li:nth-child(2), li:nth-child(odd)", "l1 l2 l3 l5")]
    [InlineData("*:first-child > span:first-child", "s1")]
    [InlineData("body > *:nth-child(3)", "svg1")]
    public void QuerySelectorAllTable(string selector, string expectedIds)
    {
        var (doc, _) = Build();
        Assert.Equal(expectedIds, Ids(doc.QuerySelectorAll(selector)));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("div >")]
    [InlineData("> div")]
    [InlineData("div,")]
    [InlineData(",div")]
    [InlineData("[a")]
    [InlineData("[a=]")]
    [InlineData("[a=1]")]
    [InlineData("[a=b x]")]
    [InlineData("a::before")]
    [InlineData(":hover-foo")]
    [InlineData(":has(p)")]
    [InlineData("svg|rect")]
    [InlineData("*|rect")]
    [InlineData("#")]
    [InlineData(".")]
    [InlineData("#1a")]
    [InlineData("div[")]
    [InlineData(":nth-child(x)")]
    [InlineData(":nth-child(2n of p)")]
    [InlineData(":not(")]
    [InlineData(":not()")]
    [InlineData("a)")]
    [InlineData("!")]
    [InlineData("div > > p")]
    [InlineData("[a='b]")]
    public void InvalidSelectorsThrowSyntaxError(string selector)
    {
        var (doc, body) = Build();
        var e1 = Assert.Throws<DomException>(() => doc.QuerySelectorAll(selector));
        Assert.Equal("SyntaxError", e1.Name);
        var e2 = Assert.Throws<DomException>(() => body.Matches(selector));
        Assert.Equal("SyntaxError", e2.Name);
        var e3 = Assert.Throws<DomException>(() => doc.QuerySelector(selector));
        Assert.Equal("SyntaxError", e3.Name);
    }

    [Fact]
    public void QuerySelectorReturnsFirstInDocumentOrder()
    {
        var (doc, _) = Build();
        Assert.Equal("d1", doc.QuerySelector("li, div, span")!.Id);
        Assert.Equal("l1", doc.QuerySelector("li")!.Id);
        Assert.Null(doc.QuerySelector("table"));
    }

    [Fact]
    public void RootMatchesTheDocumentElement()
    {
        var (doc, body) = Build();
        Assert.Same(doc.DocumentElement, doc.QuerySelector(":root"));
        Assert.Same(doc.DocumentElement, doc.QuerySelector(":scope"));
        Assert.True(doc.DocumentElement!.Matches(":root"));
        Assert.False(body.Matches(":root"));
    }

    [Fact]
    public void DescendantCombinatorMayMatchAncestorsAboveTheRoot()
    {
        var (doc, _) = Build();
        var d1 = doc.GetElementById("d1")!;
        Assert.Equal("s1 s2", Ids(d1.QuerySelectorAll("body span")));
        Assert.Equal("s1 s2", Ids(d1.QuerySelectorAll("div span")));
        Assert.Equal("", Ids(d1.QuerySelectorAll("body")));
    }

    [Fact]
    public void ScopeIsTheContextElement()
    {
        var (doc, _) = Build();
        var d1 = doc.GetElementById("d1")!;
        Assert.Equal("p1 p2", Ids(d1.QuerySelectorAll(":scope > p")));
        Assert.Equal("", Ids(d1.QuerySelectorAll(":scope")));
        Assert.True(d1.Matches(":scope"));
        Assert.Equal("l1", d1.QuerySelector(":scope li")!.Id);
    }

    [Fact]
    public void MatchesTestsTheElement()
    {
        var (doc, _) = Build();
        var s2 = doc.GetElementById("s2")!;
        Assert.True(s2.Matches("span"));
        Assert.True(s2.Matches("div > p > span.b"));
        Assert.True(s2.Matches("h1, .b"));
        Assert.False(s2.Matches("div > span"));
        Assert.False(s2.Matches("ul span"));
    }

    [Fact]
    public void ClosestWalksInclusiveAncestors()
    {
        var (doc, _) = Build();
        var r1 = doc.GetElementById("r1")!;
        Assert.Same(r1, r1.Closest("rect"));
        Assert.Equal("g1", r1.Closest("g")!.Id);
        Assert.Equal("svg1", r1.Closest("svg")!.Id);
        Assert.Equal("body", r1.Closest("body")!.LocalName);
        Assert.Null(r1.Closest("div"));
        Assert.Same(r1, r1.Closest(":scope"));
    }

    [Fact]
    public void ResultsAreInDocumentOrderAcrossNesting()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var body = doc.Body!;
        DomElement Div(string id, params DomElement[] kids)
        {
            var e = doc.CreateElement("div");
            e.Id = id;
            foreach (var k in kids) e.AppendChild(k);
            return e;
        }
        body.AppendChild(Div("a", Div("b", Div("c")), Div("d")));
        body.AppendChild(Div("e"));
        Assert.Equal("a b c d e", Ids(doc.QuerySelectorAll("div")));
        Assert.Equal("b c d", Ids(doc.QuerySelectorAll("div div")));
        Assert.Equal("c", Ids(doc.QuerySelectorAll("div div div")));
        Assert.Equal("a b c d e", Ids(doc.QuerySelectorAll("#e, div div, div")));
    }

    [Fact]
    public void ClassMatchingUsesWhitespaceSeparatedTokens()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var e = doc.CreateElement("span");
        e.SetAttribute("class", "\tfoo\nbar  baz ");
        doc.Body!.AppendChild(e);
        Assert.True(e.Matches(".foo.bar.baz"));
        Assert.False(e.Matches(".fo"));
        Assert.False(e.Matches(".FOO"));
    }

    [Fact]
    public void CheckedFollowsTheCheckedProperty()
    {
        var (doc, _) = Build();
        var i2 = doc.GetElementById("i2")!;
        Assert.False(i2.Matches(":checked"));
        i2.SetProperty("checked", true);
        Assert.True(i2.Matches(":checked"));
        var i1 = doc.GetElementById("i1")!;
        i1.SetProperty("checked", false);
        Assert.Equal("i2", Ids(doc.QuerySelectorAll(":checked")));
    }

    [Fact]
    public void QueriesWorkOnDetachedTreesAndFragments()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var frag = doc.CreateDocumentFragment();
        var g = doc.CreateElementNS(DomNamespaces.Svg, "g");
        var circle = doc.CreateElementNS(DomNamespaces.Svg, "circle");
        g.AppendChild(circle);
        frag.AppendChild(g);
        Assert.Same(circle, frag.QuerySelector("g > circle"));
        Assert.Same(circle, g.QuerySelector("circle"));
        Assert.True(g.Matches(":first-child"));
        Assert.Empty(frag.QuerySelectorAll(":root"));
    }

    [Fact]
    public void ErrorMessageNamesTheSelector()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var ex = Assert.Throws<DomException>(() => doc.Body!.QuerySelectorAll("a::b"));
        Assert.Contains("'a::b' is not a valid selector", ex.Message);
        Assert.Contains("querySelectorAll", ex.Message);
    }
}
