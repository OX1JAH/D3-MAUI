// [snippet:js-line-js]
const x = d3.scaleLinear().domain([0, 10]).range([0, 300]);
const line = d3.line().x(d => x(d.t)).y(d => y(d.v)).curve(d3.curveMonotoneX);
svg.selectAll("path").data([rows]).join("path").attr("d", line);
// [/snippet]
