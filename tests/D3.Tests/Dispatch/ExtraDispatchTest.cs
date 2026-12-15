// Extra tests for d3-dispatch (not in upstream). Expected values/messages from node d3@7.9.2 (d3-dispatch 3.0.1).
namespace D3Net.Tests;

public class ExtraDispatchTest
{
    // Replaces "{XXXX}" (hex code point) with the character, so the source stays ASCII.
    private static string U(string s) => System.Text.RegularExpressions.Regex.Replace(
        s, "\\{([0-9A-F]+)\\}", m => ((char)Convert.ToInt32(m.Groups[1].Value, 16)).ToString());

    // expected value from node d3@7.9.2
    [Theory]
    [InlineData("__proto__")]
    [InlineData("constructor")]
    [InlineData("hasOwnProperty")]
    [InlineData("toString")]
    [InlineData("valueOf")]
    [InlineData("isPrototypeOf")]
    [InlineData("propertyIsEnumerable")]
    [InlineData("toLocaleString")]
    [InlineData("__defineGetter__")]
    [InlineData("__lookupSetter__")]
    [InlineData("")]
    [InlineData("a.b")]
    [InlineData("a b")]
    [InlineData("a{A0}b")]
    [InlineData("a{FEFF}b")]
    public void Dispatch_IllegalTypes_ThrowWithJsMessage(string type)
    {
        type = U(type);
        var e = Assert.Throws<ArgumentException>(() => D3.Dispatch(type));
        Assert.Equal("illegal type: " + type, e.Message);
    }

    // expected value from node d3@7.9.2: U+0085 and U+200B are not JS whitespace; method names are legal.
    [Theory]
    [InlineData("a\u0085b")]
    [InlineData("a{200B}b")]
    [InlineData("on")]
    [InlineData("call")]
    [InlineData("apply")]
    [InlineData("copy")]
    [InlineData("_")]
    public void Dispatch_LegalTypes(string type)
    {
        type = U(type);
        Assert.IsType<Dispatch>(D3.Dispatch(type));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ErrorMessages_MatchJs()
    {
        Assert.Equal("illegal type: foo", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo", "foo")).Message);
        Assert.Equal("unknown type: bar", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").On("bar", () => { })).Message);
        Assert.Equal("unknown type: __proto__", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").On("__proto__")).Message);
        Assert.Equal("unknown type: constructor", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").On("constructor")).Message);
        Assert.Equal("invalid callback: 42", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").On("foo", 42)).Message);
        Assert.Equal("invalid callback: x", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").On("foo", "x")).Message);
        Assert.Equal("invalid callback: true", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").On("foo", true)).Message);
        Assert.Equal("invalid callback: 1,2", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").On("foo", new[] { 1, 2 })).Message);
        Assert.Equal("invalid callback: [object Object]", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").On("foo", new object())).Message);
        Assert.Equal("unknown type: bar", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").Call("bar")).Message);
        Assert.Equal("unknown type: bar", Assert.Throws<ArgumentException>(() => D3.Dispatch("foo").Apply("bar")).Message);
    }

    // expected value from node d3@7.9.2: typenames are trimmed and split on any run of JS whitespace;
    // a name may itself contain periods ("foo.a.b" has name "a.b").
    [Fact]
    public void On_ParsesTypenamesLikeJs()
    {
        DispatchCallback f = (_, _) => { };
        var d = D3.Dispatch("foo", "bar");
        Assert.Same(d, d.On(U("  foo.a{A0}{A0}bar.b{9}"), f));
        Assert.Same(f, d.On("bar.b"));
        Assert.Same(f, d.On("foo.a"));
        Assert.Same(d, d.On("foo.a.b", f));
        Assert.Same(f, d.On("foo.a.b"));
        Assert.Same(d, d.On("", f));
        Assert.Null(d.On(""));
        Assert.Null(d.On("foo bar.x"));
        Assert.Equal("unknown type: foo\u0085bar", Assert.Throws<ArgumentException>(() => d.On("foo\u0085bar", f)).Message);
        Assert.Same(d, d.On(U("foo{FEFF}bar"), f));
        Assert.Same(d, d.On(U("{FEFF}foo.z"), f));
    }

    // JS: callback == null (undefined) removes, like null.
    [Fact]
    public void On_ObjectNull_Removes()
    {
        DispatchCallback f = (_, _) => { };
        var d = D3.Dispatch("foo").On("foo", f);
        Assert.Same(d, d.On("foo", (object?)null));
        Assert.Null(d.On("foo"));
    }

    // Typed convenience: the same Action registered twice keeps one identity; Wrap returns it.
    [Fact]
    public void Wrap_IsStablePerDelegate()
    {
        int n = 0;
        Action a = () => ++n;
        var d = D3.Dispatch("foo").On("foo.x", a).On("foo.y", a);
        Assert.Same(Dispatch.Wrap(a), d.On("foo.x"));
        Assert.Same(d.On("foo.x"), d.On("foo.y"));
        d.Call("foo");
        Assert.Equal(2, n);
    }

    // Arbitrary delegates are called like JS functions: parameter i receives argument i, missing ones default.
    [Fact]
    public void ArbitraryDelegates_ReceiveArgumentsPositionally()
    {
        var seen = new List<string>();
        var d = D3.Dispatch("foo");
        d.On("foo.a", (Action<object?, object?>)((x, y) => seen.Add($"{x}|{y ?? "undefined"}")));
        d.On("foo.b", (Func<int, int>)(i => { seen.Add("b" + i); return i; }));
        d.Call("foo", null, 7);
        d.Call("foo", null, 1, 2, 3);
        Assert.Equal(new[] { "7|undefined", "b7", "1|2", "b1" }, seen);
    }

    // Each callback gets its own argument array (JS `arguments` are per-call).
    [Fact]
    public void Callbacks_ReceiveIndependentArgumentArrays()
    {
        var seen = new List<object?>();
        var d = D3.Dispatch("foo")
            .On("foo.a", (DispatchCallback)((_, args) => { seen.Add(args[0]); args[0] = "mutated"; }))
            .On("foo.b", (DispatchCallback)((_, args) => { seen.Add(args[0]); }));
        var input = new object?[] { "x" };
        d.Apply("foo", null, input);
        Assert.Equal(new object?[] { "x", "x" }, seen);
        Assert.Equal("x", input[0]);
    }

    // Exceptions thrown by a delegate wrapper propagate unwrapped.
    [Fact]
    public void WrappedDelegateExceptions_AreNotWrapped()
    {
        var d = D3.Dispatch("foo").On("foo", (Action<int>)(_ => throw new InvalidOperationException("boom")));
        Assert.Equal("boom", Assert.Throws<InvalidOperationException>(() => d.Call("foo", null, 1)).Message);
    }
}
