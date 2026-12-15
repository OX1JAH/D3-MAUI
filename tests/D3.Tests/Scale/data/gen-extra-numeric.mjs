// Generator of extra-numeric.json (expected values for ExtraScaleNumericTest.cs).
// Run: cd d3-main && TZ=America/Los_Angeles node --input-type=module < ../tests/D3.Tests/Scale/data/gen-extra-numeric.mjs > ../tests/D3.Tests/Scale/data/extra-numeric.json
import * as d3 from "d3-scale";

const enc = x => typeof x === "number"
  ? (Number.isNaN(x) ? "NaN" : x === Infinity ? "Infinity" : x === -Infinity ? "-Infinity" : Object.is(x, -0) ? "-0" : x)
  : x === undefined ? null : x;
const encA = a => Array.from(a, enc);

function inputsFor(domain, type) {
  const a = domain[0], b = domain[domain.length - 1];
  const lo = Math.min(a, b), hi = Math.max(a, b);
  const span = hi - lo || 1;
  let v = [lo, hi, (lo + hi) / 2, lo + span * 0.1, lo + span * 0.37, hi - span * 0.01, lo - span * 0.5, hi + span * 0.5,
    lo - span * 3, 0, -0, NaN, Infinity, -Infinity, ...domain];
  if (type === "log") {
    const g = lo > 0 ? [lo * 0.5, lo * 2, hi * 1.5, Math.sqrt(lo * hi), lo * 1.0001] : [lo * 2, hi * 0.5, -Math.sqrt(lo * hi), hi * 1.5];
    v = v.concat(g);
  }
  return v;
}

function invertInputs(range) {
  const a = range[0], b = range[range.length - 1];
  const span = (b - a) || 1;
  return [a, b, (a + b) / 2, a + span * 0.25, a - span, b + span * 0.3, 0, NaN, ...range];
}

const tickCounts = [null, ...Array.from({length: 26}, (_, i) => i), NaN, Infinity, 2.5, -3];
const specs = [null, "", ",f", ".2f", "s", "$s", "+%", "e", "g", "r", ".3r", "p", "d", "~s", ",.2r"];
const fmtCounts = [null, 1, 5, 20];
const logSpecs = [null, "s", ".2f", ",", "~s", "+,d"];
const logFmtCounts = [null, 5, Infinity];

function make(c) {
  let s;
  switch (c.type) {
    case "linear": s = d3.scaleLinear(); break;
    case "pow": s = d3.scalePow().exponent(c.param); break;
    case "sqrt": s = d3.scaleSqrt(); break;
    case "log": s = d3.scaleLog().base(c.param); break;
    case "symlog": s = d3.scaleSymlog().constant(c.param); break;
    case "radial": s = d3.scaleRadial(); break;
    case "identity": s = d3.scaleIdentity(); break;
  }
  s.domain(c.domain);
  if (c.type !== "identity") {
    if (c.rangeRound) s.rangeRound(c.range); else s.range(c.range);
    s.clamp(c.clamp);
  }
  if (c.nice !== null) (c.type === "log" ? s.nice() : s.nice(c.nice));
  if (c.unknown !== null) s.unknown(c.unknown);
  return s;
}

const continuous = [];
function add(type, param, domain, range, {clamp = false, nice = null, unknown = null, rangeRound = false, full = false, light = nice !== null && !full} = {}) {
  const c = {type, param, domain, range: type === "identity" ? domain : range, clamp, nice, unknown, rangeRound};
  const s = make(c);
  // "light" cases (nice without full) mainly check the niced domain, so they use fewer inputs.
  const inputs = light ? inputsFor(domain, type).slice(0, 5) : inputsFor(domain, type);
  const inv = light ? invertInputs(s.range()).slice(0, 3) : invertInputs(s.range());
  const out = {
    type, param: enc(param), domain: encA(domain), range: encA(c.range), clamp, nice: enc(nice), unknown: enc(unknown), rangeRound,
    resultDomain: encA(s.domain()), resultRange: encA(s.range()),
    inputs: encA(inputs), outputs: encA(inputs.map(x => s(x))),
    invertInputs: encA(inv), inverts: encA(inv.map(y => s.invert(y)))
  };
  if (full) {
    out.ticks = tickCounts.map(n => { try { return {count: enc(n), values: encA(n === null ? s.ticks() : s.ticks(n))}; } catch (e) { return {count: enc(n), error: e.message}; } });
    const sp = type === "log" ? logSpecs : specs, fc = type === "log" ? logFmtCounts : fmtCounts;
    out.formats = [];
    for (const n of fc) for (const spec of sp) {
      let t;
      try { t = n === null || n === Infinity ? s.ticks() : s.ticks(n); } catch (e) { continue; }
      const f = n === null ? (spec === null ? s.tickFormat() : s.tickFormat(undefined, spec)) : s.tickFormat(n, spec === null ? undefined : spec);
      out.formats.push({count: enc(n), spec, values: t.map(f)});
    }
  }
  continuous.push(out);
}

