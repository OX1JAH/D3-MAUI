// Generates extra.json: expected values from node d3-interpolate@3.0.2 (d3@7.9.2) for ExtraInterpolateTest.cs.
// Run from the repository root: node tests/D3.Tests/Interpolate/data/gen-extra.mjs   (output is deterministic)
//
// Numbers are written as N(x): String(x), with "-0" for negative zero, so string equality in C# means bit equality.
import {createRequire} from "node:module";
import {writeFileSync} from "node:fs";
import {fileURLToPath} from "node:url";
const require = createRequire(new URL("../../../../d3-main/package.json", import.meta.url));
const d3 = await import(require.resolve("d3-interpolate"));
const c3 = await import(require.resolve("d3-color"));

const N = x => Object.is(x, -0) ? "-0" : String(x);
const T = [-0.5, 0, 0.1, 0.25, 0.5, 0.75, 1, 1.5];
const TN = [...T, NaN, 1 / 3, 0.9999999999999999, 1e-17];
const out = {T: T.map(N), TN: TN.map(N)};

// 1. Numbers: interpolateNumber, interpolateRound, interpolateHue, interpolateDate (as epoch ms).
const numbers = [0, -0, 1, -1, 0.1, 0.2, 10, 42, 2e42, 335, -1e-7, 1e21, 123.456, 359, 361, -180, 720, NaN, Infinity, -Infinity];
const numberPairs = [];
for (const a of numbers) for (const b of numbers) numberPairs.push([a, b]);
out.number = numberPairs.map(([a, b]) => ({a: N(a), b: N(b),
  number: TN.map(t => N(d3.interpolateNumber(a, b)(t))),
  round: TN.map(t => N(d3.interpolateRound(a, b)(t))),
  hue: TN.map(t => N(d3.interpolateHue(a, b)(t)))}));
const dates = [0, 946684800000, 946771200000, -1e12, 8.64e15, -8.64e15 + 1, 1.5, 1234567890123.4];
out.date = [];
for (const a of dates) for (const b of dates) out.date.push({a: N(a), b: N(b), v: TN.map(t => N(+d3.interpolateDate(new Date(a), new Date(b))(t)))});

// 2. Colors. A color argument is a specifier string, null, or [space, channels…, opacity] (constructed color).
const ctor = {rgb: c3.rgb, hsl: c3.hsl, lab: c3.lab, hcl: c3.hcl, cubehelix: c3.cubehelix};
const mk = c => c === null || typeof c === "string" ? c : ctor[c[0]](...c.slice(1).map(Number));
const colors = ["steelblue", "brown", "red", "#f00", "#00f", "transparent", "rgba(70, 130, 180, 1)", "rgba(255, 0, 0, 0.2)",
  "#000", "#fff", "#ccc", "#f60", "#6f0", "purple", "orange", "hsl(10,50%,50%)", "hsl(350,50%,50%)", "rgb(300, -20, 128)",
  "rgba(10, 20, 30, 0.5)", "not a color", null,
  ["hcl", "NaN", "NaN", "0", "1"], ["hcl", "10", "50", "50", "1"], ["hcl", "380", "50", "50", "1"], ["hcl", "-170", "80", "50", "0.3"],
  ["lab", "NaN", "20", "40", "1"], ["lab", "20", "NaN", "40", "1"], ["rgb", "NaN", "20", "40", "1"], ["rgb", "20", "40", "60", "NaN"],
  ["hsl", "NaN", "0", "0.5", "1"], ["hsl", "200", "NaN", "0.5", "1"], ["cubehelix", "NaN", "NaN", "0", "1"], ["cubehelix", "20", "1.5", "0.5", "1"],
  ["cubehelix", "300", "0.5", "0", "1"], ["cubehelix", "-240", "0.5", "1", "1"]];
