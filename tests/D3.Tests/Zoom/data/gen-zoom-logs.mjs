// Generates tests/D3.Tests/Zoom/data/zoom-logs.json from scenarios.json by running real d3-zoom 3.0.1 (d3@7.9.2) in
// jsdom 21, and tests/D3.Tests/Zoom/data/zoom-unit.json (exact ZoomTransform / rescale / accessor values).
// Run from the JS reference environment (it has d3@7.9.2 and jsdom in node_modules):
//   cd .work/jsref && node ../../tests/D3.Tests/Zoom/data/gen-zoom-logs.mjs
// The C# twin of run() is ZoomScenario.Run in ../ExtraZoomScenarioTest.cs.
import {createRequire} from "node:module";
import {readFileSync, writeFileSync} from "node:fs";
import {pathToFileURL} from "node:url";
const cwd = process.cwd();
const require = createRequire(cwd + "/");
const {JSDOM} = require("jsdom");

// ---- one deterministic virtual clock for everything (the C# side uses one ManualTimerHost for d3-timer AND for
// d3-zoom/d3-drag's setTimeout): performance.now, setTimeout/clearTimeout, setInterval/clearInterval with Node's
// delay clamp (not in [1, 2^31-1] -> 1), run in order of due time then scheduling sequence (ManualTimerHost rules).
const START = 1000;
let now = START, seq = 0, timers = [];
const nodeDelay = ms => (ms >= 1 && ms <= 2147483647 ? +ms : 1);
globalThis.setTimeout = (f, ms) => { const id = ++seq; timers.push({id, f, due: now + nodeDelay(ms), seq: id, repeat: 0}); return id; };
globalThis.clearTimeout = id => { timers = timers.filter(t => t.id !== id); };
globalThis.setInterval = (f, ms) => { const id = ++seq, d = nodeDelay(ms); timers.push({id, f, due: now + d, seq: id, repeat: d}); return id; };
globalThis.clearInterval = globalThis.clearTimeout;
Object.defineProperty(globalThis, "performance", {value: {now: () => now}, configurable: true, writable: true});
function peek() {
  let best = null;
  for (const t of timers) if (!best || t.due < best.due || (t.due === best.due && t.seq < best.seq)) best = t;
  return best;
}
function runOne(t) {
  if (t.due > now) now = t.due;
  if (t.repeat > 0) { t.due = now + t.repeat; t.seq = ++seq; } else timers = timers.filter(x => x !== t);
  t.f();
}
function advance(ms) {
  const target = now + ms;
  for (let t; (t = peek()) && t.due <= target;) runOne(t);
  if (now < target) now = target;
}
function drain() {
  for (let n = 0, t; (t = peek()); ++n) { if (n > 100000) throw new Error("drain: too many timers"); runOne(t); }
}

const imp = name => import(pathToFileURL(`${cwd}/node_modules/${name}/dist/${name}.mjs`));
const d3z = await imp("d3-zoom");
const d3s = await imp("d3-selection");
const d3t = await imp("d3-transition");
const d3i = await imp("d3-interpolate");
const d3timer = await imp("d3-timer");
const d3scale = await imp("d3-scale");
const realNavigator = Object.getOwnPropertyDescriptor(globalThis, "navigator");
const dataDir = pathToFileURL(cwd + "/../../tests/D3.Tests/Zoom/data/");
const scenarios = JSON.parse(readFileSync(new URL("scenarios.json", dataDir)));

