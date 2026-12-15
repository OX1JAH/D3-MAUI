// Port of d3-transition/test/active-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionActiveTest : TransitionJsdomTest
{
    // it("active(node) returns null if the specified node has no active transition with the null name")
    [Fact]
    public void ActiveNodeReturnsNullIfTheSpecifiedNodeHasNoActiveTransitionWithTheNullName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);

        // No transitions pending.
        Assert.Null(D3.Active(root));

        // Two transitions created.
        s.Transition().Delay(50).Duration(50);
        s.Transition("foo").Duration(50);
        Assert.Null(D3.Active(root));

        // One transition scheduled; one active with a different name.
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(D3.Active(root));
            resolve();
        }));

        // No transitions remaining after the transition ends.
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(D3.Active(root));
            resolve();
        }, 100));
    });

    // it("active(node, null) returns null if the specified node has no active transition with the null name")
    [Fact]
    public void ActiveNodeNullReturnsNullIfTheSpecifiedNodeHasNoActiveTransitionWithTheNullName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);

        // No transitions pending.
        Assert.Null(D3.Active(root, null));

        // Two transitions created.
        s.Transition().Delay(50).Duration(50);
        s.Transition("foo").Duration(50);
        Assert.Null(D3.Active(root, null));

        // One transition scheduled; one active with a different name.
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(D3.Active(root, null));
            resolve();
        }));

        // No transitions remaining after the transition ends.
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(D3.Active(root, null));
            resolve();
        }, 100));
    });

    // it("active(node, undefined) returns null if the specified node has no active transition with the null name")
    // (C# has no undefined: the name is omitted through the object overload with a null value.)
    [Fact]
    public void ActiveNodeUndefinedReturnsNullIfTheSpecifiedNodeHasNoActiveTransitionWithTheNullName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);

        // No transitions pending.
        Assert.Null(D3.Active(root, (object?)null));

        // Two transitions created.
        s.Transition().Delay(50).Duration(50);
        s.Transition("foo").Duration(50);
        Assert.Null(D3.Active(root, (object?)null));

        // One transition scheduled; one active with a different name.
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(D3.Active(root, (object?)null));
            resolve();
        }));

        // No transitions remaining after the transition ends.
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(D3.Active(root, (object?)null));
            resolve();
        }, 100));
    });

    // it("active(node, name) returns null if the specified node has no active transition with the specified name")
    [Fact]
    public void ActiveNodeNameReturnsNullIfTheSpecifiedNodeHasNoActiveTransitionWithTheSpecifiedName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);

        // No transitions pending.
        Assert.Null(D3.Active(root, "foo"));

        // Two transitions created.
        s.Transition("foo").Delay(50).Duration(50);
        s.Transition().Duration(50);
        Assert.Null(D3.Active(root, null));

        // One transition scheduled; one active with a different name.
        Assert.Null(D3.Active(root, "foo"));

        // One transition scheduled.
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(D3.Active(root, "foo"));
            resolve();
        }));

        // No transitions remaining after the transition ends.
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(D3.Active(root, "foo"));
            resolve();
        }, 100));
    });

    // it("active(node) returns the active transition on the specified node with the null name")
    [Fact]
    public void ActiveNodeReturnsTheActiveTransitionOnTheSpecifiedNodeWithTheNullName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        Transition t = null!;

        void check()
        {
            var a = D3.Active(root)!;
            TransitionAsserts.AssertNodes([root], a._groups.Single());
            Assert.Single(a._groups);
            Assert.Equal([null], a._parents);
            Assert.Null(a._name);
            Assert.Equal(t._id, a._id);
        }

        Action<double> tweened()
        {
            check();
            return t =>
            {
                if (t >= 1) check();
            };
        }

        t = s.Transition().On("start", check).Tween("tween", tweened).On("end", check);

        await t.End();
    });

    // it("active(node, name) returns the active transition on the specified node with the specified name")
    [Fact]
    public void ActiveNodeNameReturnsTheActiveTransitionOnTheSpecifiedNodeWithTheSpecifiedName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        Transition t = null!;

        void check()
        {
            var a = D3.Active(root, "foo")!;
            TransitionAsserts.AssertNodes([root], a._groups.Single());
            Assert.Single(a._groups);
            Assert.Equal([null], a._parents);
            Assert.Equal("foo", a._name);
            Assert.Equal(t._id, a._id);
        }

        Action<double> tweened()
        {
            check();
            return t =>
            {
                if (t >= 1) check();
            };
        }

        t = s.Transition("foo").On("start", check).Tween("tween", tweened).On("end", check);

        await t.End();
    });
}
