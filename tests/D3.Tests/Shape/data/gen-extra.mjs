// Generates tests/D3.Tests/Shape/data/extra.json: expected values from node d3-shape@3.2.1 (d3@7.9.2).
// Run from the repository root:  node tests/D3.Tests/Shape/data/gen-extra.mjs
// Numbers are encoded as JS String(x) (with "-0" for negative zero) so that C# parses them back bit for bit.
import * as d3 from "../../../../d3-main/node_modules/d3-shape/dist/d3-shape.mjs";
import {writeFileSync} from "node:fs";
import {fileURLToPath} from "node:url";
import {dirname, join} from "node:path";

const enc = x => x === null || x === undefined ? null : Object.is(x, -0) ? "-0" : String(x);

// deterministic PRNG (mulberry32)
let seed = 42;
function rand() {
  seed |= 0; seed = seed + 0x6D2B79F5 | 0;
  let t = Math.imul(seed ^ seed >>> 15, 1 | seed);
  t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t;
  return ((t ^ t >>> 14) >>> 0) / 4294967296;
}
const pick = a => a[Math.floor(rand() * a.length)];

// ---- datasets (y NaN = undefined point) ----
const datasets = {
  empty: [],
  one: [[1, 2]],
  two: [[0, 1], [3, 7]],
  three: [[0, 1], [1.5, 4], [3, -2]],
  dupx: [[0, 0], [0, 5], [1, 5], [1, 5], [2, 1], [2, 1], [3, 3]],
  gaps: [[0, 1], [1, NaN], [2, 3], [3, 4], [4, NaN], [5, NaN], [6, 2], [7, 6], [8, 1], [9, NaN]],
  single_runs: [[0, NaN], [1, 2], [2, NaN], [3, 5], [4, 7], [5, NaN]],
  random: Array.from({length: 12}, (_, i) => [i * 10 + rand() * 9, rand() * 200 - 50]),
  fractions: [[0.1, 0.2], [0.30000000000000004, 1e-7], [1 / 3, 2 / 3], [Math.PI, Math.E], [1e21, -1e-21]],
};
datasets.closedish = [[0, 0], [10, 0], [10, 10], [0, 10]];

const curves = {
  basis: d3.curveBasis, basisClosed: d3.curveBasisClosed, basisOpen: d3.curveBasisOpen,
  bumpX: d3.curveBumpX, bumpY: d3.curveBumpY,
  bundle: d3.curveBundle, "bundle.beta(0.5)": d3.curveBundle.beta(0.5), "bundle.beta(1)": d3.curveBundle.beta(1), "bundle.beta(0)": d3.curveBundle.beta(0),
  cardinal: d3.curveCardinal, "cardinal.tension(0.5)": d3.curveCardinal.tension(0.5), "cardinal.tension(-0.3)": d3.curveCardinal.tension(-0.3),
  cardinalClosed: d3.curveCardinalClosed, "cardinalClosed.tension(0.3)": d3.curveCardinalClosed.tension(0.3),
  cardinalOpen: d3.curveCardinalOpen, "cardinalOpen.tension(0.7)": d3.curveCardinalOpen.tension(0.7),
  catmullRom: d3.curveCatmullRom, "catmullRom.alpha(0)": d3.curveCatmullRom.alpha(0), "catmullRom.alpha(1)": d3.curveCatmullRom.alpha(1), "catmullRom.alpha(0.25)": d3.curveCatmullRom.alpha(0.25),
  catmullRomClosed: d3.curveCatmullRomClosed, "catmullRomClosed.alpha(0)": d3.curveCatmullRomClosed.alpha(0), "catmullRomClosed.alpha(1)": d3.curveCatmullRomClosed.alpha(1),
  catmullRomOpen: d3.curveCatmullRomOpen, "catmullRomOpen.alpha(0)": d3.curveCatmullRomOpen.alpha(0), "catmullRomOpen.alpha(1)": d3.curveCatmullRomOpen.alpha(1),
  linear: d3.curveLinear, linearClosed: d3.curveLinearClosed,
  monotoneX: d3.curveMonotoneX, monotoneY: d3.curveMonotoneY,
  natural: d3.curveNatural,
  step: d3.curveStep, stepAfter: d3.curveStepAfter, stepBefore: d3.curveStepBefore,
};

const defined = d => !isNaN(d[1]);
const encData = data => data.map(p => p.map(enc));

