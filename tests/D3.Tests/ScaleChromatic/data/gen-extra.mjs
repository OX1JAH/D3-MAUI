// Generates extra.json: expected values from node d3-scale-chromatic@3.1.1 (d3@7.9.2) for ExtraScaleChromaticTest.cs.
// Run from the repository root: node tests/D3.Tests/ScaleChromatic/data/gen-extra.mjs   (output is deterministic)
//
// Numbers are written as N(x): String(x), with "-0" for negative zero; String(x) round-trips every double exactly.
// A JS undefined result (or an array hole) is written as null.
import {createRequire} from "node:module";
import {writeFileSync} from "node:fs";
import {fileURLToPath} from "node:url";
const require = createRequire(new URL("../../../../d3-main/package.json", import.meta.url));
const d3 = await import(require.resolve("d3-scale-chromatic"));
const {scaleSequential} = await import(require.resolve("d3-scale"));
const {interpolateRgbBasisClosed} = await import(require.resolve("d3-interpolate"));

const N = x => Object.is(x, -0) ? "-0" : String(x);
const dv = new DataView(new ArrayBuffer(8));
const nextDown = x => { // largest double < x, for x > 0
  dv.setFloat64(0, x); dv.setBigUint64(0, dv.getBigUint64(0) - 1n); return dv.getFloat64(0);
};

// t values: specials, 200 evenly spaced values in [0, 1], and every bucket edge k/256 (viridis family) and
// k/9, k/11 (the largest ColorBrewer schemes) together with the double just below it.
const T = [-0.5, 0, -0, 0.001, 0.01, 0.1, 0.25, 1 / 3, 0.5, 2 / 3, 0.75, 0.9, 0.99, 0.999, 0.9999999999999999, 1, 1.5,
  NaN, Infinity, -Infinity, 5e-324, -5e-324, 1e-300, 2, -1, 2.25, -1.75, 1e10, -1e10, 1e300];
for (let i = 0; i < 200; ++i) T.push(i / 199);
for (const n of [256, 11, 9]) for (let k = 1; k < n; ++k) T.push(k / n, nextDown(k / n));

const keys = Object.keys(d3).sort();
const out = {node: process.version, arch: process.arch, exports: keys, T: T.map(N), schemes: {}, interpolators: {}};

for (const k of keys) {
  const v = d3[k];
  if (k.startsWith("scheme")) {
    // Categorical schemes are arrays of strings; the others are arrays of arrays with holes.
    out.schemes[k] = typeof v[v.length - 1] === "string"
      ? {categorical: true, value: v.slice()}
      : {categorical: false, value: Array.from({length: v.length}, (_, i) => i in v ? v[i].slice() : null)};
  } else {
    out.interpolators[k] = T.map(t => { const r = v(t); return r === undefined ? null : r; });
  }
}

// rampClosed.js (not exported by index.js and not in the dist bundle): the same code, run on d3-scale/d3-interpolate.
function colors(specifier) {
  var n = specifier.length / 6 | 0, colors = new Array(n), i = 0;
  while (i < n) colors[i] = "#" + specifier.slice(i * 6, ++i * 6);
  return colors;
}
function rampClosed(range) {
  var s = scaleSequential(interpolateRgbBasisClosed(colors(range))).clamp(true);
  delete s.clamp;
  return s;
}
const ranges = ["1f77b4ff7f0e2ca02cd627289467bd8c564be377c27f7f7fbcbd2217becf", "8c510ad8b365f6e8c3c7eae55ab4ac01665e", "ff0000"];
out.rampClosed = ranges.map(range => {
  const s = rampClosed(range);
  return {range, domain: s.domain().map(N), clampIsDeleted: s.clamp === undefined, values: T.map(t => s(t) ?? null)};
});

writeFileSync(fileURLToPath(new URL("extra.json", import.meta.url)), JSON.stringify(out));
console.log("extra.json:", keys.length, "exports,", T.length, "t values");
