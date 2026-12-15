// Generates tests/D3.Tests/Geo/data/extra/extra.json: exact expected values from the real d3-geo 3.1.2 (node), used by
// tests/D3.Tests/Geo/Extra*Test.cs. Run from d3-main:
//   cd d3-main && node --input-type=module < ../tests/D3.Tests/Geo/data/extra/gen-extra.mjs
// Numbers are written as JSON numbers (shortest round-trip, exact) except NaN, ±Infinity and -0, which are written
// as the strings "NaN", "Infinity", "-Infinity" and "-0". Large text outputs (path strings, call sequences) are
// stored as {length, sha256, head} of the text.
import {readFileSync, writeFileSync} from "node:fs";
import {createHash} from "node:crypto";
import {resolve} from "node:path";
import {feature, mesh} from "topojson-client";
import * as d3 from "d3-geo";

const here = resolve(process.cwd(), "../tests/D3.Tests/Geo/data/extra");
const us = JSON.parse(readFileSync(resolve(here, "../us-10m.json")));
const ny = JSON.parse(readFileSync(resolve(here, "../ny.json")));
const land = feature(us, us.objects.land);
const states = feature(us, us.objects.states);
const statesMesh = mesh(us, us.objects.states, (a, b) => a !== b);
const countiesMesh = mesh(us, us.objects.counties, (a, b) => a !== b && !(a.id / 1000 ^ b.id / 1000));

function text(s) {
  if (s == null) return null;
  return {length: s.length, sha256: createHash("sha256").update(s, "utf8").digest("hex"), head: s.slice(0, 120)};
}

// deterministic pseudo-random numbers (LCG)
let seed = 42;
function random() { seed = (seed * 1664525 + 1013904223) % 4294967296; return seed / 4294967296; }

// Projection configurations, mirrored by name in ExtraGeoData.cs.
const projections = {
  albers: () => d3.geoAlbers(),
  albersUsa: () => d3.geoAlbersUsa(),
  azimuthalEqualArea: () => d3.geoAzimuthalEqualArea(),
  azimuthalEquidistant: () => d3.geoAzimuthalEquidistant(),
  conicConformal: () => d3.geoConicConformal(),
  conicEqualArea: () => d3.geoConicEqualArea(),
  conicEquidistant: () => d3.geoConicEquidistant(),
  equalEarth: () => d3.geoEqualEarth(),
  equirectangular: () => d3.geoEquirectangular(),
  gnomonic: () => d3.geoGnomonic(),
  identity: () => d3.geoIdentity(),
  mercator: () => d3.geoMercator(),
  naturalEarth1: () => d3.geoNaturalEarth1(),
  orthographic: () => d3.geoOrthographic(),
  stereographic: () => d3.geoStereographic(),
  transverseMercator: () => d3.geoTransverseMercator(),
  orthographicRotated: () => d3.geoOrthographic().rotate([-40, -30, 15]),
  mercatorCentered: () => d3.geoMercator().center([10, 20]).scale(300).translate([100, 200]),
  conicConformalParallels: () => d3.geoConicConformal().parallels([20, 60]).rotate([100, 0]),
  conicConformalZero: () => d3.geoConicConformal().parallels([0, 0]),
  conicEqualAreaSymmetric: () => d3.geoConicEqualArea().parallels([-30, 30]),
  conicEquidistantFlat: () => d3.geoConicEquidistant().parallels([0, 0]),
  conicEquidistantSouth: () => d3.geoConicEquidistant().parallels([-35, -50]).rotate([-120, 0]),
  equirectangularAngleReflect: () => d3.geoEquirectangular().angle(33).reflectX(true).reflectY(true),
  stereographicClipped: () => d3.geoStereographic().clipAngle(60).rotate([10, -20]),
  gnomonicAngle: () => d3.geoGnomonic().angle(-17).clipAngle(50),
  transverseMercatorRotated: () => d3.geoTransverseMercator().rotate([20, 30]).center([5, 5]),
  identityConfigured: () => d3.geoIdentity().scale(2).translate([10, 20]).angle(30).reflectY(true),
  equirectangularClipExtent: () => d3.geoEquirectangular().clipExtent([[100, 100], [800, 400]]),
  azimuthalEqualAreaPrecision0: () => d3.geoAzimuthalEqualArea().precision(0).rotate([0, -90]),
  naturalEarth1Fine: () => d3.geoNaturalEarth1().precision(0.1).rotate([150, 0, 0])
};

