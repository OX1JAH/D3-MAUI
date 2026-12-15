// Generates tests/D3.Tests/Random/data/sequences.json: the first draws of every d3-random distribution with a
// seeded randomLcg source, as computed by node with d3-random 7.9.2 (d3-random 3.0.2).
// Run from d3-main/:  node --input-type=module < ../tests/D3.Tests/Random/data/gen-data.mjs > ../tests/D3.Tests/Random/data/sequences.json
// Doubles are stored as 16-hex-digit IEEE-754 bit patterns; special arguments as strings ("NaN", "Infinity", "-Infinity").
import * as d3 from "d3-random";

const buf = new DataView(new ArrayBuffer(8));
const hex = (x) => { buf.setFloat64(0, x); return buf.getBigUint64(0).toString(16).padStart(16, "0"); };
const enc = (a) => a === null ? null : Number.isFinite(a) ? a : String(a);
const N = 100;

const lcgSeeds = [0, 0.42, 0.5, 0.9051667019185816, 0.999999999, 1, 1.5, 2, 42, -1, -0.5, -42.7, 1e10, -1e10,
  2 ** 31, 2 ** 32 + 5, 2 ** 53, 1e300, NaN, Infinity, -Infinity, 5e-324, -0];
const lcg = lcgSeeds.map(seed => {
  const r = d3.randomLcg(seed);
  return {seed: enc(seed), seedBits: hex(seed), values: Array.from({length: N}, () => hex(r()))};
});

// Each case: one factory = d3[fn].source(randomLcg(seed)); generators created in order from that same factory,
// each drawing n values before the next is created (exercises state shared inside a factory, e.g. gamma's normal).
const specs = {
  randomUniform: [[], [null], [42], [10, 42], [-3.5, 2.25], [null, 5], [5, null], [null, null], [NaN], [Infinity]],
  randomInt: [[], [3], [21], [10, 42], [-7.5, 7.5], [0.9], [1e9], [NaN]],
  randomNormal: [[], [42], [-2], [42, 2], [-2, 0.5], [null, 3], [0, 0], [NaN, 1]],
  randomLogNormal: [[], [1], [-2, 0.5], [null, 2], [0.5, null]],
  randomBates: [[0], [1], [10], [1.5], [4.2], [-1], [NaN]],
  randomIrwinHall: [[0], [1], [10], [1.5], [4.2], [-1], [0.3], [NaN]],
  randomExponential: [[1], [0.05], [3], [0], [-1]],
  randomPareto: [[0], [1], [3], [5], [11], [0.5]],
  randomBernoulli: [[1], [0.5], [0.25], [0], [0.05], [NaN]],
  randomGeometric: [[1], [0.5], [0.25], [0.125], [0], [0.01], [0.999]],
  randomBinomial: [[100, 1], [100, 0.5], [100, 0.25], [100, 0], [0, 0], [10, 0.3], [1000, 0.3], [100000, 0.7], [50, 0.9], [NaN, 0.5], [10, NaN]],
  randomGamma: [[0.1], [0.5], [1], [2], [10], [0], [1, 2], [2, 4], [0.3, null], [123.4, 0.5]],
  randomBeta: [[1, 1], [1, 2], [2, 1], [3, 4], [0.5, 0.5], [2.7, 0.3], [0, 1], [40, 60]],
  randomWeibull: [[9], [3], [1], [0.3], [0], [-3], [-9], [4, 1, 2], [-4, 1, 2], [2, null, 3]],
  randomCauchy: [[], [5], [0, 4], [1, 3], [3, 1], [null, 2]],
  randomLogistic: [[], [5], [0, 4], [1, 3], [3, 1], [null, 2]],
  randomPoisson: [[0.001], [0.1], [0.5], [1], [2], [10], [16], [17], [100], [1000], [123456.7], [0]],
};
const seeds = [0.42, 0.7350864698209636, 3];
const cases = [];
for (const [fn, argSets] of Object.entries(specs)) {
  for (const seed of seeds) {
    const factory = d3[fn].source(d3.randomLcg(seed));
    const calls = argSets.map(args => {
      // keep the argument count (randomUniform/randomInt depend on arguments.length); null = undefined
      const g = factory(...args.map(a => a === null ? undefined : a));
      return {args: args.map(enc), values: Array.from({length: N}, () => hex(g()))};
    });
    cases.push({fn, seed, calls});
  }
}
console.log(JSON.stringify({version: "d3-random@3.0.2 (d3@7.9.2)", n: N, lcg, cases}));