const HTML = `<!DOCTYPE html><html><head></head><body><div id="box"><div id="child"></div></div><div id="outer"><div id="inner"><div id="leaf"></div></div></div><div id="plain"></div><svg id="svgv" viewBox="10 20 300 150"><g id="gv"><rect id="rv"></rect></g></svg><svg id="svgw" width="320" height="160"><g id="gw"></g></svg></body></html>`;
const IDS = ["body", "box", "child", "outer", "inner", "leaf", "plain", "svgv", "gv", "rv", "svgw", "gw"];
const TYPES = ["wheel", "mousedown", "mousemove", "mouseup", "click", "dblclick", "touchstart", "touchmove", "touchend", "touchcancel", "dragstart"];
// [left, top, clientLeft, clientTop, clientWidth, clientHeight]
const RECTS = {body: [8, 8, 0, 0, 0, 0], box: [100, 50, 2, 3, 400, 300], child: [120, 60, 0, 0, 50, 50], outer: [150, 400, 1, 1, 200, 100], inner: [160, 410, 0, 0, 50, 40], leaf: [165, 415, 0, 0, 10, 10]};
const CTMS = {svgv: [1.5, 0, 0, 1.5, 20, 600], gv: [3, 0, 0, 3, 25, 610], rv: [3, 0, 0, 3, 25, 610], svgw: [1, 0, 0, 1, 700, 50], gw: [2, 0, 0, 2, 710, 60]};

class Matrix {
  constructor(a, b, c, d, e, f) { Object.assign(this, {a, b, c, d, e, f}); }
  inverse() { // same formula as the C# DomMatrix.Inverse
    const {a, b, c, d, e, f} = this, det = a * d - b * c;
    return new Matrix(d / det, -b / det, -c / det, a / det, (c * f - d * e) / det, (b * e - a * f) / det);
  }
}
class Point {
  constructor() { this.x = 0; this.y = 0; }
  matrixTransform(m) { const p = new Point(); p.x = m.a * this.x + m.c * this.y + m.e; p.y = m.b * this.x + m.d * this.y + m.f; return p; }
}

const str = v => String(v);
const tstr = t => t == null ? String(t) : `${str(t.k)},${str(t.x)},${str(t.y)}`;
const pstr = p => p == null ? String(p) : `[${p.map(str).join(",")}]`;
const estr = e => `[${e.map(pstr).join(",")}]`;
function name(n) { return n == null ? String(n) : n.id ? n.id : n.nodeName ? n.nodeName : n === n.window ? "window" : "?"; }
function dname(d) { return d == null ? String(d) : typeof d === "object" ? d.name : String(d); }
function srcName(e) { return e == null ? String(e) : e.type; }

