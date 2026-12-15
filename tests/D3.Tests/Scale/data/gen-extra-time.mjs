// Generates extra-time.json (expected values from node d3@7.9.2). Run from d3-main with TZ=America/Los_Angeles:
//   cd d3-main && TZ=America/Los_Angeles node --input-type=module < ../tests/D3.Tests/Scale/data/gen-extra-time.mjs > ../tests/D3.Tests/Scale/data/extra-time.json
import * as s from "d3-scale";
import * as t from "d3-time";
import * as ip from "d3-interpolate";

function num(x) {
  if (typeof x !== "number") return x;
  if (Number.isNaN(x)) return "NaN";
  if (x === Infinity) return "Infinity";
  if (x === -Infinity) return "-Infinity";
  if (Object.is(x, -0)) return "-0";
  return x;
}
const nums = a => a.map(num);
const val = v => typeof v === "number" ? num(v) : v === undefined ? null : v;
function safe(f) { try { return val(f()); } catch (e) { return {"throw": e.message}; } }
const ms = d => num(+d);

const intervals = utc => ({
  minute15: (utc ? t.utcMinute : t.timeMinute).every(15),
  hour3: (utc ? t.utcHour : t.timeHour).every(3),
  day: utc ? t.utcDay : t.timeDay,
  week: utc ? t.utcWeek : t.timeWeek,
  month3: (utc ? t.utcMonth : t.timeMonth).every(3),
  year10: (utc ? t.utcYear : t.timeYear).every(10)
});

const L = (...a) => +new Date(...a);
const U = (...a) => Date.UTC(...a);

// Domains (ms) spanning milliseconds to centuries, ascending and descending, DST.
function domains(mk) {
  return [
    [mk(2011, 0, 1, 12, 0, 0, 0), mk(2011, 0, 1, 12, 0, 0, 37)],
    [mk(2011, 0, 1, 12, 0, 0, 0), mk(2011, 0, 1, 12, 0, 1, 500)],
    [mk(2011, 0, 1, 12, 0, 3), mk(2011, 0, 1, 12, 0, 47)],
    [mk(2011, 0, 1, 12, 0, 27), mk(2011, 0, 1, 12, 14, 12)],
    [mk(2011, 0, 1, 12, 28, 27), mk(2011, 0, 1, 19, 4, 12)],
    [mk(2011, 2, 12, 20, 0), mk(2011, 2, 14, 4, 0)],
    [mk(2011, 2, 13, 0, 30), mk(2011, 2, 13, 5, 15)],
    [mk(2011, 10, 5, 22, 0), mk(2011, 10, 6, 6, 0)],
    [mk(2011, 10, 6, 0, 10), mk(2011, 10, 6, 3, 50)],
    [mk(2011, 0, 1, 16, 28, 27), mk(2011, 0, 23, 21, 34, 12)],
    [mk(2011, 0, 18), mk(2011, 4, 2)],
    [mk(2010, 11, 18), mk(2011, 10, 2)],
    [mk(2010, 11, 18), mk(2014, 2, 2)],
    [mk(1901, 6, 4), mk(2026, 1, 1)],
    [mk(1950, 0, 1), mk(1950, 0, 1)],
    [mk(2014, 2, 2), mk(2010, 11, 18)],
    [mk(2011, 10, 6, 3, 50), mk(2011, 10, 6, 0, 10)],
    [mk(2011, 0, 1, 12, 0, 1, 500), mk(2011, 0, 1, 12, 0, 0, 0)],
    [mk(2000, 0, 1), mk(2000, 6, 1), mk(2001, 0, 1)],
    [mk(1999, 11, 31, 23, 59, 59, 999), mk(2000, 0, 1, 0, 0, 0, 1)]
  ];
}

const formatDates = mk => [
  mk(2011, 0, 1), mk(2011, 1, 1), mk(2011, 1, 6), mk(2011, 1, 2), mk(2011, 1, 2, 11), mk(2011, 1, 2, 13),
  mk(2011, 1, 2, 11, 59), mk(2011, 1, 2, 12, 1, 9), mk(2011, 1, 2, 12, 1, 9, 123), mk(2011, 2, 13, 3), mk(2011, 10, 6, 1),
  mk(2011, 10, 6, 1, 30), mk(1999, 11, 31, 23, 59, 59, 999), mk(2024, 1, 29), mk(1905, 5, 15, 6, 7, 8, 9), mk(2050, 11, 31, 0, 0, 0, 1)
];

const specifiers = ["%Y-%m-%d %H:%M", "%c", "%x %X", "%B %d, %Y", "%I:%M:%S.%L %p", "%a %b %e %Y", "%Q", "%s", "%j %U %W %V %u %w"];

