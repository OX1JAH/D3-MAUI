// Generates format-extra.json: expected d3-format outputs computed by the real d3-format 7.9.2 (via node).
// Run from the repository root:  node tests/D3.Tests/Format/data/gen-extra.mjs
// Deterministic (seeded PRNG). Numbers are stored as JS number strings (String(x), "-0" for negative zero).
import {createRequire} from "node:module";
import {writeFileSync} from "node:fs";
import {dirname, join} from "node:path";
import {fileURLToPath} from "node:url";

const here = dirname(fileURLToPath(import.meta.url));
const require = createRequire(join(here, "../../../../d3-main/package.json"));
const d3 = await import(require.resolve("d3-format"));

let seed = 12345;
function random() { // mulberry32
  seed |= 0; seed = seed + 0x6D2B79F5 | 0;
  let t = Math.imul(seed ^ seed >>> 15, 1 | seed);
  t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t;
  return ((t ^ t >>> 14) >>> 0) / 4294967296;
}
const pick = a => a[Math.floor(random() * a.length)];
const num = x => Object.is(x, -0) ? "-0" : String(x);

// ---- values
const values = [
  0, -0, NaN, Infinity, -Infinity, 1, -1, 0.5, -0.5, 1.5, 2.5, -2.5, 0.1, 0.2, 0.3, 0.123456789, 1e-7, -1e-7, 1e-6,
  1.29e-30, Number.MIN_VALUE, -Number.MIN_VALUE, Number.MAX_VALUE, -Number.MAX_VALUE, 1e21, -1e21, 999999999999999900000,
  2 ** 53, 2 ** 53 + 2, 2 ** 70, -(2 ** 70), 1.2345678901234567e30, 9.9995e-4, 999.5, 999.4999, 999500, 999999.5,
  999999999.5, 1e24, 1e-24, 1e27, 1e-27, 1e-25, 1.5e-8, 0.0000015, 123456.789, -123456.789, -0.0049, -1e-12, 0xdeadbeef,
  -0xeee, 42, -42, 1234.5678, 0.045, 0.055, 1.005, 4.35, 1e15, 1e16, 1e20, 5e-324, 1.7976931348623157e300,
  999.9995, 999999.9995, 0.9999995, 9.9999995e-4, 3.14159265358979, 2.718281828459045, 1e3, 1e-3, 1e100, -1e-100,
];
for (let i = 0; i < 30; ++i) {
  const m = random() * 10, e = Math.floor(random() * 60) - 30, s = random() < 0.3 ? -1 : 1;
  values.push(s * m * 10 ** e);
}
for (let i = 0; i < 10; ++i) values.push(Math.round((random() - 0.5) * 2e6) / 100);

// ---- specifiers (random combinations of every specifier field)
const types = ["", "e", "f", "g", "r", "s", "%", "p", "b", "o", "d", "x", "X", "c", "n", "q", "A"];
function randomSpecifier() {
  let s = "";
  if (random() < 0.3) s += (random() < 0.5 ? pick(["*", "0", "_", " ", "x", "·"]) : "") + pick(["<", ">", "=", "^"]);
  if (random() < 0.4) s += pick(["+", "-", "(", " "]);
  if (random() < 0.3) s += pick(["$", "#"]);
  if (random() < 0.25) s += "0";
  if (random() < 0.4) s += String(1 + Math.floor(random() * 25));
  if (random() < 0.4) s += ",";
  if (random() < 0.6) s += "." + Math.floor(random() * 25);
  if (random() < 0.3) s += "~";
  s += pick(types);
  return s;
}
const specifiers = [
  "", "d", ",d", "08d", "+08,d", "e", ".0e", ".20e", "f", ".0f", ".20f", "g", ".1g", ".21g", "r", ".1r", ".21r",
  "s", ".0s", ".1s", ".3s", ".8s", ".21s", "~s", "%", ".0%", "p", ".1p", "b", "#b", "o", "#o", "x", "#x", "X", "#X",
  "c", "n", ",.2f", "$,.2f", "($,.2f", " $12,.1s", "020,s", ",s", "^20,.3~f", "=+$20,.2f", "_<15.3e", "0>15g", "~e",
  ".4~e", "~r", "~%", ",~g", ".12~g", "+", " ", "(", "$", "#", "0", "1", ",", ".2", "~",
];
for (let i = 0; i < 260; ++i) specifiers.push(randomSpecifier());