function run(sc) {
  // Same start as the C# TransitionTestLoop: clock at 1000, one priming wake of the (idle) timer queue.
  timers = []; now = START;
  d3timer.timer(() => {}).stop();
  drain();

  const dom = new JSDOM(HTML);
  const {window} = dom, document = window.document, root = document.documentElement;
  const el = id => id === "body" ? document.body : document.getElementById(id);
  const log = [];
  globalThis.SVGElement = window.SVGElement; // a global in the browser (and in vitest's jsdom environment)
  if (sc.touch === "navigator") Object.defineProperty(globalThis, "navigator", {value: {maxTouchPoints: 2}, configurable: true, writable: true});
  else Object.defineProperty(globalThis, "navigator", realNavigator);
  if (sc.touch === "element") for (const id of IDS) el(id).ontouchstart = null;
  // geometry stubs
  for (const id of IDS) {
    const r = RECTS[id] || [0, 0, 0, 0, 0, 0];
    el(id).getBoundingClientRect = () => ({left: r[0], top: r[1], x: r[0], y: r[1], width: r[4], height: r[5], right: r[0] + r[4], bottom: r[1] + r[5]});
    for (const [k, v] of [["clientLeft", r[2]], ["clientTop", r[3]], ["clientWidth", r[4]], ["clientHeight", r[5]]])
      Object.defineProperty(el(id), k, {value: v, configurable: true});
    if (CTMS[id]) el(id).getScreenCTM = () => new Matrix(...CTMS[id]);
  }
  for (const id of ["svgv", "svgw"]) el(id).createSVGPoint = () => new Point();
  el("svgv").viewBox = {baseVal: {x: 10, y: 20, width: 300, height: 150}};
  el("svgw").width = {baseVal: {value: 320}};
  el("svgw").height = {baseVal: {value: 160}};
  // data
  el("box").__data__ = {name: "boxD"};
  el("outer").__data__ = {name: "outerD"};
  el("svgv").__data__ = {name: "svgD"};

  const fn = (label, value) => function(d, i, nodes) {
    log.push(`A ${label} this=${name(this)} d=${dname(d)} i=${i} n=${nodes ? nodes.length : undefined}`);
    return value;
  };
  const tval = v => v && v.fn !== undefined ? fn("transform", new d3z.ZoomTransform(...v.fn)) : new d3z.ZoomTransform(...v);
  const nval = (label, v) => v !== null && typeof v === "object" ? fn(label, v.fn) : v;
  const pval = v => v == null ? v : !Array.isArray(v) ? fn("point", v.fn) : v;

  const zooms = sc.zooms.map((cfg, k) => {
    const zoom = d3z.zoom();
    if (cfg.duration !== undefined) zoom.duration(cfg.duration);
    if (cfg.scaleExtent) zoom.scaleExtent(cfg.scaleExtent);
    if (cfg.translateExtent) zoom.translateExtent(cfg.translateExtent);
    if (cfg.extent) zoom.extent(cfg.extent);
    if (cfg.clickDistance !== undefined) zoom.clickDistance(cfg.clickDistance);
    if (cfg.tapDistance !== undefined) zoom.tapDistance(cfg.tapDistance);
    if (cfg.filter === "false") zoom.filter(false);
    if (cfg.filter === "true") zoom.filter(true);
    if (cfg.wheelDelta !== undefined) zoom.wheelDelta(cfg.wheelDelta);
    if (cfg.touchable !== undefined) zoom.touchable(cfg.touchable);
    if (cfg.constrain === "none") zoom.constrain(t => t);
    if (cfg.interpolate === "rho") zoom.interpolate(d3i.interpolateZoom.rho(0.5));
    if (cfg.interpolate === "linear") zoom.interpolate((a, b) => t => [a[0] * (1 - t) + b[0] * t, a[1] * (1 - t) + b[1] * t, a[2] * (1 - t) + b[2] * t]);
    // logging wrappers
    const filter = zoom.filter(), extent = zoom.extent(), wheelDelta = zoom.wheelDelta(), constrain = zoom.constrain();
    zoom.filter(function(event, d) { const r = filter.call(this, event, d); log.push(`F${k} this=${name(this)} ev=${event.type} d=${dname(d)} -> ${!!r}`); return r; });
    zoom.extent(function() { const r = extent.apply(this, arguments); log.push(`X${k} this=${name(this)} d=${dname(arguments[0])} args=${arguments.length} -> ${estr(r)}`); return r; });
    zoom.wheelDelta(function(event, d) { const r = wheelDelta.call(this, event, d); log.push(`W${k} this=${name(this)} d=${dname(d)} -> ${str(r)}`); return r; });
    zoom.constrain(function(t, e, te) { const r = constrain(t, e, te); log.push(`C${k} ${tstr(t)} e=${estr(e)} te=${estr(te)} -> ${tstr(r)}`); return r; });
    const listen = cfg.listen || [];
    zoom.on("start.log zoom.log end.log", function(event, d) {
      log.push(`Z${k} ${event.type} this=${name(this)} d=${dname(d)} t=${tstr(event.transform)} src=${srcName(event.sourceEvent)} tgt=${event.target === zoom} same=${event.transform === this.__zoom} zooming=${!!this.__zooming}`);
      if (listen.includes("pointer") && event.sourceEvent && event.sourceEvent.currentTarget) { const p = d3s.pointer(event); log.push(`P${k} ${pstr(p)}`); }
      if (cfg.link && event.type === "zoom" && !this.__linking) {
        const target = el(cfg.link.target);
        target.__linking = true;
        zooms[cfg.link.zoom].transform(d3s.select(target), event.transform, null, event);
        delete target.__linking;
      }
    });
    return zoom;
  });
  for (const [id, k] of sc.apply) d3s.select(el(id)).call(zooms[k]);

  // probes (registered after the behaviours)
  let reached = [];
  const targets = [["window", window], ...IDS.map(id => [id, el(id)])];
  for (const [id, t] of targets) for (const type of TYPES) t.addEventListener(type, () => reached.push(id));

  const winOn = () => (window.__on || []).map(o => `${o.type}.${o.name}${o.options === true || (o.options && o.options.capture) ? "!" : ""}`).join(",");
  const zstate = () => sc.apply.map(([id]) => id).filter((id, i, a) => a.indexOf(id) === i)
    .map(id => `${id}=${tstr(el(id).__zoom)}${el(id).__zooming ? "*" : ""}${el(id).__transition ? "~" + Object.keys(el(id).__transition).length : ""}`).join(" ");
  const state = () => `${zstate()} | moz=${root.style.MozUserSelect ?? ""} win=[${winOn()}] timers=${timers.length}`;

  sc.steps.forEach((step, i) => {
    reached = [];
    let ev = null, head;
    const init = {bubbles: true, cancelable: true, view: window};
    switch (step.op) {
      case "mouse":
        ev = new window.MouseEvent(step.type, {...init, clientX: step.x, clientY: step.y, button: step.button || 0, ctrlKey: !!step.ctrl, shiftKey: !!step.shift});
        break;
      case "wheel":
        ev = new window.WheelEvent("wheel", {...init, clientX: step.x, clientY: step.y, deltaY: step.deltaY, deltaMode: step.deltaMode || 0, ctrlKey: !!step.ctrl});
        break;
      case "touch": {
        ev = new window.TouchEvent(step.type, {...init, shiftKey: !!step.shift});
        const mk = ([id, x, y]) => ({identifier: id, clientX: x, clientY: y, pageX: x + 1000, pageY: y + 1000});
        Object.defineProperty(ev, "changedTouches", {value: step.changed.map(mk)});
        Object.defineProperty(ev, "touches", {value: (step.touches || step.changed).map(mk)});
        break;
      }
      case "advance": advance(step.ms); head = `advance ${step.ms}`; break;
      case "interrupt": d3s.select(el(step.target)).interrupt(); head = `interrupt ${step.target}`; break;
      case "nodbl": d3s.select(el(step.target)).on("dblclick.zoom", null); head = `nodbl ${step.target}`; break;
      case "zt": head = `zt ${step.targets.map(id => `${id}=${tstr(d3z.zoomTransform(el(id)))}`).join(" ")}`; break;
      case "set": {
        const z = zooms[step.zoom];
        if (step.duration !== undefined) z.duration(step.duration);
        if (step.scaleExtent) z.scaleExtent(step.scaleExtent);
        head = `set ${step.zoom}`;
        break;
      }
      case "call": {
        const z = zooms[step.zoom || 0];
        const nodes = (step.targets || [step.target]).map(el);
        let c = d3s.selectAll(nodes);
        if (step.on === "transition") { c = c.transition(); if (step.duration !== undefined) c.duration(step.duration); }
        const event = step.event ? new window.Event("custom") : undefined;
        switch (step.fn) {
          case "transform": z.transform(c, tval(step.transform), pval(step.point), event); break;
          case "scaleBy": z.scaleBy(c, nval("k", step.k), pval(step.p), event); break;
          case "scaleTo": z.scaleTo(c, nval("k", step.k), pval(step.p), event); break;
          case "translateBy": z.translateBy(c, nval("x", step.x), nval("y", step.y), event); break;
          case "translateTo": z.translateTo(c, nval("x", step.x), nval("y", step.y), pval(step.p), event); break;
        }
        head = `call ${step.fn} ${step.on}`;
        break;
      }
    }
    if (ev) {
      log.push(`#${i} ${step.op === "wheel" ? "wheel" : step.type}@${step.target}`);
      el(step.target).dispatchEvent(ev);
      head = `prevented=${ev.defaultPrevented} reached=[${reached.join(",")}]`;
    } else {
      head = `#${i} ${head}`;
    }
    log.push(`${head} ${state()}`);
  });
  drain(); // let leftovers finish, as the C# TransitionTestLoop does
  window.close();
  return {name: sc.name, log};
}