function timeCase(utc, domain, range) {
  const x = (utc ? s.scaleUtc : s.scaleTime)().domain(domain.map(d => new Date(d)));
  if (range) x.range(range);
  const d0 = domain[0], d1 = domain[domain.length - 1];
  const lo = Math.min(d0, d1), hi = Math.max(d0, d1), span = hi - lo;
  const inputs = [lo - span / 3, lo, lo + span * 0.1, lo + span * 0.25, lo + span / 3, lo + span / 2, lo + span * 0.77, hi, hi + span * 0.6].map(Math.round);
  const r = x.range();
  const ys = [-0.5, 0, 0.123, 0.25, 0.5, 0.75, 0.999, 1, 1.7].map(f => r[0] + (r[r.length - 1] - r[0]) * f);
  const c = {
    utc, domain: nums(domain), range: range ? nums(range) : null,
    inputs: nums(inputs), outputs: nums(inputs.map(v => x(new Date(v)))),
    invertIn: nums(ys), invertOut: ys.map(y => ms(x.invert(y))),
    ticks: {}, ticksInterval: {}, niceInterval: {}, niceCount: {},
    nice: x.copy().nice().domain().map(ms)
  };
  for (let n = 1; n <= 20; ++n) c.ticks[n] = x.ticks(n).map(ms);
  const dur = {minute15: 9e5, hour3: 108e5, day: 864e5, week: 6048e5, month3: 7776e6, year10: 31536e7};
  for (const [k, iv] of Object.entries(intervals(utc))) {
    const tk = span / dur[k] <= 400 ? x.ticks(iv) : null;
    c.ticksInterval[k] = tk && tk.map(ms);
    c.niceInterval[k] = x.copy().nice(iv).domain().map(ms);
  }
  for (const n of [1, 3, 5, 10, 20, 100]) c.niceCount[n] = x.copy().nice(n).domain().map(ms);
  const f = x.tickFormat();
  c.tickFormat = x.ticks().map(f);
  const xc = x.copy().clamp(true);
  c.clampOutputs = nums(inputs.map(v => xc(new Date(v))));
  c.clampInvert = ys.map(y => ms(xc.invert(y)));
  return c;
}

const time = [];
for (const utc of [false, true]) {
  const mk = utc ? U : L;
  for (const d of domains(mk)) time.push(timeCase(utc, d, null));
  time.push(timeCase(utc, [mk(2011, 0, 1), mk(2012, 0, 1)], [0, 946]));
  time.push(timeCase(utc, [mk(2011, 0, 1), mk(2011, 6, 1), mk(2012, 0, 1)], [100, -20, 50]));
}

const formats = [];
for (const utc of [false, true]) {
  const mk = utc ? U : L;
  const x = (utc ? s.scaleUtc : s.scaleTime)();
  const dates = formatDates(mk);
  const f = x.tickFormat();
  const spec = {};
  for (const sp of specifiers) spec[sp] = dates.map(x.tickFormat(10, sp));
  formats.push({utc, dates: nums(dates), multi: dates.map(d => f(new Date(d))), spec});
}

// Colour ranges and unknown.
const colors = [];
for (const utc of [false, true]) {
  const mk = utc ? U : L;
  const x = (utc ? s.scaleUtc : s.scaleTime)().domain([new Date(mk(2009, 0, 1)), new Date(mk(2010, 0, 1))]).range(["red", "blue"]);
  const inputs = [mk(2008, 6, 1), mk(2009, 0, 1), mk(2009, 3, 15), mk(2009, 6, 1), mk(2010, 0, 1)];
  colors.push({utc, interp: "default", inputs: nums(inputs), outputs: inputs.map(v => x(new Date(v)))});
  x.interpolate(ip.interpolateHsl);
  colors.push({utc, interp: "hsl", inputs: nums(inputs), outputs: inputs.map(v => x(new Date(v)))});
  x.interpolate(ip.interpolateHcl).clamp(true);
  colors.push({utc, interp: "hcl-clamp", inputs: nums(inputs), outputs: inputs.map(v => x(new Date(v)))});
}

