// Port of d3-dispatch/test/dispatch-test.js
namespace D3Net.Tests;

public class DispatchTest
{
    private sealed record Call(object? This, object?[] Arguments);

    // it("dispatch(type…) returns a dispatch object with the specified types")
    [Fact]
    public void Dispatch_ReturnsADispatchObjectWithTheSpecifiedTypes()
    {
        var d = D3.Dispatch("foo", "bar");
        Assert.IsType<Dispatch>(d);
    }

    // it("dispatch(type…) does not throw an error if a specified type name collides with a dispatch method")
    [Fact]
    public void Dispatch_DoesNotThrowIfATypeNameCollidesWithADispatchMethod()
    {
        var d = D3.Dispatch("on");
        Assert.IsType<Dispatch>(d);
    }

    // it("dispatch(type…) throws an error if a specified type name is illegal")
    [Fact]
    public void Dispatch_ThrowsIfATypeNameIsIllegal()
    {
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("__proto__"); });
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("hasOwnProperty"); });
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch(""); });
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo.bar"); });
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo bar"); });
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo\tbar"); });
    }

    // it("dispatch(type…) throws an error if a specified type name is a duplicate")
    [Fact]
    public void Dispatch_ThrowsIfATypeNameIsADuplicate()
    {
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo", "foo"); });
    }

    // it("dispatch(type).call(type, object, arguments…) invokes callbacks of the specified type")
    [Fact]
    public void Call_InvokesCallbacksOfTheSpecifiedType()
    {
        int foo = 0;
        int bar = 0;
        var d = D3.Dispatch("foo", "bar").On("foo", (DispatchCallback)((_, _) => { ++foo; })).On("bar", (DispatchCallback)((_, _) => { ++bar; }));
        d.Call("foo");
        Assert.Equal(1, foo);
        Assert.Equal(0, bar);
        d.Call("foo");
        d.Call("bar");
        Assert.Equal(2, foo);
        Assert.Equal(1, bar);
    }

    // it("dispatch(type).call(type, object, arguments…) invokes callbacks with specified arguments and context")
    [Fact]
    public void Call_InvokesCallbacksWithSpecifiedArgumentsAndContext()
    {
        var results = new List<Call>();
        var foo = new object();
        var bar = new object();
        var d = D3.Dispatch("foo").On("foo", (DispatchCallback)((that, args) => { results.Add(new Call(that, args.ToArray())); }));
        d.Call("foo", foo, bar);
        Assert.Single(results);
        Assert.Same(foo, results[0].This);
        Assert.Equal(new object?[] { bar }, results[0].Arguments);
        d.Call("foo", bar, foo, 42, "baz");
        Assert.Equal(2, results.Count);
        Assert.Same(foo, results[0].This);
        Assert.Equal(new object?[] { bar }, results[0].Arguments);
        Assert.Same(bar, results[1].This);
        Assert.Equal(new object?[] { foo, 42, "baz" }, results[1].Arguments);
    }

    // it("dispatch(type).call(type, object, arguments…) invokes callbacks in the order they were added")
    [Fact]
    public void Call_InvokesCallbacksInTheOrderTheyWereAdded()
    {
        var results = new List<string>();
        var d = D3.Dispatch("foo");
        d.On("foo.a", () => { results.Add("A"); });
        d.On("foo.b", () => { results.Add("B"); });
        d.Call("foo");
        d.On("foo.c", () => { results.Add("C"); });
        d.On("foo.a", () => { results.Add("A"); }); // move to end
        d.Call("foo");
        Assert.Equal(new[] { "A", "B", "B", "C", "A" }, results);
    }

    // it("dispatch(type).call(type, object, arguments…) returns undefined")
    [Fact]
    public void Call_ReturnsUndefined()
    {
        // C#: Call returns void, which is the typed equivalent of always returning undefined.
        var d = D3.Dispatch("foo");
        Assert.Equal(typeof(void), typeof(Dispatch).GetMethod(nameof(Dispatch.Call))!.ReturnType);
        d.Call("foo");
    }

    // it("dispatch(type).apply(type, object, arguments) invokes callbacks of the specified type")
    [Fact]
    public void Apply_InvokesCallbacksOfTheSpecifiedType()
    {
        int foo = 0;
        int bar = 0;
        var d = D3.Dispatch("foo", "bar").On("foo", (DispatchCallback)((_, _) => { ++foo; })).On("bar", (DispatchCallback)((_, _) => { ++bar; }));
        d.Apply("foo");
        Assert.Equal(1, foo);
        Assert.Equal(0, bar);
        d.Apply("foo");
        d.Apply("bar");
        Assert.Equal(2, foo);
        Assert.Equal(1, bar);
    }

    // it("dispatch(type).apply(type, object, arguments) invokes callbacks with specified arguments and context")
    [Fact]
    public void Apply_InvokesCallbacksWithSpecifiedArgumentsAndContext()
    {
        var results = new List<Call>();
        var foo = new object();
        var bar = new object();
        var d = D3.Dispatch("foo").On("foo", (DispatchCallback)((that, args) => { results.Add(new Call(that, args.ToArray())); }));
        d.Apply("foo", foo, new object?[] { bar });
        Assert.Single(results);
        Assert.Same(foo, results[0].This);
        Assert.Equal(new object?[] { bar }, results[0].Arguments);
        d.Apply("foo", bar, new object?[] { foo, 42, "baz" });
        Assert.Equal(2, results.Count);
        Assert.Same(foo, results[0].This);
        Assert.Equal(new object?[] { bar }, results[0].Arguments);
        Assert.Same(bar, results[1].This);
        Assert.Equal(new object?[] { foo, 42, "baz" }, results[1].Arguments);
    }

    // it("dispatch(type).apply(type, object, arguments) invokes callbacks in the order they were added")
    [Fact]
    public void Apply_InvokesCallbacksInTheOrderTheyWereAdded()
    {
        var results = new List<string>();
        var d = D3.Dispatch("foo");
        d.On("foo.a", () => { results.Add("A"); });
        d.On("foo.b", () => { results.Add("B"); });
        d.Apply("foo");
        d.On("foo.c", () => { results.Add("C"); });
        d.On("foo.a", () => { results.Add("A"); }); // move to end
        d.Apply("foo");
        Assert.Equal(new[] { "A", "B", "B", "C", "A" }, results);
    }

    // it("dispatch(type).apply(type, object, arguments) returns undefined")
    [Fact]
    public void Apply_ReturnsUndefined()
    {
        // C#: Apply returns void, which is the typed equivalent of always returning undefined.
        var d = D3.Dispatch("foo");
        Assert.Equal(typeof(void), typeof(Dispatch).GetMethod(nameof(Dispatch.Apply))!.ReturnType);
        d.Apply("foo");
    }

    // it("dispatch(type).on(type, f) returns the dispatch object")
    [Fact]
    public void On_ReturnsTheDispatchObject()
    {
        var d = D3.Dispatch("foo");
        Assert.Same(d, d.On("foo", (DispatchCallback)((_, _) => { })));
    }

    // it("dispatch(type).on(type, f) replaces an existing callback, if present")
    [Fact]
    public void On_ReplacesAnExistingCallbackIfPresent()
    {
        int foo = 0;
        int bar = 0;
        var d = D3.Dispatch("foo", "bar");
        d.On("foo", () => { ++foo; });
        d.Call("foo");
        Assert.Equal(1, foo);
        Assert.Equal(0, bar);
        d.On("foo", () => { ++bar; });
        d.Call("foo");
        Assert.Equal(1, foo);
        Assert.Equal(1, bar);
    }

    // it("dispatch(type).on(type, f) replacing an existing callback with itself has no effect")
    [Fact]
    public void On_ReplacingAnExistingCallbackWithItselfHasNoEffect()
    {
        int foo = 0;
        DispatchCallback FOO = (_, _) => { ++foo; };
        var d = D3.Dispatch("foo").On("foo", FOO);
        d.Call("foo");
        Assert.Equal(1, foo);
        d.On("foo", FOO).On("foo", FOO).On("foo", FOO);
        d.Call("foo");
        Assert.Equal(2, foo);
    }

    // it("dispatch(type).on(type., …) is equivalent to dispatch(type).on(type, …)")
    [Fact]
    public void On_TypeDotIsEquivalentToType()
    {
        var d = D3.Dispatch("foo");
        int foos = 0;
        int bars = 0;
        DispatchCallback foo = (_, _) => { ++foos; };
        DispatchCallback bar = (_, _) => { ++bars; };
        Assert.Same(d, d.On("foo.", foo));
        Assert.Same(foo, d.On("foo."));
        Assert.Same(foo, d.On("foo"));
        Assert.Same(d, d.On("foo.", bar));
        Assert.Same(bar, d.On("foo."));
        Assert.Same(bar, d.On("foo"));
        d.Call("foo"); // returns undefined (void)
        Assert.Equal(0, foos);
        Assert.Equal(1, bars);
        Assert.Same(d, d.On(".", null));
        Assert.Null(d.On("foo"));
        d.Call("foo"); // returns undefined (void)
        Assert.Equal(0, foos);
        Assert.Equal(1, bars);
    }

    // it("dispatch(type).on(type, null) removes an existing callback, if present")
    [Fact]
    public void OnNull_RemovesAnExistingCallbackIfPresent()
    {
        int foo = 0;
        var d = D3.Dispatch("foo", "bar");
        d.On("foo", () => { ++foo; });
        d.Call("foo");
        Assert.Equal(1, foo);
        d.On("foo", null);
        d.Call("foo");
        Assert.Equal(1, foo);
    }

    // it("dispatch(type).on(type, null) does not remove a shared callback")
    [Fact]
    public void OnNull_DoesNotRemoveASharedCallback()
    {
        int a = 0;
        DispatchCallback A = (_, _) => { ++a; };
        var d = D3.Dispatch("foo", "bar").On("foo", A).On("bar", A);
        d.Call("foo");
        d.Call("bar");
        Assert.Equal(2, a);
        d.On("foo", null);
        d.Call("bar");
        Assert.Equal(3, a);
    }

    // it("dispatch(type).on(type, null) removing a missing callback has no effect")
    [Fact]
    public void OnNull_RemovingAMissingCallbackHasNoEffect()
    {
        int a = 0;
        var d = D3.Dispatch("foo");
        void A() { ++a; }
        d.On("foo.a", null).On("foo", A).On("foo", null).On("foo", null);
        d.Call("foo");
        Assert.Equal(0, a);
    }

    // it("dispatch(type).on(type, null) during a callback does not invoke the old callback")
    [Fact]
    public void OnNull_DuringACallbackDoesNotInvokeTheOldCallback()
    {
        int a = 0;
        int b = 0;
        int c = 0;
        Dispatch d = null!;
        DispatchCallback A = (_, _) => { ++a; d.On("foo.B", null); }; // remove B
        DispatchCallback B = (_, _) => { ++b; };
        d = D3.Dispatch("foo").On("foo.A", A).On("foo.B", B);
        d.Call("foo");
        Assert.Equal(1, a);
        Assert.Equal(0, b);
        Assert.Equal(0, c);
    }

    // it("dispatch(type).on(type, f) during a callback does not invoke the old or the new callback")
    [Fact]
    public void On_DuringACallbackDoesNotInvokeTheOldOrTheNewCallback()
    {
        int a = 0;
        int b = 0;
        int c = 0;
        Dispatch d = null!;
        DispatchCallback C = (_, _) => { ++c; };
        DispatchCallback A = (_, _) => { ++a; d.On("foo.B", C); }; // replace B with C
        DispatchCallback B = (_, _) => { ++b; };
        d = D3.Dispatch("foo").On("foo.A", A).On("foo.B", B);
        d.Call("foo");
        Assert.Equal(1, a);
        Assert.Equal(0, b);
        Assert.Equal(0, c);
    }

    // it("dispatch(type).on(type, f) during a callback does not invoke the new callback")
    [Fact]
    public void On_DuringACallbackDoesNotInvokeTheNewCallback()
    {
        int a = 0;
        int b = 0;
        Dispatch d = null!;
        DispatchCallback B = (_, _) => { ++b; };
        DispatchCallback A = (_, _) => { ++a; d.On("foo.B", B); }; // add B
        d = D3.Dispatch("foo").On("foo.A", A);
        d.Call("foo");
        Assert.Equal(1, a);
        Assert.Equal(0, b);
    }

    // it("dispatch(type).on(type, f) coerces type to a string")
    [Fact]
    public void On_CoercesTypeToAString()
    {
        // JS: dispatch(null, undefined).on(null, f).on(undefined, g). C# has a single null, which is coerced to
        // "null" like JS null; JS undefined coerces to the string "undefined", which is passed literally here.
        DispatchCallback f = (_, _) => { };
        DispatchCallback g = (_, _) => { };
        var d = D3.Dispatch(null, "undefined").On(null, f).On("undefined", g);
        Assert.Same(f, d.On(null));
        Assert.Same(f, d.On("null"));
        Assert.Same(g, d.On("undefined"));
    }

    // it("dispatch(\"foo\", \"bar\").on(\"foo bar\", f) adds a callback for both types")
    [Fact]
    public void On_FooBar_AddsACallbackForBothTypes()
    {
        int foos = 0;
        DispatchCallback foo = (_, _) => { ++foos; };
        var d = D3.Dispatch("foo", "bar").On("foo bar", foo);
        Assert.Same(foo, d.On("foo"));
        Assert.Same(foo, d.On("bar"));
        d.Call("foo");
        Assert.Equal(1, foos);
        d.Call("bar");
        Assert.Equal(2, foos);
    }

    // it("dispatch(\"foo\").on(\"foo.one foo.two\", f) adds a callback for both typenames")
    [Fact]
    public void On_FooOneFooTwo_AddsACallbackForBothTypenames()
    {
        int foos = 0;
        DispatchCallback foo = (_, _) => { ++foos; };
        var d = D3.Dispatch("foo").On("foo.one foo.two", foo);
        Assert.Same(foo, d.On("foo.one"));
        Assert.Same(foo, d.On("foo.two"));
        d.Call("foo");
        Assert.Equal(2, foos);
    }

    // it("dispatch(\"foo\", \"bar\").on(\"foo bar\") returns the callback for either type")
    [Fact]
    public void On_FooBar_ReturnsTheCallbackForEitherType()
    {
        DispatchCallback foo = (_, _) => { };
        var d = D3.Dispatch("foo", "bar");
        d.On("foo", foo);
        Assert.Same(foo, d.On("foo bar"));
        Assert.Same(foo, d.On("bar foo"));
        d.On("foo", null).On("bar", foo);
        Assert.Same(foo, d.On("foo bar"));
        Assert.Same(foo, d.On("bar foo"));
    }

    // it("dispatch(\"foo\").on(\"foo.one foo.two\") returns the callback for either typename")
    [Fact]
    public void On_FooOneFooTwo_ReturnsTheCallbackForEitherTypename()
    {
        DispatchCallback foo = (_, _) => { };
        var d = D3.Dispatch("foo");
        d.On("foo.one", foo);
        Assert.Same(foo, d.On("foo.one foo.two"));
        Assert.Same(foo, d.On("foo.two foo.one"));
        Assert.Same(foo, d.On("foo foo.one"));
        Assert.Same(foo, d.On("foo.one foo"));
        d.On("foo.one", null).On("foo.two", foo);
        Assert.Same(foo, d.On("foo.one foo.two"));
        Assert.Same(foo, d.On("foo.two foo.one"));
        Assert.Same(foo, d.On("foo foo.two"));
        Assert.Same(foo, d.On("foo.two foo"));
    }

    // it("dispatch(\"foo\").on(\".one .two\", null) removes the callback for either typename")
    [Fact]
    public void On_OneTwoNull_RemovesTheCallbackForEitherTypename()
    {
        DispatchCallback foo = (_, _) => { };
        var d = D3.Dispatch("foo");
        d.On("foo.one", foo);
        d.On("foo.two", foo);
        d.On("foo.one foo.two", null);
        Assert.Null(d.On("foo.one"));
        Assert.Null(d.On("foo.two"));
    }

    // it("dispatch(type).on(type, f) throws an error if f is not a function")
    [Fact]
    public void On_ThrowsIfFIsNotAFunction()
    {
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo").On("foo", 42); });
    }

    // it("dispatch(…).on(type, f) throws an error if the type is unknown")
    [Fact]
    public void On_SetThrowsIfTheTypeIsUnknown()
    {
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo").On("bar", () => { }); });
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo").On("__proto__", () => { }); });
    }

    // it("dispatch(…).on(type) throws an error if the type is unknown")
    [Fact]
    public void On_GetThrowsIfTheTypeIsUnknown()
    {
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo").On("bar"); });
        Assert.ThrowsAny<Exception>(() => { D3.Dispatch("foo").On("__proto__"); });
    }

    // it("dispatch(type).on(type) returns the expected callback")
    [Fact]
    public void On_ReturnsTheExpectedCallback()
    {
        var d = D3.Dispatch("foo");
        DispatchCallback A = (_, _) => { };
        DispatchCallback B = (_, _) => { };
        DispatchCallback C = (_, _) => { };
        d.On("foo.a", A).On("foo.b", B).On("foo", C);
        Assert.Same(A, d.On("foo.a"));
        Assert.Same(B, d.On("foo.b"));
        Assert.Same(C, d.On("foo"));
    }

    // it("dispatch(type).on(.name) returns undefined when retrieving a callback")
    [Fact]
    public void On_DotName_ReturnsUndefinedWhenRetrievingACallback()
    {
        var d = D3.Dispatch("foo").On("foo.a", (DispatchCallback)((_, _) => { }));
        Assert.Null(d.On(".a"));
    }

    // it("dispatch(type).on(.name, null) removes all callbacks with the specified name")
    [Fact]
    public void On_DotNameNull_RemovesAllCallbacksWithTheSpecifiedName()
    {
        object a = new(), b = new(), c = new();
        var those = new List<object>();
        var d = D3.Dispatch("foo", "bar");
        void A() { those.Add(a); }
        void B() { those.Add(b); }
        void C() { those.Add(c); }
        d.On("foo.a", A).On("bar.a", B).On("foo", C).On(".a", null);
        d.Call("foo");
        d.Call("bar");
        Assert.Equal(new[] { c }, those);
    }

    // it("dispatch(type).on(.name, f) has no effect")
    [Fact]
    public void On_DotNameF_HasNoEffect()
    {
        object a = new(), b = new();
        var those = new List<object>();
        var d = D3.Dispatch("foo", "bar");
        void A() { those.Add(a); }
        void B() { those.Add(b); }
        d.On(".a", A).On("foo.a", B).On("bar", B);
        d.Call("foo");
        d.Call("bar");
        Assert.Equal(new[] { b, b }, those);
        Assert.Null(d.On(".a"));
    }

    // it("dispatch(type…).copy() returns an isolated copy")
    [Fact]
    public void Copy_ReturnsAnIsolatedCopy()
    {
        DispatchCallback foo = (_, _) => { };
        DispatchCallback bar = (_, _) => { };
        var d0 = D3.Dispatch("foo", "bar").On("foo", foo).On("bar", bar);
        var d1 = d0.Copy();
        Assert.Same(foo, d1.On("foo"));
        Assert.Same(bar, d1.On("bar"));

        // Changes to d1 don’t affect d0.
        Assert.Same(d1, d1.On("bar", null));
        Assert.Null(d1.On("bar"));
        Assert.Same(bar, d0.On("bar"));

        // Changes to d0 don’t affect d1.
        Assert.Same(d0, d0.On("foo", null));
        Assert.Null(d0.On("foo"));
        Assert.Same(foo, d1.On("foo"));
    }
}