// linear
const linDomains = [[0, 1], [1, 0], [-100, 100], [0, 96], [0.96, 0], [-0.1, 51.1], [1e-12, 3e-12], [1e15, 1.0000000000005e15],
  [0, 1e15], [-1e-6, 1e-6], [123.456, 789.012], [5, 5], [0, 0], [-50, -10], [0.7, 11.001], [12, 87], [-1e300, 1e300], [0, NaN]];
for (const d of linDomains) {
  add("linear", null, d, [0, 960], {full: true});
  add("linear", null, d, [960, 0], {clamp: true});
  if (linDomains.indexOf(d) % 3 === 0 || d.some(Number.isNaN)) add("linear", null, d, [-1, 1], {unknown: -42});
  if (linDomains.indexOf(d) % 2 === 0) add("linear", null, d, [0, 100], {rangeRound: true});
  for (const n of [1, 2, 3, 5, 7, 10, 20, 100]) add("linear", null, d, [0, 1], {nice: n});
}
for (const [d, r] of [[[0, 0.25, 0.9, 1], [0, 10, 20, 100]], [[-10, 0, 100], [0, 1, 2]], [[4, 2, 1], [1, 2, 4]], [[1, 2, 4], [4, 2, 1]],
  [[-5, -1, 0, 3, 10], [100, 50, 0, -50, -100]], [[0, 10, 10, 20], [0, 1, 2, 3]], [[1.1, 1, 2, 3, 10.9], [0, 1, 2, 3, 4]], [[-10, 0], [0, 1, 2]], [[-10, 0, 100], [0, 1]]]) {
  add("linear", null, d, r, {full: true});
  add("linear", null, d, r, {clamp: true});
  add("linear", null, d, r, {nice: 10});
}
// pow / sqrt
for (const e of [0.5, 1, 2, 3, -1, 0.33]) for (const d of [[0, 1], [-1, 1], [-10, 5], [2, 0], [1, 100], [-1, 0, 1], [0.001, 1000]]) {
  add("pow", e, d, [0, 500], {full: d.length === 2 && d[0] === -10});
  add("pow", e, d, [500, 0], {clamp: true});
  add("pow", e, d, [0, 1], {nice: 5});
}
for (const d of [[0, 1], [0, 100], [-100, 100], [100, 0], [0, 50, 100]]) {
  add("sqrt", null, d, d.length === 3 ? [0, 30, 50] : [0, 50], {full: true});
  add("sqrt", null, d, [0, 50], {clamp: true, nice: 10});
}
// log
for (const b of [10, 2, Math.E, 16, 1.5]) for (const d of [[1, 10], [0.15, 0.68], [1e-3, 1e5], [-100, -1], [-0.68, -0.15], [100, 1],
  [0.95, 1.05e8], [41, 42], [286.9252014, 329.4978332], [1, 32], [1e-29, 1e-1], [1000.1, 1], [100.1, 0.02], [1.1, 1.5, 10.9]]) {
  add("log", b, d, d.length === 3 ? [0, 1, 2] : [0, 1], {full: b === 10 || b === 2 || b === Math.E});
  add("log", b, d, [0, 1], {clamp: true});
  add("log", b, d, [0, 1], {nice: 1, full: b === 10});
}
// symlog
for (const c of [1, 0.1, 10, 1000]) for (const d of [[-100, 100], [0, 1e6], [-1e3, 10], [5, -5], [-1, 0, 1]]) {
  add("symlog", c, d, d.length === 3 ? [0, 0.5, 1] : [0, 1], {full: c === 1});
  add("symlog", c, d, [0, 1], {clamp: true, nice: 10});
}
// radial
for (const [d, r] of [[[0, 1], [0, 1]], [[0, 1], [100, 200]], [[1, 2], [10, 20]], [[-10, 0, 100], [2, 3]], [[0, 0], [1, 2]], [[0, 1], [-1, -2]], [[-0.25, 0], [1, 2]], [[0, 100], [0, 1, 4]]]) {
  add("radial", null, d, r, {full: true});
  add("radial", null, d, r, {clamp: true});
  add("radial", null, d, r, {rangeRound: true, unknown: -1});
}
// identity
for (const d of [[0, 1], [1, 0], [0.123456789, 1.23456789], [-10, 0, 100], [Infinity, NaN], [1e15, 2e15]]) {
  add("identity", null, d, d, {full: true});
  add("identity", null, d, d, {nice: 5, unknown: 7});
}