const colorPairs = [];
for (let i = 0; i < colors.length; ++i) for (let j = 0; j < colors.length; ++j) if ((i * 7 + j * 3) % 4 === 0 || i < 3 || j < 3) colorPairs.push([colors[i], colors[j]]);
const colorFns = {
  rgb: d3.interpolateRgb, rgbGamma22: d3.interpolateRgb.gamma(2.2), rgbGamma05: d3.interpolateRgb.gamma(0.5), rgbGamma3: d3.interpolateRgb.gamma(3),
  hsl: d3.interpolateHsl, hslLong: d3.interpolateHslLong, lab: d3.interpolateLab, hcl: d3.interpolateHcl, hclLong: d3.interpolateHclLong,
  cubehelix: d3.interpolateCubehelix, cubehelixGamma3: d3.interpolateCubehelix.gamma(3), cubehelixGamma05: d3.interpolateCubehelix.gamma(0.5),
  cubehelixLong: d3.interpolateCubehelixLong, cubehelixLongGamma3: d3.interpolateCubehelixLong.gamma(3),
  rgbGammaThenGamma: d3.interpolateRgb.gamma(3).gamma(1), cubehelixGammaThenGamma: d3.interpolateCubehelix.gamma(3).gamma(2),
};
out.color = colorPairs.map(([a, b]) => {
  const r = {a, b};
  for (const [k, f] of Object.entries(colorFns)) r[k] = T.map(t => f(mk(a), mk(b))(t));
  return r;
});

// 3. Splines: interpolateBasis, interpolateBasisClosed, interpolateRgbBasis, interpolateRgbBasisClosed.
const lists = [[], [5], [0, 1], [0, 10, 3], [1, -2, 4, 8, -16], [0.1, 0.2, 0.3, 0.4, 0.5, 0.6], [NaN, 1, 2], [0, Infinity, 2]];
out.basis = lists.map(v => ({values: v.map(N), basis: TN.map(t => N(d3.interpolateBasis(v)(t))), basisClosed: TN.map(t => N(d3.interpolateBasisClosed(v)(t)))}));
const colorLists = [["red"], ["red", "blue"], ["#000", "steelblue", "#fff"], ["purple", "none", "orange", "rgba(10,20,30,0.5)"],
  ["#a50026", "#d73027", "#f46d43", "#fdae61", "#fee08b", "#ffffbf", "#d9ef8b", "#a6d96a", "#66bd63", "#1a9850", "#006837"]];
out.rgbBasis = colorLists.map(c => ({colors: c, basis: TN.map(t => d3.interpolateRgbBasis(c)(t)), basisClosed: TN.map(t => d3.interpolateRgbBasisClosed(c)(t))}));

// 4. Strings.
const strings = [" 10/20 30", "50/10 100 ", "1e+3", "1e+4", "1e-3", "1.e-4", "-1.e-3", "+.5e2", ".1e-2", "top: 1000px;", "top: 1e3px;",
  "M0,0L10,10", "M5.5,-3L1e21,2e-7Z", "foo", "", "rgb(1,2,3)", "translate(10,20) scale(2)", "a1b2c3", "1-2-3", "1..2", "e5 E5 1e 1e+ 1E-2",
  "٣ 3 ３", "0x10 10", "-0 +0 0", "1.5.5", "12abc34", "x 99999999999999999999 y", "1e400 -1e400", "5e-324"];
const stringPairs = [];
for (let i = 0; i < strings.length; ++i) for (let j = 0; j < strings.length; ++j) if ((i + j) % 3 === 0 || i === j + 1) stringPairs.push([strings[i], strings[j]]);
out.string = stringPairs.map(([a, b]) => ({a, b, v: T.map(t => d3.interpolateString(a, b)(t))}));

// 5. Zoom with several rho.
const views = [[0, 0, 1], [10, 0, 8], [0, 0, 1.1], [0, 0, 2], [10, 10, 5], [324.68721096803614, 59.43501602433761, 1.8827137399562621],
  [324.6872108946794, 59.43501601062763, 7.399052110984391], [-50, 120, 0.5], [1000, -1000, 300], [0, 0, 0], [5, 5, NaN]];
const rhos = [null, 0, 0.0001, 0.5, 1, Math.SQRT2, 2, 3];
out.zoom = [];
for (const p0 of views) for (const p1 of views) for (const rho of rhos) {
  const f = rho === null ? d3.interpolateZoom : d3.interpolateZoom.rho(rho);
  const i = f(p0, p1);
  out.zoom.push({p0: p0.map(N), p1: p1.map(N), rho: rho === null ? null : N(rho), duration: N(i.duration), v: T.map(t => i(t).map(N))});
}

