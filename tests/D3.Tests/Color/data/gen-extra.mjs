// Generates extra.json: expected values from node d3-color@3.1.0 (d3@7.9.2) for ExtraColorTest.cs.
// Run from the repository root: node tests/D3.Tests/Color/data/gen-extra.mjs   (output is deterministic)
import {createRequire} from "node:module";
import {writeFileSync} from "node:fs";
import {fileURLToPath} from "node:url";
const require = createRequire(new URL("../../../../d3-main/package.json", import.meta.url));
const d3 = await import(require.resolve("d3-color"));
const {color, rgb, hsl, lab, hcl, lch, gray, cubehelix} = d3;

const S = x => String(x); // JS String(number), compared with Js.NumberToString in C#
const channels = {rgb: ["r", "g", "b"], hsl: ["h", "s", "l"], lab: ["l", "a", "b"], hcl: ["h", "c", "l"], cubehelix: ["h", "s", "l"]};
const space = c => c instanceof rgb ? "rgb" : c instanceof hsl ? "hsl" : c instanceof hcl ? "hcl" : c instanceof lab ? "lab" : c instanceof cubehelix ? "cubehelix" : "?";
const ch = c => c === null ? null : [space(c), ...channels[space(c)].map(k => S(c[k])), S(c.opacity)];
const formats = c => [c.formatHex(), c.formatHex8(), c.formatHsl(), c.formatRgb(), String(c), c.displayable()];

// Deterministic PRNG (mulberry32).
let seed = 42;
const rand = () => { seed |= 0; seed = seed + 0x6D2B79F5 | 0; let t = Math.imul(seed ^ seed >>> 15, 1 | seed); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; };

// 1. Specifiers: parse, then convert to every space and format.
const named = ["aliceblue","antiquewhite","aqua","aquamarine","azure","beige","bisque","black","blanchedalmond","blue","blueviolet","brown","burlywood","cadetblue","chartreuse","chocolate","coral","cornflowerblue","cornsilk","crimson","cyan","darkblue","darkcyan","darkgoldenrod","darkgray","darkgreen","darkgrey","darkkhaki","darkmagenta","darkolivegreen","darkorange","darkorchid","darkred","darksalmon","darkseagreen","darkslateblue","darkslategray","darkslategrey","darkturquoise","darkviolet","deeppink","deepskyblue","dimgray","dimgrey","dodgerblue","firebrick","floralwhite","forestgreen","fuchsia","gainsboro","ghostwhite","gold","goldenrod","gray","green","greenyellow","grey","honeydew","hotpink","indianred","indigo","ivory","khaki","lavender","lavenderblush","lawngreen","lemonchiffon","lightblue","lightcoral","lightcyan","lightgoldenrodyellow","lightgray","lightgreen","lightgrey","lightpink","lightsalmon","lightseagreen","lightskyblue","lightslategray","lightslategrey","lightsteelblue","lightyellow","lime","limegreen","linen","magenta","maroon","mediumaquamarine","mediumblue","mediumorchid","mediumpurple","mediumseagreen","mediumslateblue","mediumspringgreen","mediumturquoise","mediumvioletred","midnightblue","mintcream","mistyrose","moccasin","navajowhite","navy","oldlace","olive","olivedrab","orange","orangered","orchid","palegoldenrod","palegreen","paleturquoise","palevioletred","papayawhip","peachpuff","peru","pink","plum","powderblue","purple","rebeccapurple","red","rosybrown","royalblue","saddlebrown","salmon","sandybrown","seagreen","seashell","sienna","silver","skyblue","slateblue","slategray","slategrey","snow","springgreen","steelblue","tan","teal","thistle","tomato","turquoise","violet","wheat","white","whitesmoke","yellow","yellowgreen"];
const specs = [...named, "transparent", "TRANSPARENT", "Red", " ReD ",
  "#000", "#fff", "#abc", "#ABC", "#abcd", "#abcdef", "#ABCDEF", "#abcdef80", "#12345678", "#ffffffff", "#00000001", "#fff0",
  "#ab", "#abcde", "#abcdef1", "#abcdef123", "#ggg", "#", "abc", "##abc",
  "rgb(0,0,0)", "rgb(255,255,255)", "rgb(256,-1,128)", "rgb(1e2,2,3)", "rgb(0.5%,99.5%,50%)", "rgb(100%, 50%, 0.1%)",
  "rgba(1,2,3,0.5)", "rgba(1,2,3,1e-3)", "rgba(1,2,3,2)", "rgba(10%,20%,30%,.25)", "rgba(1,2,3,0)", "rgba(1,2,3,-0)",
  "rgb(1,2,3,4)", "rgba(1,2,3)", "rgb(1%,2,3)", "rgb( 1 ,\t2,\n3 )", "rgb( 1, 2,﻿3　)", "rgb(1,2,3) ",
  "﻿rgb(1,2,3) ", "rgb(1,2,3) x", "rgb(1,2,3)\nx", "rgb(١,2,3)", "rgb(+-1,2,3)", "rgb(1.,2,3)",
  "hsl(0,0%,0%)", "hsl(0,100%,50%)", "hsl(120,100%,25%)", "hsl(240,100%,50%)", "hsl(359.9,50%,50%)", "hsl(720,50%,50%)",
  "hsl(-30,50%,50%)", "hsl(30,150%,50%)", "hsl(30,50%,150%)", "hsl(1e3,1e1%,5e1%)", "hsl(.5,.5%,.5%)", "hsl(60,100%,20%)",
  "hsla(60,100%,20%,.5)", "hsla(60,100%,20%,0)", "hsla(60,0%,20%,0.5)", "hsla(60,10%,100%,0.5)", "hsl(60,100,20)", "hsl(60deg,100%,20%)",
  "\u0130ndigo", "\u212Ahaki", "\u212Aaki", "RGB(1,2,3)", "", " ", "none", "currentcolor", "inherit", "constructor", "toString", "valueOf", "null", "undefined"];
