// Generates the expected values for tests/D3.Tests/Time/ExtraTimeDataTest.cs from the real JS (node + d3-time 3.1.1,
// the version in d3@7.9.2). Run from d3-main/ so that d3-time resolves:
//   cd d3-main && TZ=America/Los_Angeles node ../tests/D3.Tests/Time/data/gen-data.mjs
// Time values are plain JSON numbers (all integral ms); NaN is written as null. Output is deterministic.
import fs from "node:fs";
import path from "node:path";
import {pathToFileURL} from "node:url";
const d3 = await import(pathToFileURL(path.join(process.cwd(), "node_modules/d3-time/dist/d3-time.mjs")).href); // cwd must be d3-main/

if (Intl.DateTimeFormat().resolvedOptions().timeZone !== "America/Los_Angeles") throw new Error("run with TZ=America/Los_Angeles");
const out = import.meta.dirname;
let seed = 0x2545f491;
function rnd() { seed |= 0; seed = seed + 0x6D2B79F5 | 0; let t = Math.imul(seed ^ seed >>> 15, 1 | seed); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }
const randInt = (a, b) => a + Math.floor(rnd() * (b - a + 1));
const pick = a => a[Math.floor(rnd() * a.length)];
const num = x => Number.isNaN(x) ? null : x;
const write = (name, obj) => { fs.writeFileSync(path.join(out, name), JSON.stringify(obj)); console.log(name, fs.statSync(path.join(out, name)).size); };
const H = 36e5, D = 864e5;

// ---- sample instants -------------------------------------------------------------------------------------------
// LMT (before 1883-11-18 20:00Z in Los Angeles) is excluded from the exact local tables: .NET's TimeZoneInfo rounds
// the -7:52:58 LMT offset to -7:53 (see ExtraTimeTest for that documented deviation).
const lmtEnd = Date.UTC(1883, 10, 18, 20);
const instants = [];
// DST transitions (spring forward / fall back) of many years, with nearby instants.
for (let y = 1918; y <= 2040; y += (y < 1970 ? 7 : 1)) {
  for (let m = 0; m < 12; m++) {
    const a = new Date(y, m, 1), b = new Date(y, m + 1, 1);
    if (a.getTimezoneOffset() === b.getTimezoneOffset()) continue;
    // binary search the transition instant
    let lo = +a, hi = +b;
    while (hi - lo > 1) { const mid = Math.floor((lo + hi) / 2); if (new Date(mid).getTimezoneOffset() === a.getTimezoneOffset()) lo = mid; else hi = mid; }
    for (const d of [-25 * H, -H - 1, -H, -1, 0, 1, 30 * 6e4, H - 1, H, H + 1, 2 * H, 23 * H, 25 * H]) instants.push(hi + d);
  }
}
for (let i = 0; i < 600; i++) instants.push(randInt(lmtEnd + D, Date.UTC(2100, 0, 1)));
for (let i = 0; i < 60; i++) instants.push(randInt(Date.UTC(2100, 0, 1), 8.64e15));                 // far future
for (const t of [8.64e15, 8.64e15 - 1, Date.UTC(9999, 11, 31, 23, 59, 59, 999), Date.UTC(10000, 0, 1), Date.UTC(275760, 8, 13) - 1,
  0, -1, 1, Date.UTC(1970, 0, 1, 8), Date.UTC(2000, 1, 29, 12), Date.UTC(2100, 1, 28, 12), Date.UTC(2016, 11, 31, 23, 59, 59, 999)]) instants.push(t);
// UTC-only extremes (any instant; local getters differ before 1883 because of the LMT rounding)
const utcOnly = [-8.64e15, -8.64e15 + 1, Date.UTC(-1, 0, 1), Date.UTC(0, 0, 1), Date.UTC(-271821, 3, 20), -62135596800000, -62135596800001];
for (let i = 0; i < 60; i++) utcOnly.push(randInt(-8.64e15, lmtEnd));