// 6. piecewise / quantize / discrete.
out.piecewise = [
  {kind: "number", values: [0, 2, 10].map(N), v: TN.slice(0, 8).map(t => N(d3.piecewise([0, 2, 10])(t)))},
  {kind: "number", values: [5, -5].map(N), v: TN.slice(0, 8).map(t => N(d3.piecewise([5, -5])(t)))},
  {kind: "number", values: [1, 2, 3, 4, 5, 6, 7].map(N), v: TN.slice(0, 8).map(t => N(d3.piecewise([1, 2, 3, 4, 5, 6, 7])(t)))},
  {kind: "string", values: ["a0", "a2", "a10"], v: TN.slice(0, 8).map(t => d3.piecewise(["a0", "a2", "a10"])(t))},
  {kind: "string", values: ["red", "green", "blue"], v: TN.slice(0, 8).map(t => d3.piecewise(["red", "green", "blue"])(t))},
  {kind: "hcl", values: ["red", "green", "blue", "#888"], v: TN.slice(0, 8).map(t => d3.piecewise(d3.interpolateHcl, ["red", "green", "blue", "#888"])(t))},
  {kind: "round", values: [0, 7.5, 3].map(N), v: TN.slice(0, 8).map(t => N(d3.piecewise(d3.interpolateRound, [0, 7.5, 3])(t)))},
];
out.quantize = [1, 2, 3, 5, 7, 10].map(n => ({n, number: d3.quantize(d3.interpolateNumber(-3, 17), n).map(N),
  rgb: d3.quantize(d3.interpolateRgb("steelblue", "brown"), n), cubehelix: d3.quantize(d3.interpolateCubehelixLong("purple", "orange"), n)}));
out.discrete = [[], [7], [0, 1], [1, 2, 3, 4, 5]].map(v => ({values: v.map(N),
  v: TN.map(t => { const x = d3.interpolateDiscrete(v)(t); return x === undefined ? null : N(x); })}));

// 7. The value dispatcher on JSON-representable values (numbers, strings, arrays, objects, null, booleans).
const valuePairs = [[1, 2], ["1", "2"], [" 1", " 2"], ["red", "blue"], [0, "10px"], ["5px", "10px"], [null, "red"],
  [[1, "red", [2]], [3, "blue", [4], "extra"]], [{a: 1, b: "red", c: {d: [1, 2]}}, {a: 3, b: "#00f", c: {d: [3]}, e: "x"}],
  [{}, {"2": 4, "1": 2, "b": 3, "a": 1}], [{"1": 0, "b": 0}, {"b": 10, "x": "y", "1": 10, "0": 5}], [5, null], [5, true],
  [[1, 2], {"0": 3, "1": 4}], [{"0": 3}, [5, 6]], ["abc", [1, 2]], [null, [1, 2]], [0, {a: 1}], [{a: "1"}, {a: "2"}]];
// Results are encoded exactly: numbers {n: N(x)}, objects {o: [[key, value]…]} in property order, undefined "undefined".
const enc = r => typeof r === "number" ? {n: N(r)} : r === undefined ? "undefined" : r === null || typeof r !== "object" ? r
  : Array.isArray(r) ? r.map(enc) : r instanceof Date ? {date: N(+r)} : {o: Object.keys(r).map(k => [k, enc(r[k])])};
out.value = valuePairs.map(([a, b]) => { let i; try { i = d3.interpolate(a, b); } catch (e) { return {a, b, error: e.constructor.name + ": " + e.message}; }
  return {a, b, v: T.map(t => enc(i(t)))}; });

// 8. Transforms. There is no DOM in node: DOMMatrix and the SVG node are stubbed with matrices computed here from the
// spec formulas (CSS: double arguments, sin/cos exact for multiples of 90°, deg → rad by * (Math.PI / 180); SVG:
// float arguments (Math.fround), plain cos/sin), and the real d3-interpolate code does the decomposition and the
// string building.
const D2R = Math.PI / 180;
const mul = (m, n) => [m[0] * n[0] + m[2] * n[1], m[1] * n[0] + m[3] * n[1], m[0] * n[2] + m[2] * n[3], m[1] * n[2] + m[3] * n[3],
  m[0] * n[4] + m[2] * n[5] + m[4], m[1] * n[4] + m[3] * n[5] + m[5]];
