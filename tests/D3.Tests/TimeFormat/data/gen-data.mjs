// Generates the node-verified tables for ExtraTimeFormatDataTest.cs (expected values from node, d3@7.9.2):
//   cd d3-main && TZ=America/Los_Angeles node ../tests/D3.Tests/TimeFormat/data/gen-data.mjs
// Output (deterministic): format.json, parse.json, isoparse.json, zones.json in this folder.
import fs from "node:fs";
import path from "node:path";
import {spawnSync} from "node:child_process";
import {pathToFileURL} from "node:url";

const out = import.meta.dirname;
const mainDir = process.cwd(); // must be d3-main/
const d3 = await import(pathToFileURL(path.join(mainDir, "node_modules/d3-time-format/dist/d3-time-format.mjs")).href);
const zoneMode = process.argv[2] === "--zone";
if (!zoneMode && process.env.TZ !== "America/Los_Angeles") throw new Error("run with TZ=America/Los_Angeles");

// mulberry32
function rng(seed) {
  return function() {
    seed |= 0; seed = seed + 0x6D2B79F5 | 0;
    let t = Math.imul(seed ^ seed >>> 15, 1 | seed);
    t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t;
    return ((t ^ t >>> 14) >>> 0) / 4294967296;
  };
}

const num = x => Number.isNaN(x) ? "NaN" : x;
const dateResult = d => d === null ? null : num(+d);
const LMT_CUTOFF = Date.UTC(1883, 10, 18, 20, 0, 0); // before this, .NET rounds LA's LMT offset to whole minutes

const localeNames = ["en-US", "fr-FR", "de-DE", "ja-JP", "ru-RU", "zh-CN", "ar-EG", "fi-FI", "he-IL", "ko-KR", "mk-MK", "ca-ES"];
const definitions = {};
for (const name of localeNames) definitions[name] = JSON.parse(fs.readFileSync(path.join(mainDir, "node_modules/d3-time-format/locale", name + ".json"), "utf8"));
// Custom definitions exercising name matching corner cases (prefix order, regex specials, case folding, duplicates,
// empty names, short arrays) and every directive inside %c/%x/%X.
definitions["custom"] = {
  dateTime: "%A %e %B %Y %X (%a %b)",
  date: "%d/%m/%Y",
  time: "%H:%M:%S.%L",
  periods: ["a.m.", "P.M."],
  days: ["Sun", "Sunday", "Mon.", "(Tue)", "W|ed", "Th*u", "Sat?"],
  shortDays: ["sun", "SUN", "m", "t[u]", "w{1}", "^th$", "s\\a"],
  months: ["Jan", "January", "Ma[r]", "Straße", "ſeptember", "ǅuly", "ΣΑΒ", "İst", "Ãug", "", "Nov", "Déc"],
  shortMonths: ["J", "F", "M", "A", "M", "J", "J", "A", "S", "O", "N", "D"]
};
definitions["short"] = {
  dateTime: "%a %A %b %B %p",
  date: "%-d",
  time: "%H",
  periods: ["x"],
  days: ["d0", "d1", "d2"],
  shortDays: [],
  months: ["m0"],
  shortMonths: ["s0", "s1", "s2", "s3", "s4", "s5", "s6", "s7", "s8", "s9", "s10"]
};
const locales = {};
for (const [name, def] of Object.entries(definitions)) locales[name] = d3.timeFormatLocale(def);

// ---- dates ----------------------------------------------------------------------------------------------------------
function localNoLmt(y, m, d, H = 0, M = 0, S = 0, L = 0) {
  if (0 <= y && y < 100) { const date = new Date(-1, m, d, H, M, S, L); date.setFullYear(y); return +date; }
  return +new Date(y, m, d, H, M, S, L);
}
function utcT(y, m, d, H = 0, M = 0, S = 0, L = 0) {
  if (0 <= y && y < 100) { const date = new Date(Date.UTC(-1, m, d, H, M, S, L)); date.setUTCFullYear(y); return +date; }
  return Date.UTC(y, m, d, H, M, S, L);
}

