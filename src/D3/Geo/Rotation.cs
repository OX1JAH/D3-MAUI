// Port of d3-geo/src/rotation.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoRotationImpl
{
    private static double[] RotationIdentityFn(double lambda, double phi)
    {
        if (Abs(lambda) > Pi) lambda -= Js.Round(lambda / Tau) * Tau;
        return [lambda, phi];
    }

    private static readonly GeoRawProjection RotationIdentity = new(RotationIdentityFn, RotationIdentityFn);

    internal static GeoRawProjection RotateRadians(double deltaLambda, double deltaPhi, double deltaGamma)
    {
        return Js.Truthy(deltaLambda %= Tau)
            ? (Js.Truthy(deltaPhi) || Js.Truthy(deltaGamma)
                ? GeoCompose.Compose(RotationLambda(deltaLambda), RotationPhiGamma(deltaPhi, deltaGamma))
                : RotationLambda(deltaLambda))
            : (Js.Truthy(deltaPhi) || Js.Truthy(deltaGamma)
                ? RotationPhiGamma(deltaPhi, deltaGamma)
                : RotationIdentity);
    }

    private static Func<double, double, double[]> ForwardRotationLambda(double deltaLambda) =>
        (lambda, phi) =>
        {
            lambda += deltaLambda;
            if (Abs(lambda) > Pi) lambda -= Js.Round(lambda / Tau) * Tau;
            return [lambda, phi];
        };

    private static GeoRawProjection RotationLambda(double deltaLambda) =>
        new(ForwardRotationLambda(deltaLambda), ForwardRotationLambda(-deltaLambda));

    private static GeoRawProjection RotationPhiGamma(double deltaPhi, double deltaGamma)
    {
        double cosDeltaPhi = Cos(deltaPhi),
            sinDeltaPhi = Sin(deltaPhi),
            cosDeltaGamma = Cos(deltaGamma),
            sinDeltaGamma = Sin(deltaGamma);

        double[] rotation(double lambda, double phi)
        {
            double cosPhi = Cos(phi),
                x = Cos(lambda) * cosPhi,
                y = Sin(lambda) * cosPhi,
                z = Sin(phi),
                k = z * cosDeltaPhi + x * sinDeltaPhi;
            return
            [
                Atan2(y * cosDeltaGamma - k * sinDeltaGamma, x * cosDeltaPhi - z * sinDeltaPhi),
                Asin(k * cosDeltaGamma + y * sinDeltaGamma)
            ];
        }

        double[] invert(double lambda, double phi)
        {
            double cosPhi = Cos(phi),
                x = Cos(lambda) * cosPhi,
                y = Sin(lambda) * cosPhi,
                z = Sin(phi),
                k = z * cosDeltaGamma - y * sinDeltaGamma;
            return
            [
                Atan2(y * cosDeltaGamma + z * sinDeltaGamma, x * cosDeltaPhi + k * sinDeltaPhi),
                Asin(k * cosDeltaPhi - x * sinDeltaPhi)
            ];
        }

        return new GeoRawProjection(rotation, invert);
    }
}

/// <summary>A rotation function returned by <see cref="D3.GeoRotation"/>.</summary>
public sealed class GeoRotation
{
    private readonly GeoRawProjection _rotate;

    internal GeoRotation(double[] rotate)
    {
        _rotate = GeoRotationImpl.RotateRadians(rotate[0] * Radians, rotate[1] * Radians, rotate.Length > 2 ? rotate[2] * Radians : 0);
    }

    /// <summary>Returns a new array [longitude, latitude] in degrees representing the rotated point of the given point.</summary>
    public double[] Invoke(double[] coordinates)
    {
        coordinates = _rotate.Invoke(coordinates[0] * Radians, coordinates[1] * Radians);
        coordinates[0] *= Degrees; coordinates[1] *= Degrees;
        return coordinates;
    }

    /// <summary>Returns a new array [longitude, latitude] in degrees representing the point of the given rotated point; the inverse of <see cref="Invoke"/>.</summary>
    public double[] Invert(double[] coordinates)
    {
        coordinates = _rotate.Invert(coordinates[0] * Radians, coordinates[1] * Radians)!;
        coordinates[0] *= Degrees; coordinates[1] *= Degrees;
        return coordinates;
    }

    /// <summary>The rotation as a function.</summary>
    public static implicit operator Func<double[], double[]>(GeoRotation rotation) => rotation.Invoke;
}

public static partial class D3
{
    /// <summary>
    /// Returns a rotation function for the given angles, which must be a two- or three-element array of numbers
    /// [lambda, phi, gamma] specifying the rotation angles in degrees about each spherical axis.
    /// </summary>
    public static D3Net.GeoRotation GeoRotation(double[] rotate) => new(rotate);
}