// colour ranges
const colors = [];
for (const [d, r, interp] of [[[0, 1], ["white", "steelblue"]], [[0, 100], ["red", "blue"]], [[-1, 0, 1], ["red", "blue", "green"]],
  [[0, 50, 100], ["#ff0000", "hsl(120, 100%, 50%)", "rgba(0, 0, 255, 0.5)"]], [[1, 0], ["0px", "100px"]], [[0, 1], ["hsl(0,100%,50%)", "hsl(240,100%,50%)"]]]) {
  for (const type of ["linear", "log", "pow", "symlog"]) {
    const dd = type === "log" ? d.map(x => x + 2) : d;
    const s = (type === "linear" ? d3.scaleLinear() : type === "log" ? d3.scaleLog() : type === "pow" ? d3.scalePow().exponent(2) : d3.scaleSymlog()).domain(dd).range(r);
    for (const clamp of [false, true]) {
      s.clamp(clamp);
      const inputs = inputsFor(dd, type);
      colors.push({type, domain: encA(dd), range: r, clamp, inputs: encA(inputs), outputs: inputs.map(x => s(x) === undefined ? null : s(x))});
    }
  }
}

// free tickFormat
const tickFormats = [];
for (const [a, b] of [[0, 1], [-100, 100], [0, 9], [0, 0.9], [0.19, 0.21], [0, 1e6], [0, NaN], [-1e-7, 1e-7], [1e9, 1e10], [3, 3], [-5, 123456]])
  for (const n of [1, 5, 20])
    for (const spec of specs) {
      const t = d3.scaleLinear().domain([a, b]).ticks(n);
      const values = [...t, a, b, (a + b) / 3, 0.1234567, -2.5, 1e21];
      const f = d3.tickFormat(a, b, n, spec === null ? undefined : spec);
      tickFormats.push({start: enc(a), stop: enc(b), count: n, spec, values: encA(values), outputs: values.map(f)});
    }

// band / point
const bands = [];
const letters = ["a", "b", "c", "d", "e", "f"];
for (const type of ["band", "point"]) for (let n = 0; n <= 6; ++n) for (const range of [[0, 960], [120, 0], [0, 100], [1, 2], [-50, 50.5]])
  for (const v of [{}, {padding: 0.2}, {padding: 0.5}, {padding: 1}, {paddingInner: 0.1, paddingOuter: 0.3}, {align: 0}, {align: 1},
    {round: true}, {round: true, padding: 0.1}, {round: true, align: 0.25, paddingInner: 0.3}, {rangeRound: true}, {paddingInner: 2, paddingOuter: -1}, {align: 3}]) {
    if (type === "point" && "paddingInner" in v) continue;
    const s = type === "band" ? d3.scaleBand() : d3.scalePoint();
    s.domain(letters.slice(0, n));
    if (v.rangeRound) s.rangeRound(range); else s.range(range);
    if (v.round) s.round(true);
    if ("padding" in v) s.padding(v.padding);
    if ("paddingInner" in v) s.paddingInner(v.paddingInner);
    if ("paddingOuter" in v) s.paddingOuter(v.paddingOuter);
    if ("align" in v) s.align(v.align);
    bands.push({type, n, range, ...v, step: enc(s.step()), bandwidth: enc(s.bandwidth()), values: encA(s.domain().map(s)), missing: enc(s("zz")),
      paddingInnerOut: type === "band" ? enc(s.paddingInner()) : null, paddingOuterOut: type === "band" ? enc(s.paddingOuter()) : enc(s.padding()), alignOut: enc(s.align())});
  }

