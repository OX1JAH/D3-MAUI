// Port of d3-transition/test/transition/on-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionOnTest : TransitionJsdomTest
{
    // JS schedule.on.on(typename): the listener as registered (the original delegate).
    private static Delegate? ScheduleOn(TransitionSchedule schedule, string typename) => TransitionFns.Original(schedule.On.On(typename));

    // it("transition.on(type, listener) throws an error if listener is not a function")
    [Fact]
    public void TransitionOnTypeListenerThrowsAnErrorIfListenerIsNotAFunction() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        Assert.ThrowsAny<Exception>(() => { t.On("start", 42); });
    });

    // it("transition.on(typename) returns the listener with the specified typename, if any")
    [Fact]
    public void TransitionOnTypenameReturnsTheListenerWithTheSpecifiedTypenameIfAny() => Run(() =>
    {
        var root = document.DocumentElement!;
        Action foo = () => { };
        Action bar = () => { };
        var t = D3.Select(root).Transition().On("start", foo).On("start.bar", bar);
        Assert.Same(foo, t.On("start"));
        Assert.Null(t.On("start.foo"));
        Assert.Same(bar, t.On("start.bar"));
        Assert.Null(t.On("end"));
    });

    // it("transition.on(typename) throws an error if the specified type is not supported")
    [Fact]
    public void TransitionOnTypenameThrowsAnErrorIfTheSpecifiedTypeIsNotSupported() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        Assert.ThrowsAny<Exception>(() => { t.On("foo"); });
    });

    // it("transition.on(typename, listener) throws an error if the specified type is not supported")
    [Fact]
    public void TransitionOnTypenameListenerThrowsAnErrorIfTheSpecifiedTypeIsNotSupported() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        Assert.ThrowsAny<Exception>(() => { t.On("foo", () => { }); });
    });

    // it("transition.on(typename, listener) throws an error if the specified listener is not a function")
    [Fact]
    public void TransitionOnTypenameListenerThrowsAnErrorIfTheSpecifiedListenerIsNotAFunction() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        Assert.ThrowsAny<Exception>(() => { t.On("foo", 42); });
    });

    // it("transition.on(typename, null) removes the listener with the specified typename, if any")
    [Fact]
    public void TransitionOnTypenameNullRemovesTheListenerWithTheSpecifiedTypenameIfAny() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int starts = 0;
        var t = D3.Select(root).Transition().On("start.foo", () => { ++starts; });
        var schedule = Schedule(root, t._id);
        Assert.Same(t, t.On("start.foo", null));
        Assert.Null(t.On("start.foo"));
        Assert.Null(ScheduleOn(schedule, "start.foo"));
        await Timeout();
        Assert.Equal(0, starts);
    });

    // it("transition.on(\"start\", listener) registers a listener for the start event")
    [Fact]
    public void TransitionOnStartListenerRegistersAListenerForTheStartEvent() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        var schedule = Schedule(root, t._id);
        await Promise(resolve => t.On("start", () =>
        {
            Assert.Equal(TransitionState.Starting, schedule.State);
            resolve();
        }));
    });

    // it("transition.on(\"interrupt\", listener) registers a listener for the interrupt event (during start)")
    [Fact]
    public void TransitionOnInterruptListenerRegistersAListenerForTheInterruptEventDuringStart() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition();
        var schedule = Schedule(root, t._id);
        D3.Timeout(_ => s.Interrupt());
        await Promise(resolve => t.On("interrupt", () =>
        {
            Assert.Equal(TransitionState.Ended, schedule.State);
            resolve();
        }));
    });

    // it("transition.on(\"interrupt\", listener) registers a listener for the interrupt event (during run)")
    [Fact]
    public void TransitionOnInterruptListenerRegistersAListenerForTheInterruptEventDuringRun() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition();
        var schedule = Schedule(root, t._id);
        D3.Timeout(_ => s.Interrupt(), 50);
        await Promise(resolve => t.On("interrupt", () =>
        {
            Assert.Equal(TransitionState.Ended, schedule.State);
            resolve();
        }));
    });

    // it("transition.on(\"end\", listener) registers a listener for the end event")
    [Fact]
    public void TransitionOnEndListenerRegistersAListenerForTheEndEvent() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition().Duration(50);
        var schedule = Schedule(root, t._id);
        await Promise(resolve => t.On("end", () =>
        {
            Assert.Equal(TransitionState.Ending, schedule.State);
            resolve();
        }));
    });

    // it("transition.on(typename, listener) uses copy-on-write to apply changes")
    [Fact]
    public void TransitionOnTypenameListenerUsesCopyOnWriteToApplyChanges() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Action foo = () => { };
        Action bar = () => { };
        var t = D3.SelectAll([one, two]).Transition();
        var schedule1 = Schedule(one, t._id);
        var schedule2 = Schedule(two, t._id);
        t.On("start", foo);
        Assert.Same(foo, ScheduleOn(schedule1, "start"));
        Assert.Same(schedule1.On, schedule2.On);
        t.On("start", bar);
        Assert.Same(bar, ScheduleOn(schedule1, "start"));
        Assert.Same(schedule1.On, schedule2.On);
        D3.Select(two).Transition(t).On("start", foo);
        Assert.Same(bar, ScheduleOn(schedule1, "start"));
        Assert.Same(foo, ScheduleOn(schedule2, "start"));
    });
}
