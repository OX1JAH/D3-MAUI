// Generates tests/D3.Tests/Brush/data/scenarios.json (the scenario definitions below) and brush-logs.json (what real
// d3-brush 3.0.1 from d3@7.9.2 does in jsdom 21 for each scenario). The C# test ExtraBrushScenarioTest replays the same
// scenarios against the C# element tree and compares the logs line by line.
// Run from the JS reference environment (it has d3@7.9.2 and jsdom in node_modules):
//   cd .work/jsref && node ../../tests/D3.Tests/Brush/data/gen-brush-logs.mjs
import {createRequire} from "node:module";
import {writeFileSync} from "node:fs";
import {pathToFileURL} from "node:url";
const cwd = process.cwd();
const require = createRequire(cwd + "/");
const {JSDOM, VirtualConsole} = require("jsdom");

// ---- one virtual clock for every JS timer (d3-timer frames/timeouts/intervals, brush's and dragEnable's
// setTimeout): the same rules as the C# ManualTimerHost (Node's delay rule: not in [1, 2^31-1] → 1; due time,
// then scheduling order; intervals re-armed before their callback runs) ----
let T = 1000, seq = 0, entries = [];
const clamp = d => (d >= 1 && d <= 2147483647 ? d : 1);
globalThis.performance = {now: () => T};
globalThis.setTimeout = (f, d) => { const e = {f, due: T + clamp(+d), seq: ++seq, rep: 0}; entries.push(e); return e; };
globalThis.clearTimeout = e => { if (e) e.cancelled = true; };
globalThis.setInterval = (f, d) => { const e = {f, due: T + clamp(+d), seq: ++seq, rep: clamp(+d)}; entries.push(e); return e; };
globalThis.clearInterval = e => { if (e) e.cancelled = true; };
const peek = () => { entries = entries.filter(e => !e.cancelled); let b = null; for (const e of entries) if (!b || e.due < b.due || (e.due === b.due && e.seq < b.seq)) b = e; return b; };
function runOne(e) {
  if (e.due > T) T = e.due;
  if (e.rep > 0) e.due = T + e.rep, e.seq = ++seq; else entries.splice(entries.indexOf(e), 1);
  e.f();
}
function advance(ms) {
  const target = T + ms;
  for (;;) { const e = peek(); if (!e || e.due > target) break; runOne(e); }
  if (T < target) T = target;
}
function drain() { for (let e; (e = peek());) runOne(e); }
const pending = () => entries.filter(e => !e.cancelled).length;

const imp = name => import(pathToFileURL(cwd + `/node_modules/${name}/dist/${name}.mjs`));
const d3b = await imp("d3-brush");
const d3s = await imp("d3-selection");
const d3t = await imp("d3-transition");
const d3timer = await imp("d3-timer");
const d3ease = await imp("d3-ease");
const realNavigator = Object.getOwnPropertyDescriptor(globalThis, "navigator");

// jsdom's cssstyle drops these two properties, which browsers (and the C# Dom) keep: store them like browsers do.
{
  const proto = Object.getPrototypeOf(new JSDOM("").window.document.body.style);
  const setProperty = proto.setProperty;
  proto.setProperty = function(name, value, priority) {
    if ((name === "touch-action" || name === "-webkit-tap-highlight-color") && value != null && value !== "") return this._setProperty(name, value, priority);
    return setProperty.call(this, name, value, priority);
  };
}

const HTML = `<!DOCTYPE html><html><head></head><body><svg id="svg" width="400" height="300"><g id="gx"></g><g id="gy"></g><g id="gxy"></g><g id="gm1"></g><g id="gm2"></g></svg><svg id="svg2" viewBox="10 20 200 100" width="400" height="200"><g id="gv"></g><g id="gv2"></g></svg><div id="div"></div></body></html>`;
const GIDS = ["gx", "gy", "gxy", "gm1", "gm2", "gv", "gv2"];
const PROBES = ["body", "svg", "svg2", ...GIDS];
const TYPES = ["mousedown", "mousemove", "mouseup", "click", "touchstart", "touchmove", "touchend", "touchcancel", "keydown", "keyup", "dragstart", "selectstart"];
const CTMS = {gx: [1, 0, 0, 1, 10, 5], gy: [1, 0, 0, 1, 0, 0], gxy: [2, 0, 0, 2, 30, 40], gm1: [1, 0, 0, 1, 0, 0], gm2: [1, 0, 0, 1, 0, 200], gv: [0.5, 0, 0, 0.5, 3, 7], gv2: [3, 0, 0, 3, 1, 1]};
const DATA = {gxy: "dxy", gm1: "m1", gm2: "m2", gv2: "v2"};

class Matrix {
  constructor(a, b, c, d, e, f) { Object.assign(this, {a, b, c, d, e, f}); }
  inverse() { // same formula as the C# DomMatrix.Inverse
    const {a, b, c, d, e, f} = this, det = a * d - b * c;
    return new Matrix(d / det, -b / det, -c / det, a / det, (c * f - d * e) / det, (b * e - a * f) / det);
  }
}
class Point {
  constructor() { this.x = 0; this.y = 0; }
  matrixTransform(m) { const p = new Point(); p.x = m.a * this.x + m.c * this.y + m.e * 1; p.y = m.b * this.x + m.d * this.y + m.f * 1; return p; }
}