// quantile
const quantiles = [];
for (const domain of [[3, 6, 7, 8, 8, 10, 13, 15, 16, 20], [3, 6, 7, 8, 8, 9, 10, 13, 15, 16, 20], [1], [], [5, 5, 5], [-1e3, 0.5, 2, 1e6, 7, 7, 7.5],
  Array.from({length: 50}, (_, i) => Math.sin(i) * 100)])
  for (const k of [1, 2, 3, 4, 5, 7, 10]) {
    const range = Array.from({length: k}, (_, i) => i * 10);
    const s = d3.scaleQuantile().domain(domain).range(range);
    const inputs = [...inputsFor(domain.length ? [Math.min(...domain), Math.max(...domain)] : [0, 1], "linear"), ...domain];
    quantiles.push({domain: encA(domain), range, quantiles: encA(s.quantiles()), inputs: encA(inputs), outputs: encA(inputs.map(x => s(x))),
      extents: range.concat([-1]).map(y => encA(s.invertExtent(y)))});
  }

// quantize
const quantizes = [];
for (const domain of [[0, 1], [1, 0], [-1.2, 2.4], [4.2, 6.2], [0, 1e-9], [5, 5], [-100, 100]])
  for (const k of [1, 2, 3, 4, 7, 10])
    for (const nice of [null, 5, 10]) {
      const range = Array.from({length: k}, (_, i) => i);
      const s = d3.scaleQuantize().domain(domain).range(range);
      if (nice !== null) s.nice(nice);
      const inputs = inputsFor(s.domain(), "linear");
      quantizes.push({domain: encA(domain), range, nice, resultDomain: encA(s.domain()), thresholds: encA(s.thresholds()),
        inputs: encA(inputs), outputs: encA(inputs.map(x => s(x))), extents: range.concat([-1]).map(y => encA(s.invertExtent(y))),
        ticks: [1, 5, 10].map(n => encA(s.ticks(n)))});
    }

// threshold
const thresholds = [];
for (const [domain, range] of [[[0.5], [0, 1]], [[1 / 3, 2 / 3], [0, 1, 2]], [[0, 10, 100], [0, 1, 2, 3]], [[0, 10, 100], [0, 1]],
  [[5, 1], [0, 1, 2]], [[-1, 0, 1, 2, 3], [0, 1, 2, 3, 4, 5]], [[0, 1], [7]], [[0, 1], []]]) {
  const s = d3.scaleThreshold().domain(domain).range(range);
  const inputs = [-1e9, -1, -0.5, 0, 0.2, 1 / 3, 0.4, 0.5, 2 / 3, 0.9, 1, 1.5, 2, 3, 10, 50, 100, 1e9, NaN, Infinity, -Infinity];
  thresholds.push({strings: false, domain: encA(domain), range, inputs: encA(inputs), outputs: encA(inputs.map(x => s(x))),
    extents: range.concat([-1]).map(y => encA(s.invertExtent(y)))});
}
for (const [domain, range] of [[["10", "2"], [0, 1, 2]], [["b", "d", "f"], [0, 1, 2, 3]], [["apple", "banana"], [0, 1, 2]]]) {
  const s = d3.scaleThreshold().domain(domain).range(range);
  const inputs = ["0", "1", "10", "100", "12", "2", "3", "a", "b", "c", "d", "e", "f", "g", "", "apple", "apricot", "zebra", "B"];
  thresholds.push({strings: true, domain, range, inputs, outputs: encA(inputs.map(x => s(x))),
    extents: range.concat([-1]).map(y => s.invertExtent(y).map(v => v === undefined ? null : v))});
}

// ordinal
const ordinals = [];
for (const [domain, range, unknown, inputs] of [
  [null, ["a", "b", "c"], null, ["x", "y", "z", "w", "x", "v", "u", "y"]],
  [["x", "y"], ["a", "b", "c"], null, ["x", "y", "z", "w", "x", "q"]],
  [["x", "y", "x", "z"], ["a"], "gray", ["x", "y", "z", "w", "q"]],
  [["x", "y"], [], null, ["x", "z"]],
  [["x", "y"], ["a", "b"], "", ["x", "z", "y"]],
  [[], ["r", "g", "b", "k"], null, ["1", "2", "3", "4", "5", "6", "1", "9"]]]) {
  const s = d3.scaleOrdinal().range(range);
  if (domain) s.domain(domain);
  if (unknown !== null) s.unknown(unknown);
  const outputs = inputs.map(x => s(x) === undefined ? null : s(x));
  ordinals.push({domain, range, unknown, inputs, outputs, resultDomain: s.domain()});
}

process.stdout.write(JSON.stringify({continuous, colors, tickFormats, bands, quantiles, quantizes, thresholds, ordinals}));
