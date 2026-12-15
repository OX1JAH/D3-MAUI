// Port of d3-array/src/blur.js
namespace D3Net;

/// <summary>
/// The <c>{data, width, height}</c> object accepted by <see cref="D3.Blur2{T}(BlurData{T}, double, double?)"/> and
/// <see cref="D3.BlurImage(BlurData{byte}, double, double?)"/>. <see cref="Height"/> may be null (JS undefined), in
/// which case it is derived from <c>Data.Length / Width</c>.
/// </summary>
public sealed class BlurData<T>
{
    /// <summary>Creates a grid of values.</summary>
    public BlurData(T[] data, double width, double? height = null)
    {
        Data = data;
        Width = width;
        Height = height;
    }

    /// <summary>The values in row-major order (for <see cref="D3.BlurImage"/>, RGBA quadruplets).</summary>
    public T[] Data { get; set; }

    /// <summary>The width of the grid.</summary>
    public double Width { get; set; }

    /// <summary>The height of the grid, or null to derive it from the data length.</summary>
    public double? Height { get; set; }
}

public static partial class D3
{
    /// <summary>
    /// Blurs an array of numbers in-place by applying three iterations of a moving average transform (box filter)
    /// for a fast approximation of a Gaussian kernel of the given radius, a non-negative number. Returns the given
    /// array.
    /// </summary>
    public static double[] Blur(double[] values, double r) => ArrayBlur.Blur<double, ArrayBlur.DoubleStore>(values, r);

    /// <summary>Blurs a <c>Float32Array</c>-like array of numbers in-place (see <see cref="Blur(double[], double)"/>).</summary>
    public static float[] Blur(float[] values, double r) => ArrayBlur.Blur<float, ArrayBlur.FloatStore>(values, r);

    /// <summary>
    /// Blurs a matrix of the given width and height in-place, by applying a horizontal blur of radius rx and a
    /// vertical blur of radius ry (which defaults to rx). Returns the given data object.
    /// </summary>
    public static BlurData<double> Blur2(BlurData<double> data, double rx, double? ry = null) =>
        ArrayBlur.Blur2<double, ArrayBlur.DoubleStore>(data, rx, ry ?? rx, false);

    /// <summary>Blurs a <c>Float32Array</c>-like matrix in-place (see <see cref="Blur2(BlurData{double}, double, double?)"/>).</summary>
    public static BlurData<float> Blur2(BlurData<float> data, double rx, double? ry = null) =>
        ArrayBlur.Blur2<float, ArrayBlur.FloatStore>(data, rx, ry ?? rx, false);

    /// <summary>Generic overload of <see cref="Blur2(BlurData{double}, double, double?)"/> for any supported element type.</summary>
    public static BlurData<T> Blur2<T>(BlurData<T> data, double rx, double? ry = null) => typeof(T) == typeof(double)
        ? (BlurData<T>)(object)Blur2((BlurData<double>)(object)data, rx, ry)
        : typeof(T) == typeof(float)
            ? (BlurData<T>)(object)Blur2((BlurData<float>)(object)data, rx, ry)
            : throw new ArgumentException("unsupported element type " + typeof(T));

    /// <summary>
    /// Blurs an RGBA image (a <c>Uint8ClampedArray</c> of width × height × 4 bytes) in-place, blurring each channel
    /// independently by the horizontal radius rx and vertical radius ry (which defaults to rx). Returns the data.
    /// </summary>
    public static BlurData<byte> BlurImage(BlurData<byte> data, double rx, double? ry = null) =>
        ArrayBlur.Blur2<byte, ArrayBlur.ByteClampedStore>(data, rx, ry ?? rx, true);
}

internal static class ArrayBlur
{
    /// <summary>How a typed array element is read as and written from a JS number.</summary>
    public interface IStore<T>
    {
        static abstract double Load(T value);
        static abstract T Store(double value);
    }

    /// <summary>Float64Array / Array semantics.</summary>
    public struct DoubleStore : IStore<double>
    {
        public static double Load(double value) => value;
        public static double Store(double value) => value;
    }

    /// <summary>Float32Array semantics (round to nearest float).</summary>
    public struct FloatStore : IStore<float>
    {
        public static double Load(float value) => value;
        public static float Store(double value) => (float)value;
    }

    /// <summary>Uint8ClampedArray semantics (clamp to [0, 255], round half to even, NaN → 0).</summary>
    public struct ByteClampedStore : IStore<byte>
    {
        public static double Load(byte value) => value;
        public static byte Store(double value)
        {
            if (!(value > 0)) return 0;
            if (value >= 255) return 255;
            return (byte)Math.Round(value, MidpointRounding.ToEven);
        }
    }

    private delegate void BlurFn<T>(T[] target, T[] source, int start, int stop, int step);

    public static T[] Blur<T, TS>(T[] values, double r) where TS : IStore<T>
    {
        if (!(r >= 0)) throw new ArgumentOutOfRangeException(nameof(r), "invalid r");
        double length = values.Length;
        if (!((length = Math.Floor(length)) >= 0)) throw new ArgumentOutOfRangeException(nameof(values), "invalid length");
        if (length == 0 || r == 0) return values;
        var blur = Blurf<T, TS>(r);
        var temp = (T[])values.Clone();
        blur(values, temp, 0, (int)length, 1);
        blur(temp, values, 0, (int)length, 1);
        blur(values, temp, 0, (int)length, 1);
        return values;
    }

