// Generates tests/D3.Tests/Drag/data/drag-logs.json from scenarios.json by running real d3-drag 3.0.1 in jsdom 21.
// Run from the JS reference environment (it has d3@7.9.2 and jsdom in node_modules):
//   cd .work/jsref && node ../../tests/D3.Tests/Drag/data/gen-drag-logs.mjs   (or the working copy .work/Drag/gen.mjs)
import {createRequire} from "node:module";
import {readFileSync, writeFileSync} from "node:fs";
import {pathToFileURL} from "node:url";
const cwd = process.cwd();
const require = createRequire(cwd + "/");
const {JSDOM} = require("jsdom");
const d3 = await import(pathToFileURL(cwd + "/node_modules/d3-drag/dist/d3-drag.mjs"));
const d3s = await import(pathToFileURL(cwd + "/node_modules/d3-selection/dist/d3-selection.mjs"));
const dataDir = pathToFileURL(cwd + "/../../tests/D3.Tests/Drag/data/");
const scenarios = JSON.parse(readFileSync(new URL("scenarios.json", dataDir)));

// ---- deterministic fake timers (global setTimeout/clearTimeout, as d3-drag calls them) ----
let now = 0, seq = 0, timers = [];
globalThis.setTimeout = (f, ms) => { const id = ++seq; timers.push({id, f, t: now + Math.max(0, +ms || 0), seq: id}); return id; };
globalThis.clearTimeout = id => { timers = timers.filter(t => t.id !== id); };
function advance(ms) {
  const end = now + ms;
  for (;;) {
    const due = timers.filter(t => t.t <= end).sort((a, b) => a.t - b.t || a.seq - b.seq);
    if (!due.length) break;
    const t = due[0];
    timers = timers.filter(x => x !== t);
    now = t.t;
    t.f();
  }
  now = end;
}
const realNavigator = Object.getOwnPropertyDescriptor(globalThis, "navigator");

const HTML = `<!DOCTYPE html><html><head></head><body><div id="box"><div id="a"></div><div id="b"></div><div id="outer"><div id="inner"></div></div></div><svg id="svg"><g id="g"><circle id="c"></circle></g></svg></body></html>`;
const IDS = ["body", "box", "a", "b", "outer", "inner", "svg", "g", "c"];
const TYPES = ["mousedown", "mousemove", "mouseup", "click", "touchstart", "touchmove", "touchend", "touchcancel", "dragstart", "selectstart"];
const RECTS = {body: [8, 8, 0, 0], box: [100, 50, 2, 3], outer: [150, 70, 1, 1]};
const CTMS = {svg: [1, 0, 0, 1, 20, 10], g: [2, 0, 0, 2, 30, 40], c: [2, 0, 0, 2, 30, 40]};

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
function name(n) { return n == null ? String(n) : n.id ? n.id : n.nodeName ? n.nodeName : n === n.window ? "window" : "?"; }
function dname(d) { return d == null ? String(d) : d.name; }
function sdesc(s) { return s === undefined ? "undefined" : s === null ? "null" : s.name !== undefined ? `${s.name}(${str(s.x)},${str(s.y)})` : `{${str(s.x)},${str(s.y)}}`; }

