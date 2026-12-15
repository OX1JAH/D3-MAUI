// Port of d3-shape/src/pointRadial.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the point [x, y] for the given <paramref name="angle"/> in radians, with 0 at -y (12 o’clock) and
    /// positive angles proceeding clockwise, and the given <paramref name="radius"/>.
    /// </summary>
    public static double[] PointRadial(double angle, double radius)
    {
        // return [(y = +y) * Math.cos(x -= Math.PI / 2), y * Math.sin(x)];
        double x = angle, y = radius;
        return [y * Js.Cos(x -= Math.PI / 2), y * Js.Sin(x)];
    }
}