const lattice = [];
for (let lon = -180; lon <= 180; lon += 22.5) for (let lat = -90; lat <= 90; lat += 15) lattice.push([lon, lat]);
lattice.push([0.1234, -0.5678], [179.999, 89.999], [-179.999, -89.999], [-73.95, 40.7], [-122.4, 37.8], [-157.86, 21.3], [-149.9, 61.2], [2.35, 48.86]);
const planar = [];
for (let x = 0; x <= 960; x += 120) for (let y = 0; y <= 500; y += 100) planar.push([x, y]);

const out = {};

out.projections = Object.entries(projections).map(([name, f]) => {
  const p = f();
  const forward = lattice.map(q => [q, p(q)]);
  const invert = p.invert ? forward.filter(([, r]) => r && isFinite(r[0]) && isFinite(r[1])).map(([, r]) => [r, p.invert(r)])
      .concat(planar.map(r => [r, p.invert(r)])) : [];
  const r = {name, forward, invert};
  if (p.scale) r.scale = p.scale();
  if (p.translate) r.translate = p.translate();
  if (p.rotate) r.rotate = p.rotate();
  if (p.center) r.center = p.center();
  if (p.clipExtent) r.clipExtent = p.clipExtent();
  if (p.clipAngle) r.clipAngle = p.clipAngle();
  if (p.precision) r.precision = p.precision();
  if (p.angle) r.angle = p.angle();
  if (p.parallels) r.parallels = p.parallels();
  return r;
});

const raws = {
  azimuthalEqualArea: d3.geoAzimuthalEqualAreaRaw,
  azimuthalEquidistant: d3.geoAzimuthalEquidistantRaw,
  equalEarth: d3.geoEqualEarthRaw,
  equirectangular: d3.geoEquirectangularRaw,
  gnomonic: d3.geoGnomonicRaw,
  mercator: d3.geoMercatorRaw,
  naturalEarth1: d3.geoNaturalEarth1Raw,
  orthographic: d3.geoOrthographicRaw,
  stereographic: d3.geoStereographicRaw,
  transverseMercator: d3.geoTransverseMercatorRaw,
  conicConformal: d3.geoConicConformalRaw(0.5, 1),
  conicConformalNeg: d3.geoConicConformalRaw(-0.8, -0.2),
  conicEqualArea: d3.geoConicEqualAreaRaw(0.5, 1),
  conicEquidistant: d3.geoConicEquidistantRaw(0.5, 1),
  conicEquidistantSame: d3.geoConicEquidistantRaw(0.7, 0.7)
};
const radLattice = [];
for (let l = -3; l <= 3; l += 0.5) for (let p = -1.5; p <= 1.5; p += 0.25) radLattice.push([l, p]);
out.raws = Object.entries(raws).map(([name, raw]) => {
  const forward = radLattice.map(q => [q, raw(q[0], q[1])]);
  const invert = forward.filter(([, r]) => isFinite(r[0]) && isFinite(r[1])).map(([, r]) => [r, raw.invert(r[0], r[1])]);
  return {name, forward, invert};
});

const rotations = [[90, 0], [-45, 45], [10, 20, 30], [400, -100, 725], [0, 0, 90], [0, 0]];
out.rotations = rotations.map(rot => {
  const r = d3.geoRotation(rot);
  return {rotate: rot, forward: lattice.map(q => [q, r(q)]), invert: lattice.map(q => [q, r.invert(q)])};
});

out.measures = [];
const measured = [
  ...ny.features.map((f, i) => ["ny" + i, f]),
  ...states.features.map((f, i) => ["state" + i, f]),
  ["land", land], ["statesMesh", statesMesh], ["sphere", {type: "Sphere"}], ["graticule10", d3.geoGraticule10()],
  ["circle", d3.geoCircle().center([120, -30]).radius(40)()], ["empty", {type: "MultiPolygon", coordinates: []}],
  ["points", {type: "MultiPoint", coordinates: lattice}], ["line", {type: "LineString", coordinates: lattice.slice(0, 40)}]
];
for (const [name, o] of measured) {
  out.measures.push({name, area: d3.geoArea(o), bounds: d3.geoBounds(o), centroid: d3.geoCentroid(o), length: d3.geoLength(o)});
}

