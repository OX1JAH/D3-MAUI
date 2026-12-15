// Port of d3-interpolate/src/index.js
namespace D3Net;

// index.js re-exports the public API. In C# every export is a member of the partial class D3:
//   interpolate                                  -> D3.Interpolate(a, b)                 (Value.cs)
//   interpolateArray                             -> D3.InterpolateArray(a, b)            (Array.cs)
//   interpolateBasis, interpolateBasisClosed     -> D3.InterpolateBasis(values), D3.InterpolateBasisClosed(values)
//   interpolateDate                              -> D3.InterpolateDate(a, b)             (Date.cs)
//   interpolateDiscrete                          -> D3.InterpolateDiscrete(values)       (Discrete.cs)
//   interpolateHue                               -> D3.InterpolateHue(a, b)              (Hue.cs)
//   interpolateNumber                            -> D3.InterpolateNumber(a, b)           (Number.cs)
//   interpolateNumberArray                       -> D3.InterpolateNumberArray(a, b)      (NumberArray.cs)
//   interpolateObject                            -> D3.InterpolateObject(a, b)           (Object.cs)
//   interpolateRound                             -> D3.InterpolateRound(a, b)            (Round.cs)
//   interpolateString                            -> D3.InterpolateString(a, b)           (String.cs)
//   interpolateTransformCss, interpolateTransformSvg
//                                                -> D3.InterpolateTransformCss(a, b), D3.InterpolateTransformSvg(a, b)
//                                                                                        (Transform/Index.cs)
//   interpolateZoom                              -> D3.InterpolateZoom (property, ZoomInterpolatorFactory; .Rho) (Zoom.cs)
//   interpolateRgb, interpolateRgbBasis, interpolateRgbBasisClosed
//                                                -> D3.InterpolateRgb (property, RgbInterpolatorFactory; .Gamma),
//                                                   D3.InterpolateRgbBasis(colors), D3.InterpolateRgbBasisClosed(colors)
//   interpolateHsl, interpolateHslLong           -> D3.InterpolateHsl(a, b), D3.InterpolateHslLong(a, b)
//   interpolateLab                               -> D3.InterpolateLab(a, b)
//   interpolateHcl, interpolateHclLong           -> D3.InterpolateHcl(a, b), D3.InterpolateHclLong(a, b)
//   interpolateCubehelix, interpolateCubehelixLong
//                                                -> D3.InterpolateCubehelix, D3.InterpolateCubehelixLong (properties,
//                                                   CubehelixInterpolatorFactory / CubehelixLongInterpolatorFactory; .Gamma)
//   piecewise                                    -> D3.Piecewise([interpolate,] values)  (Piecewise.cs)
//   quantize                                     -> D3.Quantize(interpolator, n)         (Quantize.cs)
//
// Exports that carry extra members (interpolateRgb.gamma, interpolateCubehelix[Long].gamma, interpolateZoom.rho)
// are static properties of a delegate type, so they can be called like the JS function (D3.InterpolateRgb(a, b),
// or .Invoke(a, b)), passed around as a value, and extended (D3.InterpolateRgb.Gamma(2.2)(a, b)) through the
// extension methods in InterpolatorFactoryExtensions.
