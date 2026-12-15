// Generates tests/D3.Tests/Force/data/scenarios.json (expected values from node d3@7.9.2).
// Run: cd d3-main && node --input-type=module < ../tests/D3.Tests/Force/data/gen-scenarios.mjs
import * as d3 from "d3-force";
import fs from "node:fs";

const OUT = "/Users/elilabs/Documents/github/D3-MAUI/tests/D3.Tests/Force/data/scenarios.json";

function hex(x) {
  const b = new DataView(new ArrayBuffer(8));
  b.setFloat64(0, x);
  return b.getBigUint64(0).toString(16).padStart(16, "0");
}

// Accessor table; mirrored in ExtraForceTest.cs.
const fns = {
  radiusMod7: (d, i) => 3 + (i % 7) * 2,
  xGroup: (d) => d.group * 100,
  yGroup: (d) => (d.group % 2) * 80 - 40,
  strengthGroup: (d) => 0.05 + d.group * 0.02,
  radiusAlt: (d, i) => i % 2 ? 100 : 200,
  radiusNaNEvery5: (d, i) => i % 5 === 0 ? NaN : 150,
  chargeIndex: (d, i) => -10 - (i % 5) * 8,
  chargeMixed: (d, i) => i % 4 === 0 ? 20 : -25,
  chargeZeroSome: (d, i) => i % 3 === 0 ? 0 : -30,
  linkDist: (l, i) => 20 + (i % 4) * 15,
  linkStrength: (l) => 0.3 + (l.source.index % 3) * 0.2,
  xNaNOdd: (d, i) => i % 2 ? NaN : 50,
  nodeId: (d) => d.id,
};
const randoms = {
  lcg2: () => { let s = 12345; return () => (s = (s * 69069 + 1) % 4294967296) / 4294967296; },
};
const val = (v) => typeof v === "string" ? fns[v] : v;

function chainLinks(n) { const l = []; for (let i = 1; i < n; ++i) l.push([i - 1, i]); return l; }
function graphLinks(n, extra) {
  // tree + a few deterministic cross links
  const l = [];
  for (let i = 1; i < n; ++i) l.push([Math.floor((i - 1) / 2), i]);
  for (let k = 0; k < extra; ++k) l.push([(k * 7) % n, (k * 13 + 5) % n]);
  return l.filter(([s, t]) => s !== t);
}
function spiralPositions(n) { const p = []; for (let i = 0; i < n; ++i) p.push([((i * 37) % 101) - 50 + 0.25 * i, ((i * 53) % 97) - 48 - 0.5 * i]); return p; }

const scenarios = [
  {name: "manyBodyOnly", n: 50, forces: [{type: "manyBody"}]},
  {name: "graphLinkManyBodyCenter", n: 30, forces: [
    {type: "link", links: graphLinks(30, 6)}, {type: "manyBody"}, {type: "center", x: 100, y: 50}]},
  {name: "collideVaryingRadii", n: 40, forces: [
    {type: "collide", radius: "radiusMod7", strength: 0.7, iterations: 2}, {type: "manyBody", strength: -5}]},
  {name: "xyPositioning", n: 30, forces: [
    {type: "x", x: "xGroup", strength: "strengthGroup"}, {type: "y", y: 50, strength: 0.05}, {type: "manyBody", strength: -15}]},
  {name: "xyAccessorsNaN", n: 20, forces: [
    {type: "x", x: "xNaNOdd"}, {type: "y", y: "yGroup", strength: 0.2}, {type: "collide", radius: 5}]},
  {name: "radial", n: 40, forces: [
    {type: "radial", radius: "radiusAlt", x: 10, y: -20, strength: 0.3}, {type: "collide", radius: 4}]},
  {name: "radialNaNRadius", n: 25, forces: [
    {type: "radial", radius: "radiusNaNEvery5"}, {type: "manyBody", strength: -10}]},
  {name: "fixedNodes", n: 20, fixed: [[0, 0, 0], [5, 100, null], [12, null, -80], [19, -60, 60]], forces: [
    {type: "link", links: chainLinks(20)}, {type: "manyBody"}, {type: "center"}]},
  {name: "customStrengthsDistances", n: 30, forces: [
    {type: "link", links: graphLinks(30, 10), distance: "linkDist", strength: "linkStrength", iterations: 3},
    {type: "manyBody", strength: "chargeIndex"}]},
  {name: "thetaDistanceMinMax", n: 60, forces: [
    {type: "manyBody", theta: 0.5, distanceMin: 5, distanceMax: 80}]},
  {name: "thetaLarge", n: 60, positions: true, forces: [
    {type: "manyBody", theta: 1.5, distanceMax: 1e6, strength: "chargeMixed"}]},
  {name: "chargeZeroSome", n: 45, forces: [{type: "manyBody", strength: "chargeZeroSome"}, {type: "center", strength: 0.5}]},
  {name: "decays", n: 30, alphaDecay: 0.05, velocityDecay: 0.2, alphaTarget: 0.3, alphaMin: 0.01, forces: [
    {type: "link", links: graphLinks(30, 4), distance: 40}, {type: "manyBody", strength: -50}]},
  {name: "coincident", n: 15, coincident: true, forces: [{type: "manyBody"}, {type: "collide", radius: 3}]},
  {name: "coincidentLinks", n: 8, coincident: true, forces: [{type: "link", links: chainLinks(8)}]},
  {name: "stringIds", n: 25, idMode: "id", forces: [
    {type: "link", links: graphLinks(25, 5), id: "nodeId"}, {type: "manyBody", strength: -40}, {type: "center", x: -30}]},
  {name: "explicitPositions", n: 35, positions: true, forces: [
    {type: "manyBody"}, {type: "collide", radius: 6, strength: 0.4}, {type: "x"}, {type: "y"}]},
  {name: "customRandom", n: 12, coincident: true, random: "lcg2", forces: [{type: "manyBody"}, {type: "collide", radius: 2}]},
  {name: "midChanges", n: 30, forces: [
    {type: "link", links: chainLinks(30)}, {type: "manyBody"}, {type: "collide", radius: 3}],
    after100: [{op: "alpha", value: 1}, {op: "collideRadius", name: "collide2", value: 12}, {op: "removeForce", name: "link0"},
      {op: "fix", i: 3, fx: 10, fy: 20}, {op: "unfix", i: 0}, {op: "velocityDecay", value: 0.5}]},
  {name: "large", n: 200, forces: [
    {type: "link", links: graphLinks(200, 40)}, {type: "manyBody"}, {type: "center"}, {type: "collide", radius: "radiusMod7"}]},
];