// ---- formatting (the C# twin must format identically) ----
const num = v => v === undefined ? "undefined" : Object.is(v, -0) ? "-0" : String(v);
const fmt = v => v === null ? "null" : v === undefined ? "undefined" : Array.isArray(v) ? "[" + v.map(fmt).join(",") + "]" : typeof v === "number" ? num(v) : "?";
function name(n) { return n == null ? String(n) : n.id ? n.id : n.nodeName ? n.nodeName : n === n.window ? "window" : "?"; }
function dname(d) { return d == null ? String(d) : d.name !== undefined ? d.name : d.type !== undefined ? `{${d.type}}` : "?"; }
function srcname(s) { return s == null ? String(s) : typeof s.type === "string" && "bubbles" in s ? `ev:${s.type}` : dname(s); }

// Selection value functions used by "move"/"tmove" steps (value: "fn:<name>").
const FNS = {
  x: (d, i) => [10 + i * 5, 80 + i * 5],
  xy: (d, i) => [[10 + i, 20], [90, 70 - i]],
  nul: () => null,
};
// Extent functions used by brush configs (extent: "fn:<name>").
const EXTENTS = {
  byIndex: (d, i) => [[i * 10, 5], [300 - i, 200 + i / 4]],
  third: () => [[1 / 3, 2 / 3], [100 / 3, 200 / 3]],
};