out.distances = [];
out.interpolations = [];
for (let i = 0; i < 300; ++i) {
  const a = [random() * 360 - 180, random() * 180 - 90], b = i % 10 === 0 ? [a[0] + 1e-9, a[1]] : [random() * 360 - 180, random() * 180 - 90];
  out.distances.push([a, b, d3.geoDistance(a, b)]);
  if (i < 100) {
    const f = d3.geoInterpolate(a, b);
    out.interpolations.push({a, b, distance: f.distance, values: [0, 0.1, 0.25, 0.5, 0.75, 0.9, 1, -0.5, 1.5].map(t => [t, f(t)])});
  }
}

const circles = [
  {center: [0, 0], radius: 90, precision: 2}, {center: [120, -30], radius: 40, precision: 6}, {center: [-75, 80], radius: 15, precision: 1},
  {center: [179, 0], radius: 120, precision: 10}, {center: [0, 90], radius: 30, precision: 3}, {center: [33, 44], radius: 0.5, precision: 0.1}
];
out.circles = circles.map(c => {
  const o = d3.geoCircle().center(c.center).radius(c.radius).precision(c.precision)();
  const contains = lattice.map(q => d3.geoContains(o, q));
  return {...c, coordinates: o.coordinates, contains};
});

out.contains = [];
const cities = [[-73.95, 40.7], [-122.4, 37.8], [-157.86, 21.3], [-149.9, 61.2], [2.35, 48.86], [-95.99, 36.15], [-87.6, 41.9], [-80.2, 25.8]];
for (const [i, f] of states.features.entries()) out.contains.push({state: i, values: cities.map(c => d3.geoContains(f, c))});
out.containsLine = lattice.slice(0, 60).map(q => d3.geoContains({type: "LineString", coordinates: [[-10, -10], [10, 10], [20, -30]]}, q));

const g = d3.geoGraticule();
out.graticule = {
  lines: text(JSON.stringify(d3.geoGraticule10().coordinates)),
  outline: g.outline().coordinates,
  custom: text(JSON.stringify(d3.geoGraticule().extentMajor([[-100, -60], [120, 70]]).extentMinor([[-50, -40], [60, 45]]).stepMajor([45, 30]).stepMinor([7, 3]).precision(1.3).lines().map(l => l.coordinates))),
  customOutline: d3.geoGraticule().extent([[-30, -20], [40, 50]]).precision(7).outline().coordinates
};

const pathObjects = {land, statesMesh, countiesMesh, graticule: d3.geoGraticule10(), sphere: {type: "Sphere"}, circle: d3.geoCircle().center([-100, 40]).radius(20)()};
out.paths = [];
for (const name of Object.keys(projections)) {
  const p = projections[name]();
  const path = d3.geoPath(p);
  for (const [oname, o] of Object.entries(pathObjects)) {
    if (name.startsWith("identity") && oname === "sphere") continue; // the identity transform has no sphere support
    out.paths.push({projection: name, object: oname, path: text(path(o)), area: path.area(o), measure: path.measure(o), bounds: path.bounds(o), centroid: path.centroid(o)});
  }
}
out.pathDigits = [0, 1, 2, 6, 10, 15, 16, null].map(digits => ({digits, path: text(d3.geoPath(d3.geoAlbers()).digits(digits)(statesMesh))}));

out.fits = [];
for (const name of Object.keys(projections)) {
  const o = name.startsWith("identity") ? statesMesh : land;
  const r = {name};
  let p = projections[name]().fitExtent([[10, 20], [900, 480]], o); r.fitExtent = [p.scale(), p.translate()];
  p = projections[name]().fitSize([960, 500], o); r.fitSize = [p.scale(), p.translate()];
  p = projections[name]().fitWidth(700, o); r.fitWidth = [p.scale(), p.translate()];
  p = projections[name]().fitHeight(400, o); r.fitHeight = [p.scale(), p.translate()];
  out.fits.push(r);
}