function makeForce(f) {
  switch (f.type) {
    case "manyBody": {
      const m = d3.forceManyBody();
      if (f.strength !== undefined) m.strength(val(f.strength));
      if (f.theta !== undefined) m.theta(f.theta);
      if (f.distanceMin !== undefined) m.distanceMin(f.distanceMin);
      if (f.distanceMax !== undefined) m.distanceMax(f.distanceMax);
      return m;
    }
    case "link": {
      const l = d3.forceLink();
      if (f.id) l.id(fns[f.id]);
      l.links(f.links.map(([s, t]) => f.id ? {source: "n" + s, target: "n" + t} : {source: s, target: t}));
      if (f.distance !== undefined) l.distance(val(f.distance));
      if (f.strength !== undefined) l.strength(val(f.strength));
      if (f.iterations !== undefined) l.iterations(f.iterations);
      return l;
    }
    case "center": {
      const c = d3.forceCenter(f.x, f.y);
      if (f.strength !== undefined) c.strength(f.strength);
      return c;
    }
    case "collide": {
      const c = d3.forceCollide(val(f.radius));
      if (f.strength !== undefined) c.strength(f.strength);
      if (f.iterations !== undefined) c.iterations(f.iterations);
      return c;
    }
    case "x": {
      const x = d3.forceX(val(f.x));
      if (f.strength !== undefined) x.strength(val(f.strength));
      return x;
    }
    case "y": {
      const y = d3.forceY(val(f.y));
      if (f.strength !== undefined) y.strength(val(f.strength));
      return y;
    }
    case "radial": {
      const r = d3.forceRadial(val(f.radius), f.x, f.y);
      if (f.strength !== undefined) r.strength(val(f.strength));
      return r;
    }
  }
  throw new Error(f.type);
}

function run(s) {
  const nodes = [];
  const pos = s.positions ? spiralPositions(s.n) : null;
  for (let i = 0; i < s.n; ++i) {
    const d = {id: "n" + i, group: i % 4};
    if (pos) d.x = pos[i][0], d.y = pos[i][1];
    if (s.coincident) d.x = 0, d.y = 0;
    nodes.push(d);
  }
  for (const [i, fx, fy] of s.fixed || []) { if (fx !== null) nodes[i].fx = fx; if (fy !== null) nodes[i].fy = fy; }
  const sim = d3.forceSimulation(nodes).stop();
  if (s.random) sim.randomSource(randoms[s.random]());
  if (s.alphaDecay !== undefined) sim.alphaDecay(s.alphaDecay);
  if (s.velocityDecay !== undefined) sim.velocityDecay(s.velocityDecay);
  if (s.alphaTarget !== undefined) sim.alphaTarget(s.alphaTarget);
  if (s.alphaMin !== undefined) sim.alphaMin(s.alphaMin);
  s.forces.forEach((f, k) => sim.force(f.name || f.type + k, makeForce(f)));
  const snap = (ticks) => ({ticks, alpha: hex(sim.alpha()),
    nodes: nodes.map(d => [d.index, hex(d.x), hex(d.y), hex(d.vx), hex(d.vy)])});
  const checkpoints = [snap(0)];
  let done = 0;
  for (const t of [1, 10, 100, 300]) {
    sim.tick(t - done); done = t;
    if (t === 100 && s.after100) {
      for (const a of s.after100) {
        switch (a.op) {
          case "alpha": sim.alpha(a.value); break;
          case "velocityDecay": sim.velocityDecay(a.value); break;
          case "collideRadius": sim.force(a.name).radius(a.value); break;
          case "removeForce": sim.force(a.name, null); break;
          case "fix": nodes[a.i].fx = a.fx; nodes[a.i].fy = a.fy; break;
          case "unfix": nodes[a.i].fx = null; nodes[a.i].fy = null; break;
        }
      }
    }
    checkpoints.push(snap(t));
  }
  const finds = [];
  for (const x of [-200, -50, 0, 50, 200]) for (const y of [-200, -50, 0, 50, 200]) for (const r of [null, 10, 40]) {
    const f = r === null ? sim.find(x, y) : sim.find(x, y, r);
    finds.push([x, y, r, f === undefined ? -1 : f.index]);
  }
  // link state after the run (resolved endpoints)
  const links = [];
  for (const [name, force] of [...s.forces.entries()].map(([k, f]) => [f.name || f.type + k, sim.force(f.name || f.type + k)])) {
    if (force && force.links) links.push({name, endpoints: force.links().map(l => [l.index, l.source.index, l.target.index])});
  }
  return {checkpoints, finds, links};
}

const out = scenarios.map(s => ({spec: s, result: run(s)}));
fs.writeFileSync(OUT, JSON.stringify(out));
console.log("wrote", out.length, "scenarios", fs.statSync(OUT).size, "bytes");
