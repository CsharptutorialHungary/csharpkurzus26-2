// AI-generated: this file was generated with Claude Code (Anthropic).

namespace MusicAnalyzer.Core.Services.Analysis;

/// <summary>In-place iterative radix-2 Cooley–Tukey FFT.</summary>
internal static class Fft
{
    /// <param name="re">Real parts; the length must be a power of two.</param>
    /// <param name="im">Imaginary parts, same length as <paramref name="re"/>.</param>
    public static void Transform(double[] re, double[] im)
    {
        int n = re.Length;
        if (n == 0 || (n & (n - 1)) != 0 || im.Length != n)
        {
            throw new ArgumentException("Both arrays must have the same power-of-two length.");
        }

        // Bit-reversal permutation.
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1)
            {
                j ^= bit;
            }
            j ^= bit;

            if (i < j)
            {
                (re[i], re[j]) = (re[j], re[i]);
                (im[i], im[j]) = (im[j], im[i]);
            }
        }

        for (int length = 2; length <= n; length <<= 1)
        {
            double angle = -2 * Math.PI / length;
            double stepRe = Math.Cos(angle);
            double stepIm = Math.Sin(angle);
            int half = length / 2;

            for (int start = 0; start < n; start += length)
            {
                double wRe = 1;
                double wIm = 0;

                for (int k = 0; k < half; k++)
                {
                    int a = start + k;
                    int b = a + half;

                    double tRe = re[b] * wRe - im[b] * wIm;
                    double tIm = re[b] * wIm + im[b] * wRe;
                    re[b] = re[a] - tRe;
                    im[b] = im[a] - tIm;
                    re[a] += tRe;
                    im[a] += tIm;

                    double nextRe = wRe * stepRe - wIm * stepIm;
                    wIm = wRe * stepIm + wIm * stepRe;
                    wRe = nextRe;
                }
            }
        }
    }
}