// ---- 1. getters ------------------------------------------------------------------------------------------------
const localGetters = ["getFullYear", "getMonth", "getDate", "getDay", "getHours", "getMinutes", "getSeconds", "getMilliseconds", "getTimezoneOffset"];
const utcGetters = ["getUTCFullYear", "getUTCMonth", "getUTCDate", "getUTCDay", "getUTCHours", "getUTCMinutes", "getUTCSeconds", "getUTCMilliseconds"];
const getters = [];
for (const t of instants) { const d = new Date(t); getters.push([t, d.toISOString(), ...localGetters.map(g => d[g]()), ...utcGetters.map(g => d[g]())]); }
const utcGetterRows = [];
for (const t of utcOnly) { const d = new Date(t); utcGetterRows.push([t, d.toISOString(), ...utcGetters.map(g => d[g]())]); }

// ---- 2. constructor / Date.UTC ---------------------------------------------------------------------------------
const ctor = [];
const fieldPool = () => [randInt(1890, 2060), randInt(-14, 25), randInt(-35, 70), randInt(-30, 50), randInt(-100, 150), randInt(-100, 150), randInt(-2000, 2000)];
for (let i = 0; i < 400; i++) {
  const f = fieldPool();
  const n = randInt(2, 7);
  const args = f.slice(0, n);
  if (rnd() < 0.1) args[randInt(1, n - 1)] += 0.5;
  ctor.push([args, num(+new Date(...args)), num(Date.UTC(...args))]);
}
// gaps and overlaps: every half hour around each transition day
for (let y = 1990; y <= 2030; y += 3) for (const [m, d] of [[2, 8], [2, 9], [2, 10], [2, 11], [2, 12], [2, 13], [2, 14], [10, 1], [10, 2], [10, 3], [10, 4], [10, 5], [10, 6], [10, 7], [3, 1], [3, 2], [9, 25], [9, 26], [9, 27], [9, 28], [9, 29], [9, 30], [9, 31]])
  for (const [h, mi] of [[0, 59], [1, 0], [1, 30], [1, 59], [2, 0], [2, 30], [2, 59], [3, 0], [3, 30]])
    ctor.push([[y, m, d, h, mi], num(+new Date(y, m, d, h, mi)), num(Date.UTC(y, m, d, h, mi))]);
for (const args of [[0, 0], [99, 11, 31], [100, 0], [-1, 0], [-1, 11, 18], [10000, 0], [275760, 8, 13], [275760, 8, 14], [-271821, 3, 20], [-271821, 3, 19], [NaN, 0], [2000, NaN], [2000, 0, Infinity], [1e6, 0], [1000001, 0], [2000, 1e7], [2000, 1e8], [2000, 0, 1e8], [2000, 0, 1, 1e10]])
  ctor.push([args.map(num), num(+new Date(...args)), num(Date.UTC(...args))]);

// ---- 3. setters ------------------------------------------------------------------------------------------------
const setterArity = { setMilliseconds: 1, setSeconds: 2, setMinutes: 3, setHours: 4, setDate: 1, setMonth: 2, setFullYear: 3,
  setUTCMilliseconds: 1, setUTCSeconds: 2, setUTCMinutes: 3, setUTCHours: 4, setUTCDate: 1, setUTCMonth: 2, setUTCFullYear: 3, setTime: 1 };