const curveCases = [];
for (const [cname, curve] of Object.entries(curves)) {
  for (const [dname, data] of Object.entries(datasets)) {
    for (const digits of [null, 3]) {
      const c = {curve: cname, data: dname, digits};
      c.line = d3.line().defined(defined).curve(curve).digits(digits)(data);
      c.lineRadial = d3.lineRadial().defined(defined).curve(curve).digits(digits)(data);
      if (!cname.startsWith("bundle") || cname === "bundle.beta(1)") {
        c.area = d3.area().defined(defined).curve(curve).digits(digits)(data);
        c.areaY0 = d3.area().defined(defined).curve(curve).digits(digits).y0(d => d[1] / 3 - 1).x1(d => d[0] + 0.5)(data);
        c.areaRadial = d3.areaRadial().defined(defined).curve(curve).digits(digits).innerRadius(d => d[0] / 7)(data);
      }
      curveCases.push(c);
    }
  }
}
let bundleAreaError = null;
try { d3.area().curve(d3.curveBundle)([[0, 1], [1, 2]]); } catch (e) { bundleAreaError = e.message; }

// ---- arcs ----
const arcCases = [];
const radii = [0, 1e-13, 10, 50, 100];
const starts = [0, 1, -2, 5, Math.PI];
const spans = [0, 1e-8, 0.3, Math.PI / 2, 2, Math.PI, 3.5, 2 * Math.PI - 1e-4, 2 * Math.PI, 7, -0.3, -Math.PI / 2, -4, -2 * Math.PI];
const corners = [0, 3, 20, Infinity];
const pads = [0, 0.02, 0.2, 1];
const padRadii = [null, 120, 5];
for (let k = 0; k < 2500; ++k) {
  const r0 = pick(radii), r1 = pick(radii), a0 = pick(starts), a1 = a0 + pick(spans);
  const cr = pick(corners), pa = pick(pads), pr = pick(padRadii);
  const a = d3.arc().innerRadius(r0).outerRadius(r1).startAngle(a0).endAngle(a1).cornerRadius(cr).padAngle(pa).padRadius(pr).digits(null);
  arcCases.push({r0: enc(r0), r1: enc(r1), a0: enc(a0), a1: enc(a1), cr: enc(cr), pa: enc(pa), pr: enc(pr),
    path: a(), path3: a.digits(3)(), centroid: a.centroid().map(enc)});
}

// ---- pies ----
const pieData = {
  simple: [1, 3, 2],
  zeros: [0, 0, 0],
  mixed: [5, -1, 0, NaN, 2.5, 7, 1e-9, 3],
  random: Array.from({length: 9}, () => Math.round(rand() * 1000) / 10),
  ties: [2, 1, 2, 1, 2],
  empty: [],
};
const pieVariants = {
  default: p => p,
  "sortValues(null)": p => p.sortValues(null),
  "sortValues(asc)": p => p.sortValues((a, b) => a - b),
  "sort(desc data)": p => p.sort((a, b) => b - a),
  "pad(0.05)": p => p.padAngle(0.05),
  "pad(10)": p => p.padAngle(10),
  "start(-1).end(2)": p => p.startAngle(-1).endAngle(2),
  "start(1).end(-3)": p => p.startAngle(1).endAngle(-3),
  "start(0).end(20).pad(0.1)": p => p.startAngle(0).endAngle(20).padAngle(0.1),
};
const pieCases = [];
for (const [dname, data] of Object.entries(pieData)) {
  for (const [vname, v] of Object.entries(pieVariants)) {
    const arcs = v(d3.pie())(data);
    pieCases.push({data: dname, variant: vname, values: data.map(enc), arcs: arcs.map(a => [a.index, enc(a.value), enc(a.startAngle), enc(a.endAngle), enc(a.padAngle)])});
  }
}

