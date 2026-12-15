// Generates the *.json files next to this script from the real JS engine (node). Doubles are encoded as 16-hex-digit
// IEEE-754 bit patterns so that -0, NaN, ±Infinity and every last bit survive JSON.
import fs from 'node:fs';
import path from 'node:path';
const out = import.meta.dirname; // run: node tests/D3.Tests/Core/data/gen-data.mjs
fs.mkdirSync(out, { recursive: true });

let seed = 0x9e3779b9;
function rnd() { seed |= 0; seed = seed + 0x6D2B79F5 | 0; let t = Math.imul(seed ^ seed >>> 15, 1 | seed); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }
const dv = new DataView(new ArrayBuffer(8));
const hex = x => { dv.setFloat64(0, x); return dv.getBigUint64(0).toString(16).padStart(16, '0'); };
const fromBits = (hi, lo) => { dv.setUint32(0, hi >>> 0); dv.setUint32(4, lo >>> 0); return dv.getFloat64(0); };
const cu = str => str.split('').map(c => c.charCodeAt(0)); // UTF-16 code units (JSON readers reject lone surrogates)
const randInt = n => Math.floor(rnd() * n);
const write = (name, obj) => { fs.writeFileSync(path.join(out, name), JSON.stringify(obj)); console.log(name, fs.statSync(path.join(out, name)).size); };
const env = { node: process.version, v8: process.versions.v8, arch: process.arch, platform: process.platform };

// ---------------------------------------------------------------------------------------------------------------
// Numbers
// ---------------------------------------------------------------------------------------------------------------
const specials = [0, -0, NaN, Infinity, -Infinity, 1, -1, 0.5, -0.5, 1.5, -1.5, 2.5, -2.5, 3.5, 0.49999999999999994,
  -0.49999999999999994, 0.5000000000000001, 1e21, -1e21, 999999999999999900000, 1e21 - 65536, 1.0000000000000001e21,
  1e-7, 1.5e-7, 9.99e-8, 1e-6, 0.000001234, 0.0000001234, 123.456, 1.005, 1.045, 1.45, 1.55, 8.345, 1.255, 0.615,
  10.235, 5e-324, -5e-324, 1e-323, 2.2250738585072014e-308, 2.225073858507201e-308, Number.MAX_VALUE, -Number.MAX_VALUE,
  2 ** 53, 2 ** 53 + 2, 2 ** 53 - 1, -(2 ** 53), 2 ** 52, 2 ** 52 + 0.5, 2 ** 52 + 1, 2 ** 31, -(2 ** 31), 2 ** 31 - 1,
  2 ** 31 + 0.5, -(2 ** 31) - 0.5, 2 ** 32, 2 ** 32 - 1, 2 ** 32 + 1, 4294967295.5, -4294967295.5, 2 ** 64, -(2 ** 64),
  2 ** 64 + 2 ** 12, 1e300, 0.1, 0.2, 0.3, 0.1 + 0.2, 1 / 3, 2 / 3, 100, 1e15, 1e16, 1e17, 123456789012345680000,
  0.000001, 0.0000001, 1.25, 1.35, 0.125, 0.375, 1e-10, 1.7976931348623157e308, 4.35, 0.045, 1234.5678, 99.995,
  -99.995, 0.95, 9.95, 0.05, 0.005, 0.0005, 25, 255, 256, 65535, 65536, 1 / 1024, 1 / 3e10, Math.PI, Math.E, -Math.PI,
  Math.PI / 2, Math.PI / 4, 3 * Math.PI / 4, 1e22, 1e23, 1.5e300, 12345678901234567890, 0.1 * 3, 1e-5, 1e-300,
  2 ** -1022, 2 ** -1074, 2 ** -1073, 4503599627370497, 9007199254740993, 1e308, 18014398509481984, 0.7, 0.07,
  1.1, 2.675, 1.0049999999999999, 4.5, 5.5, -4.5, -5.5, 1e-7 / 3, 7e-7, 6.02214076e23, 1.602176634e-19];