function run(sc) {
  T = 1000; seq = 0; entries = [];
  d3timer.timer(() => {}).stop(); drain(); // the C# TransitionTestLoop's priming wake
  const dom = new JSDOM(HTML, {virtualConsole: new VirtualConsole()});
  const {window} = dom, document = window.document, root = document.documentElement;
  globalThis.document = document; // d3.selectAll(string)
  const sel = s => s === "window" ? window : document.querySelector(s);
  const log = [];
  window.addEventListener("error", e => log.push(`ERR ${e.error && e.error.message}`));
  if (sc.selectstart) root.onselectstart = null; // makes "onselectstart" in root true, as in browsers
  if (sc.touch === "navigator") Object.defineProperty(globalThis, "navigator", {value: {maxTouchPoints: 2}, configurable: true, writable: true});
  else Object.defineProperty(globalThis, "navigator", realNavigator);
  if (sc.touch === "element") for (const id of GIDS) sel("#" + id).ontouchstart = null;
  // geometry stubs
  for (const s of [sel("#svg"), sel("#svg2")]) {
    s.createSVGPoint = () => new Point();
    Object.defineProperty(s, "viewBox", {configurable: true, get() { const a = this.getAttribute("viewBox").trim().split(/[\s,]+/).map(Number); return {baseVal: {x: a[0], y: a[1], width: a[2], height: a[3]}}; }});
    Object.defineProperty(s, "width", {configurable: true, get() { return {baseVal: {value: Number(this.getAttribute("width"))}}; }});
    Object.defineProperty(s, "height", {configurable: true, get() { return {baseVal: {value: Number(this.getAttribute("height"))}}; }});
  }
  for (const id of GIDS) sel("#" + id).getScreenCTM = () => new Matrix(...CTMS[id]);
  for (const id in DATA) sel("#" + id).__data__ = {name: DATA[id]};

  const brushes = sc.brushes.map((cfg, k) => {
    const brush = cfg.kind === "x" ? d3b.brushX() : cfg.kind === "y" ? d3b.brushY() : d3b.brush();
    if (cfg.extent !== undefined) brush.extent(typeof cfg.extent === "string" ? EXTENTS[cfg.extent.slice(3)] : cfg.extent);
    if (cfg.filter === "false") brush.filter(false);
    if (cfg.filter === "true") brush.filter(true);
    if (cfg.filter === "noShift") brush.filter(event => !event.shiftKey);
    if (cfg.touchable !== undefined) brush.touchable(cfg.touchable);
    if (cfg.handleSize !== undefined) brush.handleSize(cfg.handleSize);
    if (cfg.keyModifiers !== undefined) brush.keyModifiers(cfg.keyModifiers);
    // logging wrappers
    const extent = brush.extent(), filter = brush.filter(), touchable = brush.touchable();
    brush.extent(function(d, i, nodes) { const r = extent.call(this, d, i, nodes); log.push(`X${k} this=${name(this)} d=${dname(d)} i=${i} n=${nodes.length} -> ${fmt(r)}`); return r; });
    brush.filter(function(event, d) { const r = filter.call(this, event, d); log.push(`F${k} this=${name(this)} ev=${event.type} d=${dname(d)} -> ${!!r}`); return r; });
    brush.touchable(function(d, i, nodes) { const r = touchable.call(this, d, i, nodes); log.push(`T${k} this=${name(this)} d=${dname(d)} i=${i} -> ${!!r}`); return r; });
    const listen = cfg.listen || [];
    let movedInBrush = false, movedInStart = false;
    const listener = function(event, d) {
      log.push(`B${k} ${event.type} this=${name(this)} d=${dname(d)} mode=${num(event.mode)} sel=${fmt(event.selection)} same=${event.selection === d3b.brushSelection(this)} src=${srcname(event.sourceEvent)} tgt=${event.target === brush} keys=${Object.keys(event).join("|")}`);
      if (listen.includes("pointer") && event.sourceEvent && "clientX" in event.sourceEvent) { const p = d3s.pointer(event); log.push(`P${k} ${num(p[0])},${num(p[1])}`); }
      if (listen.includes("pointerThis") && event.sourceEvent && "clientX" in event.sourceEvent) { const p = d3s.pointer(event, this); log.push(`Q${k} ${num(p[0])},${num(p[1])}`); }
      if (listen.includes("moveInBrush") && event.type === "brush" && event.mode && !movedInBrush) { movedInBrush = true; brush.move(d3s.select(this), cfg.moveValue); log.push(`M${k} moved`); }
      if (listen.includes("moveInStart") && event.type === "start" && event.mode && !movedInStart) { movedInStart = true; brush.move(d3s.select(this), cfg.moveValue, event.sourceEvent); log.push(`M${k} moved`); }
    };
    brush.on("start.log brush.log end.log", listener);
    return brush;
  });

  const valueOf = (v, k) => typeof v === "string" && v.startsWith("fn:") ? function(d, i, nodes) { const r = FNS[v.slice(3)].call(this, d, i, nodes); log.push(`V this=${name(this)} d=${dname(d)} i=${i} n=${nodes.length} -> ${fmt(r)}`); return r; } : v;
  const markup = () => document.body.innerHTML;
  const winOn = () => (window.__on || []).map(o => `${o.type}.${o.name}${o.options === true || (o.options && o.options.capture) ? "!" : ""}`).join(",");
  const state = () => {
    const parts = [];
    for (const id of GIDS) {
      const n = sel("#" + id), s = n.__brush;
      if (s) parts.push(`${id}:${s.dim.name} sel=${fmt(s.selection)} ext=${fmt(s.extent)} em=${s.emitter ? 1 : 0} bs=${fmt(d3b.brushSelection(n))}`);
    }
    return `${parts.join(" ")} moz=${root.style.MozUserSelect ?? ""} noselect=${root.__noselect ?? ""} win=[${winOn()}] timers=${pending()} now=${num(T)}`;
  };
  let lastMarkup = "";
  const snapshot = () => { const m = markup(); if (m !== lastMarkup) { log.push(`html ${m}`); lastMarkup = m; } log.push(`state ${state()}`); };
  const attempt = f => { try { f(); } catch (e) { log.push(`THROW ${e.message}`); } };

  for (const [target, k] of sc.apply || []) attempt(() => d3s.selectAll(target).call(brushes[k]));
  snapshot();

  // probes (registered after the brushes)
  let reached = [];
  const targets = [["window", window], ...PROBES.map(id => [id, sel(id === "body" ? "body" : "#" + id)])];
  for (const [id, t] of targets) for (const type of TYPES) t.addEventListener(type, () => reached.push(id));

  sc.steps.forEach((step, i) => {
    reached = [];
    let ev = null, head = null;
    const init = {bubbles: true, cancelable: true, view: window, altKey: !!step.alt, shiftKey: !!step.shift, metaKey: !!step.meta, ctrlKey: !!step.ctrl};
    switch (step.op) {
      case "mouse":
        ev = new window.MouseEvent(step.type, {...init, clientX: step.x, clientY: step.y, button: step.button || 0});
        break;
      case "key":
        ev = new window.KeyboardEvent(step.type, {...init, keyCode: step.keyCode});
        break;
      case "touch": {
        ev = new window.TouchEvent(step.type, init);
        const mk = ([id, x, y]) => ({identifier: id, clientX: x, clientY: y, pageX: x + 1000, pageY: y + 1000});
        Object.defineProperty(ev, "touches", {value: step.touches.map(mk)});
        Object.defineProperty(ev, "changedTouches", {value: step.changed.map(mk)});
        break;
      }
      case "event":
        ev = new window.Event(step.type, {bubbles: true, cancelable: true});
        break;
      case "advance": advance(step.ms); head = `advance ${step.ms}`; break;
      case "call": attempt(() => d3s.selectAll(step.target).call(brushes[step.brush])); head = `call ${step.target} ${step.brush}`; break;
      case "extent": attempt(() => brushes[step.brush].extent(step.value)); head = `extent ${fmt(step.value)}`; break;
      case "handleSize": brushes[step.brush].handleSize(step.value); head = `handleSize ${step.value}`; break;
      case "attr": d3s.select(step.target).attr(step.name, step.value); head = `attr ${step.target} ${step.name}=${step.value}`; break;
      case "move": attempt(() => step.event ? brushes[step.brush].move(d3s.selectAll(step.target), valueOf(step.value), {name: step.event}) : brushes[step.brush].move(d3s.selectAll(step.target), valueOf(step.value))); head = `move ${step.target} ${fmt(step.value)}`; break;
      case "clear": attempt(() => step.event ? brushes[step.brush].clear(d3s.selectAll(step.target), {name: step.event}) : brushes[step.brush].clear(d3s.selectAll(step.target))); head = `clear ${step.target}`; break;
      case "tmove": case "tclear": attempt(() => {
        let t = d3s.selectAll(step.target).transition();
        if (step.duration !== undefined) t = t.duration(step.duration);
        if (step.delay !== undefined) t = t.delay(step.delay);
        if (step.linear) t = t.ease(d3ease.easeLinear);
        if (step.op === "tmove") brushes[step.brush].move(t, valueOf(step.value)); else brushes[step.brush].clear(t);
      }); head = `${step.op} ${step.target} ${fmt(step.value)}`; break;
      case "interrupt": d3t.interrupt(sel(step.target)); head = `interrupt ${step.target}`; break;
      case "bsel": head = `bsel ${step.target} = ${fmt(d3b.brushSelection(sel(step.target)))}`; break;
    }
    if (ev) {
      log.push(`#${i} ${step.type}@${step.target}`);
      const tgt = sel(step.target); if (!tgt) throw new Error(`${sc.name}: no target ${step.target}\n${log.join("\n")}`);
      tgt.dispatchEvent(ev);
      head = `prevented=${ev.defaultPrevented} reached=[${reached.join(",")}]`;
    } else {
      head = `#${i} ${head}`;
    }
    log.push(head);
    snapshot();
  });
  window.close();
  return {name: sc.name, log};
}