function datesFor(seed, randomCount) {
  const r = rng(seed);
  const set = new Set([0, NaN, 8.64e15, -8.64e15, 1, -1, 999, 1000, -1000, 86399999]);
  // DST transitions in Los Angeles (and their neighbours).
  for (const y of [1918, 1942, 1945, 1974, 1987, 2006, 2007, 2010, 2020, 2038, 2099]) {
    let prev = new Date(Date.UTC(y, 0, 1)).getTimezoneOffset();
    for (let t = Date.UTC(y, 0, 1); t < Date.UTC(y + 1, 0, 1); t += 3600000) {
      const o = new Date(t).getTimezoneOffset();
      if (o !== prev) for (const dt of [-3600001, -3600000, -1, 0, 1, 1800000, 3600000, 3600001]) set.add(t + dt);
      prev = o;
    }
  }
  // Year boundaries and ISO week edges.
  for (const y of [1970, 1999, 2000, 2004, 2005, 2008, 2009, 2010, 2015, 2016, 2020, 2021, 2026, 2027, 2038, 2100, 9999]) {
    for (const t of [localNoLmt(y, 0, 1), utcT(y, 0, 1)]) for (const dt of [-1, 0, 1]) set.add(t + dt);
  }
  for (const y of [2004, 2008, 2009, 2015, 2020, 2026]) {
    for (let k = 26; k <= 36; k++) { set.add(localNoLmt(y, 11, k, 12)); set.add(utcT(y, 11, k)); }
  }
  // Small, negative and large years (UTC; local ones are before 1883 and only used in UTC comparisons).
  for (const y of [0, 1, 9, 50, 68, 69, 99, 100, 123, 999, 1000, 1582, 1800, -1, -2, -100, -9999, -10000, -271821, 10000, 10002, 99999, 275760]) {
    set.add(utcT(y, 0, 1)); set.add(utcT(y, 5, 15, 13, 7, 9, 45));
  }
  for (let k = 0; k < randomCount; k++) set.add(Math.floor(Date.UTC(1884, 0, 1) + r() * (Date.UTC(2100, 0, 1) - Date.UTC(1884, 0, 1))));
  for (let k = 0; k < randomCount / 10; k++) set.add(Math.floor((r() * 2 - 1) * 8.64e15));
  return [...set].filter(t => !(Math.abs(t) > 8.64e15));
}

const dates = datesFor(1, 120);
const directives = "aAbBcdefgGHIjLmMpqQsSuUVwWxXyYZ%kEO";
const specifiers = [];
for (const c of directives) for (const p of ["", "-", "_", "0"]) specifiers.push("%" + p + c);
specifiers.push("", "%", "%-", "%_", "%0", "abc", "%Y-%m-%dT%H:%M:%S.%LZ", "%c|%x|%X", "%%Y", "%-%", "100%", "%e%e",
  "%_d.%-m.%0y", "%I:%M %p", "%G-W%V-%u", "%Q %s", "%-j/%_j/%0j", "%-U %-W %-V", "%_L %_f %-f");

function formatTable(locale, specs, ds, utc) {
  return ds.map(t => specs.map(s => {
    if (!utc && t < LMT_CUTOFF) return null; // not compared (see LMT note)
    return (utc ? locale.utcFormat(s) : locale.format(s))(new Date(t));
  }));
}

const format = {
  dates: dates.map(num),
  specifiers,
  local: formatTable(locales["en-US"], specifiers, dates, false),
  utc: formatTable(locales["en-US"], specifiers, dates, true),
  locales: {}
};
const localeSpecs = ["%a", "%A", "%b", "%B", "%c", "%x", "%X", "%p", "%-c", "%I %p %A"];
const localeDates = datesFor(2, 10).filter((t, i) => i % 7 === 0 || Number.isNaN(t));
format.localeDates = localeDates.map(num);
format.localeSpecifiers = localeSpecs;
for (const name of Object.keys(definitions)) {
  format.locales[name] = {local: formatTable(locales[name], localeSpecs, localeDates, false), utc: formatTable(locales[name], localeSpecs, localeDates, true)};
}
format.definitions = definitions;
// isoFormat
format.iso = dates.map(t => { try { return d3.isoFormat(new Date(t)); } catch (e) { return "throws: " + e.message; } });