    public static BlurData<T> Blur2<T, TS>(BlurData<T> data, double rx, double ry, bool image) where TS : IStore<T>
    {
        if (!(rx >= 0)) throw new ArgumentOutOfRangeException(nameof(rx), "invalid rx");
        if (!(ry >= 0)) throw new ArgumentOutOfRangeException(nameof(ry), "invalid ry");
        var values = data.Data;
        double width = data.Width, height = data.Height ?? double.NaN;
        if (!((width = Math.Floor(width)) >= 0)) throw new ArgumentOutOfRangeException(nameof(data), "invalid width");
        if (!((height = Math.Floor(data.Height is not null ? height : values.Length / width)) >= 0)) throw new ArgumentOutOfRangeException(nameof(data), "invalid height");
        if (width == 0 || height == 0 || (rx == 0 && ry == 0)) return data;
        var blurx = rx != 0 ? (image ? BlurfImage<T, TS>(rx) : Blurf<T, TS>(rx)) : null;
        var blury = ry != 0 ? (image ? BlurfImage<T, TS>(ry) : Blurf<T, TS>(ry)) : null;
        var temp = (T[])values.Clone();
        int w = (int)width, h = (int)height;
        if (blurx != null && blury != null)
        {
            Blurh(blurx, temp, values, w, h);
            Blurh(blurx, values, temp, w, h);
            Blurh(blurx, temp, values, w, h);
            Blurv(blury, values, temp, w, h);
            Blurv(blury, temp, values, w, h);
            Blurv(blury, values, temp, w, h);
        }
        else if (blurx != null)
        {
            Blurh(blurx, values, temp, w, h);
            Blurh(blurx, temp, values, w, h);
            Blurh(blurx, values, temp, w, h);
        }
        else if (blury != null)
        {
            Blurv(blury, values, temp, w, h);
            Blurv(blury, temp, values, w, h);
            Blurv(blury, values, temp, w, h);
        }
        return data;
    }

    private static void Blurh<T>(BlurFn<T> blur, T[] T_, T[] S, int w, int h)
    {
        for (int y = 0, n = w * h; y < n;)
        {
            blur(T_, S, y, y += w, 1);
        }
    }

    private static void Blurv<T>(BlurFn<T> blur, T[] T_, T[] S, int w, int h)
    {
        for (int x = 0, n = w * h; x < w; ++x)
        {
            blur(T_, S, x, x + n, w);
        }
    }

    private static BlurFn<T> BlurfImage<T, TS>(double radius) where TS : IStore<T>
    {
        var blur = Blurf<T, TS>(radius);
        return (T_, S, start, stop, step) =>
        {
            start <<= 2; stop <<= 2; step <<= 2;
            blur(T_, S, start + 0, stop + 0, step);
            blur(T_, S, start + 1, stop + 1, step);
            blur(T_, S, start + 2, stop + 2, step);
            blur(T_, S, start + 3, stop + 3, step);
        };
    }

    // Given a target array T, a source array S, sets each value T[i] to the average
    // of {S[i - r], …, S[i], …, S[i + r]}, where r = ⌊radius⌋, start <= i < stop,
    // for each i, i + step, i + 2 * step, etc., and where S[j] is clamped between
    // S[start] (inclusive) and S[stop] (exclusive). If the given radius is not an
    // integer, S[i - r - 1] and S[i + r + 1] are added to the sum, each weighted
    // according to r - ⌊radius⌋.
    private static BlurFn<T> Blurf<T, TS>(double radius) where TS : IStore<T>
    {
        var radius0 = Math.Floor(radius);
        if (radius0 == radius) return Bluri<T, TS>(radius);
        var t = radius - radius0;
        var w = 2 * radius + 1;
        return (T_, S, start, stop, step) => // stop must be aligned!
        {
            if (!((stop -= step) >= start)) return; // inclusive stop
            var sum = radius0 * TS.Load(S[start]);
            var s0 = step * (int)radius0;
            var s1 = s0 + step;
            for (int i = start, j = start + s0; i < j; i += step)
            {
                sum += TS.Load(S[Math.Min(stop, i)]);
            }
            for (int i = start, j = stop; i <= j; i += step)
            {
                sum += TS.Load(S[Math.Min(stop, i + s0)]);
                T_[i] = TS.Store((sum + t * (TS.Load(S[Math.Max(start, i - s1)]) + TS.Load(S[Math.Min(stop, i + s1)]))) / w);
                sum -= TS.Load(S[Math.Max(start, i - s0)]);
            }
        };
    }

    // Like blurf, but optimized for integer radius.
    private static BlurFn<T> Bluri<T, TS>(double radius) where TS : IStore<T>
    {
        var w = 2 * radius + 1;
        return (T_, S, start, stop, step) => // stop must be aligned!
        {
            if (!((stop -= step) >= start)) return; // inclusive stop
            var sum = radius * TS.Load(S[start]);
            var s = step * (int)radius;
            for (int i = start, j = start + s; i < j; i += step)
            {
                sum += TS.Load(S[Math.Min(stop, i)]);
            }
            for (int i = start, j = stop; i <= j; i += step)
            {
                sum += TS.Load(S[Math.Min(stop, i + s)]);
                T_[i] = TS.Store(sum / w);
                sum -= TS.Load(S[Math.Max(start, i - s)]);
            }
        };
    }
}