const xs = [...specials];
for (let i = 0; i < 600; i++) { const v = fromBits(randInt(0x7ff00000) | (rnd() < 0.5 ? 0x80000000 : 0), randInt(2 ** 32)); xs.push(v); }
for (let i = 0; i < 300; i++) xs.push((rnd() - 0.5) * 2e6);
for (let i = 0; i < 300; i++) xs.push(rnd());
for (let i = 0; i < 400; i++) xs.push(10 ** ((rnd() - 0.5) * 60) * (rnd() < 0.5 ? -1 : 1));
for (let i = 0; i < 400; i++) xs.push(Math.round((rnd() - 0.3) * 1e6) / 10 ** randInt(9));
for (let i = 0; i < 150; i++) xs.push((randInt(10000) + 0.5) / 10 ** randInt(5));
for (let i = 0; i < 150; i++) xs.push(randInt(1 << 20) / 2 ** randInt(30));
for (let i = 0; i < 100; i++) xs.push(randInt(2 ** 53) * (rnd() < 0.5 ? -1 : 1));
for (let i = 0; i < 100; i++) xs.push((2 ** 31) * (randInt(5) - 2) + randInt(200) - 100 + (rnd() < 0.3 ? 0.5 : 0));
for (let i = 0; i < 100; i++) xs.push(fromBits(randInt(0x100000), randInt(2 ** 32)) * (rnd() < 0.5 ? -1 : 1));

const fixedDigits = [0, 1, 2, 3, 5, 10, 20];
const expDigits = [null, 0, 1, 2, 5, 10, 16, 20];
const precDigits = [1, 2, 3, 5, 7, 10, 16, 17, 21];
const radixes = [2, 3, 7, 16, 36];
const numberFormat = xs.map((x, i) => ({
  x: hex(x),
  str: String(x),
  fixed: fixedDigits.map(f => x.toFixed(f)),
  exp: expDigits.map(f => f === null ? x.toExponential() : x.toExponential(f)),
  prec: precDigits.map(p => x.toPrecision(p)),
  radix: radixes.map(r => (r === 2 && i % 4 !== 0) ? null : x.toString(r)),
}));
const wide = xs.filter((_, i) => i % 40 === 0).map(x => ({ x: hex(x), fixed100: x.toFixed(100), exp100: x.toExponential(100), prec100: x.toPrecision(100) }));
write('number-format.json', { env, fixedDigits, expDigits, precDigits, radixes, cases: numberFormat, wide });

// ---------------------------------------------------------------------------------------------------------------
// Math (unary + binary)
// ---------------------------------------------------------------------------------------------------------------
const mathXs = [...xs];
for (let i = 0; i < 3000; i++) {
  const k = i % 6;
  if (k === 0) mathXs.push((rnd() - 0.5) * 20);
  else if (k === 1) mathXs.push((rnd() - 0.5) * 2);
  else if (k === 2) mathXs.push(rnd() * 1000);
  else if (k === 3) mathXs.push(10 ** ((rnd() - 0.5) * 40) * (rnd() < 0.5 ? -1 : 1));
  else if (k === 4) mathXs.push((rnd() - 0.5) * 1e7);
  else mathXs.push(Math.round((rnd() - 0.5) * 2000) / 4);
}
const unaryNames = ['round', 'fround', 'trunc', 'floor', 'ceil', 'sign', 'abs', 'sqrt', 'cbrt', 'exp', 'expm1', 'log', 'log1p',
  'log2', 'log10', 'sin', 'cos', 'tan', 'asin', 'acos', 'atan', 'sinh', 'cosh', 'tanh', 'asinh', 'acosh', 'atanh', 'clz32',
  'toInt32', 'toUint32', 'toUint16'];
const unary = (n, x) => n === 'toInt32' ? x | 0 : n === 'toUint32' ? x >>> 0 : n === 'toUint16' ? (x | 0) & 0xffff : Math[n](x);
write('math-unary.json', { env, names: unaryNames, cases: mathXs.map(x => [hex(x), ...unaryNames.map(n => hex(unary(n, x)))]) });

const pairs = [];
const pick = () => mathXs[randInt(mathXs.length)];
for (const a of specials) for (const b of [0, -0, NaN, Infinity, -Infinity, 1, -1, 0.5, -0.5, 2, 3, -3, 1e300, 5e-324]) pairs.push([a, b]);
for (let i = 0; i < 4000; i++) {
  const k = i % 5;
  if (k === 0) pairs.push([pick(), pick()]);
  else if (k === 1) pairs.push([rnd() * 100, randInt(41) - 20]);
  else if (k === 2) pairs.push([10, randInt(700) - 350]);
  else if (k === 3) pairs.push([(rnd() - 0.5) * 10, (rnd() - 0.5) * 10]);
  else pairs.push([-(rnd() * 10), randInt(21) - 10]);
}
const binaryNames = ['pow', 'atan2', 'max', 'min', 'hypot', 'imul', 'mod', 'shl', 'sar', 'shr'];
const binary = (n, a, b) => n === 'pow' ? a ** b : n === 'mod' ? a % b : n === 'shl' ? a << b : n === 'sar' ? a >> b : n === 'shr' ? a >>> b : Math[n](a, b);
write('math-binary.json', { env, names: binaryNames, cases: pairs.map(([a, b]) => [hex(a), hex(b), ...binaryNames.map(n => hex(binary(n, a, b)))]) });

