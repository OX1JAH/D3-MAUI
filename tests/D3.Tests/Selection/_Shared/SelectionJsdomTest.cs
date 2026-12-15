// Port of d3-selection/test/setup.js (plus the jsdom global document the tests run against)
namespace D3Net.Tests;

/// <summary>
/// Base class for tests that, like d3's vitest + jsdom setup, need a global <c>document</c>: every test method gets
/// a fresh HTML document (<c>&lt;html&gt;&lt;head&gt;&lt;/head&gt;&lt;body&gt;&lt;/body&gt;&lt;/html&gt;</c>, i.e. setup.js's
/// <c>document.documentElement.innerHTML = ""</c>) installed as <see cref="D3.Document"/> for the test's async flow,
/// so tests run in parallel without sharing a document. Reusable by later modules (transition, drag, zoom, brush, axis).
/// </summary>
public abstract class SelectionJsdomTest : IDisposable
{
    private readonly IDisposable _scope;

    /// <summary>Creates the test document and makes it the ambient global document.</summary>
    protected SelectionJsdomTest()
    {
        document = SelectionJsdom.CreateDocument();
        _scope = DomDocument.UseGlobal(document);
    }

    /// <summary>The test's global document (JS <c>document</c>).</summary>
    protected DomDocument document { get; }

    /// <summary>Restores the previous global document.</summary>
    public void Dispose()
    {
        _scope.Dispose();
        GC.SuppressFinalize(this);
    }
}

/// <summary>jsdom-like document helpers for tests that do not derive from <see cref="SelectionJsdomTest"/>.</summary>
public static class SelectionJsdom
{
    /// <summary>A new HTML document with an empty head and body, like jsdom's after setup.js.</summary>
    public static DomDocument CreateDocument(string html = "")
    {
        var document = DomDocument.CreateHtmlDocument();
        document.DocumentElement!.InnerHTML = html;
        return document;
    }

    /// <summary>Runs <paramref name="action"/> with a fresh document (from <paramref name="html"/>) as the global document.</summary>
    public static void Run(string html, Action<DomDocument> action)
    {
        var document = CreateDocument(html);
        using (DomDocument.UseGlobal(document)) action(document);
    }
}