const sincos = deg => { const n = deg / 90; if (Number.isInteger(n)) { const k = ((n % 4) + 4) % 4; return [[0, 1], [1, 0], [0, -1], [-1, 0]][k]; } return [Math.sin(deg * D2R), Math.cos(deg * D2R)]; };
const css = {
  translate: (x, y = 0) => [1, 0, 0, 1, x, y], translateX: x => [1, 0, 0, 1, x, 0], translateY: y => [1, 0, 0, 1, 0, y],
  scale: (x, y = x) => [x, 0, 0, y, 0, 0], scaleX: x => [x, 0, 0, 1, 0, 0], scaleY: y => [1, 0, 0, y, 0, 0],
  rotate: a => { const [s, c] = sincos(a); return [c, s, -s, c, 0, 0]; },
  skew: (ax, ay = 0) => [1, Math.tan(ay * D2R), Math.tan(ax * D2R), 1, 0, 0], skewX: a => [1, 0, Math.tan(a * D2R), 1, 0, 0], skewY: a => [1, Math.tan(a * D2R), 0, 1, 0, 0],
  matrix: (a, b, c, d, e, f) => [a, b, c, d, e, f],
};
const F = Math.fround;
const svgRotate = (a, cx = 0, cy = 0) => { const r = F(a) * D2R, c = Math.cos(r), s = Math.sin(r);
  let m = [1, 0, 0, 1, F(cx), F(cy)]; m = mul(m, [c, s, -s, c, 0, 0]); return mul(m, [1, 0, 0, 1, -F(cx), -F(cy)]); };