const specCases = specs.map(s => {
  const c = color(s);
  return {s, color: ch(c),
    formats: c === null ? null : formats(c),
    rgb: ch(rgb(s)), hsl: ch(hsl(s)), lab: ch(lab(s)), hcl: ch(hcl(s)), lch: ch(lch(s)), cubehelix: ch(cubehelix(s)),
    rgbFormats: formats(rgb(s)), hslFormats: formats(hsl(s)), labFormats: formats(lab(s)), hclFormats: formats(hcl(s)), cubehelixFormats: formats(cubehelix(s))};
});

// 2. Channel constructions in every space (random and special values), with conversions, formats, brighter/darker.
const specials = [0, -0, 1, -1, 0.5, 100, 255, 255.5, -0.5, 254.5, 360, -360, 1e-9, NaN, Infinity, -Infinity];
const pick = (lo, hi) => rand() < 0.15 ? specials[Math.floor(rand() * specials.length)] : lo + (hi - lo) * rand();
const ranges = {rgb: [[-20, 280], [-20, 280], [-20, 280]], hsl: [[-400, 800], [-0.2, 1.2], [-0.2, 1.2]], lab: [[-10, 110], [-150, 150], [-150, 150]], hcl: [[-400, 800], [-10, 200], [-10, 110]], cubehelix: [[-400, 800], [-0.5, 2.5], [-0.1, 1.1]]};
const ctor = {rgb, hsl, lab, hcl, cubehelix};
const A = x => Object.is(x, -0) ? "-0" : String(x); // arguments keep the sign of zero
const channelCases = [];
for (const sp of Object.keys(ranges)) {
  for (let i = 0; i < 120; ++i) {
    const v = ranges[sp].map(([lo, hi]) => pick(lo, hi));
    const o = rand() < 0.7 ? 1 : pick(-0.3, 1.3);
    const c = ctor[sp](v[0], v[1], v[2], o);
    channelCases.push({space: sp, args: [...v, o].map(A), formats: formats(c),
      rgb: ch(rgb(c)), hsl: ch(hsl(c)), lab: ch(lab(c)), hcl: ch(hcl(c)), cubehelix: ch(cubehelix(c)), self: ch(c.rgb()),
      brighter: ch(c.brighter()), brighterHalf: ch(c.brighter(0.5)), darker: ch(c.darker()), darker2: ch(c.darker(2)), darkerNaN: ch(c.darker(NaN)),
      clamp: c.clamp ? ch(c.clamp()) : null});
  }
}

// 3. gray(l, opacity) and lch(l, c, h, opacity).
const grayCases = [0, 25, 50, 75, 100, -5, 120, NaN].map(l => ({l: A(l), lab: ch(gray(l)), rgb: ch(gray(l).rgb()), hex: gray(l, 0.5).formatHex8()}));
const lchCases = [[50, 40, 30], [0, 0, 0], [100, 10, 270], [70, 230, -30]].map(([l, c, h]) => ({args: [l, c, h].map(A), hcl: ch(lch(l, c, h)), rgb: ch(lch(l, c, h).rgb())}));

const file = fileURLToPath(new URL("./extra.json", import.meta.url));
writeFileSync(file, JSON.stringify({specCases, channelCases, grayCases, lchCases}, null, 0) + "\n");
console.log(specCases.length, channelCases.length, grayCases.length, lchCases.length);