// ---- parse ----------------------------------------------------------------------------------------------------------
const parseCases = [];
function addParse(localeName, utc, spec, input) {
  const p = utc ? locales[localeName].utcParse(spec) : locales[localeName].parse(spec);
  parseCases.push([localeName, utc ? 1 : 0, spec, input, dateResult(p(input))]);
}
const rtSpecs = ["%Y-%m-%dT%H:%M:%S.%LZ", "%c", "%x, %X", "%A, %B %e, %Y %I:%M:%S.%L %p", "%Q", "%s", "%s.%L", "%s.%f",
  "%G-W%V-%u", "%g W%V %w %H:%M", "%Y %U %w", "%Y %U %a", "%Y %W %u", "%Y %W %A", "%Y-%j", "%Y %q", "%Y Q%q %m",
  "%m/%d/%y %H:%M:%S %Z", "%d.%m.%Y %H:%M %Z", "%b %d %Y", "%-m/%-d/%Y", "%e %B %Y", "%Y %V", "%G %V", "%y%m%d%H%M%S%L"];
const rtDates = dates.filter((t, i) => i % 3 === 0 && t >= Date.UTC(1900, 0, 1) && t < Date.UTC(2100, 0, 1));
for (const t of rtDates) for (const s of rtSpecs) for (const fu of [0, 1]) {
  const str = (fu ? d3.utcFormat(s) : d3.timeFormat(s))(new Date(t));
  addParse("en-US", 0, s, str);
  addParse("en-US", 1, s, str);
}
for (const name of ["fr-FR", "fi-FI", "ru-RU", "de-DE", "ja-JP", "zh-CN", "custom"]) {
  for (const t of rtDates.filter((_, i) => i % 4 === 0)) for (const s of ["%c", "%x", "%X", "%A %e %B %Y", "%a %b %d %Y %I %p"]) {
    const str = locales[name].format(s)(new Date(t));
    addParse(name, 0, s, str);
    addParse(name, 1, s, str.toUpperCase());
    addParse(name, 0, s, str.toLowerCase());
  }
}
// Hand-written edge cases.
const edge = [
  ["%Z", ["Z", "z", "+0000", "-0000", "+01", "-01", "+01:30", "-0130", "+1", "+123", "+12345", "x+0100", "ab+01:00", "abc+0100", "abcd+0100", "abcde+0100", "+01:3", "+0130x", "--0100", "+-0100", "Z+0100"]],
  ["%Y %Z", ["2000 +0000", "2000 x+0100", "2000 -2359", "2000 +9999"]],
  ["%H:%M %Z", ["10:00 +0130", "10:00 -0130", "23:59 -2359", "00:00 +2359"]],
  ["%V %Y", ["00 2000", "01 2000", "53 2000", "53 2004", "54 2004", "1 2000", " 1 2000"]],
  ["%V", ["01", "52", "53"]],
  ["%u %V %G", ["7 01 2000", "0 01 2000", "8 01 2000", "9 52 2020"]],
  ["%w %U %Y", ["0 00 2000", "6 53 2000", "7 00 2000", "9 99 2000"]],
  ["%a %W %Y", ["Sun 00 2012", "Mon 53 2012", "sun 00 2012", "SUNDAY 00 2012"]],
  ["%j", ["000", "001", "060", "366", "367", "999", "1", " 1", "  1"]],
  ["%j %Y", ["366 2000", "366 2001", "000 2000"]],
  ["%m/%d/%Y", ["00/01/2000", "13/01/2000", "99/99/9999", "02/30/2000", "1/1/2000", " 1/ 1/ 200", "1 / 1/2000", "01/01/20000", "-1/01/2000", "+1/01/2000"]],
  ["%H:%M:%S.%L", ["24:00:00.000", "99:99:99.999", "23:59:60.000", "1:2:3.4", "01:02:03.45", "01:02:03.4567"]],
  ["%I:%M %p", ["13:00 PM", "00:00 AM", "12:00 AM", "12:00 PM", "0:00 pm", "99:00 am", "12:00 pM", "12:00 P M"]],
  ["%f", ["1", "12", "123456", "999999", "1234567"]],
  ["%L", ["1", "12", "123", "1234"]],
  ["%Q", ["0", "1", "-1", "8640000000000000", "8640000000000001", "99999999999999999999", "1".repeat(400), " 5", "5.5"]],
  ["%s", ["0", "8640000000000", "8640000000001", "-5", "1e3"]],
  ["%s.%L", ["1.5", "1.05", "1.005", "1.0005"]],
  ["%Q %Y", ["0 2000"]],
  ["%Y %Q", ["2000 0"]],
  ["%y", ["00", "49", "50", "68", "69", "99", "0", "9", "100"]],
  ["%Y", ["0", "0000", "0001", "0050", "0099", "0100", "1883", "1884", "9999", "10000", "-1", " 2000", "\t2000", "\n2000", " 2000", "﻿2000", " 2000", "　2000", "２０００"]],
  ["%G", ["2000", "0099"]],
  ["%q", ["0", "1", "4", "5", "9"]],
  ["%Y %q %j", ["2000 2 001"]],
  ["%B %Y", ["MAY 2000", "may 2000", "Mayo 2000", "Ma 2000", "Jun 2000", "June2000", "June 2000"]],
  ["%b", ["Jan", "jAN", "Janu", "Ja"]],
  ["%b%d", ["Jan01", "May05"]],
  ["%A", ["Sunday", "SUNDAY", "sun", "Sundays"]],
  ["%%", ["%", "%%", "x"]],
  ["%", ["", "%", "x"]],
  ["%-", ["", "x"]],
  ["%k", ["k", ""]],
  ["", ["", "x"]],
  ["abc", ["abc", "ABC", "ab"]],
  ["%c", ["1/1/2000, 12:00:00 AM", "1/1/2000,12:00:00 AM", "01/01/2000, 12:00:00 am", "1/1/2000, 12:00:00 AM ", " 1/1/2000, 12:00:00 AM"]],
  ["%x %X", ["3/14/2010 2:30:00 AM", "3/14/2010 2:30:00 PM", "11/7/2010 1:30:00 AM", "3/13/2011 2:00:00 AM", "11/6/2011 1:00:00 AM", "1/1/1883 12:00:00 PM", "11/19/1883 12:00:00 AM"]],
  ["%Y-%m-%d %H:%M", ["2010-03-14 02:00", "2010-03-14 02:59", "2010-03-14 03:00", "2010-11-07 01:00", "2010-11-07 01:59", "2010-11-07 02:00", "1918-03-31 02:30", "2099-03-08 02:30"]],
  ["%-m/%0d/%_Y", ["01/ 1/1990", "1/01/1990", " 1/ 1/ 1990"]],
  ["%e/%m", [" 5/12", "5/12", "  5/12"]],
];
for (const [spec, inputs] of edge) for (const input of inputs) { addParse("en-US", 0, spec, input); addParse("en-US", 1, spec, input); }
for (const [spec, inputs] of [
  ["%p", ["a.m.", "A.M.", "P.M.", "p.m.", "am", "pm"]],
  ["%A", ["sunday", "SUNDAY", "Sun", "Mon.", "(tue)", "W|ED", "th*u", "sat?", "Sunday"]],
  ["%a", ["sun", "Sun", "SUN", "M", "T[U]", "W{1}", "^TH$", "S\\A"]],
  ["%B", ["JANUARY", "january", "Jan", "ma[r]", "MA[R]", "STRASSE", "straße", "STRAẞE", "ſeptember", "September", "SEPTEMBER", "ǅuly", "ǆuly", "Ǆuly", "σαβ", "ςαβ", "ΣΑΒ", "İst", "ist", "IST", "i̇st", "ãug", "ÃUG", "", "x", "déc", "DÉC"]],
  ["%B %Y", ["September 2000", "ſeptember 2000", "Strasse 2000", "ΣΑΒ 2000", "ςαβ 2000", "İST 2000", "x 2000", " 2000"]],
  ["%Y %B", ["2000 ", "2000 x"]],
  ["%b %Y", ["j 2000", "A 2000", "m 2000"]],
  ["%c", ["Sunday 2 January 2000 10:11:12.013 (sun J)"]],
]) for (const input of inputs) { addParse("custom", 0, spec, input); addParse("custom", 1, spec, input); }
for (const [spec, inputs] of [["%p %a %A %b %B", ["x d0 d0 s0 m0", "X D1 D2 S10 M0"]], ["%c", ["anything"]]]) for (const input of inputs) addParse("short", 0, spec, input);
for (const [spec, inputs] of [["%I:%M:%S %p", ["12:00:00 a.m.", "11:59:59 A.M.", "12:00:00 p.m.", "11:59:59 P.M.", "11:59:59 PM"]], ["%A %B", ["MAANANTAI TAMMIKUU", "maanantai tammikuu"]]]) for (const input of inputs) addParse("fi-FI", 0, spec, input);
// Fuzz: mutations of formatted strings.
{
  const r = rng(3);
  const chars = "0123456789 :-+./,%ZTaApPMmJjDdSs\t";
  const pick = s => s[Math.floor(r() * s.length)];
  const fuzzSpecs = ["%Y-%m-%dT%H:%M:%S.%LZ", "%c", "%a %b %e %Y %I:%M %p %Z", "%G-W%V-%u", "%Y %U %w", "%j/%y", "%Q", "%s.%L", "%B %-d, %Y"];
  for (let k = 0; k < 1500; k++) {
    const t = rtDates[Math.floor(r() * rtDates.length)], s = fuzzSpecs[Math.floor(r() * fuzzSpecs.length)];
    let str = d3.timeFormat(s)(new Date(t));
    const ops = 1 + Math.floor(r() * 3);
    for (let o = 0; o < ops; o++) {
      const i = Math.floor(r() * (str.length + 1)), op = Math.floor(r() * 6);
      if (op === 0) str = str.slice(0, i) + str.slice(i + 1);
      else if (op === 1) str = str.slice(0, i) + pick(chars) + str.slice(i);
      else if (op === 2) str = str.slice(0, i) + str.slice(i, i + 1) + str.slice(i);
      else if (op === 3 && /\d/.test(str[i])) str = str.slice(0, i) + pick("0123456789") + str.slice(i + 1);
      else if (op === 4) str = r() < 0.5 ? str.toUpperCase() : str.toLowerCase();
      else str = r() < 0.5 ? " " + str : str + " ";
    }
    addParse("en-US", Math.floor(r() * 2), s, str);
  }
}