const out = scenarios.map(run);
writeFileSync(new URL("zoom-logs.json", dataDir), JSON.stringify(out, null, 1) + "\n");
console.log(`wrote ${out.length} scenarios, ${out.reduce((n, s) => n + s.log.length, 0)} log lines`);

// ---- exact values of ZoomTransform methods, rescaleX/Y and the default accessors ----
const values = [0, -0, 1, -1, 0.1, 0.7, 2.5, -3.25, 1 / 3, 1e-7, 123456.789, 1e21, -1e-300, NaN, Infinity, -Infinity];
const ks = [1, 2, 0.5, 1 / 3, 7.123, 1e-5, 0, -2, NaN, Infinity];
const unit = [];
const num = v => Object.is(v, -0) ? "-0" : String(v); // exact inputs (String(-0) is "0")
const tdesc = t => [t.k, t.x, t.y].map(num);
let s = 1;
const rnd = () => (s = (s * 16807) % 2147483647) / 2147483647;
for (let n = 0; n < 60; ++n) {
  const k = n < ks.length ? ks[n] : rnd() * 10, x = n < values.length ? values[n] : (rnd() - 0.5) * 1000, y = values[(n * 7) % values.length] + rnd();
  const t = new d3z.ZoomTransform(k, x, y);
  const a = values[(n * 3) % values.length], b = n % 5 === 0 ? values[(n * 5) % values.length] : (rnd() - 0.5) * 100;
  const scale = d3scale.scaleLinear().domain([a, b + 1]).range([n, n * 3 + 50]);
  unit.push({
    t: tdesc(t),
    a: num(a), b: num(b),
    scale: tdesc(t.scale(a)), translate: tdesc(t.translate(a, b)),
    apply: t.apply([a, b]).map(str), applyX: str(t.applyX(a)), applyY: str(t.applyY(b)),
    invert: t.invert([a, b]).map(str), invertX: str(t.invertX(a)), invertY: str(t.invertY(b)),
    toString: t.toString(),
    sdomain: scale.domain().map(num), srange: scale.range().map(num),
    rescaleX: t.rescaleX(scale).domain().map(str), rescaleY: t.rescaleY(scale).domain().map(str),
  });
}
// default constrain and wheel delta (through a probe zoom)
const zc = d3z.zoom(), constrain = zc.constrain(), wheelDelta = zc.wheelDelta();
const extents = [[[0, 0], [400, 300]], [[10, 20], [310, 170]], [[0, 0], [0, 0]], [[-5, -5], [5, 5]]];
const tes = [[[-Infinity, -Infinity], [Infinity, Infinity]], [[0, 0], [400, 300]], [[0, 0], [100, 100]], [[-100, -50], [1000, 1000]], [[0, 0], [NaN, 10]]];
const constrains = [];
for (let n = 0; n < 80; ++n) {
  const t = new d3z.ZoomTransform(n < 4 ? [1, 2, 0.5, 4][n] : rnd() * 5 + 0.01, (rnd() - 0.5) * 2000, (rnd() - 0.5) * 2000);
  const e = extents[n % extents.length], te = tes[Math.floor(n / extents.length) % tes.length];
  constrains.push({t: tdesc(t), e: e.map(p => p.map(num)), te: te.map(p => p.map(num)), r: tdesc(constrain(t, e, te))});
}
const wheels = [];
for (const deltaMode of [0, 1, 2, 3]) for (const ctrlKey of [false, true]) for (const deltaY of [0, -0, 1, -1, 3, -100, 53.5, 1e-3, -1e5])
  wheels.push({deltaMode, ctrlKey, deltaY: num(deltaY), r: str(wheelDelta({deltaY, deltaMode, ctrlKey}))});
writeFileSync(new URL("zoom-unit.json", dataDir), JSON.stringify({transforms: unit, constrains, wheels}, null, 1) + "\n");
console.log(`wrote ${unit.length} transforms, ${constrains.length} constrains, ${wheels.length} wheel deltas`);
