// Port of d3-random/test/statistics.js
namespace D3Net.Tests;

/// <summary>Sample skewness and excess kurtosis, exactly as computed by d3-random's tests.</summary>
public static class RandomStatistics
{
    /// <summary>JS <c>kurtosis(numbers)</c>.</summary>
    public static double Kurtosis(double[] numbers)
    {
        double m = D3.Mean(numbers) ?? double.NaN,
            sum4 = 0,
            sum2 = 0,
            v;
        int i = -1,
            n = numbers.Length;

        while (++i < n)
        {
            v = numbers[i] - m;
            sum2 += v * v;
            sum4 += v * v * v * v;
        }

        return (1.0 / n) * sum4 / Js.Pow((1.0 / n) * sum2, 2) - 3;
    }

    /// <summary>JS <c>skewness(numbers)</c>.</summary>
    public static double Skewness(double[] numbers)
    {
        double m = D3.Mean(numbers) ?? double.NaN,
            sum3 = 0,
            sum2 = 0,
            v;
        int i = -1,
            n = numbers.Length;

        while (++i < n)
        {
            v = numbers[i] - m;
            sum2 += v * v;
            sum3 += v * v * v;
        }

        return (1.0 / n) * sum3 / Js.Pow((1.0 / (n - 1)) * sum2, 3.0 / 2);
    }
}
