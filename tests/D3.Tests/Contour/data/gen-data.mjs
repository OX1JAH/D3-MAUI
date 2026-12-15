// Generates tests/D3.Tests/Contour/data/extra-*.json: expected values from d3-contour 4.0.3 (d3@7.9.2).
// Run from d3-main/ (so the d3-* packages resolve):
//   cd d3-main && node --input-type=module < ../tests/D3.Tests/Contour/data/gen-data.mjs
// Output is deterministic (seeded LCG). Numbers are written as JSON numbers when finite and not -0; otherwise as
// the strings "NaN", "Infinity", "-Infinity", "-0". JS null is written as null.
import {writeFileSync, readFileSync} from "node:fs";
import {contours, contourDensity} from "d3-contour";
import {max, extent} from "d3-array";
import {tsvParse, autoType} from "d3-dsv";
import {scaleLinear} from "d3-scale";

const out = new URL("../tests/D3.Tests/Contour/data/", "file://" + process.cwd() + "/");

function enc(x) {
  if (x === null) return null;
  if (typeof x === "number") {
    if (Number.isNaN(x)) return "NaN";
    if (x === Infinity) return "Infinity";
    if (x === -Infinity) return "-Infinity";
    if (Object.is(x, -0)) return "-0";
    return x;
  }
  if (Array.isArray(x) || ArrayBuffer.isView(x)) return Array.from(x, enc);
  if (typeof x === "object") return Object.fromEntries(Object.entries(x).map(([k, v]) => [k, enc(v)]));
  return x;
}

// Numerical Recipes LCG on 32 bits -> [0, 1).
function lcg(seed) {
  let s = seed >>> 0;
  return () => (s = (Math.imul(s, 1664525) + 1013904223) >>> 0) / 4294967296;
}

function geom(c) {
  return {value: c.value, coordinates: c.coordinates};
}

// ---------- grids ----------
const grids = [];
function grid(name, width, height, values) {
  grids.push({name, width, height, values});
}

{
  const r = lcg(1);
  grid("random20x15", 20, 15, Array.from({length: 20 * 15}, r));
}
{
  const r = lcg(42);
  grid("random37x23", 37, 23, Array.from({length: 37 * 23}, () => r() * 200 - 100));
}
{
  // Goldstein–Price, as in the README example (log scale).
  const n = 64, m = 48, values = new Array(n * m);
  for (let j = 0.5, k = 0; j < m; ++j) {
    for (let i = 0.5; i < n; ++i, ++k) {
      values[k] = goldsteinPrice(i / n * 4 - 2, 1 - j / m * 3);
    }
  }
  grid("goldsteinPrice64x48", n, m, values.map(v => Math.log(v)));
}
{
  const n = 30, m = 20, values = new Array(n * m);
  for (let j = 0, k = 0; j < m; ++j) {
    for (let i = 0; i < n; ++i, ++k) {
      values[k] = Math.sin(i / n * 2 * Math.PI) * Math.cos(j / m * 3 * Math.PI);
    }
  }
  grid("sinCos30x20", n, m, values);
}
{
  // invalid values sprinkled in
  const r = lcg(7), n = 25, m = 18, values = [];
  for (let k = 0; k < n * m; ++k) {
    const u = r(), v = r() * 10;
    values.push(u < 0.05 ? NaN : u < 0.1 ? null : u < 0.14 ? Infinity : u < 0.18 ? -Infinity : v);
  }
  grid("invalid25x18", n, m, values);
}
{
  // flat regions and exact ties with integer thresholds
  const r = lcg(99), n = 16, m = 12, values = [];
  for (let j = 0; j < m; ++j) {
    for (let i = 0; i < n; ++i) {
      values.push(i > 3 && i < 10 && j > 2 && j < 8 ? 5 : Math.floor(r() * 4) * 2);
    }
  }
  grid("flat16x12", n, m, values);
}
{
  // null in the first cell of the last row (JS coerces it to 0 there), plus negative values
  const r = lcg(5), n = 6, m = 5, values = Array.from({length: n * m}, () => r() * 4 - 3);
  values[(m - 1) * n] = null;
  values[0] = null;
  grid("lastRowNull6x5", n, m, values);
}
{
  const r = lcg(11);
  grid("row1x9", 1, 9, Array.from({length: 9}, r));
  grid("col9x1", 9, 1, Array.from({length: 9}, r));
  grid("tiny2x2", 2, 2, [0, 1, 1, 0]);
  grid("short5x5", 5, 5, Array.from({length: 20}, r)); // fewer values than width × height
  grid("long4x3", 4, 3, Array.from({length: 17}, r)); // more values than width × height
  grid("allNaN4x4", 4, 4, Array.from({length: 16}, () => NaN));
  grid("constant4x4", 4, 4, Array.from({length: 16}, () => 3));
  grid("pow2count8x8", 8, 8, Array.from({length: 64}, r)); // Sturges with count = 64 = 2^6
  grid("checker7x6", 7, 6, Array.from({length: 42}, (_, k) => ((k % 7) + Math.floor(k / 7)) % 2));
}

