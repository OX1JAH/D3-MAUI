// Generates zones.json (expected values for ExtraTimeZonesTest.cs) by running d3-time 3.1.1 under several TZ values.
//   cd d3-main && node ../tests/D3.Tests/Time/data/gen-zones.mjs
import fs from "node:fs";
import path from "node:path";
import {pathToFileURL, fileURLToPath} from "node:url";
import {execFileSync} from "node:child_process";

const zones = [
  ["Europe/London", 2019], ["Australia/Lord_Howe", 2019], ["Asia/Kolkata", 2019], ["America/Sao_Paulo", 2018],
  ["America/St_Johns", 2019], ["Pacific/Chatham", 2019], ["Europe/Berlin", 1996], ["America/New_York", 2007], ["UTC", 2020],
];
const H = 36e5, D = 864e5;

if (process.argv[2] === "child") {
  const d3 = await import(pathToFileURL(path.join(process.cwd(), "node_modules/d3-time/dist/d3-time.mjs")).href);
  const Y = +process.argv[3];
  const start = new Date(Date.UTC(Y, 0, 1)), stop = new Date(Date.UTC(Y + 1, 0, 1));
  const days = d3.timeDay.range(start, stop).map(Number);
  const odd = []; // [d0, d1] pairs where the local day is not 24 h long
  for (let i = 1; i < days.length; i++) if (days[i] - days[i - 1] !== D) odd.push([days[i - 1], days[i]]);
  const probes = [];
  for (const [d0, d1] of odd) for (let t = d0 - 2 * H; t <= d1 + 2 * H; t += 17 * 6e4 + 13e3) probes.push(t);
  for (let k = 0; k < 40; k++) probes.push(+start + Math.floor((k + 0.37) * 365 * D / 40));
  const ops = [];
  for (const t of probes) {
    const d = new Date(t);
    ops.push([t, d.getTimezoneOffset(), d.getHours(), d.getMinutes(),
      +d3.timeDay.floor(d), +d3.timeDay.ceil(d), +d3.timeDay.round(d), +d3.timeDay.offset(d, 1), +d3.timeDay.offset(d, -1),
      +d3.timeHour.floor(d), +d3.timeHour.ceil(d), +d3.timeHour.offset(d, 1),
      +d3.timeMinute.every(15).floor(d), +d3.timeMinute.every(30).ceil(d),
      +d3.timeWeek.floor(d), +d3.timeMonday.ceil(d), +d3.timeMonth.floor(d), +d3.timeMonth.offset(d, 1), +d3.timeYear.floor(d),
      d3.timeDay.count(start, d), d3.timeWeek.count(start, d), d3.timeHour.count(start, d)]);
  }
  const out = {
    days, ops,
    hours: odd.map(([d0, d1]) => d3.timeHour.range(new Date(d0), new Date(d1)).map(Number)),
    hours3: odd.map(([d0, d1]) => d3.timeHour.every(3).range(new Date(d0), new Date(d1)).map(Number)),
    days2: d3.timeDay.every(2).range(start, stop).map(Number),
    weeks: d3.timeWeek.range(start, stop).map(Number),
    mondays: d3.timeMonday.range(start, stop).map(Number),
    months: d3.timeMonth.range(start, stop).map(Number),
    years: d3.timeYear.range(new Date(Y - 30, 0, 1), new Date(Y + 30, 0, 1)).map(Number),
    ticks: [10, 30, 100].map(c => d3.timeTicks(start, stop, c).map(Number)),
  };
  process.stdout.write(JSON.stringify(out));
} else {
  const self = fileURLToPath(import.meta.url);
  const result = {};
  for (const [zone, year] of zones) {
    result[zone] = { year, ...JSON.parse(execFileSync(process.execPath, [self, "child", String(year)], {env: {...process.env, TZ: zone}, maxBuffer: 1 << 28}).toString()) };
  }
  const file = path.join(path.dirname(self), "zones.json");
  fs.writeFileSync(file, JSON.stringify(result));
  console.log("zones.json", fs.statSync(file).size);
}