// ---- scenarios ----
const md = (target, x, y, o = {}) => ({op: "mouse", type: "mousedown", target, x, y, ...o});
const mm = (x, y, o = {}) => ({op: "mouse", type: "mousemove", target: o.target || "body", x, y, ...o});
const mu = (x, y, o = {}) => ({op: "mouse", type: "mouseup", target: o.target || "body", x, y, ...o});
const click = (x, y) => ({op: "mouse", type: "click", target: "body", x, y});
const key = (type, keyCode, o = {}) => ({op: "key", type, target: o.target || "body", keyCode, ...o});
const touch = (type, target, touches, changed, o = {}) => ({op: "touch", type, target, touches, changed, ...o});
const adv = ms => ({op: "advance", ms});
const move = (brush, target, value, event) => ({op: "move", brush, target, value, ...(event ? {event} : {})});
const tmove = (brush, target, value, o = {}) => ({op: "tmove", brush, target, value, ...o});
const bsel = target => ({op: "bsel", target});

const X = (o = {}) => ({kind: "x", ...o}), Y = (o = {}) => ({kind: "y", ...o}), XY = (o = {}) => ({kind: "xy", ...o});
const scenarios = [
  // --- brushX ---
  {name: "x-draw", brushes: [X()], apply: [["#gx", 0]], steps: [md("#gx .overlay", 60, 20), mm(110, 30), mm(160, 40), mu(160, 40), click(160, 40), adv(1), bsel("#gx")]},
  {name: "x-draw-leftwards-clamped", brushes: [X()], apply: [["#gx", 0]], steps: [md("#gx .overlay", 200.5, 20), mm(100.25, 30), mm(-50, 40), mm(1000, 10), mm(5, 10), mu(5, 10)]},
  {name: "x-drag-selection", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [50, 150]), md("#gx .selection", 100, 20), mm(130, 25), mm(700, 25), mm(-300, 0), mm(-300, 0), mu(-300, 0), click(-300, 0), adv(5)]},
  {name: "x-handle-e-flip", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [50, 150]), md("#gx .handle--e", 160, 50), mm(200, 50), mm(40, 50), mm(-100, 50), mm(500, 50), mu(500, 50)]},
  {name: "x-handle-w-flip", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [50, 150]), md("#gx .handle--w", 60, 50), mm(20, 50), mm(300, 50), mm(161, 50), mm(160, 50), mu(160, 50)]},
  {name: "x-click-clears", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [50, 150]), md("#gx .overlay", 100, 20), mu(100, 20), click(100, 20), adv(1), click(100, 20), bsel("#gx")]},
  {name: "x-click-empty", brushes: [X()], apply: [["#gx", 0]], steps: [md("#gx .overlay", 100, 20), mu(100, 20), click(100, 20)]},
  {name: "x-shift-alt-space", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [100, 200]), md("#gx .handle--e", 210, 50, {shift: true}), mm(230, 80), key("keydown", 16), key("keydown", 18), mm(250, 80), key("keyup", 18), mm(260, 80), key("keydown", 32), mm(280, 80), key("keyup", 32), key("keydown", 65), mm(300, 80), mu(300, 80)]},
  {name: "x-meta-on-selection", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [100, 200]), md("#gx .selection", 150, 50, {meta: true}), mm(180, 50), mu(180, 50)]},
  {name: "x-alt-overlay", brushes: [X()], apply: [["#gx", 0]], steps: [md("#gx .overlay", 150, 50, {alt: true}), mm(180, 50), mm(100, 50), key("keyup", 18), mm(120, 50), mu(120, 50)]},
  // --- brushY ---
  {name: "y-draw", brushes: [Y()], apply: [["#gy", 0]], steps: [md("#gy .overlay", 60, 20), mm(70, 120), mm(80, 400), mu(80, 400)]},
  {name: "y-handle-n-flip", brushes: [Y()], apply: [["#gy", 0]], steps: [move(0, "#gy", [100, 200]), md("#gy .handle--n", 50, 100), mm(50, 80), mm(50, 250), mm(50, -20), mu(50, -20)]},
  {name: "y-handle-s-center", brushes: [Y()], apply: [["#gy", 0]], steps: [move(0, "#gy", [100, 200]), md("#gy .handle--s", 50, 200, {alt: true}), mm(50, 220), mm(50, 400), key("keyup", 18), mm(50, 150), key("keydown", 18), mm(50, 0), mu(50, 0)]},
  {name: "y-drag-space", brushes: [Y()], apply: [["#gy", 0]], steps: [move(0, "#gy", [100, 200]), md("#gy .selection", 50, 150), mm(50, 170), key("keydown", 32), key("keydown", 16), key("keyup", 16), mm(50, 500), mu(50, 500)]},
  // --- brush (2-D) ---
  {name: "xy-draw", brushes: [XY()], apply: [["#gxy", 0]], steps: [md("#gxy .overlay", 300, 250), mm(200, 150), mm(101, 77), mm(10, 10), mm(2000, 2000), mu(2000, 2000), bsel("#gxy")]},
  ...["nw", "ne", "se", "sw", "n", "e", "s", "w"].map(h => ({name: `xy-handle-${h}`, brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), md(`#gxy .handle--${h}`, 200, 200), mm(230, 190), mm(-100, -100), mm(1000, 1000), mm(150, 170), mu(150, 170)]})),
  {name: "xy-drag-clamp", brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), md("#gxy .selection", 200, 200), mm(250, 230), mm(5000, -5000), mm(-5000, 5000), mu(-5000, 5000)]},
  {name: "xy-shift-lock-x", brushes: [XY()], apply: [["#gxy", 0]], steps: [md("#gxy .overlay", 100, 100, {shift: true}), mm(110, 150), mm(200, 300), key("keyup", 16), mm(210, 310), key("keydown", 16), mm(220, 400), mu(220, 400)]},
  {name: "xy-shift-lock-y", brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), md("#gxy .selection", 200, 200, {shift: true}), mm(260, 210), mm(300, 400), mu(300, 400)]},
  {name: "xy-shift-handle-n", brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), md("#gxy .handle--n", 200, 200, {shift: true}), mm(260, 210), key("keydown", 16), mm(300, 400), mu(300, 400)]},
  {name: "xy-alt-center", brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), md("#gxy .handle--se", 330, 280, {alt: true}), mm(350, 300), mm(500, 500), key("keyup", 18), mm(360, 290), key("keydown", 18), mm(100, 100), mu(100, 100)]},
  {name: "xy-space-then-alt", brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), md("#gxy .handle--nw", 130, 120), mm(150, 140), key("keydown", 32), mm(170, 150), key("keyup", 32, {alt: true}), mm(180, 170), key("keydown", 32), mm(190, 175), key("keyup", 32), mm(200, 180), key("keydown", 18), key("keydown", 32), mm(210, 190), key("keyup", 32), mu(210, 190)]},
  {name: "xy-meta-alt", brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), md("#gxy .selection", 200, 200, {meta: true, alt: true}), mm(250, 260), mu(250, 260)]},
  {name: "xy-keymodifiers-false", brushes: [XY({keyModifiers: false})], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), md("#gxy .selection", 200, 200, {meta: true, alt: true, shift: true}), mm(250, 260), key("keydown", 32), key("keydown", 18), mm(260, 270), mu(260, 270), md("#gxy .handle--e", 200, 200, {alt: true}), mm(250, 200), mu(250, 200)]},
  {name: "xy-pointer", brushes: [XY({listen: ["pointer", "pointerThis"]})], apply: [["#gxy", 0]], steps: [md("#gxy .overlay", 100, 100), mm(110, 150), mu(110, 150)]},
  // --- filter / extent / handleSize ---
  {name: "filter-default", brushes: [X()], apply: [["#gx", 0]], steps: [md("#gx .overlay", 60, 20, {ctrl: true}), md("#gx .overlay", 60, 20, {button: 2}), md("#gx .overlay", 60, 20, {button: 1}), mm(100, 20), mu(100, 20)]},
  {name: "filter-false", brushes: [X({filter: "false"})], apply: [["#gx", 0]], steps: [md("#gx .overlay", 60, 20), mm(100, 20), mu(100, 20)]},
  {name: "filter-true", brushes: [X({filter: "true"})], apply: [["#gx", 0]], steps: [md("#gx .overlay", 60, 20, {ctrl: true, button: 2}), mm(100, 20), mu(100, 20)]},
  {name: "filter-custom", brushes: [XY({filter: "noShift"})], apply: [["#gxy", 0]], steps: [md("#gxy .overlay", 60, 60, {shift: true}), md("#gxy .overlay", 60, 60, {ctrl: true}), mm(100, 100), mu(100, 100)]},
  {name: "extent-constant", brushes: [XY({extent: [[10, 20], [200, 150]]})], apply: [["#gxy", 0]], steps: [md("#gxy .overlay", 100, 100), mm(1000, 1000), mm(-1000, -1000), mu(-1000, -1000)]},
  {name: "extent-function", brushes: [X({extent: "fn:byIndex"})], apply: [["#gm1, #gm2", 0]], steps: [md("#gm2 .overlay", 100, 300), mm(500, 300), mu(500, 300), md("#gm1 .overlay", 20, 20), mm(-50, 20), mu(-50, 20)]},
  {name: "extent-thirds", brushes: [XY({extent: "fn:third"})], apply: [["#gv2", 0]], steps: [md("#gv2 .overlay", 10, 10), mm(50, 70), mm(200, 300), mu(200, 300), move(0, "#gv2", [[0.1, 0.2], [0.3, 0.7]])]},
  {name: "extent-change-recall", brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [350, 280]]), {op: "extent", brush: 0, value: [[0, 0], [100, 100]]}, {op: "call", brush: 0, target: "#gxy"}, md("#gxy .handle--se", 200, 200), mm(250, 250), mu(250, 250), {op: "extent", brush: 0, value: [[0, 0]]}, {op: "extent", brush: 0, value: null}, {op: "attr", target: "#svg", name: "width", value: "123.5"}, {op: "call", brush: 0, target: "#gxy"}]},
  {name: "extent-default-viewbox", brushes: [XY()], apply: [["#gv", 0]], steps: [md("#gv .overlay", 50, 50), mm(80, 90), mm(1000, 1000), mu(1000, 1000), {op: "attr", target: "#svg2", name: "viewBox", value: "-5 -5 50 60"}, {op: "call", brush: 0, target: "#gv"}, md("#gv .handle--nw", 0, 0), mm(-100, -100), mu(-100, -100)]},
  {name: "handle-size", brushes: [XY({handleSize: 10})], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[50, 40], [150, 120]]), {op: "handleSize", brush: 0, value: 2.5}, move(0, "#gxy", [[51, 41], [149, 119]]), {op: "call", brush: 0, target: "#gxy"}]},
  {name: "recall-other-dimension", brushes: [X(), Y(), XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [100, 200]), {op: "call", brush: 1, target: "#gxy"}, bsel("#gxy"), move(1, "#gxy", [10, 20]), {op: "call", brush: 2, target: "#gxy"}, bsel("#gxy"), md("#gxy .handle--sw", 100, 100), mm(110, 120), mu(110, 120), {op: "call", brush: 0, target: "#gxy"}, bsel("#gxy")]},
  // --- programmatic moves on selections ---
  {name: "move-selection", brushes: [X(), XY()], apply: [["#gx", 0], ["#gm1, #gm2", 1]], steps: [move(0, "#gx", [10, 50], "custom"), move(0, "#gx", [80, 20]), move(0, "#gx", [5]), move(0, "#gx", "fn:x"), {op: "clear", brush: 0, target: "#gx", event: "custom"}, bsel("#gx"), move(1, "#gm1, #gm2", "fn:xy"), move(1, "#gm1, #gm2", [[1, 2], [3, 4]]), move(1, "#gm1", [[1, 2]]), move(1, "#gm1", "fn:nul"), {op: "clear", brush: 1, target: "#gm2"}, move(0, "#gy", [1, 2]), bsel("#gm1"), bsel("#svg"), bsel("#div")]},
  {name: "move-in-brush-listener", brushes: [XY({listen: ["moveInBrush"], moveValue: [[5, 6], [70, 80]]})], apply: [["#gxy", 0]], steps: [md("#gxy .overlay", 100, 100), mm(150, 150), mm(160, 170), mu(160, 170)]},
  {name: "move-in-start-listener", brushes: [X({listen: ["moveInStart"], moveValue: [30, 30]})], apply: [["#gx", 0]], steps: [md("#gx .overlay", 100, 100), mu(100, 100), md("#gx .overlay", 100, 100), mm(150, 100), mu(150, 100)]},
  // --- transitions ---
  {name: "transition-x-linear", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [10, 50]), tmove(0, "#gx", [100, 210], {duration: 100, linear: true}), adv(17), adv(17), adv(17), adv(17), adv(17), adv(17), adv(17), adv(17), bsel("#gx")]},
  {name: "transition-xy-cubic", brushes: [XY()], apply: [["#gxy", 0]], steps: [move(0, "#gxy", [[10, 20], [30, 40]]), tmove(0, "#gxy", [[100, 110], [123.4, 155.5]], {duration: 70}), adv(10), adv(10), adv(10), adv(10), adv(10), adv(10), adv(10), adv(10), adv(10), adv(10), adv(10), adv(10)]},
  {name: "transition-from-null", brushes: [Y()], apply: [["#gy", 0]], steps: [tmove(0, "#gy", [100, 200], {duration: 50}), adv(17), adv(17), adv(100)]},
  {name: "transition-to-null", brushes: [Y()], apply: [["#gy", 0]], steps: [move(0, "#gy", [100, 200]), {op: "tclear", brush: 0, target: "#gy", duration: 50}, adv(17), adv(17), adv(100)]},
  {name: "transition-function-multi", brushes: [XY()], apply: [["#gm1, #gm2", 0]], steps: [move(0, "#gm1, #gm2", [[0, 0], [10, 10]]), tmove(0, "#gm1, #gm2", "fn:xy", {duration: 40, linear: true}), adv(17), adv(17), adv(17), adv(17)]},
  {name: "transition-interrupted-by-gesture", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [10, 50]), tmove(0, "#gx", [100, 210], {duration: 100}), adv(17), adv(17), md("#gx .overlay", 300, 20), mm(320, 20), adv(17), mu(320, 20), adv(100)]},
  {name: "transition-cancelled-by-move", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [10, 50]), tmove(0, "#gx", [100, 210], {duration: 100, delay: 50}), adv(17), move(0, "#gx", [1, 2]), adv(100), tmove(0, "#gx", [100, 210], {duration: 100}), adv(17), adv(17), {op: "interrupt", target: "#gx"}, adv(100)]},
  {name: "transition-during-gesture", brushes: [X()], apply: [["#gx", 0]], steps: [move(0, "#gx", [10, 50]), md("#gx .handle--e", 60, 20), mm(100, 20), tmove(0, "#gx", [200, 300], {duration: 34, linear: true}), adv(17), mm(110, 20), adv(17), adv(17), mm(120, 20), mu(120, 20)]},
  // --- multiple brushes ---
  {name: "two-brushes", brushes: [X(), Y()], apply: [["#gx", 0], ["#gy", 1]], steps: [md("#gx .overlay", 60, 20), mm(100, 20), md("#gy .overlay", 50, 50), mm(150, 150), mu(150, 150), mm(200, 200), mu(200, 200), click(1, 1), adv(1), bsel("#gx"), bsel("#gy")]},
  {name: "one-brush-two-nodes", brushes: [XY()], apply: [["#gm1, #gm2", 0]], steps: [md("#gm1 .overlay", 10, 10), mm(50, 50), mu(50, 50), md("#gm2 .overlay", 10, 250), mm(60, 260), mu(60, 260), bsel("#gm1"), bsel("#gm2")]},
  // --- touch ---
  {name: "touch-single", brushes: [X({touchable: true})], apply: [["#gx", 0]], steps: [touch("touchstart", "#gx .overlay", [[1, 60, 20]], [[1, 60, 20]]), touch("touchmove", "#gx .overlay", [[1, 100, 20]], [[1, 100, 20]]), touch("touchmove", "#gx .overlay", [[1, 140, 20]], [[1, 140, 20]]), touch("touchend", "#gx .overlay", [], [[1, 140, 20]]), md("#gx .overlay", 10, 10), mu(10, 10), adv(499), md("#gx .overlay", 10, 10), adv(1), md("#gx .overlay", 10, 10), mm(30, 10), mu(30, 10)]},
  {name: "touch-two-fingers-x", brushes: [X({touchable: true})], apply: [["#gx", 0]], steps: [touch("touchstart", "#gx .overlay", [[1, 60, 20], [2, 160, 30]], [[1, 60, 20], [2, 160, 30]]), touch("touchmove", "#gx .overlay", [[1, 50, 20], [2, 160, 30]], [[1, 50, 20]]), touch("touchmove", "#gx .overlay", [[1, 50, 20], [2, 250, 30]], [[2, 250, 30]]), touch("touchend", "#gx .overlay", [[2, 250, 30]], [[1, 50, 20]]), touch("touchmove", "#gx .overlay", [[2, 260, 30]], [[2, 260, 30]]), touch("touchend", "#gx .overlay", [], [[2, 260, 30]]), adv(600)]},
  {name: "touch-two-fingers-y", brushes: [Y({touchable: true})], apply: [["#gy", 0]], steps: [touch("touchstart", "#gy .overlay", [[7, 60, 200], [8, 160, 30]], [[7, 60, 200], [8, 160, 30]]), touch("touchend", "#gy .overlay", [], [[7, 60, 200], [8, 160, 30]]), adv(600)]},
  {name: "touch-two-fingers-x-end-at-once", brushes: [X({touchable: true})], apply: [["#gx", 0]], steps: [touch("touchstart", "#gx .overlay", [[1, 60, 20], [2, 160, 30]], [[1, 60, 20], [2, 160, 30]]), touch("touchend", "#gx .overlay", [], [[1, 60, 20], [2, 160, 30]]), adv(600)]},
  {name: "touch-two-fingers-xy", brushes: [XY({touchable: true})], apply: [["#gxy", 0]], steps: [touch("touchstart", "#gxy .overlay", [[1, 300, 300], [2, 100, 120]], [[1, 300, 300], [2, 100, 120]]), touch("touchmove", "#gxy .overlay", [[1, 50, 60], [2, 100, 120]], [[1, 50, 60]]), touch("touchcancel", "#gxy .overlay", [], [[1, 50, 60], [2, 100, 120]]), adv(600)]},
  {name: "touch-second-start", brushes: [XY({touchable: true})], apply: [["#gxy", 0]], steps: [touch("touchstart", "#gxy .overlay", [[1, 100, 100]], [[1, 100, 100]]), touch("touchmove", "#gxy .overlay", [[1, 150, 150]], [[1, 150, 150]]), touch("touchstart", "#gxy .selection", [[1, 150, 150], [2, 200, 200]], [[2, 200, 200]]), touch("touchmove", "#gxy .selection", [[1, 150, 150], [2, 220, 230]], [[2, 220, 230]]), touch("touchend", "#gxy .selection", [[2, 220, 230]], [[1, 150, 150]]), touch("touchend", "#gxy .selection", [], [[2, 220, 230]]), adv(250), touch("touchstart", "#gxy .overlay", [[3, 10, 10]], [[3, 10, 10]], {shift: true, alt: true}), touch("touchmove", "#gxy .overlay", [[3, 40, 20]], [[3, 40, 20]]), touch("touchend", "#gxy .overlay", [], [[3, 40, 20]]), adv(250), adv(250)]},
  {name: "touch-without-gesture", brushes: [X({touchable: true})], apply: [["#gx", 0]], steps: [touch("touchmove", "#gx .overlay", [[1, 1, 1]], [[1, 1, 1]]), touch("touchend", "#gx .overlay", [], [[1, 1, 1]]), md("#gx .overlay", 10, 10), touch("touchmove", "#gx .overlay", [[1, 1, 1]], [[1, 1, 1]]), mu(10, 10)]},
  {name: "touch-not-touchable", brushes: [X({touchable: false})], apply: [["#gx", 0]], steps: [touch("touchstart", "#gx .overlay", [[1, 60, 20]], [[1, 60, 20]]), touch("touchend", "#gx .overlay", [], [[1, 60, 20]])]},
  {name: "touch-default-navigator", touch: "navigator", brushes: [X()], apply: [["#gx", 0]], steps: [touch("touchstart", "#gx .overlay", [[1, 60, 20]], [[1, 60, 20]]), touch("touchend", "#gx .overlay", [], [[1, 60, 20]]), adv(500)]},
  {name: "touch-default-element", touch: "element", brushes: [XY()], apply: [["#gxy, #gx", 0]], steps: [touch("touchstart", "#gxy .overlay", [[1, 60, 70]], [[1, 60, 70]]), touch("touchmove", "#gxy .overlay", [[1, 90, 100]], [[1, 90, 100]]), touch("touchend", "#gxy .overlay", [], [[1, 90, 100]]), adv(500)]},
  {name: "touch-default-none", brushes: [X()], apply: [["#gx", 0]], steps: [touch("touchstart", "#gx .overlay", [[1, 60, 20]], [[1, 60, 20]])]},
  // --- odd targets and errors ---
  {name: "mousedown-on-group", brushes: [X(), XY()], apply: [["#gx", 0], ["#gxy", 1]], steps: [md("#gx", 10, 10), mu(10, 10), md("#gxy", 10, 10), mu(10, 10), move(1, "#gxy", [[50, 40], [150, 120]]), md("#gxy", 200, 200), mm(250, 250), mu(250, 250)]},
  {name: "mousedown-on-handle-without-selection", brushes: [X()], apply: [["#gx", 0]], steps: [md("#gx .handle--e", 10, 10), mu(10, 10), move(0, "#gx", [1, 2])]},
  {name: "errors", brushes: [XY(), X()], apply: [["#gxy", 0]], steps: [{op: "extent", brush: 0, value: [[0, 0]]}, {op: "extent", brush: 0, value: []}, {op: "extent", brush: 0, value: null}, {op: "extent", brush: 0, value: [[0], [1, 2, 3]]}, {op: "call", brush: 0, target: "#gxy"}, move(0, "#gxy", [[1, 2]]), move(1, "#gx", [1, 2]), move(0, "#gm1", [[1, 2], [3, 4]])]},
  {name: "selectstart-path", selectstart: true, brushes: [XY()], apply: [["#gxy", 0]], steps: [md("#gxy .overlay", 100, 100), {op: "event", type: "selectstart", target: "#gxy"}, {op: "event", type: "dragstart", target: "#gxy"}, mm(120, 120), mu(120, 120), click(1, 1), adv(1)]},
  {name: "mouse-on-window", brushes: [X()], apply: [["#gx", 0]], steps: [md("#gx .overlay", 60, 20), mm(80, 20, {target: "window"}), key("keydown", 32, {target: "window"}), mm(90, 20, {target: "window"}), mu(90, 20, {target: "window"}), click(90, 20)]},
];

const out = scenarios.map(run);
writeFileSync(new URL("scenarios.json", pathToFileURL(cwd + "/../../tests/D3.Tests/Brush/data/")), JSON.stringify(scenarios, null, 1) + "\n");
writeFileSync(new URL("brush-logs.json", pathToFileURL(cwd + "/../../tests/D3.Tests/Brush/data/")), JSON.stringify(out, null, 1) + "\n");
console.log(`wrote ${out.length} scenarios, ${out.reduce((n, s) => n + s.log.length, 0)} log lines`);
