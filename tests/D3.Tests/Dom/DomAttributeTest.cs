// Tests of attributes, namespaces and classList (no JS counterpart: expected values follow the DOM standard).
namespace D3Net.Tests;

public class DomAttributeTest
{
    private static DomDocument Doc() => DomDocument.CreateHtmlDocument();

    [Fact]
    public void HtmlAttributeNamesAreLowercased()
    {
        var div = Doc().CreateElement("div");
        div.SetAttribute("DATA-Foo", "1");
        Assert.Equal("1", div.GetAttribute("data-foo"));
        Assert.Equal("1", div.GetAttribute("DATA-FOO"));
        Assert.True(div.HasAttribute("data-foo"));
        Assert.Equal("data-foo", div.Attributes[0].Name);
    }

    [Fact]
    public void SvgAttributeNamesKeepTheirCase()
    {
        var svg = Doc().CreateElementNS(DomNamespaces.Svg, "svg");
        svg.SetAttribute("viewBox", "0 0 10 10");
        Assert.Equal("0 0 10 10", svg.GetAttribute("viewBox"));
        Assert.Null(svg.GetAttribute("viewbox"));
    }

    [Fact]
    public void MissingAttributesAreNull()
    {
        var div = Doc().CreateElement("div");
        Assert.Null(div.GetAttribute("nope"));
        div.RemoveAttribute("nope");
        Assert.False(div.HasAttribute("nope"));
    }

    [Fact]
    public void InvalidAttributeNamesThrowInvalidCharacterError()
    {
        var div = Doc().CreateElement("div");
        var ex = Assert.Throws<DomException>(() => div.SetAttribute("a b", "1"));
        Assert.Equal("InvalidCharacterError", ex.Name);
    }

    [Fact]
    public void NamespacedAttributesAreDistinctFromUnnamespacedOnes()
    {
        var use = Doc().CreateElementNS(DomNamespaces.Svg, "use");
        use.SetAttributeNS(DomNamespaces.Xlink, "xlink:href", "#a");
        use.SetAttribute("href", "#b");
        Assert.Equal("#a", use.GetAttributeNS(DomNamespaces.Xlink, "href"));
        Assert.Equal("#b", use.GetAttributeNS(null, "href"));
        Assert.Equal("#a", use.GetAttribute("xlink:href"));
        use.RemoveAttributeNS(DomNamespaces.Xlink, "href");
        Assert.Null(use.GetAttributeNS(DomNamespaces.Xlink, "href"));
        Assert.Equal("#b", use.GetAttribute("href"));
    }

    [Fact]
    public void XmlnsPrefixRequiresTheXmlnsNamespace()
    {
        var g = Doc().CreateElementNS(DomNamespaces.Svg, "g");
        var ex = Assert.Throws<DomException>(() => g.SetAttributeNS(DomNamespaces.Svg, "xmlns:x", "y"));
        Assert.Equal("NamespaceError", ex.Name);
        g.SetAttributeNS(DomNamespaces.Xmlns, "xmlns:xlink", DomNamespaces.Xlink);
        Assert.Equal(DomNamespaces.Xlink, g.GetAttribute("xmlns:xlink"));
    }

    [Fact]
    public void ToggleAttributeAddsAndRemoves()
    {
        var input = Doc().CreateElement("input");
        Assert.True(input.ToggleAttribute("disabled"));
        Assert.Equal("", input.GetAttribute("disabled"));
        Assert.False(input.ToggleAttribute("disabled"));
        Assert.True(input.ToggleAttribute("disabled", true));
        Assert.True(input.ToggleAttribute("disabled", true));
    }

    [Fact]
    public void IdAndClassNameReflectAttributes()
    {
        var div = Doc().CreateElement("div");
        div.Id = "x";
        div.ClassName = "a b";
        Assert.Equal("x", div.GetAttribute("id"));
        Assert.Equal("a b", div.GetAttribute("class"));
    }

    [Fact]
    public void ClassListAddRemoveToggleContains()
    {
        var div = Doc().CreateElement("div");
        var list = div.ClassList;
        list.Add("a", "b");
        list.Add("a");
        Assert.Equal("a b", div.GetAttribute("class"));
        Assert.True(list.Contains("b"));
        Assert.True(list.Toggle("c"));
        Assert.False(list.Toggle("a"));
        Assert.Equal("b c", div.ClassName);
        Assert.Equal(2, list.Length);
        Assert.Equal("c", list.Item(1));
        Assert.Null(list.Item(2));
    }

    [Fact]
    public void ClassListIsLiveAndDeduplicates()
    {
        var div = Doc().CreateElement("div");
        var list = div.ClassList;
        div.SetAttribute("class", "  x  y x ");
        Assert.Equal(2, list.Length);
        Assert.True(list.Contains("y"));
        list.Remove("z");
        Assert.Equal("x y", div.GetAttribute("class"));
    }

    [Fact]
    public void ClassListRemovingTheLastClassLeavesAnEmptyAttribute()
    {
        var div = Doc().CreateElement("div");
        div.ClassList.Add("a");
        div.ClassList.Remove("a");
        Assert.Equal("", div.GetAttribute("class"));
        var span = Doc().CreateElement("span");
        span.ClassList.Remove("a");
        Assert.Null(span.GetAttribute("class"));
    }

    [Fact]
    public void ClassListRejectsEmptyAndWhitespaceTokens()
    {
        var list = Doc().CreateElement("div").ClassList;
        Assert.Equal("SyntaxError", Assert.Throws<DomException>(() => list.Add("")).Name);
        Assert.Equal("InvalidCharacterError", Assert.Throws<DomException>(() => list.Add("a b")).Name);
    }

    [Fact]
    public void ClassListWorksOnSvgElements()
    {
        var g = Doc().CreateElementNS(DomNamespaces.Svg, "g");
        g.ClassList.Add("axis");
        Assert.Equal("axis", g.GetAttribute("class"));
        Assert.Equal(1, g.ClassList.Length);
    }
}
