// Generates expected.json for tests/D3.Tests/Delaunay/ExtraDelaunayTest.cs.
// Run from the repository root:  node tests/D3.Tests/Delaunay/data/gen-data.mjs
//
// It runs the upstream sources (upstream/d3-delaunay/src + upstream/delaunator/index.js, which includes the issue #98
// fix that d3-main/node_modules/delaunator lacks), copied to .work/Delaunay/jsref/ with their bare imports pointed at
// the files in this repository. As a cross-check every case is also run through the published
// d3-main/node_modules/d3-delaunay (dist) and any difference is printed.
//
// Numbers are encoded as JS String(x), except -0 which is "-0" (so the C# side can compare bit for bit).
import fs from "node:fs";
import path from "node:path";
import {fileURLToPath, pathToFileURL} from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, "../../../..");
const jsref = path.join(root, ".work/Delaunay/jsref");
fs.mkdirSync(jsref, {recursive: true});
const rp = pathToFileURL(path.join(root, "d3-main/node_modules/robust-predicates/index.js")).href;
fs.writeFileSync(path.join(jsref, "delaunator.js"),
  fs.readFileSync(path.join(root, "upstream/delaunator/index.js"), "utf8").replace("'robust-predicates'", JSON.stringify(rp)));
for (const f of ["delaunay.js", "voronoi.js", "path.js", "polygon.js", "index.js"]) {
  fs.writeFileSync(path.join(jsref, f),
    fs.readFileSync(path.join(root, "upstream/d3-delaunay/src", f), "utf8").replace('"delaunator"', '"./delaunator.js"'));
}
fs.writeFileSync(path.join(jsref, "package.json"), '{"type":"module"}\n');

const {Delaunay} = await import(pathToFileURL(path.join(jsref, "index.js")).href);
const dist = await import(pathToFileURL(path.join(root, "d3-main/node_modules/d3-delaunay/dist/d3-delaunay.mjs")).href);

// The LCG, implemented identically in ExtraDelaunayTest.cs.
function lcg(seed) {
  let s = seed >>> 0;
  return () => (s = (s * 1664525 + 1013904223) >>> 0) / 4294967296;
}

const enc = x => x === undefined ? "undefined" : x === null ? "null" : Object.is(x, -0) ? "-0" : String(x);
const encArr = a => a == null ? null : Array.from(a, enc);
const encPoly = p => p == null ? null : p.map(q => q.map(enc));

function randomPoints(seed, n, x0, y0, w, h) {
  const r = lcg(seed);
  return Array.from({length: n}, () => [x0 + r() * w, y0 + r() * h]);
}

function intPoints(seed, n, k) {
  const r = lcg(seed);
  return Array.from({length: n}, () => [Math.floor(r() * k), Math.floor(r() * k)]);
}

const cases = [];
function add(name, points, bounds, opts = {}) { cases.push({name, points, bounds, ...opts}); }