function run(sc) {
  now = 0; seq = 0; timers = [];
  const dom = new JSDOM(HTML);
  const {window} = dom, document = window.document, root = document.documentElement;
  const el = id => id === "body" ? document.body : document.getElementById(id);
  const log = [];
  if (sc.selectstart) root.onselectstart = null; // makes "onselectstart" in root true, as in browsers
  if (sc.touch === "element") for (const id of ["a", "b", "outer", "inner", "c"]) el(id).ontouchstart = null;
  if (sc.touch === "navigator") Object.defineProperty(globalThis, "navigator", {value: {maxTouchPoints: 2}, configurable: true, writable: true});
  else Object.defineProperty(globalThis, "navigator", realNavigator);
  // geometry stubs
  for (const id of IDS) {
    const r = RECTS[id] || [0, 0, 0, 0];
    el(id).getBoundingClientRect = () => ({left: r[0], top: r[1], x: r[0], y: r[1], width: 0, height: 0, right: r[0], bottom: r[1]});
    Object.defineProperty(el(id), "clientLeft", {value: r[2], configurable: true});
    Object.defineProperty(el(id), "clientTop", {value: r[3], configurable: true});
    if (CTMS[id]) el(id).getScreenCTM = () => new Matrix(...CTMS[id]);
  }
  el("svg").createSVGPoint = () => new Point();
  // data
  el("a").__data__ = {name: "a", x: 10, y: 20};
  el("outer").__data__ = {name: "outer", x: 0, y: 0};
  el("c").__data__ = {name: "c", x: 5, y: 7};

  const drags = sc.drags.map((cfg, k) => {
    const drag = d3.drag();
    if (cfg.clickDistance !== undefined) drag.clickDistance(cfg.clickDistance);
    if (cfg.filter === "false") drag.filter(false);
    if (cfg.filter === "true") drag.filter(true);
    const touchable = cfg.touchable !== undefined ? cfg.touchable : sc.touchable;
    if (touchable !== undefined) drag.touchable(touchable);
    if (cfg.container === "null") drag.container(null);
    if (cfg.container === "body") drag.container(document.body);
    if (cfg.container === "grandparent") drag.container(function() { return this.parentNode.parentNode; });
    if (cfg.subject === "null") drag.subject(null);
    if (cfg.subject === "fixed") drag.subject({name: "fixed", x: 1000, y: 2000});
    if (cfg.subject === "noxy") drag.subject({name: "noxy"});
    if (cfg.subject === "datumOrNull") drag.subject((event, d) => d == null ? null : d);
    // logging wrappers
    const filter = drag.filter(), container = drag.container(), subject = drag.subject();
    drag.filter(function(event, d) { const r = filter.call(this, event, d); log.push(`F${k} this=${name(this)} ev=${event.type} d=${dname(d)} -> ${!!r}`); return r; });
    drag.container(function(event, d) { const r = container.call(this, event, d); log.push(`C${k} this=${name(this)} ev=${event.type} d=${dname(d)} -> ${name(r)}`); return r; });
    drag.subject(function(event, d) {
      const r = subject.call(this, event, d);
      log.push(`S${k} this=${name(this)} type=${event.type} id=${str(event.identifier)} active=${event.active} x=${str(event.x)} y=${str(event.y)} dx=${event.dx} dy=${event.dy} s=${sdesc(event.subject)} src=${event.sourceEvent.type} tgt=${event.target === drag} d=${dname(d)} -> ${sdesc(r)}`);
      return r;
    });
    const listen = cfg.listen || [];
    let first = true;
    const listener = function(event, d) {
      log.push(`L${k} ${event.type} this=${name(this)} d=${dname(d)} id=${str(event.identifier)} active=${event.active} x=${str(event.x)} y=${str(event.y)} dx=${str(event.dx)} dy=${str(event.dy)} s=${sdesc(event.subject)} tgt=${event.target === drag} src=${event.sourceEvent.type}`);
      if (listen.includes("pointer")) { const p = d3s.pointer(event); log.push(`P${k} ${str(p[0])},${str(p[1])}`); }
      if (listen.includes("mutate") && event.type === "drag") { event.subject.x = event.x; event.subject.y = event.y; }
      if (listen.includes("eventOn") && event.type === "start") {
        const extra = function(e, dd) { log.push(`X${k} ${e.type} this=${name(this)} d=${dname(dd)} x=${str(e.x)} same=${e === event}`); };
        const r = event.on("drag.extra end.extra", extra);
        log.push(`E${k} returnsEvent=${r === event} get=${event.on("drag.extra") === extra} getLog=${typeof event.on("end.log")} globalExtra=${typeof drag.on("drag.extra")}`);
        event.on("end.log", null);
      }
      if (listen.includes("offGlobal") && event.type === "start" && first) {
        first = false;
        const r = drag.on("drag.log", null);
        log.push(`O${k} returnsDrag=${r === drag} get=${typeof drag.on("drag.log")}`);
      }
    };
    drag.on("start.log drag.log end.log", listener);
    return drag;
  });
  for (const [id, k] of sc.apply) d3s.select(el(id)).call(drags[k]);

  // probes (registered after the behaviours)
  let reached = [];
  const targets = [["window", window], ...IDS.map(id => [id, el(id)])];
  for (const [id, t] of targets) for (const type of TYPES) t.addEventListener(type, () => reached.push(id));

  const winOn = () => (window.__on || []).map(o => `${o.type}.${o.name}${o.options && o.options.capture ? "!" : ""}`).join(",");
  const state = () => `moz=${root.style.MozUserSelect ?? ""} noselect=${root.__noselect ?? ""} win=[${winOn()}] timers=${timers.length}`;

  sc.steps.forEach((step, i) => {
    reached = [];
    let ev = null, head;
    switch (step.op) {
      case "mouse":
        ev = new window.MouseEvent(step.type, {bubbles: true, cancelable: true, view: window, clientX: step.x, clientY: step.y, button: step.button || 0, ctrlKey: !!step.ctrl, shiftKey: !!step.shift});
        break;
      case "touch": {
        ev = new window.TouchEvent(step.type, {bubbles: true, cancelable: true, view: window});
        const touches = step.changed.map(([id, x, y]) => ({identifier: id, clientX: x, clientY: y, pageX: x + 1000, pageY: y + 1000}));
        Object.defineProperty(ev, "changedTouches", {value: touches});
        Object.defineProperty(ev, "touches", {value: touches});
        break;
      }
      case "event":
        ev = new window.Event(step.type, {bubbles: true, cancelable: true});
        break;
      case "advance": advance(step.ms); head = `advance ${step.ms}`; break;
      case "disable": d3.dragDisable(window); head = "dragDisable"; break;
      case "enable": d3.dragEnable(window, step.noclick); head = `dragEnable ${step.noclick}`; break;
    }
    if (ev) {
      log.push(`#${i} ${step.type}@${step.target}`);
      el(step.target).dispatchEvent(ev);
      head = `prevented=${ev.defaultPrevented} reached=[${reached.join(",")}]`;
    } else {
      head = `#${i} ${head}`;
    }
    log.push(`${head} ${state()}`);
  });
  window.close();
  return {name: sc.name, log};
}

const out = scenarios.map(run);
writeFileSync(new URL("drag-logs.json", dataDir), JSON.stringify(out, null, 1) + "\n");
console.log(`wrote ${out.length} scenarios, ${out.reduce((n, s) => n + s.log.length, 0)} log lines`);
