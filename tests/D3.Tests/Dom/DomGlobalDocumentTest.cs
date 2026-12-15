// Tests of the ambient global document (no JS counterpart).
namespace D3Net.Tests;

public class DomGlobalDocumentTest
{
    [Fact]
    public void UseGlobalScopesTheDocumentAndRestoresThePreviousOne()
    {
        var before = DomDocument.Global;
        var doc = DomDocument.CreateHtmlDocument();
        using (DomDocument.UseGlobal(doc))
        {
            Assert.Same(doc, DomDocument.Global);
            Assert.Same(doc, D3.Document);
            var inner = DomDocument.CreateHtmlDocument();
            using (DomDocument.UseGlobal(inner)) Assert.Same(inner, D3.Document);
            Assert.Same(doc, D3.Document);
        }
        Assert.Same(before, DomDocument.Global);
    }

    [Fact]
    public async Task TheScopeFlowsIntoAsyncContinuationsButNotToOtherFlows()
    {
        var doc = DomDocument.CreateHtmlDocument();
        using (DomDocument.UseGlobal(doc))
        {
            await Task.Yield();
            Assert.Same(doc, DomDocument.Global);
            var other = await Task.Run(() => DomDocument.Global);
            Assert.Same(doc, other); // Task.Run captures the execution context
        }
        var outside = await Task.Run(() => DomDocument.Global);
        Assert.NotSame(doc, outside);
    }

    [Fact]
    public void ParseHtmlBuildsADocument()
    {
        var doc = DomDocument.ParseHtml("<!DOCTYPE html><title>T</title><p id=a>x</p>");
        Assert.Equal("T", doc.Title);
        Assert.Equal("x", doc.GetElementById("a")!.TextContent);
        Assert.NotNull(doc.Doctype);
    }

    [Fact]
    public void TheWindowOfADocument()
    {
        var doc = DomDocument.CreateHtmlDocument();
        var window = doc.DefaultView!;
        Assert.Same(doc, window.Document);
        Assert.Same(window, DomWindow.Of(doc.Body!));
        Assert.Same(window, DomWindow.Of(doc));
        Assert.Same(window, DomWindow.Of(window));
    }
}