add("random50", randomPoints(1, 50, 0, 0, 960, 500), undefined, {gen: {seed: 1, n: 50, x0: 0, y0: 0, w: 960, h: 500}});
add("random200-clipped", randomPoints(42, 200, 0, 0, 960, 500), [100, 100, 800, 400], {gen: {seed: 42, n: 200, x0: 0, y0: 0, w: 960, h: 500}});
add("random30-negative", randomPoints(7, 30, -50, -20, 100, 40), [-60, -30, 60, 30], {gen: {seed: 7, n: 30, x0: -50, y0: -20, w: 100, h: 40}});
add("random40-offset", randomPoints(99, 40, 1e6, 2e6, 1000, 1000), [1e6 - 100, 2e6 - 100, 1e6 + 1100, 2e6 + 1100], {gen: {seed: 99, n: 40, x0: 1e6, y0: 2e6, w: 1000, h: 1000}});
add("random60-tight", randomPoints(123, 60, 0, 0, 100, 100), [20, 30, 70, 60], {gen: {seed: 123, n: 60, x0: 0, y0: 0, w: 100, h: 100}});
add("grid6x5", Array.from({length: 30}, (_, i) => [i % 6, Math.floor(i / 6)]), [-1, -1, 6, 5]);
add("grid4x4-inner-bounds", Array.from({length: 16}, (_, i) => [10 * (i % 4), 10 * Math.floor(i / 4)]), [5, 5, 25, 25]);
add("int-duplicates", intPoints(5, 40, 6), [-1, -1, 7, 7], {gen: {seed: 5, n: 40, k: 6}});
add("exact-duplicates", [[0, 0], [10, 0], [0, 10], [10, 10], [5, 5], [5, 5], [0, 0], [10, 10], [3, 7], [3, 7]], [-2, -2, 12, 12]);
add("collinear-horizontal", Array.from({length: 10}, (_, i) => [i * 10, 50]), [0, 0, 100, 100]);
add("collinear-vertical", Array.from({length: 8}, (_, i) => [5, 3 * i]), [-10, -10, 20, 30]);
add("collinear-diagonal", Array.from({length: 12}, (_, i) => [i * 7, i * 3 + 1]), [0, 0, 100, 50]);
add("collinear-shuffled", [[0, 1], [0, 2], [0, 4], [0, 0], [0, 3], [0, 4], [0, 4]], [-5, -1, 5, 6]);
add("collinear-3", [[0, 0], [1, 0], [-1, 0]], [-1, -1, 2, 2]);
add("empty", [], [-1, -1, 2, 2]);
add("one", [[3, 4]], [0, 0, 10, 10]);
add("one-outside", [[30, 40]], [0, 0, 10, 10]);
add("two", [[1, 1], [4, 2]], [0, 0, 5, 5]);
add("two-vertical", [[2, 1], [2, 4]], [0, 0, 5, 5]);
add("two-coincident-plus", [[0, 0], [1, 0], [1, 0], [1, 0]], [-1, -1, 2, 2]);
add("three", [[0, 0], [1, 0], [0, 1]], [-1, -1, 2, 2]);
add("three-obtuse", [[0, 0], [10, 0], [5, 0.5]], [-5, -5, 15, 5]);
add("square", [[0, 0], [1, 0], [0, 1], [1, 1]], undefined);
add("issue88-a", [[289, 25], [3, 22], [93, 165], [282, 184], [65, 89]], [0, 0, 290, 190]);
add("issue136", [[447.27981036477433, 698.9400262172304], [485.27830313288746, 668.9946483670656], [611.9525697080425, 397.71056371206487], [491.44637766366105, 692.071157339428], [697.553622336339, 692.071157339428], [497.00778156318086, 667.1990851383492], [691.9922184368191, 667.1990851383492], [544.9897579870977, 407.0828550310619], [543.1738215956482, 437.35879519252677]], [0, 0, 1000, 1000]);
add("issue141", [[10, 190]].concat(Array.from({length: 7}, (d, i) => [i * 80, (i * 50) / 7])), [1, 1, 499, 199]);
add("degenerate-triangle", [[424.75, 253.75], [424.75, 253.74999999999997], [407.17640687119285, 296.17640687119285], [364.75, 313.75], [322.32359312880715, 296.17640687119285], [304.75, 253.75], [322.32359312880715, 211.32359312880715], [364.75, 193.75], [407.17640687119285, 211.32359312880715], [624.75, 253.75], [607.1764068711929, 296.17640687119285], [564.75, 313.75], [522.3235931288071, 296.17640687119285], [504.75, 253.75], [564.75, 193.75]], [10, 10, 960, 500]);
add("circle24", Array.from({length: 24}, (_, i) => [50 + 40 * Math.cos(i * Math.PI / 12), 50 + 40 * Math.sin(i * Math.PI / 12)]), [0, 0, 100, 100]);
add("zero-area-bounds", randomPoints(3, 10, 0, 0, 10, 10), [5, 5, 5, 5], {gen: {seed: 3, n: 10, x0: 0, y0: 0, w: 10, h: 10}});
add("random25-update", randomPoints(11, 25, 0, 0, 200, 100), [0, 0, 200, 100], {gen: {seed: 11, n: 25, x0: 0, y0: 0, w: 200, h: 100}, update: true});