// Stream call sequences through projection streams, clips and transforms.
function streamRecorder() {
  const lines = [];
  return {
    lines,
    point(x, y, z) { lines.push(`point ${x} ${y} ${z}`); },
    sphere() { lines.push("sphere"); },
    lineStart() { lines.push("lineStart"); },
    lineEnd() { lines.push("lineEnd"); },
    polygonStart() { lines.push("polygonStart"); },
    polygonEnd() { lines.push("polygonEnd"); }
  };
}
const streamTransforms = {
  equirectangularPreclipCircle: () => d3.geoEquirectangular().preclip(d3.geoClipCircle(0.5)).postclip(d3.geoClipRectangle(100, 100, 700, 400)),
  orthographicRotated: () => projections.orthographicRotated(),
  stereographicClipped: () => projections.stereographicClipped(),
  gnomonicAngle: () => projections.gnomonicAngle(),
  albersUsa: () => d3.geoAlbersUsa(),
  mercatorCentered: () => projections.mercatorCentered(),
  equirectangularPreclipAntimeridian: () => d3.geoEquirectangular().rotate([30, 10]).preclip(d3.geoClipAntimeridian).precision(0),
  transform: () => d3.geoTransform({point(x, y) { this.stream.point(x * 2, y + 1); }, lineStart() { this.stream.lineStart(); this.stream.point(0, 0); }}),
  clipExtent: () => d3.geoClipExtent().extent([[-100, -40], [50, 60]]),
  mutator: () => { const m = d3.geoProjectionMutator(a => d3.geoConicEqualAreaRaw(a, a + 0.5)); const p = m(0.2); m(0.6); return p.scale(200); }
};
const streamObjects = {
  land, statesMesh, sphere: {type: "Sphere"}, circle: d3.geoCircle().center([150, 60]).radius(50)(),
  points: {type: "MultiPoint", coordinates: lattice.map(q => [q[0], q[1], q[0] + q[1]])},
  polygonHole: {type: "Polygon", coordinates: [[[-170, -60], [170, -60], [170, 60], [-170, 60], [-170, -60]], [[-10, -10], [-10, 10], [10, 10], [10, -10], [-10, -10]]]}
};
out.streams = [];
for (const [tname, t] of Object.entries(streamTransforms)) {
  for (const [oname, o] of Object.entries(streamObjects)) {
    if ((tname === "transform" || tname === "clipExtent") && oname === "sphere") continue;
    const r = streamRecorder();
    let error = null;
    try { d3.geoStream(o, t().stream(r)); } catch (e) { error = e.constructor.name; }
    out.streams.push({transform: tname, object: oname, error, calls: text(r.lines.join("\n"))});
  }
}

// geoPath rendering to a context, with a radius function.
function contextRecorder() {
  const lines = [];
  return {
    lines,
    moveTo(x, y) { lines.push(`M ${x} ${y}`); },
    lineTo(x, y) { lines.push(`L ${x} ${y}`); },
    closePath() { lines.push("Z"); },
    arc(x, y, r, a0, a1) { lines.push(`A ${x} ${y} ${r} ${a0} ${a1}`); }
  };
}
out.contextPaths = [];
for (const name of ["albers", "orthographicRotated", "naturalEarth1Fine", "identityConfigured"]) {
  const c = contextRecorder();
  const path = d3.geoPath(projections[name](), c).pointRadius((d, i) => d.type === "MultiPoint" ? 2.5 : 7 + (i || 0));
  path(land); path(streamObjects.points); path({type: "Point", coordinates: [-100, 40]}, 3); path(statesMesh);
  out.contextPaths.push({projection: name, calls: text(c.lines.join("\n")), area: path.area(land), bounds: path.bounds(statesMesh)});
}
out.pointPaths = [1, 2.5, 4.5, 10].map(r => ({radius: r, path: text(d3.geoPath(d3.geoEquirectangular()).pointRadius(r)(streamObjects.points))}));

function replacer(key, value) {
  if (typeof value === "number") {
    if (Number.isNaN(value)) return "NaN";
    if (value === Infinity) return "Infinity";
    if (value === -Infinity) return "-Infinity";
    if (Object.is(value, -0)) return "-0";
  }
  return value;
}
writeFileSync(resolve(here, "extra.json"), JSON.stringify(out, replacer) + "\n");
console.log("ok", JSON.stringify(out, replacer).length);