// ---- locales
const locales = [
  {}, // d3 default-locale-like with no fields at all (minus "−", no grouping, no currency)
  {thousands: ",", grouping: [3], currency: ["$", ""]}, // the default locale
  {decimal: ",", thousands: " ", grouping: [3], currency: ["", " €"], percent: " %"}, // fr-FR
  {decimal: ".", thousands: ",", grouping: [3, 2, 2, 2, 2, 2, 2, 2, 2, 2], currency: ["₹", ""]}, // en-IN
  {decimal: "٫", thousands: "٬", grouping: [3], currency: ["", " د.إ."], numerals: ["٠", "١", "٢", "٣", "٤", "٥", "٦", "٧", "٨", "٩"]}, // ar-AE
  {decimal: "/", thousands: "'", grouping: [2, 1], currency: ["<", ">"], minus: "-", nan: "N/A", percent: "pct"},
  {thousands: ".", grouping: [], currency: ["$"], numerals: ["a", "b", "c"]}, // degenerate: empty grouping, short arrays
];

const cases = [];
for (const [li, def] of locales.entries()) {
  const locale = d3.formatLocale(def);
  const specs = li === 1 ? specifiers : specifiers.filter(() => random() < 0.25);
  for (const spec of specs) {
    const f = locale.format(spec);
    const vals = li === 1 ? values : values.filter(() => random() < 0.5);
    for (const v of vals) cases.push([li, spec, num(v), f(v)]);
  }
}

// ---- formatPrefix
const prefixSpecs = [",.0s", ",.3s", " $12,.1s", "($~s", ",.2", "+.1f", "020,.2s", "^15.4~r", "", "e", "c", "x", ".8g"];
const prefixRefs = [0, 1e-30, 1e-27, 1e-24, 1e-9, 1e-6, 1.1e-6, 999e-6, 1e-3, 1, 999, 1000, 1e6, 4.2e6, 1e9, 1e24, 1e27, 1e30, -1e3, NaN, Infinity];
const prefixCases = [];
for (const [li, def] of [[1, locales[1]], [2, locales[2]], [4, locales[4]]]) {
  const locale = d3.formatLocale(def);
  for (const spec of prefixSpecs) for (const ref of prefixRefs) {
    const f = locale.formatPrefix(spec, ref);
    for (const v of values.filter(() => random() < 0.15)) prefixCases.push([li, spec, num(ref), num(v), f(v)]);
  }
}

// ---- precision functions
const steps = [0, -0, NaN, Infinity, 1, 0.5, 0.25, 0.001, 1e-9, 2.5e-7, 10, 100, 1e3, 1e5, 1e-30, 1e30, -0.01, 3, 0.07];
const maxes = [0, 1, 1.01, 2, 9.99, 10, 99, 100, 1e3, 1e6, 1.5e7, -5, 1e-6, NaN, 1e30];
const precision = [];
for (const s of steps) {
  precision.push(["fixed", num(s), "0", num(d3.precisionFixed(s))]);
  for (const m of maxes) {
    precision.push(["prefix", num(s), num(m), num(d3.precisionPrefix(s, m))]);
    precision.push(["round", num(s), num(m), num(d3.precisionRound(s, m))]);
  }
}

// ---- specifier normalisation and errors
const normal = [];
for (const spec of [...specifiers, "<", "0=", "*^", "☃>", "0<", ".99999999999999999999999f", "999999999999999999999d", "(00012,.3~X"])
  normal.push([spec, String(d3.formatSpecifier(spec)), String(d3.format(spec))]);
const errors = [];
for (const spec of ["foo", ".-2s", ".f", "1.2.3f", "ff", "\n>d", ">>d", "%%", ",,d", "~~f", "é", "0.e", "10ex", "d\n"]) {
  try { d3.format(spec); errors.push([spec, null]); } catch (e) { errors.push([spec, e.message]); }
}

// ---- runtime-typed values (JS any): strings, booleans, undefined (C# null)
const anyValues = ["12", " 1e3 ", "", "abc", "0x1f", "-0", "☃", "Infinity", true, false, undefined];
const anyCases = [];
const defaultLocale = d3.formatLocale(locales[1]);
for (const spec of ["", "d", ".2f", "c", "020c", "$c", "s", "x", "e"]) {
  const f = defaultLocale.format(spec), fp = defaultLocale.formatPrefix(spec, 1e3);
  for (const v of anyValues) anyCases.push([spec, v === undefined ? null : v, f(v), fp(v)]);
}

const data = {locales, cases, prefixCases, precision, normal, errors, anyCases};
writeFileSync(join(here, "format-extra.json"), JSON.stringify(data));
console.log(`cases ${cases.length}, prefix ${prefixCases.length}, precision ${precision.length}, normal ${normal.length}, errors ${errors.length}, any ${anyCases.length}`);