// Sequential / diverging.
const interpolators = {
  identity: null,
  rgb: ip.interpolateRgb("red", "blue"),
  hcl: ip.interpolateHcl("steelblue", "brown"),
  hsl: ip.interpolateHsl("#fff", "#000"),
  cubehelix: ip.interpolateCubehelix("purple", "orange"),
  number: ip.interpolateNumber(10, -30)
};
const factories = {
  sequential: s.scaleSequential, sequentialLog: s.scaleSequentialLog, sequentialPow: s.scaleSequentialPow,
  sequentialSqrt: s.scaleSequentialSqrt, sequentialSymlog: s.scaleSequentialSymlog,
  diverging: s.scaleDiverging, divergingLog: s.scaleDivergingLog, divergingPow: s.scaleDivergingPow,
  divergingSqrt: s.scaleDivergingSqrt, divergingSymlog: s.scaleDivergingSymlog
};
const seqDomains = {
  sequential: [[0, 1], [-10, 30], [30, -10], [2, 2], [NaN, 2], [0.001, 1000]],
  sequentialLog: [[1, 10], [10, 1], [0.01, 500], [-100, -1], [3, 3]],
  sequentialPow: [[0, 1], [-10, 30], [30, -10], [5, 5]],
  sequentialSqrt: [[0, 1], [-4, 100], [100, 0]],
  sequentialSymlog: [[0, 1], [-1000, 1000], [1000, -10]],
  diverging: [[0, 0.5, 1], [-10, 0, 30], [30, 0, -10], [2, 2, 3], [1, 2, 2], [2, 2, 2], [NaN, 2, 3]],
  divergingLog: [[0.1, 1, 10], [3, 2, 1], [-1, -2, -3], [1, 100, 1000]],
  divergingPow: [[0, 0.5, 1], [-10, 0, 30], [30, 0, -10]],
  divergingSqrt: [[0, 0.5, 1], [-4, 1, 100]],
  divergingSymlog: [[-100, 0, 100], [-1000, 10, 1000]]
};
const params = {
  sequentialLog: [["base", 10], ["base", 2], ["base", Math.E]],
  divergingLog: [["base", 10], ["base", 2]],
  sequentialPow: [["exponent", 1], ["exponent", 2], ["exponent", 0.5], ["exponent", 0.3]],
  divergingPow: [["exponent", 1], ["exponent", 3]],
  sequentialSymlog: [["constant", 1], ["constant", 10]],
  divergingSymlog: [["constant", 1], ["constant", 0.5]]
};
const seq = [];
for (const [kind, f] of Object.entries(factories)) {
  const diverging = kind.startsWith("diverging");
  for (const domain of seqDomains[kind]) {
    for (const [pname, pval] of params[kind] ?? [[null, null]]) {
      const configs = [
        ["identity", null], ["rgb", null], ["hcl", null], ["number", null],
        ["range", diverging ? [0, 50, 200] : [0, 100]],
        ["rangeRound", diverging ? [0, 50, 200] : [0, 100]],
        ["rangeColor", diverging ? ["red", "white", "green"] : ["white", "steelblue"]]
      ];
      for (const [cfg, r] of configs) for (const clamp of [false, true]) {
        const x = f();
        if (pname) x[pname](pval);
        x.domain(domain);
        if (cfg === "range") x.range(r);
        else if (cfg === "rangeRound") x.rangeRound(r);
        else if (cfg === "rangeColor") x.range(r);
        else if (interpolators[cfg]) x.interpolator(interpolators[cfg]);
        x.clamp(clamp);
        const lo = Math.min(...domain.filter(v => !isNaN(v))), hi = Math.max(...domain.filter(v => !isNaN(v)));
        const sp = hi - lo || 1;
        const inputs = [lo - sp, lo, lo + sp * 0.01, lo + sp * 0.2, lo + sp * 0.5, lo + sp * 0.73, hi, hi + sp * 0.5, NaN];
        const outs = inputs.map(v => safe(() => x(v)));
        const c = {kind, pname, pval: num(pval), domain: nums(domain), cfg, r: r ?? null, clamp,
          inputs: nums(inputs), outputs: outs,
          range: [0, 0.5, 1].filter((_, i) => diverging || i !== 1).map(v => safe(() => x.interpolator()(v)))};
        if (!clamp && (cfg === "identity" || cfg === "rgb")) {
          c.ticks = {};
          c.tickFormat = {};
          for (const n of [1, 2, 5, 10, 20]) {
            const tk = x.ticks(n);
            c.ticks[n] = nums(tk);
            c.tickFormat[n] = tk.map(x.tickFormat(n));
          }
          c.nice = nums(x.copy().nice().domain());
          c.copyOutputs = nums(inputs.map(v => { const y = x.copy()(v); return typeof y === "number" ? y : NaN; }));
        }
        seq.push(c);
      }
    }
  }
}

// sequentialQuantile
const sq = [];
for (const domain of [[0, 1, 2, 3, 10], [3, 6, 7, 8, 8, 10, 13, 15, 16, 20], [5], [], [1.5, -2, 7.25, NaN, 0.1, 100, 3, 3, 3]]) {
  for (const cfg of ["identity", "rgb"]) {
    const x = s.scaleSequentialQuantile(interpolators[cfg] ?? (t => t)).domain(domain);
    const inputs = [-5, 0, 0.5, 1, 2.5, 3, 7, 8, 10, 15, 20, 101, NaN];
    sq.push({cfg, domain: nums(domain), inputs: nums(inputs), outputs: inputs.map(v => { const y = x(v); return typeof y === "number" ? num(y) : y ?? null; }),
      range: x.range().map(v => typeof v === "number" ? num(v) : v),
      quantiles: Object.fromEntries([1, 2, 3, 4, 10].map(n => [n, nums(x.quantiles(n))])),
      sorted: nums(x.domain())});
  }
}

process.stdout.write(JSON.stringify({time, formats, colors, seq, sq}));
