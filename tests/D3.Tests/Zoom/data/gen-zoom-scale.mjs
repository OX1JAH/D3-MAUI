// Generates tests/D3.Tests/Zoom/data/zoom-scale.json: transform.rescaleX/rescaleY applied to real d3-scale scales
// (d3@7.9.2) — the rescaled domains, a few mapped values and ticks of the rescaled copy, and the original scale's
// domain afterwards (must be unchanged). Used by ZoomScaleRescaleTest (tests/D3.Tests/Zoom/ExtraZoomScaleTest.cs).
// Run from the JS reference environment (it has d3@7.9.2 in node_modules):
//   cd .work/jsref && TZ=America/Los_Angeles node ../../tests/D3.Tests/Zoom/data/gen-zoom-scale.mjs
import {createRequire} from "node:module";
import {writeFileSync} from "node:fs";
const require = createRequire(process.cwd() + "/");
const d3 = require("d3");

const num = v => Object.is(v, -0) ? "-0" : String(+v); // dates as their time value; -0 kept
const D = s => new Date(s);

// name -> [factory, sample inputs (numbers, or ISO strings for time scales)]
const scales = {
  linear: [() => d3.scaleLinear().domain([0, 100]).range([0, 960]), [0, 12.5, 50, 100, 133.7]],
  linearReversed: [() => d3.scaleLinear().domain([-3.5, 17.25]).range([500, 20]), [-3.5, 0, 1 / 3, 17.25]],
  linearClamped: [() => d3.scaleLinear().domain([0, 10]).range([0, 600]).clamp(true), [-1, 0, 2.5, 10, 11]],
  polylinear: [() => d3.scaleLinear().domain([0, 50, 100]).range([0, 300, 960]), [0, 25, 50, 75, 100]],
  linearRound: [() => d3.scaleLinear().domain([0, 1]).rangeRound([0, 333]), [0, 0.1, 0.5, 1]],
  pow: [() => d3.scalePow().exponent(2).domain([0, 10]).range([0, 800]), [0, 1, 2.5, 7, 10]],
  powCube: [() => d3.scalePow().exponent(3).domain([-5, 5]).range([-400, 400]), [-5, -1, 0, 0.5, 5]],
  sqrt: [() => d3.scaleSqrt().domain([0, 1e6]).range([0, 50]), [0, 1, 1000, 250000, 1e6]],
  log: [() => d3.scaleLog().domain([1, 1000]).range([0, 600]), [1, 2, 10, 500, 1000]],
  logBase2: [() => d3.scaleLog().base(2).domain([1, 1024]).range([0, 960]), [1, 3, 64, 1024]],
  logNegative: [() => d3.scaleLog().domain([-1000, -1]).range([0, 600]), [-1000, -100, -2, -1]],
  symlog: [() => d3.scaleSymlog().domain([-100, 100]).range([0, 500]), [-100, -1, 0, 3, 100]],
  symlogConstant: [() => d3.scaleSymlog().constant(2).domain([0, 1e4]).range([0, 960]), [0, 1, 50, 1e4]],
  time: [() => d3.scaleTime().domain([D("2020-01-01T08:00:00Z"), D("2021-01-01T08:00:00Z")]).range([0, 960]),
    ["2020-01-01T08:00:00Z", "2020-03-08T10:30:00Z", "2020-07-04T00:00:00Z", "2021-01-01T08:00:00Z"]],
  timeShort: [() => d3.scaleTime().domain([D("2024-03-10T09:00:00Z"), D("2024-03-10T11:00:00Z")]).range([600, 0]),
    ["2024-03-10T09:00:00Z", "2024-03-10T10:00:00Z", "2024-03-10T10:59:59.999Z"]],
  utc: [() => d3.scaleUtc().domain([D("1999-12-31T00:00:00Z"), D("2000-01-02T00:00:00Z")]).range([0, 800]),
    ["1999-12-31T00:00:00Z", "1999-12-31T13:37:00Z", "2000-01-02T00:00:00Z"]],
  identity: [() => d3.scaleIdentity([0, 960]), [0, 1, 480.5, 960]],
  identityReversed: [() => d3.scaleIdentity([300, -20]), [300, 0, -20]],
  radial: [() => d3.scaleRadial().domain([0, 100]).range([0, 200]), [0, 1, 25, 100]],
  radialOffset: [() => d3.scaleRadial().domain([10, 20]).range([30, 90]), [10, 12.5, 20]],
};

const transforms = [
  [1, 0, 0],
  [2, 20, 0],          // translate(10, 0).scale(2)
  [0.5, -37.25, 12.5],
  [3.7, 123.4, -55.5],
  [1 / 3, 0.1, 0.7],
  [7.123, -1e3, 1e3],
  [1e-5, 3, -4],
  [0, 0, 0],           // invertX/Y give ±Infinity / NaN
];

const isTime = name => name.startsWith("time") || name === "utc";
const out = [];
for (const [name, [make, samples]] of Object.entries(scales)) {
  for (const [k, x, y] of transforms) {
    const s = make(), before = s.domain().map(num), t = new d3.ZoomTransform(k, x, y);
    const inputs = samples.map(v => isTime(name) ? D(v) : v);
    const one = r => {
      const dom = r.domain();
      const finite = dom.every(v => isFinite(+v));
      let ticks = null;
      if (finite) ticks = r.ticks(5).map(num);
      return {domain: dom.map(num), range: r.range().map(num), values: inputs.map(v => num(r(v))), ticks};
    };
    out.push({
      scale: name, t: [k, x, y].map(num), samples: inputs.map(num),
      x: one(t.rescaleX(s)), y: one(t.rescaleY(s)),
      after: s.domain().map(num), before,
    });
  }
}
writeFileSync(new URL("zoom-scale.json", import.meta.url), JSON.stringify(out, null, 1) + "\n");
console.log(`wrote ${out.length} cases`);
