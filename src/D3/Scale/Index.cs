// Port of d3-scale/src/index.js
//
// index.js only re-exports. Each export is a D3 member defined in the file that ports its module:
//   scaleBand, scalePoint                 → D3.ScaleBand, D3.ScalePoint                 (Band.cs)
//   scaleIdentity                         → D3.ScaleIdentity                            (Identity.cs)
//   scaleLinear                           → D3.ScaleLinear                              (Linear.cs)
//   scaleLog                              → D3.ScaleLog                                 (Log.cs)
//   scaleSymlog                           → D3.ScaleSymlog                              (Symlog.cs)
//   scaleOrdinal, scaleImplicit           → D3.ScaleOrdinal, D3.ScaleImplicit           (Ordinal.cs)
//   scalePow, scaleSqrt                   → D3.ScalePow, D3.ScaleSqrt                   (Pow.cs)
//   scaleRadial                           → D3.ScaleRadial                              (Radial.cs)
//   scaleQuantile                         → D3.ScaleQuantile                            (Quantile.cs)
//   scaleQuantize                         → D3.ScaleQuantize                            (Quantize.cs)
//   scaleThreshold                        → D3.ScaleThreshold                           (Threshold.cs)
//   scaleTime                             → D3.ScaleTime                                (Time.cs)
//   scaleUtc                              → D3.ScaleUtc                                 (UtcTime.cs)
//   scaleSequential, scaleSequentialLog, scaleSequentialPow, scaleSequentialSqrt, scaleSequentialSymlog
//                                         → D3.ScaleSequential…                         (Sequential.cs)
//   scaleSequentialQuantile               → D3.ScaleSequentialQuantile                  (SequentialQuantile.cs)
//   scaleDiverging, scaleDivergingLog, scaleDivergingPow, scaleDivergingSqrt, scaleDivergingSymlog
//                                         → D3.ScaleDiverging…                          (Diverging.cs)
//   tickFormat                            → D3.TickFormat                               (TickFormat.cs)
namespace D3Net;