// ---- isoParse (V8 Date parsing) ---------------------------------------------------------------------------------
const isoInputs = [
  "1990-01-01T00:00:00.000Z", "2011-12-31T23:59:59.000Z", "1990-01-01T00:00:00.000X",
  "2000", "2000-01", "2000-01-01", "2000-01-01T00:00", "2000-01-01T00:00:00", "2000-01-01T00:00:00.0",
  "2000-01-01T00:00:00.00", "2000-01-01T00:00:00.000", "2000-01-01T00:00:00.0000", "2000-01-01T00:00:00.123456789123",
  "2000-01-01T00:00:00.999999999", "2000-01-01T00:00:00.0009", "2000-01-01T24:00", "2000-01-01T24:00:00.000Z",
  "2000-01-01T24:00:01", "2000-01-01T24:01", "2000-01-01T24:00:00.001", "2000-01-01T23:59:60", "2000-01-01T23:60",
  "2000-01-01T25:00", "2000-01-01T00:00Z", "2000-01-01T00:00+01:00", "2000-01-01T00:00-01:00", "2000-01-01T00:00+0100",
  "2000-01-01T00:00+01", "2000-01-01T00:00+24:00", "2000-01-01T00:00+23:59", "2000-01-01T00:00+23:60", "2000-01-01T00:00-00:00",
  "2000-01-01T00:00+2400", "2000-01-01T00:00+2359", "2000-01-01T00:00:00Z ", "2000-01-01T00:00:00Z junk",
  "+002000-01-01T00:00:00Z", "-002000-01-01T00:00:00Z", "+000000-01-01T00:00:00Z", "-000000-01-01T00:00:00Z", "+000000",
  "+275760-09-13T00:00:00.000Z", "+275760-09-13T00:00:00.001Z", "-271821-04-20T00:00:00.000Z",
  "-271821-04-19T23:59:59.999Z", "-271821-04-20", "+275760-09-13", "+275760-09-14", "-271821-04-19", "+275760-09-13T00:00",
  "-271821-04-20T00:00", "-271821-04-21T00:00", "+999999-12-31", "-999999-01-01", "+1000000-01-01", "+02000-01-01", "+2000-01-01",
  "2000-13-01", "2000-00-01", "2000-02-30", "2000-02-31", "2000-01-32", "2000-01-00", "2000-1-1", "2000-01-1", "20000-01-01",
  "200-01-01", "0000-01-01", "0000", "0099-01-01", "0049", "0050", "2000-01-01T1:00", "2000-01-01t00:00", "2000-01-01 00:00",
  "2000-01-01  00:00", "2000-01-01T00", "2000-01-01T00Z", "2000-01-01Z", "2000-01Z", "2000Z", "2000-01-01T00:00:00,000",
  "2000-01-01T00:00:00.Z", "2000-01-01T00:00:00.", " 2000-01-01", "2000-01-01 ", "2000-01-01T00:00:00.000+01:00",
  "2000-01-01T00:00:00.000+01:00:00", "2000-01-01T00:00.000", "2000-01-01T", "2000-01-01TZ", "2000-01-01T00:00:00.000z",
  "2010-03-14T02:30", "2010-03-14T02:30:00", "2010-11-07T01:30", "2010-11-07T01:30:00.000", "1883-11-18T12:00", "1884-01-01T00:00",
  "2099-03-08T02:30", "2000-06-15", "2000-06-15T00:00",
  "Jan 1 2000", "January 1, 2000", "1 January 2000", "2000 Jan 1", "Jan 2000", "Jan 5", "5 Jan", "jan 5 99", "JANUARY 05 2049",
  "Sat Jan 01 2000 00:00:00 GMT-0800 (Pacific Standard Time)", "Sat, 01 Jan 2000 00:00:00 GMT", "Thu, 01 Jan 1970 00:00:00 GMT-0400",
  "1/2/2000", "1/2/00", "1/2/49", "1/2/50", "1/2/99", "1/2/100", "1/2/0", "2000/01/02", "2000/1/2 10:00", "1-2-2000", "2000-1-2",
  "12/31/1999 23:59:59.999", "1/1/2000 12:00 AM", "1/1/2000 12:00 PM", "1/1/2000 13:00 PM", "1/1/2000 0:00 am", "1/1/2000 12 pm",
  "1/1/2000 10:00 PST", "1/1/2000 10:00 PDT", "1/1/2000 10:00 EDT", "1/1/2000 10:00 EST", "1/1/2000 10:00 CDT", "1/1/2000 10:00 CST",
  "1/1/2000 10:00 MDT", "1/1/2000 10:00 MST", "1/1/2000 10:00 UTC+5", "1/1/2000 10:00 UT", "1/1/2000 10:00 GMT+0530",
  "1/1/2000 10:00 GMT+5:30", "1/1/2000 10:00 GMT+05:30", "1/1/2000 10:00 GMT-12345", "1/1/2000 10:00 Z", "1/1/2000 10:00 +0100",
  "1/1/2000 10:00 +01:00", "1/1/2000 10:00+0100", "1/1/2000 10:00 GMT+", "1/1/2000 10:00 GMT-", "1/1/2000 10:00 GMT+1",
  "1/1/2000 10:00 GMT+123", "1/1/2000 10:00 UTC+99", "1/1/2000 10:00 GMT+9999", "1/1/2000 10:00 GMT+999999999:",
  "1/1/2000 GMT", "GMT 1/1/2000", "PST 1/1/2000 10:00", "1/1/2000 PST 10:00",
  "10:00 1/1/2000", "2000-01-01 10:00", "2000-01-01 10:00Z", "2000-01-01 10:00 +0100", "2000-01-01T10:00 extra",
  "2000-01-01 10:00:00.123", "2000-01-01 10:00:00.1234567", "2000-01 10:00", "2000 10:00",
  "foo", "", " ", "0", "1", "12", "13", "31", "32", "49", "50", "99", "100", "999", "1000", "2000", "20000", "999999", "1e3", "-1", "+2000",
  "(comment) Jan 1 2000", "Jan 1 2000 (comment)", "Jan (x) 1 2000", "Jan 1 2000 )", "Jan 1 2000 ((nested) comment)", "Jan 1 2000 (unclosed",
  "Mon Jan 1 2000", "Monday, January 1, 2000", "Foo Jan 1 2000", "Foo1 Jan 1 2000", "1 2 3", "1 2 3 4", "32/1/2000", "1/32/2000",
  "Jan 32 2000", "Feb 30 2000", "2000 Feb 30", "2000 Feb 31", "Feb 2000 30", "30 2000 Feb", "12:00", "12:00:00", "1/1/2000 25:00",
  "1/1/2000 24:00", "1/1/2000 24:00:01", "1/1/2000 12::", "1/1/2000 12::30", "1/1/2000 12:30.5", "1/1/2000 12:30:15.5",
  "1/1/2000 12:30:15.12345", "1/1/2000 12:30:15.", "1/1/2000 12:30:15.x", "1/1/2000 12:30x", "1/1/2000 12:30:15x",
  "1/1/2000 T 12:00", "1/1/2000T12:00", "Dec 25, 1995 13:30 GMT+0100", "Dec 25, 1995 1:30 PM GMT+0100",
  "2000-01-01T00:00:00.000Z\u0000junk", "Jan 1 2000", "Jan 1 2000", "Jan  1 2000", "Jan　1 2000",
  "Jan﻿1 2000", "1.2.2000", "2000.01.02", "01.02.2000 10:00", "12 noon", "1/1/2000 noon", "Jan-1-2000", "1-Jan-2000",
  "2000-Jan-01", "Jan 1, 2000 - 10:00", "Jan 1 2000 10:00:00 GMT+0100 (CET)", "Jan 1 2000 10:00 am pm", "Jan 1 2000 am 10:00",
  "Jan 1 2000 10 am", "Jan 1 2000 10:00 a.m.", "Jan Feb 1 2000", "1 2 Jan", "Jan 1 2 3", "June 31, 2000", "Sept 5 2000",
  "Septembre 5 2000", "Ma 5 2000", "Mayday 5 2000", "Jan 1 10000", "Jan 1 275760", "Jan 1 275761", "Jan 1 -2000", "Jan 1 +2000",
  "Jan 1 2000 +1", "Jan 1 2000 10:00 -", "Jan 1 2000 10:00 +-1", "1/1/2000 10:00:00 Z+01:00", "Z 1/1/2000",
  "T10:00", "2000T10:00", "2000-01-01T10:00:00+01:00Z", "2000-01-01T10:00:00Z+01:00", "Ä 1 2000", "ü 1 2000",
  "[x] Jan 1 2000", "_Jan 1 2000", "Jan_1_2000", "Jan,1,2000", "Jan;1;2000", "Jan/1/2000", "Jan 1 2000 10h00",
  "2000-01-01T10:00:00.000+05:30", "2000-01-01T10:00:00.000-05:30", "1883-11-18 12:00", "1800-01-01", "1800-01-01T00:00",
  "Jan 1 1800", "Jan 1 0099", "0099-01-01T00:00"
];
{
  const r = rng(4);
  const tokens = ["2000", "1999", "01", "1", "12", "31", "32", "99", "0", "00", "275760", "123456", "1234567890123",
    "Jan", "january", "Dec", "Sept", "Mon", "Tuesday", "am", "PM", "UTC", "GMT", "Z", "z", "T", "t", "PST", "EDT", "ut", "foo",
    ":", "::", "-", "+", ".", "/", ",", " ", "  ", "(", ")", "(x)", "\t", " ", " ", "　", "é", "_"];
  for (let k = 0; k < 4000; k++) {
    const n = 1 + Math.floor(r() * 9);
    let s = "";
    for (let i = 0; i < n; i++) s += tokens[Math.floor(r() * tokens.length)];
    isoInputs.push(s);
  }
  const bases = ["2000-01-01T00:00:00.000Z", "2010-03-14T02:30:00", "1999-12-31", "+002000-06-15T12:30:45.678+05:30", "Jan 1 2000 10:00 GMT+0100", "1/2/2000 3:04:05 PM"];
  for (let k = 0; k < 2000; k++) {
    let s = bases[Math.floor(r() * bases.length)];
    for (let o = 0; o < 1 + Math.floor(r() * 2); o++) {
      const i = Math.floor(r() * (s.length + 1)), op = Math.floor(r() * 4);
      if (op === 0) s = s.slice(0, i) + s.slice(i + 1);
      else if (op === 1) s = s.slice(0, i) + "0123456789:-+.TZ ".charAt(Math.floor(r() * 17)) + s.slice(i);
      else if (op === 2 && /\d/.test(s[i])) s = s.slice(0, i) + String(Math.floor(r() * 10)) + s.slice(i + 1);
      else s = s.slice(0, i) + s.slice(i, i + 1) + s.slice(i);
    }
    isoInputs.push(s);
  }
}
{
  // Character soup: every token class of V8's tokenizer, including NUL (V8's end-of-input), lone surrogates,
  // non-ASCII letters (read as words), Zs spaces and line terminators.
  const r = rng(6);
  const pool = ["0", "1", "2", "5", "9", "0", "1", "2", "3", "4", "6", "7", "8", ":", "-", "+", ".", ")", "(", "/", ",", " ", "T", "Z",
    "a", "j", "n", "m", "p", "J", "A", "N", "M", "P", "G", "U", "t", "z", "[", "_", "~", "\u0000", "\u00a0", "\u2028", "\u2029",
    "\u3000", "\ufeff", "\u0130", "\u017f", "\ud800", "\udc00", "\u00e9", "\n", "\t", "@", "!"];
  for (let k = 0; k < 4000; k++) {
    const n = 1 + Math.floor(r() * 24);
    let s = "";
    for (let i = 0; i < n; i++) s += pool[Math.floor(r() * pool.length)];
    isoInputs.push(s);
  }
  // Mostly-valid legacy strings with random variations.
  const parts = [["Jan", "Feb", "Sep", "December", "", "Mon"], [" ", "-", "/", ", "], ["1", "15", "31", "00", "2000"], [" ", ", ", "/", "-"],
    ["2000", "99", "49", "1999", "02000", ""], [" ", "T", ""], ["10:00", "23:59:59", "1:2:3.4567", "12:00 am", "12 PM", "24:00", "10::", ""],
    [" ", ""], ["GMT", "UTC+1", "Z", "+0530", "-08:00", "PST", "(x)", ""]];
  for (let k = 0; k < 3000; k++) isoInputs.push(parts.map(a => a[Math.floor(r() * a.length)]).join(""));
}
// Strings containing surrogate code units are stored as arrays of UTF-16 code units (System.Text.Json rejects lone surrogates).
const encode = s => /[\ud800-\udfff]/.test(s) ? Array.from({length: s.length}, (_, i) => s.charCodeAt(i)) : s;
const isoparse = [...new Set(isoInputs)].map(s => [encode(s), dateResult(d3.isoParse(s))]);