const variadic = [[], [1], [1, 2, 3], [NaN, 1], [1, NaN], [Infinity, NaN], [NaN, -Infinity], [0, -0], [-0, 0], [-0, -0], [3, 4], [3, 4, 12],
  [1e300, 1e300], [1e-300, 1e-300, 1e-300], [5e-324, 5e-324], [-3, 4, -12, 84], [0.1, 0.2, 0.3, 0.4, 0.5]];
for (let i = 0; i < 300; i++) variadic.push(Array.from({ length: 1 + randInt(6) }, pick));
write('math-variadic.json', { env, cases: variadic.map(v => ({ args: v.map(hex), max: hex(Math.max(...v)), min: hex(Math.min(...v)), hypot: hex(Math.hypot(...v)) })) });

// ---------------------------------------------------------------------------------------------------------------
// Parsing
// ---------------------------------------------------------------------------------------------------------------
const longDigits = '1234567890'.repeat(80);
const strs = ['', ' ', '\t\n\v\f\r ', '0', '-0', '+0', '00', '007', '0x10', '0X1f', '-0x10', '+0x10', '0x', '0x ', '0b101', '0B2', '0o17',
  '0O8', '0b', '0o', '1e3', '1E-3', '1e', '1e+', '1e-', '.5', '5.', '.', '+.5', '-.5e-3', 'Infinity', '-Infinity', '+Infinity',
  'infinity', 'INFINITY', 'Infinityx', ' Infinity ', '1_000', '１', ' 12 ', '  12﻿', '\u0085 12', '᠎12',
  '​12', '  7  ', '　 8   ', ' -9', '12px', '0.1e-400', '1e400', '-1e400',
  '123456789012345678901234567890', longDigits, '0.' + longDigits + 'e10', longDigits + '.5', '0.' + '0'.repeat(400) + '1e400',
  '  -12.5e+2xyz', '--1', '+-1', '0x1p3', '1.2.3', '08', '09.5', '0xg', '0x7fffffffffffffffff', '0x1fffffffffffff', '0x20000000000001',
  '0x20000000000003', '0x' + 'f'.repeat(260), '0b' + '1'.repeat(60), '0b' + '1'.repeat(1100), '1e1000000000', '1e-1000000000', '-', '+',
  'e5', 'x', 'null', 'undefined', 'true', 'NaN', '-NaN', '1e+308', '1.7976931348623157e308', '1.7976931348623158e308',
  '1.7976931348623159e308', '2.4703282292062327e-324', '2.4703282292062328e-324', '4.9406564584124654e-324', '9007199254740993',
  '9007199254740993.0000000001', '-0.0', '0.0e0', '1.e2', '.e2', '+.e2', '0.5e', '12e3.4', ' \n\t-  1', '- 1', '0x-1', '0x+1', '1e05',
  '00001', '0.30000000000000004', '123abc', 'abc123', '1 2', '36', 'z', 'Z', 'zz', '0xZZ', '-0x0', '0xF', ' 0xF ', '١٢٣'];
