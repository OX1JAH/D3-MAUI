// Tests of the JS-property bag (no JS counterpart: expected values follow the DOM standard and JS objects).
namespace D3Net.Tests;

public class DomPropertyTest
{
    private static DomDocument Doc() => DomDocument.CreateHtmlDocument();

    [Fact]
    public void DatumIsTheDataProperty()
    {
        var div = Doc().CreateElement("div");
        Assert.False(div.HasDatum);
        Assert.False(div.HasProperty("__data__"));
        div.Datum = 42;
        Assert.True(div.HasDatum);
        Assert.Equal(42, div.GetProperty("__data__"));
        div.SetProperty("__data__", "x");
        Assert.Equal("x", div.Datum);
        Assert.True(div.DeleteProperty("__data__"));
        Assert.False(div.HasDatum);
        Assert.Null(div.Datum);
    }

    [Fact]
    public void ExpandoPropertiesAreStoredPerNode()
    {
        var a = Doc().CreateElement("div");
        var b = Doc().CreateElement("div");
        a.SetProperty("foo", 1);
        Assert.Equal(1, a.GetProperty("foo"));
        Assert.Null(b.GetProperty("foo"));
        Assert.Equal(1, a.GetProperty<int>("foo"));
        Assert.Contains("foo", a.ExpandoPropertyNames);
        a.DeleteProperty("foo");
        Assert.False(a.HasProperty("foo"));
    }

    [Fact]
    public void DomPropertiesMapToMembers()
    {
        var doc = Doc();
        var div = doc.CreateElement("div");
        div.SetProperty("textContent", "hi");
        Assert.Equal("hi", div.TextContent);
        div.SetProperty("innerHTML", "<b>x</b>");
        Assert.Equal("<b>x</b>", div.GetProperty("innerHTML"));
        div.SetProperty("id", "q");
        Assert.Equal("q", div.GetAttribute("id"));
        Assert.Equal("DIV", div.GetProperty("tagName"));
        Assert.Equal(1, Convert.ToInt32(div.GetProperty("nodeType")));
    }

    [Fact]
    public void FormControlStateIsSeparateFromAttributes()
    {
        var input = Doc().CreateElement("input");
        input.SetAttribute("value", "a");
        Assert.Equal("a", input.GetProperty("value"));
        input.SetProperty("value", "b");
        Assert.Equal("b", input.GetProperty("value"));
        Assert.Equal("a", input.GetAttribute("value"));
        input.SetProperty("checked", true);
        Assert.Equal(true, input.GetProperty("checked"));
        Assert.Null(input.GetAttribute("checked"));
    }

    [Fact]
    public void EventHandlerPropertiesExistOnElementsAndWindows()
    {
        var doc = Doc();
        Assert.True(doc.Body!.HasProperty("onclick"));
        Assert.True(doc.DefaultView!.HasProperty("onmousemove"));
        Assert.False(doc.Body.HasProperty("ontouchstart"));
        doc.DefaultView.TouchEventsSupported = true;
        Assert.True(doc.Body.HasProperty("ontouchstart"));
    }

    [Fact]
    public void BareEventTargetsActLikePlainObjects()
    {
        var target = new DomEventTarget { Datum = "hello" };
        target.SetProperty("x", 1);
        Assert.Equal("hello", target.GetProperty("__data__"));
        Assert.Equal(1, target.GetProperty("x"));
    }
}