// ---- other time zones -------------------------------------------------------------------------------------------------
function zoneTable() {
  const zds = datesFor(5, 40).filter(t => t >= Date.UTC(1950, 0, 1) && t < Date.UTC(2100, 0, 1));
  const specs = ["%Y-%m-%d %H:%M:%S.%L %Z", "%c", "%j %U %W %V %G %u %w", "%I %p"];
  const fmt = zds.map(t => specs.map(s => d3.timeFormat(s)(new Date(t))));
  const parses = [];
  for (const t of zds) {
    const s = d3.timeFormat("%Y-%m-%d %H:%M:%S")(new Date(t));
    parses.push([s, dateResult(d3.timeParse("%Y-%m-%d %H:%M:%S")(s))]);
    const g = d3.timeFormat("%G %V %u")(new Date(t));
    parses.push([g, dateResult(d3.timeParse("%G %V %u")(g))]);
    const iso = d3.timeFormat("%Y-%m-%dT%H:%M")(new Date(t));
    parses.push(["iso:" + iso, dateResult(d3.isoParse(iso))]);
  }
  for (const s of ["2000-03-26 02:30:00", "2000-10-29 01:30:00", "2010-03-28 01:30:00", "2010-10-31 01:30:00", "2010-04-04 02:15:00"]) {
    parses.push([s, dateResult(d3.timeParse("%Y-%m-%d %H:%M:%S")(s))]);
  }
  return {dates: zds, specifiers: specs, format: fmt, parse: parses};
}

if (zoneMode) {
  process.stdout.write(JSON.stringify(zoneTable()));
} else {
  const zones = {};
  for (const zone of ["Europe/London", "Australia/Lord_Howe", "Asia/Kolkata", "America/St_Johns", "Pacific/Chatham", "UTC"]) {
    const res = spawnSync(process.execPath, [import.meta.filename, "--zone"], {cwd: mainDir, env: {...process.env, TZ: zone}, encoding: "utf8", maxBuffer: 1 << 28});
    if (res.status !== 0) throw new Error(res.stderr);
    zones[zone] = JSON.parse(res.stdout);
  }
  fs.writeFileSync(path.join(out, "format.json"), JSON.stringify(format));
  fs.writeFileSync(path.join(out, "parse.json"), JSON.stringify(parseCases));
  fs.writeFileSync(path.join(out, "isoparse.json"), JSON.stringify(isoparse));
  fs.writeFileSync(path.join(out, "zones.json"), JSON.stringify(zones));
  console.log(`format: ${format.dates.length} dates x ${specifiers.length} specifiers; parse: ${parseCases.length}; isoparse: ${isoparse.length}`);
}