for (let i = 0; i < 400; i++) {
  const x = xs[randInt(xs.length)];
  const k = i % 4;
  let s = k === 0 ? String(x) : k === 1 ? x.toExponential(randInt(20)) : k === 2 ? x.toFixed(randInt(12)) : x.toPrecision(1 + randInt(21));
  if (rnd() < 0.3) s = ' \t'.slice(0, randInt(3)) + s;
  if (rnd() < 0.3) s += ['px', 'e', 'e+', ' ', 'x', '.', '..', '_1'][randInt(8)];
  strs.push(s);
}
for (let i = 0; i < 100; i++) strs.push((rnd() < 0.5 ? '0x' : '') + Math.floor(rnd() * 2 ** 53).toString(16) + (rnd() < 0.5 ? 'g' : ''));
const parseRadixes = [0, 2, 3, 7, 8, 10, 16, 36, 1, 37];
const parse = strs.map(s => ({ s, number: hex(Number(s)), parseFloat: hex(parseFloat(s)), parseInt: hex(parseInt(s)), radix: parseRadixes.map(r => hex(parseInt(s, r))) }));
const radixCases = [];
for (let r = 2; r <= 36; r++) {
  for (let i = 0; i < 12; i++) {
    const len = 1 + randInt(i < 6 ? 12 : 60);
    let s = '';
    for (let j = 0; j < len; j++) { const d = randInt(r); s += d.toString(36)[rnd() < 0.2 ? 'toUpperCase' : 'toLowerCase'](); }
    if (rnd() < 0.2) s = '-' + s;
    if (rnd() < 0.2) s += '!';
    radixCases.push({ s, r, v: hex(parseInt(s, r)) });
  }
}
write('parse.json', { env, radixes: parseRadixes, cases: parse, radixCases });

// ---------------------------------------------------------------------------------------------------------------
// Sorting (V8 TimSort, incl. inconsistent comparators)
// ---------------------------------------------------------------------------------------------------------------
const d3asc = (a, b) => a < b ? -1 : a > b ? 1 : a >= b ? 0 : NaN;
const comparators = {
  asc: (a, b) => a - b,
  desc: (a, b) => b - a,
  d3asc,
  bogus: (a, b) => ((a * 31 + b * 17) % 7) - 3,
  constant: () => 0,
  signFlip: (a, b) => (a + b) % 2 === 0 ? a - b : b - a,
};
const sizes = [0, 1, 2, 3, 4, 5, 7, 8, 10, 16, 31, 32, 33, 63, 64, 65, 100, 127, 128, 200, 257, 500, 1000, 2049, 3000];
const arrays = [];
for (const n of sizes) {
  arrays.push(Array.from({ length: n }, () => randInt(1000)));
  arrays.push(Array.from({ length: n }, () => randInt(5)));
  arrays.push(Array.from({ length: n }, (_, i) => i < n / 2 ? i : n - i));
  arrays.push(Array.from({ length: n }, (_, i) => (i % 50 < 40 ? i : 1000 - i)));
  if (n >= 64) arrays.push(Array.from({ length: n }, (_, i) => (i < n * 0.8 ? i * 2 : randInt(2 * n))));
  if (n >= 64) arrays.push([...Array.from({ length: n >> 1 }, (_, i) => i * 3), ...Array.from({ length: n - (n >> 1) }, (_, i) => i * 3 + 1)]);
  if (n >= 64) arrays.push([...Array.from({ length: n - 5 }, (_, i) => i), ...Array.from({ length: 5 }, () => randInt(n))]);
}
const sortCases = [];
for (const a of arrays) for (const [name, cmp] of Object.entries(comparators)) sortCases.push({ cmp: name, input: a, output: a.slice().sort(cmp) });
// NaN-containing arrays with d3.ascending (inconsistent): NaN encoded as null in JSON
for (let t = 0; t < 40; t++) {
  const n = [5, 10, 20, 40, 70, 150, 300, 1000][t % 8];
  const a = Array.from({ length: n }, () => rnd() < 0.15 ? NaN : randInt(100));
  sortCases.push({ cmp: 'd3asc', input: a, output: a.slice().sort(d3asc) });
  sortCases.push({ cmp: 'asc', input: a, output: a.slice().sort((x, y) => x - y) });
}
// default sort on numbers (string order)
const defaultNumbers = [];
for (let t = 0; t < 30; t++) {
  const n = [3, 10, 50, 100, 400][t % 5];
  const a = Array.from({ length: n }, () => [randInt(200), -randInt(50), rnd() * 100, NaN, Infinity, -Infinity, 1e21, 1e-7, -0][rnd() < 0.8 ? 0 : 1 + randInt(8)]);
  defaultNumbers.push({ input: a.map(hex), output: a.slice().sort().map(hex) });
}
// default sort on strings, incl. surrogates
const pool = ['a', 'B', 'b', 'A', 'é', 'e', 'z', 'Z', '\u{1F600}', 'Ａ', '\uD83D', '', '10', '9', '', ' ', 'aa', 'ab', 'Ab', 'éa', 'é'];
const defaultStrings = [];
for (let t = 0; t < 30; t++) {
  const n = 1 + randInt(t < 20 ? 30 : 300);
  const a = Array.from({ length: n }, () => pool[randInt(pool.length)] + (rnd() < 0.5 ? pool[randInt(pool.length)] : ''));
  defaultStrings.push({ input: a.map(cu), output: a.slice().sort().map(cu) });
}
// stability: objects keyed by small ints
const stability = [];
for (const n of [10, 50, 100, 1000, 3000]) {
  const a = Array.from({ length: n }, (_, i) => ({ k: randInt(10), i }));
  stability.push({ keys: a.map(o => o.k), order: a.slice().sort((p, q) => p.k - q.k).map(o => o.i) });
}
// undefined handling: undefined goes last without comparator calls
const withUndefined = [];
for (let t = 0; t < 10; t++) {
  const a = Array.from({ length: 5 + randInt(60) }, () => rnd() < 0.2 ? undefined : randInt(50));
  withUndefined.push({ input: a.map(v => v === undefined ? null : v), output: a.slice().sort((x, y) => x - y).map(v => v === undefined ? null : v) });
}
write('sort.json', { env, cases: sortCases, defaultNumbers, defaultStrings, stability, withUndefined });

