// Extra tests (no JS counterpart): the C# overloads of the value methods (append…on). Expected values derived from
// source (d3-selection 3.0.1; jsdom is not installed in d3-main to run them against node d3@7.9.2).

namespace D3Net.Tests;

public class SelectionExtraOverloadTest : SelectionJsdomTest
{
    private static object? Upper(object? d) => d?.ToString()?.ToUpperInvariant();

    private static object? Indexed(object? d, int i) => d + "-" + i;

    private static object? Full(DomEventTarget node, object? d, int i, IReadOnlyList<DomEventTarget?> nodes) => d + "/" + nodes.Count;

    // expected value derived from source
    [Fact]
    public void NullConstant_RemovesOrClears()
    {
        document.DocumentElement!.InnerHTML = "<p id='a' class='c' style='color: red;' foo='1'>t</p>";
        var p = document.QuerySelector("p")!;
        var s = D3.Select(p).Property("bar", 1).Datum("d");
        s.Attr("foo", null).Style("color", null).Classed("c", null).Property("bar", null).Datum(null);
        Assert.False(p.HasAttribute("foo"));
        Assert.Equal("", p.Style.GetPropertyValue("color"));
        Assert.False(p.ClassList.Contains("c"));
        Assert.False(p.HasProperty("bar"));
        Assert.False(p.HasDatum);
        s.Text(null);
        Assert.Equal("", p.TextContent);
        D3.Select(p).Html("<b>x</b>").Html(null);
        Assert.Equal("", p.InnerHTML);
        s.Insert("i", null);
        Assert.Equal("i", ((DomElement)p.LastChild!).LocalName);
    }

    // expected value derived from source
    [Fact]
    public void MethodGroups_BindToTheMatchingDelegateOverloads()
    {
        document.DocumentElement!.InnerHTML = "<p></p><p></p>";
        var s = D3.SelectAll("p").Data(new[] { "a", "b" });
        s.Attr("x", Upper).Attr("y", Indexed).Attr("z", Full).Text(Upper).Style("font-family", Indexed).Property("q", Full);
        var p = s.Nodes().Cast<DomElement>().ToArray();
        Assert.Equal("B", p[1].GetAttribute("x"));
        Assert.Equal("b-1", p[1].GetAttribute("y"));
        Assert.Equal("b/2", p[1].GetAttribute("z"));
        Assert.Equal("B", p[1].TextContent);
        Assert.Equal("b-1", p[1].Style.GetPropertyValue("font-family"));
        Assert.Equal("b/2", p[1].GetProperty("q"));
        s.Datum(Upper);
        Assert.Equal(new object?[] { "A", "B" }, s.Data());
    }

    // expected value derived from source
    [Fact]
    public void ExplicitlyTypedStringLambda_Works()
    {
        document.DocumentElement!.InnerHTML = "<p></p><p></p>";
        var s = D3.SelectAll("p").Data(new[] { "a", "b" });
        s.Attr("x", (string d) => d + "!").Text((string d, int i) => d + i).Classed("on", (string d) => d == "b");
        var p = s.Nodes().Cast<DomElement>().ToArray();
        Assert.Equal("a!", p[0].GetAttribute("x"));
        Assert.Equal("b1", p[1].TextContent);
        Assert.True(p[1].ClassList.Contains("on"));
        Assert.False(p[0].ClassList.Contains("on"));
    }

    private sealed record Item(string Name, double Value);

    // expected value derived from source
    [Fact]
    public void TypedDatumLambdas_BindToTheTypedOverloadsOrTheDelegatePath()
    {
        var s = D3.Select(document.Body).SelectAll("p").Data(new[] { new Item("a", 1), new Item("b", 2) }).Enter().Append("p");
        s.Attr("title", (Item d) => d.Name)
            .Attr("data-i", (Item d, int i) => d.Name + i)
            .Style("width", (Item d) => d.Value * 10 + "px")
            .Classed("big", (Item d) => d.Value > 1)
            .Property("foo", (Item d) => d.Value)
            .Text((Item d) => d.Name.ToUpperInvariant());
        var nodes = s.Nodes().Cast<DomElement>().ToArray();
        Assert.Equal("a", nodes[0].GetAttribute("title"));
        Assert.Equal("b1", nodes[1].GetAttribute("data-i"));
        Assert.Equal("20px", nodes[1].Style.GetPropertyValue("width"));
        Assert.False(nodes[0].ClassList.Contains("big"));
        Assert.True(nodes[1].ClassList.Contains("big"));
        Assert.Equal(2.0, nodes[1].GetProperty("foo"));
        Assert.Equal("B", nodes[1].TextContent);
        s.Html((Item d) => "<b>" + d.Name + "</b>");
        Assert.Equal("<b>a</b>", nodes[0].InnerHTML);
        s.Datum((Item d) => d.Value);
        Assert.Equal(new object?[] { 1.0, 2.0 }, s.Data());
    }

    // expected value derived from source
    [Fact]
    public void SelectionFnVariablesAndDelegatesAsObject_AreTreatedAsFunctions()
    {
        document.DocumentElement!.InnerHTML = "<p></p><p></p>";
        var s = D3.SelectAll("p");
        SelectionFn<object?> fn = (node, d, i, nodes) => "v" + i;
        object boxed = fn;
        s.Attr("a", fn).Attr("b", boxed).Style("color", fn).Property("p", fn).Text(fn);
        var p = s.Nodes().Cast<DomElement>().ToArray();
        Assert.Equal("v1", p[1].GetAttribute("a"));
        Assert.Equal("v1", p[1].GetAttribute("b"));
        Assert.Equal("v1", p[1].GetProperty("p"));
        Assert.Equal("v1", p[1].TextContent);
        s.Classed("x", (SelectionFn<object?>)((node, d, i, nodes) => i == 1));
        Assert.True(p[1].ClassList.Contains("x"));
        Assert.False(p[0].ClassList.Contains("x"));
        s.Html(fn);
        Assert.Equal("v0", p[0].InnerHTML);
        s.Datum(fn);
        Assert.Equal(new object?[] { "v0", "v1" }, s.Data());
    }

    // expected value derived from source
    [Fact]
    public void TypedEventListener_ReceivesTypedEventAndDatum()
    {
        var s = D3.Select(document.Body).Datum(new Item("x", 3));
        double got = 0;
        s.On("click", (DomCustomEvent e, Item d) => got = d.Value);
        s.Dispatch("click");
        Assert.Equal(3, got);
    }
}
