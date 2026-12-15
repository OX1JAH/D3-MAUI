// Cleanup 4: writes extra-contour-geo.json for ContourGeoInteropTest (ExtraGeoInteropTest.cs).
// Run: cd .work/jsref && node ../../tests/D3.Tests/Contour/data/gen-contour-geo.cjs > ../../tests/D3.Tests/Contour/data/extra-contour-geo.json
const d3 = require("module").createRequire(process.cwd() + "/")("d3");
const n = 8, m = 6, values = [];
for (let j = 0; j < m; ++j) for (let i = 0; i < n; ++i) values.push(Math.sin(i * 0.9) * Math.cos(j * 0.7) * 10 + i);
const contours = d3.contours().size([n, m]).thresholds([0, 3, 6])(values);
const path = d3.geoPath(), s = v => Object.is(v, -0) ? "-0" : String(v);
const out = contours.map(c => {
  const st = []; d3.geoStream(c, {point(x, y) { st.push("p" + s(x) + "," + s(y)); }, lineStart() { st.push("ls"); }, lineEnd() { st.push("le"); }, polygonStart() { st.push("ps"); }, polygonEnd() { st.push("pe"); }, sphere() { st.push("s"); }});
  let radiusArg; const p2 = d3.geoPath().pointRadius((d, a) => (radiusArg = [d === c, d.value, a], 1)); p2(c, "extra");
  return {
    value: c.value, path: path(c), area: s(path.area(c)), bounds: path.bounds(c).flat().map(s), centroid: path.centroid(c).map(s), measure: s(path.measure(c)),
    geoArea: s(d3.geoArea(c)), geoBounds: d3.geoBounds(c).flat().map(s), geoCentroid: d3.geoCentroid(c).map(s), geoLength: s(d3.geoLength(c)),
    geoContains: d3.geoContains(c, [3.5, 2.5]), stream: st.join(" "), radiusArg,
    fit: (() => { const pr = d3.geoIdentity().fitSize([100, 50], c); return [pr.scale(), ...pr.translate()].map(s); })(),
  };
});
console.log(JSON.stringify({values, out}));
