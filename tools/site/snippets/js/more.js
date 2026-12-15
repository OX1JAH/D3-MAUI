// [snippet:js-more-js]
const extent = d3.extent(rows, d => d.v);
const money = d3.format("$,.2f")(1234.5);
const day = d3.timeFormat("%b %-d")(new Date(2026, 4, 4));
const color = d3.interpolateBlues(0.5);

svg.append("g").attr("class", "dots")
  .selectAll("circle").data(rows).join("circle")
    .attr("cx", d => d.t).attr("cy", d => d.v).attr("r", 3)
    .on("click", (event, d) => console.log(d.v));
// [/snippet]