function snapshot(delaunay, voronoi, queries, bounds) {
  const n = delaunay.points.length / 2;
  const out = {};
  out.points = encArr(delaunay.points);
  out.triangles = Array.from(delaunay.triangles);
  out.halfedges = Array.from(delaunay.halfedges);
  out.hull = Array.from(delaunay.hull);
  out.inedges = Array.from(delaunay.inedges);
  out.collinear = delaunay.collinear ? Array.from(delaunay.collinear) : null;
  out.render = delaunay.render();
  out.renderHull = delaunay.renderHull();
  out.renderPoints = delaunay.renderPoints();
  out.renderPoints3 = delaunay.renderPoints(3.5);
  out.hullPolygon = encPoly(delaunay.hullPolygon());
  const nt = delaunay.triangles.length / 3;
  out.renderTriangle = Array.from({length: nt}, (_, i) => delaunay.renderTriangle(i));
  out.trianglePolygons = Array.from(delaunay.trianglePolygons(), encPoly);
  out.delaunayNeighbors = Array.from({length: n}, (_, i) => Array.from(delaunay.neighbors(i)));
  out.circumcenters = encArr(voronoi.circumcenters);
  out.vectors = encArr(voronoi.vectors);
  out.voronoiRender = voronoi.render();
  out.renderBounds = voronoi.renderBounds();
  out.renderCell = Array.from({length: n}, (_, i) => voronoi.renderCell(i) ?? null);
  out.cellPolygon = Array.from({length: n}, (_, i) => encPoly(voronoi.cellPolygon(i)));
  out.cellPolygonsIndex = Array.from(voronoi.cellPolygons(), c => c.index);
  out.voronoiNeighbors = Array.from({length: n}, (_, i) => Array.from(voronoi.neighbors(i)));
  out.find = queries.map(([x, y, i]) => delaunay.find(x, y, i));
  out.contains = queries.map(([x, y, i]) => n ? [0, 1, 2].map(k => voronoi.contains((i + k) % n, x, y)) : []);
  return out;
}

const result = [];
let mismatches = 0;
for (const c of cases) {
  const r = lcg(1000 + cases.indexOf(c));
  const n = c.points.length;
  const [x0, y0, x1, y1] = c.bounds ?? [0, 0, 960, 500];
  const w = x1 - x0 || 10, h = y1 - y0 || 10;
  const queries = Array.from({length: 40}, (_, q) => [x0 - 0.2 * w + r() * 1.4 * w, y0 - 0.2 * h + r() * 1.4 * h, n ? q % n : 0]);
  // a few exact hits on the input points
  for (let i = 0; i < Math.min(n, 5); ++i) queries.push([c.points[i][0], c.points[i][1], (i * 3) % n]);

  const run = D => {
    const delaunay = D.from(c.points);
    const voronoi = c.bounds ? delaunay.voronoi(c.bounds) : delaunay.voronoi();
    const s = {initial: snapshot(delaunay, voronoi, queries, c.bounds)};
    if (c.update) {
      // move every point in place (a deterministic Lloyd-like shake) and update the voronoi
      const p = delaunay.points;
      for (let i = 0; i < p.length; ++i) p[i] = p[i] * 0.9 + (i % 2 ? 5 : 10) + Math.sin(i);
      voronoi.update();
      s.updated = snapshot(delaunay, voronoi, queries, c.bounds);
    }
    return s;
  };
  const s = run(Delaunay);
  const sd = run(dist.Delaunay);
  if (JSON.stringify(s) !== JSON.stringify(sd)) { ++mismatches; console.log("upstream vs node_modules dist differ:", c.name); }
  result.push({name: c.name, input: c.points.map(p => p.map(enc)), bounds: c.bounds ? c.bounds.map(enc) : null,
    gen: c.gen ?? null, queries: queries.map(q => q.map(enc)), ...s});
}
fs.writeFileSync(path.join(here, "expected.json"), JSON.stringify(result));
console.log(`${result.length} cases written; ${mismatches} differ from node_modules dist`);
