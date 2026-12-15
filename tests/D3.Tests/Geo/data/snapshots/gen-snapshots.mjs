// Generates the expected drawing-call sequences for the C# port of d3-geo/test/snapshots.js.
// Run from d3-main (so that d3-geo and topojson-client resolve):
//   cd d3-main && node --input-type=module < ../tests/D3.Tests/Geo/data/snapshots/gen-snapshots.mjs
// Instead of rendering to node-canvas and comparing PNGs, each snapshot function is run with a recording context;
// every path call is serialized as one line ("M x y", "L x y", "Z", "A x y r a0 a1") with numbers printed by
// String(x) (shortest round-trip, so exact), and each path(...) invocation starts with a "P <name>" line.
// For each snapshot we store the number of lines, the SHA-256 of the text (lines joined by "\n"), and every 997th line.
import {readFileSync, writeFileSync, existsSync} from "node:fs";
import {createHash} from "node:crypto";
import {resolve} from "node:path";
import {feature, mesh} from "topojson-client";
import * as d3 from "d3-geo";

const here = resolve(process.cwd(), "../tests/D3.Tests/Geo/data/snapshots");
const width = 960, height = 500;

function recorder() {
  const lines = [];
  return {
    lines,
    begin(name) { lines.push(`P ${name}`); },
    moveTo(x, y) { lines.push(`M ${x} ${y}`); },
    lineTo(x, y) { lines.push(`L ${x} ${y}`); },
    closePath() { lines.push("Z"); },
    arc(x, y, r, a0, a1) { lines.push(`A ${x} ${y} ${r} ${a0} ${a1}`); }
  };
}

const worldFile = resolve(here, "../world-50m.json");
const world = existsSync(worldFile) ? JSON.parse(readFileSync(worldFile)) : null;
const us = JSON.parse(readFileSync(resolve(here, "../us-10m.json")));

function renderWorld(projection) {
  const context = recorder();
  const graticule = d3.geoGraticule();
  const sphere = {type: "Sphere"};
  const path = d3.geoPath(projection, context);
  context.begin("land"); path(feature(world, world.objects.land));
  context.begin("graticule"); path(graticule());
  context.begin("sphere"); path(sphere);
  return context.lines;
}

function renderUs(projection) {
  const context = recorder();
  const path = d3.geoPath(projection, context);
  context.begin("land"); path(feature(us, us.objects.land));
  context.begin("counties"); path(mesh(us, us.objects.counties, (a, b) => a !== b && !(a.id / 1000 ^ b.id / 1000)));
  context.begin("states"); path(mesh(us, us.objects.states, (a, b) => a !== b));
  return context.lines;
}

const snapshots = {
  azimuthalEqualArea: () => renderWorld(d3.geoAzimuthalEqualArea().precision(0.1)),
  azimuthalEquidistant: () => renderWorld(d3.geoAzimuthalEquidistant().precision(0.1)),
  conicConformal: () => renderWorld(d3.geoConicConformal().precision(0.1)),
  conicEqualArea: () => renderWorld(d3.geoConicEqualArea().precision(0.1)),
  conicEquidistant: () => renderWorld(d3.geoConicEquidistant().precision(0.1)),
  equalEarth: () => renderWorld(d3.geoEqualEarth().precision(0.1)),
  equirectangular: () => renderWorld(d3.geoEquirectangular().precision(0.1)),
  gnomonic: () => renderWorld(d3.geoGnomonic().precision(0.1)),
  mercator: () => renderWorld(d3.geoMercator().precision(0.1)),
  naturalEarth1: () => renderWorld(d3.geoNaturalEarth1().precision(0.1)),
  angleorient30: () => renderWorld(d3.geoEquirectangular().clipAngle(90).angle(-30).precision(0.1).fitExtent([[0, 0], [width, height]], {type: "Sphere"})),
  orthographic: () => renderWorld(d3.geoOrthographic().precision(0.1)),
  stereographic: () => renderWorld(d3.geoStereographic().precision(0.1)),
  transverseMercator: () => renderWorld(d3.geoTransverseMercator().precision(0.1)),
  albers: () => renderUs(d3.geoAlbers().precision(0.1)),
  albersUsa: () => renderUs(d3.geoAlbersUsa().precision(0.1))
};

const usOnly = new Set(["albers", "albersUsa"]);
for (const [name, snapshot] of Object.entries(snapshots)) {
  if (!world && !usOnly.has(name)) { console.warn(`skipping ${name}: ${worldFile} not found`); continue; }
  const lines = snapshot();
  const text = lines.join("\n");
  const sha256 = createHash("sha256").update(text, "utf8").digest("hex");
  const samples = [];
  for (let i = 0; i < lines.length; i += 997) samples.push([i, lines[i]]);
  writeFileSync(resolve(here, `${name}.json`), JSON.stringify({name, count: lines.length, sha256, samples}, null, 1) + "\n");
  console.log(name, lines.length, sha256);
}