// ---- stacks ----
const matrices = {
  basic: [[1, 3, 5, 1], [2, 4, 2, 3], [1, 2, 4, 2]],
  negatives: [[1, -3, 5, -1], [-2, 4, -2, 3], [1, -2, 0, 2], [0, 0, -4, 1]],
  nans: [[1, NaN, 5, 1], [NaN, 4, 2, NaN], [1, 2, NaN, 2]],
  zeros: [[0, 0, 0], [0, 0, 0]],
  random: Array.from({length: 8}, () => Array.from({length: 5}, () => Math.round((rand() * 200 - 50)) / 10)),
  single: [[3, 1, 2]],
  empty: [],
};
const offsets = {none: d3.stackOffsetNone, expand: d3.stackOffsetExpand, diverging: d3.stackOffsetDiverging, silhouette: d3.stackOffsetSilhouette, wiggle: d3.stackOffsetWiggle};
const orders = {none: d3.stackOrderNone, reverse: d3.stackOrderReverse, appearance: d3.stackOrderAppearance, ascending: d3.stackOrderAscending, descending: d3.stackOrderDescending, insideOut: d3.stackOrderInsideOut};
const stackCases = [];
for (const [mname, m] of Object.entries(matrices)) {
  const keys = m.length ? m[0].map((_, i) => i) : [0, 1];
  for (const [oname, off] of Object.entries(offsets)) {
    for (const [rname, ord] of Object.entries(orders)) {
      const s = d3.stack().keys(keys).offset(off).order(ord)(m);
      stackCases.push({matrix: mname, offset: oname, order: rname, keys, rows: m.map(r => r.map(enc)),
        series: s.map(ser => ({key: ser.key, index: ser.index, points: ser.map(p => [enc(p[0]), enc(p[1])])}))});
    }
  }
}

// ---- symbols ----
const symbolTypes = {asterisk: d3.symbolAsterisk, circle: d3.symbolCircle, cross: d3.symbolCross, diamond: d3.symbolDiamond, diamond2: d3.symbolDiamond2, plus: d3.symbolPlus, square: d3.symbolSquare, square2: d3.symbolSquare2, star: d3.symbolStar, times: d3.symbolTimes, triangle: d3.symbolTriangle, triangle2: d3.symbolTriangle2, wye: d3.symbolWye};
const symbolCases = [];
for (const [tname, type] of Object.entries(symbolTypes)) {
  for (const size of [0, 1, 3, 10, 12.5, 64, 100, 1000, 1e6]) {
    symbolCases.push({type: tname, size: enc(size), path: d3.symbol(type, size).digits(null)(), path3: d3.symbol(type, size)()});
  }
}

// ---- links ----
const linkPoints = [[[0, 0], [100, 50]], [[10.5, -3], [-20, 40.25]], [[0, 1], [Math.PI, Math.E]], [[5, 5], [5, 5]]];
const linkCases = [];
for (const [lname, make] of Object.entries({horizontal: d3.linkHorizontal, vertical: d3.linkVertical, radial: d3.linkRadial})) {
  for (const [s, t] of linkPoints) {
    linkCases.push({link: lname, source: s.map(enc), target: t.map(enc), path: make().digits(null)({source: s, target: t}), path3: make()({source: s, target: t})});
  }
}

// ---- pointRadial ----
const pointRadialCases = [];
for (const a of [0, 1, -1, Math.PI / 2, Math.PI, 2.5, 7, -10, 1e-9]) {
  for (const r of [0, 1, 3.7, 100, -5]) {
    pointRadialCases.push({angle: enc(a), radius: enc(r), point: d3.pointRadial(a, r).map(enc)});
  }
}

// ---- digits ----
const digitsCases = [];
const dpts = [[0, Math.PI], [Math.E, 4], [-1.23456789, 1e-7], [123456.7891, -0.5]];
for (const digits of [0, 1, 2, 2.9, 5, 15, 16, null]) {
  digitsCases.push({digits, line: d3.line().digits(digits)(dpts)});
}
const digitsErrors = [];
for (const digits of [NaN, -1, -0.5]) {
  try { d3.line().digits(digits); digitsErrors.push({digits: enc(digits), message: null}); }
  catch (e) { digitsErrors.push({digits: enc(digits), message: e.message, name: e.name}); }
}

// ---- pie → arc (donut) ----
const donut = d3.pie()([3, 1, 2]).map(d3.arc().innerRadius(40).outerRadius(80).cornerRadius(3).digits(null));

const out = {donut, curveDatasets: Object.fromEntries(Object.entries(datasets).map(([k, v]) => [k, encData(v)])),
  curveCases, bundleAreaError, arcCases, pieCases, stackCases, symbolCases, linkCases, pointRadialCases, digitsCases, digitsErrors};
const file = join(dirname(fileURLToPath(import.meta.url)), "extra.json");
writeFileSync(file, JSON.stringify(out));
console.log(file, curveCases.length, arcCases.length, pieCases.length, stackCases.length, symbolCases.length);