function goldsteinPrice(x, y) {
  return (1 + Math.pow(x + y + 1, 2) * (19 - 14 * x + 3 * x * x - 14 * y + 6 * x * y + 3 * y * y))
      * (30 + Math.pow(2 * x - 3 * y, 2) * (18 - 32 * x + 12 * x * x + 48 * y - 36 * x * y + 27 * y * y));
}

// Threshold specs (the C# test maps each name to the same function).
const thresholdSpecs = {
  "default": null,
  "count5": 5,
  "count20": 20,
  "array": values => { const e = extent(values.filter(isFinite)); return e[0] === undefined ? [0.5, 0, 1] : [e[1] * 0.7 + e[0] * 0.3, e[0], (e[0] + e[1]) / 2, e[0] * 0.9 + e[1] * 0.1, (e[0] + e[1]) / 2]; },
  "fnCount7": () => () => 7,
  "fnArray": () => values => [values.length % 3, 0.25, -1, 0.75]
};

const contourCases = [];
for (const g of grids) {
  for (const smooth of [true, false]) {
    for (const [tname, spec] of Object.entries(thresholdSpecs)) {
      const c = contours().size([g.width, g.height]).smooth(smooth);
      const arr = tname === "array" ? spec(g.values) : undefined;
      if (tname === "array") c.thresholds(arr);
      else if (typeof spec === "function") c.thresholds(spec());
      else if (spec !== null) c.thresholds(spec);
      const result = c(g.values);
      contourCases.push({grid: g.name, smooth, thresholds: tname, thresholdValues: arr, result: result.map(geom)});
    }
    // single contours
    const c = contours().size([g.width, g.height]).smooth(smooth);
    const finite = g.values.filter(v => v !== null && isFinite(v));
    const e = finite.length ? extent(finite) : [0, 1];
    for (const t of [e[0], (e[0] + e[1]) / 2, e[1], e[0] - 1, 0]) {
      contourCases.push({grid: g.name, smooth, single: t, result: [geom(c.contour(g.values, t))]});
    }
  }
}

writeFileSync(new URL("extra-contours.json", out), JSON.stringify(enc({
  grids,
  cases: contourCases
})));

// ---------- density ----------
const pointSets = [];
{
  const r = lcg(3);
  pointSets.push({name: "random200", points: Array.from({length: 200}, () => [r() * 960, r() * 500])});
}
{
  const r = lcg(8);
  const pts = [];
  for (let i = 0; i < 150; ++i) {
    const cx = i % 2 ? 200 : 600, cy = i % 3 ? 150 : 350;
    pts.push([cx + (r() + r() + r() - 1.5) * 120, cy + (r() + r() + r() - 1.5) * 80, i % 5 === 0 ? -1 : i % 7 === 0 ? 0 : i % 11 === 0 ? NaN : r() * 3]);
  }
  pts.push([-50, 20, 1], [2000, 20, 1], [10, -500, 1], [NaN, 3, 1]); // off-grid points
  pointSets.push({name: "clustersWeighted", points: pts});
}
{
  const r = lcg(21);
  pointSets.push({name: "small", points: Array.from({length: 12}, () => [r() * 300, r() * 200, 1 + r()])});
}