// ---------------------------------------------------------------------------------------------------------------
// String helpers
// ---------------------------------------------------------------------------------------------------------------
const sample = ['', 'a', 'hello', 'hello world', 'aaa', 'a,b,,c,', ',', 'ab\u{1F600}cd', ' \t x﻿ ', 'abcabcabc'];
const idx = [undefined, -20, -5, -1, 0, 1, 2, 3, 5, 11, 20];
const ops = [];
const enc = v => v === undefined ? null : typeof v === 'string' ? cu(v) : v;
for (const s of sample) {
  for (const a of idx) for (const b of idx) {
    if (a === undefined && b !== undefined) continue;
    ops.push({ op: 'slice', s, args: [enc(a), enc(b)], r: s.slice(a, b) });
    ops.push({ op: 'substring', s, args: [enc(a), enc(b)], r: s.substring(a, b) });
    ops.push({ op: 'substr', s, args: [enc(a), enc(b)], r: s.substr(a, b) });
  }
  for (const i of [-1, 0, 1, 3, 100]) { ops.push({ op: 'charAt', s, args: [i], r: s.charAt(i) }); ops.push({ op: 'charCodeAt', s, args: [i], r: hex(s.charCodeAt(i)) }); }
  for (const n of [-1, 0, 3, 8, 15]) for (const p of [undefined, '', '-', 'ab', '123456789']) {
    ops.push({ op: 'padStart', s, args: [n, enc(p)], r: s.padStart(n, p) });
    ops.push({ op: 'padEnd', s, args: [n, enc(p)], r: s.padEnd(n, p) });
  }
  for (const c of [0, 1, 3]) ops.push({ op: 'repeat', s, args: [c], r: s.repeat(c) });
  for (const sep of ['', ',', 'a', 'bc', 'zz', 'hello']) for (const lim of [undefined, 0, 1, 2, 100]) ops.push({ op: 'split', s, args: [sep, enc(lim)], r: s.split(sep, lim) });
  for (const q of ['', 'a', 'b', 'abc', 'l', 'o w', 'zz']) for (const p of [undefined, -3, 0, 1, 4, 100]) {
    ops.push({ op: 'indexOf', s, args: [q, enc(p)], r: s.indexOf(q, p) });
    ops.push({ op: 'lastIndexOf', s, args: [q, enc(p)], r: s.lastIndexOf(q, p) });
    ops.push({ op: 'includes', s, args: [q, enc(p)], r: s.includes(q, p) });
    ops.push({ op: 'startsWith', s, args: [q, enc(p)], r: s.startsWith(q, p) });
    ops.push({ op: 'endsWith', s, args: [q, enc(p)], r: s.endsWith(q, p) });
  }
  ops.push({ op: 'trim', s, args: [], r: s.trim() }, { op: 'trimStart', s, args: [], r: s.trimStart() }, { op: 'trimEnd', s, args: [], r: s.trimEnd() });
}
const ws = Array.from({ length: 0x3001 }, (_, c) => String.fromCharCode(c)).concat(['﻿']).filter(ch => ch.trim() === '').map(ch => ch.charCodeAt(0));
for (const o of ops) { o.s = cu(o.s); if (typeof o.r === 'string' && o.op !== 'charCodeAt') o.r = cu(o.r); else if (Array.isArray(o.r)) o.r = o.r.map(cu); }
write('strings.json', { env, ops, whitespace: ws });