const svg = {
  translate: (x, y = 0) => [1, 0, 0, 1, F(x), F(y)], scale: (x, y = x) => [F(x), 0, 0, F(y), 0, 0], rotate: svgRotate,
  skewX: a => [1, 0, Math.tan(F(a) * D2R), 1, 0, 0], skewY: a => [1, Math.tan(F(a) * D2R), 0, 1, 0, 0], matrix: (...v) => v.map(F),
};
// Each case: [text, list of [function, args…]] (args in px / deg); null list = identity (none / empty / invalid).
const cssCases = [
  ["", null], ["none", null], ["  NONE  ", null], ["translate(10px, 20px)", [["translate", 10, 20]]], ["translateY(12px) scale(2)", [["translateY", 12], ["scale", 2]]],
  ["translateX(48px) rotate(5deg)", [["translateX", 48], ["rotate", 5]]], ["matrix(1.0, 2.0, 3.0, 4.0, 5.0, 6.0)", [["matrix", 1, 2, 3, 4, 5, 6]]],
  ["translate(3px,90px)", [["translate", 3, 90]]], ["rotate(90deg)", [["rotate", 90]]], ["rotate(-270deg) scale(1, -1)", [["rotate", -270], ["scale", 1, -1]]],
  ["rotate(0.5turn)", [["rotate", 0.5 * 360]]], ["rotate(1rad)", [["rotate", 1 * (180 / Math.PI)]]], ["rotate(100grad)", [["rotate", 100 * (360 / 400)]]],
  ["skewX(30deg) skewY(-10deg)", [["skewX", 30], ["skewY", -10]]], ["skew(20deg, 10deg)", [["skew", 20, 10]]], ["scale(-1)", [["scale", -1]]],
  ["scale(50%, 200%)", [["scale", 0.5, 2]]], ["translate(1in, 2.54cm) scale(0)", [["translate", 96, 2.54 * (96 / 2.54)], ["scale", 0]]],
  ["translate(12pt,1pc)", [["translate", 12 * (96 / 72), 16]]], ["rotate(45deg) translate(100px) scale(2, 0.5) skewX(10deg)", [["rotate", 45], ["translate", 100], ["scale", 2, 0.5], ["skewX", 10]]],
  ["matrix(0, 1, -1, 0, 7, 8)", [["matrix", 0, 1, -1, 0, 7, 8]]], ["matrix(2,0,0,2,0,0)", [["matrix", 2, 0, 0, 2, 0, 0]]], ["scaleX(-2) scaleY(3) rotate(200deg)", [["scaleX", -2], ["scaleY", 3], ["rotate", 200]]],
  ["ROTATE(30DEG)translate(1e1px,-.5e1px)", [["rotate", 30], ["translate", 10, -5]]], ["rotate(0)", [["rotate", 0]]], ["translate(0, 0)", [["translate", 0, 0]]],
];
const svgCases = [
  ["", null], ["foo", null], ["translate(10px)", null], ["translate(10, 20", null], ["translate(10,)", null], ["translate(10 20),", null], ["Rotate(30)", null],
  ["translate(10)", [["translate", 10]]], ["translate(10, 20)", [["translate", 10, 20]]], ["translate(10 20) scale(2)", [["translate", 10, 20], ["scale", 2]]],
  ["rotate(30)", [["rotate", 30]]], ["rotate(30, 10, 10)", [["rotate", 30, 10, 10]]], ["rotate(90)", [["rotate", 90]]], ["rotate(-45 5,5)scale(2,3)", [["rotate", -45, 5, 5], ["scale", 2, 3]]],
  ["skewX(30) skewY(-10)", [["skewX", 30], ["skewY", -10]]], ["matrix(1 2 3 4 5 6)", [["matrix", 1, 2, 3, 4, 5, 6]]], ["matrix(0,1,-1,0,7,8)", [["matrix", 0, 1, -1, 0, 7, 8]]],
  ["translate(0.1, 0.2)", [["translate", 0.1, 0.2]]], ["scale(-1) , translate(+1.5e1-3)", [["scale", -1], ["translate", 15, -3]]], ["  translate(100.7,33.3)  ", [["translate", 100.7, 33.3]]],
  ["scale(.5.5)", [["scale", 0.5, 0.5]]], ["translate(4,5) rotate(30) scale(2)", [["translate", 4, 5], ["rotate", 30], ["scale", 2]]],
];
const build = (fns, list) => list.reduce((m, [f, ...args]) => mul(m, fns[f](...args)), [1, 0, 0, 1, 0, 0]);
const cssMatrices = new Map(cssCases.map(([s, l]) => [s, l && build(css, l)]));
const svgMatrices = new Map(svgCases.map(([s, l]) => [s, l && build(svg, l)]));
globalThis.DOMMatrix = class { constructor(s) { const m = cssMatrices.get(s) ?? [1, 0, 0, 1, 0, 0]; [this.a, this.b, this.c, this.d, this.e, this.f] = m;
  this.isIdentity = m[0] === 1 && m[1] === 0 && m[2] === 0 && m[3] === 1 && m[4] === 0 && m[5] === 0; } };
globalThis.document = {createElementNS: () => { let v; return {setAttribute: (_, x) => { v = x; },
  transform: {baseVal: {consolidate: () => { const m = svgMatrices.get(v); return m ? {matrix: {a: m[0], b: m[1], c: m[2], d: m[3], e: m[4], f: m[5]}} : null; }}}}; }};
const tpairs = cases => { const r = []; for (let i = 0; i < cases.length; ++i) for (let j = 0; j < cases.length; ++j) if ((i * 5 + j) % 3 === 0 || i === 0) r.push([cases[i][0], cases[j][0]]); return r; };
out.transformCss = tpairs(cssCases).map(([a, b]) => ({a, b, v: T.map(t => d3.interpolateTransformCss(a, b)(t))}));
out.transformSvg = tpairs(svgCases).map(([a, b]) => ({a, b, v: T.map(t => d3.interpolateTransformSvg(a, b)(t))}));
out.transformSvg.push({a: null, b: "translate(10, 20)", v: T.map(t => d3.interpolateTransformSvg(null, "translate(10, 20)")(t))});

writeFileSync(fileURLToPath(new URL("extra.json", import.meta.url)), JSON.stringify(out));
console.log(Object.entries(out).map(([k, v]) => `${k}: ${Array.isArray(v) ? v.length : "-"}`).join(", "));
