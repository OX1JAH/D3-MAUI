// Port of d3-geo/src/projection/fit.js
namespace D3Net;

internal static class GeoFit
{
    private static void Fit(IGeoFittable projection, Action<double[][]> fitBounds, GeoObject? @object)
    {
        var clip = projection.HasClipExtent ? projection.GetClipExtent() : null;
        projection.SetScale(150);
        projection.SetTranslate([0, 0]);
        if (clip != null) projection.SetClipExtent(null);
        // JS uses the module-level path/bounds.js stream; here a fresh one per call.
        var boundsStream = new GeoPathBoundsStream();
        GeoStreamImpl.Stream(@object, projection.Stream(boundsStream));
        fitBounds(boundsStream.Result());
        if (clip != null) projection.SetClipExtent(clip);
    }

    internal static void FitExtent(IGeoFittable projection, double[][] extent, GeoObject? @object)
    {
        Fit(projection, b =>
        {
            double w = extent[1][0] - extent[0][0],
                h = extent[1][1] - extent[0][1],
                k = Js.Min(w / (b[1][0] - b[0][0]), h / (b[1][1] - b[0][1])),
                x = +extent[0][0] + (w - k * (b[1][0] + b[0][0])) / 2,
                y = +extent[0][1] + (h - k * (b[1][1] + b[0][1])) / 2;
            projection.SetScale(150 * k);
            projection.SetTranslate([x, y]);
        }, @object);
    }

    internal static void FitSize(IGeoFittable projection, double[] size, GeoObject? @object) =>
        FitExtent(projection, [[0, 0], size], @object);

    internal static void FitWidth(IGeoFittable projection, double width, GeoObject? @object)
    {
        Fit(projection, b =>
        {
            double w = +width,
                k = w / (b[1][0] - b[0][0]),
                x = (w - k * (b[1][0] + b[0][0])) / 2,
                y = -k * b[0][1];
            projection.SetScale(150 * k);
            projection.SetTranslate([x, y]);
        }, @object);
    }

    internal static void FitHeight(IGeoFittable projection, double height, GeoObject? @object)
    {
        Fit(projection, b =>
        {
            double h = +height,
                k = h / (b[1][1] - b[0][1]),
                x = -k * b[0][0],
                y = (h - k * (b[1][1] + b[0][1])) / 2;
            projection.SetScale(150 * k);
            projection.SetTranslate([x, y]);
        }, @object);
    }
}