const argPool = [0, 1, 2, 3, 12, 13, 15, 23, 24, 25, 28, 29, 30, 31, 32, 59, 60, 61, 99, 100, 999, 1000, 1001, -1, -2, -13, -59, -61, -1000, 1.5, -1.5, 0.9, 2010, 2011, 1969, 2038, 0, 1e5];
const setters = [];
const setterBases = [...instants.filter((_, i) => i % 3 === 0), NaN];
for (const t of setterBases) {
  for (let k = 0; k < 4; k++) {
    const name = pick(Object.keys(setterArity));
    const n = randInt(1, setterArity[name]);
    const args = Array.from({length: n}, () => name.endsWith("FullYear") && rnd() < 0.7 ? randInt(1890, 2060) : pick(argPool));
    if (name === "setTime") args[0] = t + randInt(-1e9, 1e9);
    const d = new Date(t);
    const r = d[name](...args);
    setters.push([num(t), name, args, num(r)]);
  }
}
// DST-sensitive setter calls (hours into gaps/overlaps)
for (const t of instants.slice(0, 400)) for (const [name, args] of [["setHours", [2, 30]], ["setHours", [1, 30]], ["setMinutes", [30]], ["setHours", [0, 0, 0, 0]], ["setDate", [1]], ["setMonth", [0, 1]], ["setFullYear", [2012]]]) {
  const d = new Date(t); setters.push([t, name, args, num(d[name](...args))]);
}

// ---- 4. intervals ----------------------------------------------------------------------------------------------
const intervalNames = Object.keys(d3).filter(k => typeof d3[k] === "function" && typeof d3[k].floor === "function").sort();
const dates = instants.filter((_, i) => i % 5 === 0).filter(t => t > Date.UTC(1884, 0, 1) && t < Date.UTC(9000, 0, 1));
const intervals = [];
for (const name of intervalNames) {
  const iv = d3[name];
  const rows = [];
  for (const t of dates) {
    const step = pick([0, 1, -1, 2, -3, 5, 1.5, -0.5]);
    const span = pick([H, D, 7 * D, 40 * D, 400 * D]) * (rnd() * 3);
    const t2 = Math.floor(t + span);
    rows.push([t, +iv.floor(new Date(t)), +iv.ceil(new Date(t)), +iv.round(new Date(t)), step, num(+iv.offset(new Date(t), step)),
      t2, iv.count(new Date(t), new Date(t2))]);
  }
  const every = [];
  for (const k of [2, 3, 4, 5, 6, 10, 15, 30]) {
    const e = iv.every(k);
    if (!e) { every.push([k, null]); continue; }
    const sample = [];
    for (const t of dates.filter((_, i) => i % 7 === 0)) {
      const unit = name.includes("Millisecond") ? 10 : name.includes("Second") ? 1e3 * 20 : name.includes("Minute") ? 6e4 * 20 : name.includes("Hour") ? H * 20 : name.includes("Day") ? D * 20 : name.includes("Month") ? D * 365 : name.includes("Year") ? D * 365 * 30 : D * 7 * 20;
      const t2 = t + unit;
      sample.push([t, +e.floor(new Date(t)), +e.ceil(new Date(t)), num(+e.offset(new Date(t), 2)), num(+e.offset(new Date(t), -1)), t2, e.range(new Date(t), new Date(t2)).map(Number)]);
    }
    every.push([k, sample]);
  }
  intervals.push({ name, rows, every });
}

// ---- 5. ticks --------------------------------------------------------------------------------------------------
const ticks = [];
for (let i = 0; i < 400; i++) {
  const t0 = randInt(Date.UTC(1990, 0, 1), Date.UTC(2030, 0, 1));
  const span = 10 ** (rnd() * 11.5);
  const t1 = Math.floor(t0 + (rnd() < 0.2 ? -span : span));
  const count = pick([1, 2, 3, 4, 5, 6, 7, 8, 10, 12, 15, 20, 50]);
  ticks.push([t0, t1, count, d3.timeTicks(new Date(t0), new Date(t1), count).map(Number), d3.utcTicks(new Date(t0), new Date(t1), count).map(Number),
    d3.timeTickInterval(new Date(t0), new Date(t1), count) ? 1 : 0, d3.utcTickInterval(new Date(t0), new Date(t1), count) ? 1 : 0]);
}

write("jsdate.json", { getters, utcGetters: utcGetterRows, ctor, setters });
write("intervals.json", { intervals, ticks });
