// Tests of inline and computed styles (no JS counterpart: expected values follow CSSOM and jsdom/cssstyle).
namespace D3Net.Tests;

public class DomStyleTest
{
    private static DomDocument Doc() => DomDocument.CreateHtmlDocument();

    [Fact]
    public void SetPropertyUpdatesTheStyleAttribute()
    {
        var div = Doc().CreateElement("div");
        div.Style.SetProperty("color", "red");
        div.Style.SetProperty("opacity", "0.5", "important");
        Assert.Equal("color: red; opacity: 0.5 !important;", div.GetAttribute("style"));
        Assert.Equal("red", div.Style.GetPropertyValue("color"));
        Assert.Equal("important", div.Style.GetPropertyPriority("opacity"));
        Assert.Equal("", div.Style.GetPropertyPriority("color"));
        Assert.Equal(2, div.Style.Length);
        Assert.Equal("color", div.Style.Item(0));
    }

    [Fact]
    public void TheStyleAttributeUpdatesTheDeclaration()
    {
        var div = Doc().CreateElement("div");
        div.SetAttribute("style", "color: blue; font-size: 12px");
        Assert.Equal("blue", div.Style.GetPropertyValue("color"));
        Assert.Equal("12px", div.Style.GetPropertyValue("font-size"));
        Assert.Equal("12px", div.Style["fontSize"]);
    }

    [Fact]
    public void SetPropertyWithNullOrEmptyRemoves()
    {
        var div = Doc().CreateElement("div");
        div.Style.SetProperty("color", "red");
        div.Style.SetProperty("color", "");
        Assert.Equal("", div.Style.GetPropertyValue("color"));
        div.Style.SetProperty("color", "red");
        div.Style.SetProperty("color", null);
        Assert.Equal(0, div.Style.Length);
        div.Style.SetProperty("color", "red");
        Assert.Equal("red", div.Style.RemoveProperty("color"));
        Assert.Equal("", div.Style.RemoveProperty("color"));
    }

    [Fact]
    public void InvalidValuesAndPrioritiesAreIgnored()
    {
        var div = Doc().CreateElement("div");
        div.Style.SetProperty("font-size", "15px");
        div.Style.SetProperty("font-size", "10"); // a unitless length is invalid (jsdom/cssstyle)
        Assert.Equal("15px", div.Style.GetPropertyValue("font-size"));
        div.Style.SetProperty("font-size", "NaN");
        Assert.Equal("15px", div.Style.GetPropertyValue("font-size"));
        div.Style.SetProperty("color", "red", "bogus");
        Assert.Equal("", div.Style.GetPropertyValue("color"));
    }

    [Fact]
    public void CustomPropertiesKeepTheirCase()
    {
        var div = Doc().CreateElement("div");
        div.Style.SetProperty("--My-Var", "1");
        Assert.Equal("1", div.Style.GetPropertyValue("--My-Var"));
        Assert.Equal("", div.Style.GetPropertyValue("--my-var"));
    }

    [Fact]
    public void CssTextReplacesAllDeclarations()
    {
        var div = Doc().CreateElement("div");
        div.Style.SetProperty("color", "red");
        div.Style.CssText = "opacity: 1";
        Assert.Equal("", div.Style.GetPropertyValue("color"));
        Assert.Equal("opacity: 1;", div.Style.CssText);
    }

    [Fact]
    public void CamelCaseConversions()
    {
        Assert.Equal("font-size", DomCss.CamelToCss("fontSize"));
        Assert.Equal("fontSize", DomCss.CssToCamel("font-size"));
        Assert.Equal("-webkit-transform", DomCss.CamelToCss("WebkitTransform"));
    }

    [Fact]
    public void ComputedStylePrefersInlineThenResolverThenInheritedThenDefaults()
    {
        var doc = Doc();
        var parent = doc.Body!.AppendChild(doc.CreateElement("div"));
        var child = parent.AppendChild(doc.CreateElement("span"));
        var window = doc.DefaultView!;
        parent.Style.SetProperty("color", "rgb(1, 2, 3)");
        Assert.Equal("rgb(1, 2, 3)", window.GetComputedStyle(child).GetPropertyValue("color")); // inherited
        window.StyleResolver = new DomStyleResolver((e, p) => e == child && p == "color" ? "rgb(9, 9, 9)" : null);
        Assert.Equal("rgb(9, 9, 9)", window.GetComputedStyle(child).GetPropertyValue("color"));
        child.Style.SetProperty("color", "red");
        Assert.Equal("red", window.GetComputedStyle(child).GetPropertyValue("color"));
    }

    [Fact]
    public void ComputedStyleUsesSvgPresentationAttributes()
    {
        var doc = Doc();
        var svg = doc.Body!.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "svg"));
        var rect = svg.AppendChild(doc.CreateElementNS(DomNamespaces.Svg, "rect"));
        svg.SetAttribute("fill", "red");
        rect.SetAttribute("stroke", "blue");
        var style = doc.DefaultView!.GetComputedStyle(rect);
        Assert.Equal("blue", style.GetPropertyValue("stroke"));
        Assert.Equal("red", style.GetPropertyValue("fill")); // inherited from the svg's presentation attribute
    }

    [Fact]
    public void ComputedStyleIsReadOnly()
    {
        var doc = Doc();
        var style = doc.DefaultView!.GetComputedStyle(doc.Body!);
        Assert.ThrowsAny<Exception>(() => style.SetProperty("color", "red"));
    }

    [Fact]
    public void MinimalDefaultsResolveLikeJsdom()
    {
        var doc = Doc();
        doc.DefaultView!.ComputedStyleDefaults = DomCssDefaults.Minimal;
        var style = doc.DefaultView.GetComputedStyle(doc.Body!);
        Assert.Equal("visible", style.GetPropertyValue("visibility"));
    }
}
