import * as d3 from "d3-force";
const s = d3.forceSimulation().stop();
console.log("alphaDecay", s.alphaDecay(), "velocityDecay", s.velocityDecay(), "alphaMin", s.alphaMin(), "alpha", s.alpha(), "alphaTarget", s.alphaTarget());
const r = s.randomSource(); console.log("lcg", r(), r(), r());
let n = 0; const s2 = d3.forceSimulation().stop(); while (s2.alpha() >= s2.alphaMin()) { s2.tick(); ++n; } console.log("ticksToEnd", n, s2.alpha());
s.velocityDecay(0.3); console.log("vd", s.velocityDecay());
const m = d3.forceManyBody(); console.log("mb", m.theta(), m.distanceMin(), m.distanceMax(), m.strength()());
m.theta(0.5).distanceMin(2).distanceMax(100); console.log("mb2", m.theta(), m.distanceMin(), m.distanceMax());
const l = d3.forceLink(); console.log("link", l.iterations(), l.distance()(), l.links().length, l.id()({index: 7}));
const c = d3.forceCollide(); console.log("collide", c.radius()(), c.strength(), c.iterations());
const ce = d3.forceCenter(); console.log("center", ce.x(), ce.y(), ce.strength());
const x = d3.forceX(); console.log("x", x.x()(), x.strength()());
const rad = d3.forceRadial(); console.log("radial", rad.radius()(), rad.x(), rad.y(), rad.strength()());
try { d3.forceSimulation([{}, {}]).force("link", d3.forceLink([{source: 0, target: 5}])); } catch (e) { console.log("err", e.message); }
try { d3.forceSimulation([{id:"a"}]).force("link", d3.forceLink([{source: "a", target: "zz"}]).id(d => d.id)); } catch (e) { console.log("err", e.message); }
// standalone forces without a simulation
const nodes = [{index: 0, x: 1, y: 2, vx: 0, vy: 0}, {index: 1, x: 5, y: -3, vx: 1, vy: 0}];
const fx = d3.forceX(10); fx.initialize(nodes); fx(0.5); console.log("standaloneX", nodes.map(d => [d.vx, d.vy]));
const fr = d3.forceRadial(3, 1, 1); fr.initialize(nodes); fr(0.5); console.log("standaloneRadial", nodes.map(d => [d.vx, d.vy]));
const fc = d3.forceCenter(1, 1); fc.initialize(nodes); fc(); console.log("standaloneCenter", nodes.map(d => [d.x, d.y]));
// custom force function and tick(iterations) edge cases
const ns = [{}, {}, {}]; const s3 = d3.forceSimulation(ns).stop(); let calls = [];
s3.force("custom", a => calls.push(a)); s3.tick(2.5); console.log("calls", calls.length, calls); s3.tick(NaN); s3.tick(0); s3.tick(-1); console.log("calls2", calls.length);
// force replacement keeps order
const order = []; const s4 = d3.forceSimulation().stop();
s4.force("a", () => order.push("a")).force("b", () => order.push("b")).force("a", () => order.push("A")).force("c", () => order.push("c")).force("b", null).force("b", () => order.push("B"));
s4.tick(); console.log("order", order.join(""));
// fx = NaN
const nn = [{fx: NaN, y: 3}]; d3.forceSimulation(nn).stop().tick(); console.log("fxNaN", nn[0].x, nn[0].vx, nn[0].y);
// nodes re-set reinitializes link
const A = {id: 1}, B = {id: 2}; const lk = {source: 1, target: 2};
const s5 = d3.forceSimulation([A, B]).force("l", d3.forceLink([lk]).id(d => d.id)).stop(); console.log("resolved", lk.source === A, lk.target === B, lk.index);
// int vs double ids
// events: count tick events before end via timerFlush in fake loop not possible simply; use ticksToEnd.