const densitySpecs = [
  {set: "random200"},
  {set: "random200", bandwidth: 10, thresholds: 10},
  {set: "random200", cellSize: 1, bandwidth: 5, size: [400, 300], thresholds: 5},
  {set: "random200", cellSize: 8, thresholds: "fnMaxFrac"},
  {set: "random200", cellSize: 3, thresholds: [1e-6, 5e-7, 2e-6]},
  {set: "clustersWeighted", weight: true},
  {set: "clustersWeighted", weight: true, bandwidth: 40, cellSize: 16, size: [900, 600], thresholds: "fnCount"},
  {set: "clustersWeighted", weight: false, bandwidth: 0, cellSize: 4},
  {set: "small", weight: true, size: [300, 200], bandwidth: 15.5, cellSize: 2},
  {set: "small", weight: "const", size: [300.5, 200.25], bandwidth: 7}
];

function makeDensity(spec, points) {
  const d = contourDensity();
  if (spec.weight === true) d.weight(p => p[2]);
  if (spec.weight === "const") d.weight(2.5);
  if (spec.size) d.size(spec.size);
  if (spec.cellSize !== undefined) d.cellSize(spec.cellSize);
  if (spec.bandwidth !== undefined) d.bandwidth(spec.bandwidth);
  if (spec.thresholds === "fnMaxFrac") {
    const pow4k = Math.pow(d.cellSize(), 2);
    d.thresholds(v => [0.25, 0.5, 0.75].map(f => max(v) * f / pow4k));
  } else if (spec.thresholds === "fnCount") {
    d.thresholds(() => 6);
  } else if (spec.thresholds !== undefined) {
    d.thresholds(spec.thresholds);
  }
  return d;
}

const densityCases = [];
for (const spec of densitySpecs) {
  const points = pointSets.find(s => s.name === spec.set).points;
  const d = makeDensity(spec, points);
  const result = d(points).map(geom);
  const cs = makeDensity(spec, points).contours(points);
  const m = cs.max;
  const singles = [m / 10, m / 2, m * 0.9, m * 2].map(t => geom(cs(t)));
  densityCases.push({spec, size: d.size(), cellSize: d.cellSize(), bandwidth: d.bandwidth(), result, max: m, singles});
}

// faithful (the upstream snapshot data), with the scale positions precomputed
const faithful = tsvParse(readFileSync(new URL("faithful.tsv", out), "utf8"), autoType);
const x = scaleLinear().domain(extent(faithful, d => d.waiting)).nice().rangeRound([40, 960 - 30]);
const y = scaleLinear().domain(extent(faithful, d => d.eruptions)).nice().rangeRound([500 - 30, 20]);
const faithfulPoints = faithful.map(d => [x(d.waiting), y(d.eruptions)]);
const fd = contourDensity().size([960, 500]).bandwidth(30);
const faithfulDefault = fd(faithfulPoints).map(geom);
const faithful30 = contourDensity().size([960, 500]).bandwidth(30).thresholds(30)(faithfulPoints).map(geom);
const fc = contourDensity().size([960, 500]).bandwidth(30).contours(faithfulPoints);

writeFileSync(new URL("extra-density.json", out), JSON.stringify(enc({
  pointSets,
  cases: densityCases,
  faithful: {points: faithfulPoints, default: faithfulDefault, thresholds30: faithful30, max: fc.max, contour0002: geom(fc(0.002))}
})));
