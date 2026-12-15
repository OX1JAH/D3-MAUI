// Port of d3-geo/src/index.js
// index.js only re-exports; each export is a D3.* member defined next to its implementation:
//   geoArea → D3.GeoArea (Area.cs)                         geoBounds → D3.GeoBounds (Bounds.cs)
//   geoCentroid → D3.GeoCentroid (Centroid.cs)             geoCircle → D3.GeoCircle (Circle.cs)
//   geoClipAntimeridian → D3.GeoClipAntimeridian (Clip/Antimeridian.cs)
//   geoClipCircle → D3.GeoClipCircle (Clip/Circle.cs)      geoClipExtent → D3.GeoClipExtent (Clip/Extent.cs, deprecated)
//   geoClipRectangle → D3.GeoClipRectangle (Clip/Rectangle.cs)
//   geoContains → D3.GeoContains (Contains.cs)             geoDistance → D3.GeoDistance (Distance.cs)
//   geoGraticule, geoGraticule10 → D3.GeoGraticule, D3.GeoGraticule10 (Graticule.cs)
//   geoInterpolate → D3.GeoInterpolate (Interpolate.cs)    geoLength → D3.GeoLength (Length.cs)
//   geoPath → D3.GeoPath (Path/Index.cs)
//   geoAlbers → D3.GeoAlbers (Projection/Albers.cs)        geoAlbersUsa → D3.GeoAlbersUsa (Projection/AlbersUsa.cs)
//   geoAzimuthalEqualArea[Raw], geoAzimuthalEquidistant[Raw], geoConicConformal[Raw], geoConicEqualArea[Raw],
//   geoConicEquidistant[Raw], geoEqualEarth[Raw], geoEquirectangular[Raw], geoGnomonic[Raw], geoMercator[Raw],
//   geoNaturalEarth1[Raw], geoOrthographic[Raw], geoStereographic[Raw], geoTransverseMercator[Raw]
//     → D3.Geo…() and D3.Geo…Raw (Projection/*.cs; the conic *Raw are methods of (phi0, phi1), the others properties)
//   geoIdentity → D3.GeoIdentity (Projection/Identity.cs)
//   geoProjection, geoProjectionMutator → D3.GeoProjection, D3.GeoProjectionMutator (Projection/Index.cs)
//   geoRotation → D3.GeoRotation (Rotation.cs)             geoStream → D3.GeoStream (Stream.cs)
//   geoTransform → D3.GeoTransform (Transform.cs)
namespace D3Net;
