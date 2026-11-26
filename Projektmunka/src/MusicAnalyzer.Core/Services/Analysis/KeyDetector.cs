// AI-generated: this file was generated with Claude Code (Anthropic).

namespace MusicAnalyzer.Core.Services.Analysis;

/// <summary>
/// Estimates the musical key:
/// 1. a chromagram is built with FFT (how strongly each of the 12 pitch classes sounds),
/// 2. it is correlated with the Krumhansl–Kessler profile of all 24 major and minor keys,
/// 3. the best matching key wins and is returned in Camelot notation.
/// </summary>
public static class KeyDetector
{
    private const int FftSize = 8192;         // ~5.4 Hz resolution at 44.1 kHz
    private const double MinFrequency = 100;  // below this the bins are wider than a semitone
    private const double MaxFrequency = 4000;
    private const double MinPeakRatio = 0.01;  // ignore peaks 40 dB below the loudest one in the frame

    // Camelot wheel, indexed by the tonic's pitch class (C, C#, D, D#, E, F, F#, G, G#, A, A#, B).
    // B = major, A = minor; neighbouring numbers and the same number A/B mix harmonically.
    private static readonly string[] MajorCamelot = ["8B", "3B", "10B", "5B", "12B", "7B", "2B", "9B", "4B", "11B", "6B", "1B"];
    private static readonly string[] MinorCamelot = ["5A", "12A", "7A", "2A", "9A", "4A", "11A", "6A", "1A", "8A", "3A", "10A"];

    private static readonly double[] MajorProfile = [6.35, 2.23, 3.48, 2.33, 4.38, 4.09, 2.52, 5.19, 2.39, 3.66, 2.29, 2.88];
    private static readonly double[] MinorProfile = [6.33, 2.68, 3.52, 5.38, 2.60, 3.53, 2.54, 4.75, 3.98, 2.69, 3.34, 3.17];

    /// <returns>The key in Camelot notation, e.g. <c>"8B"</c> (C major) or <c>"8A"</c> (A minor),
    /// or <c>null</c> if there is not enough tonal content.</returns>
    public static string? Detect(ReadOnlySpan<float> samples, int sampleRate)
    {
        double[]? chroma = Chromagram(samples, sampleRate);
        if (chroma is null)
        {
            return null;
        }

        string? best = null;
        double bestCorrelation = double.NegativeInfinity;

        for (int tonic = 0; tonic < 12; tonic++)
        {
            double major = Correlation(chroma, MajorProfile, tonic);
            if (major > bestCorrelation)
            {
                bestCorrelation = major;
                best = MajorCamelot[tonic];
            }

            double minor = Correlation(chroma, MinorProfile, tonic);
            if (minor > bestCorrelation)
            {
                bestCorrelation = minor;
                best = MinorCamelot[tonic];
            }
        }

        return best;
    }

    /// <summary>Summed, per-frame normalized energy of the 12 pitch classes (index 0 = C).</summary>
    public static double[]? Chromagram(ReadOnlySpan<float> samples, int sampleRate)
    {
        if (sampleRate <= 0 || samples.Length < FftSize)
        {
            return null;
        }

        double binWidth = (double)sampleRate / FftSize;
        int firstBin = Math.Max(1, (int)(MinFrequency / binWidth));
        int lastBin = Math.Min(FftSize / 2 - 2, (int)(MaxFrequency / binWidth) + 1);

        double[] window = HannWindow();
        var re = new double[FftSize];
        var im = new double[FftSize];
        var magnitude = new double[FftSize / 2];
        var chroma = new double[12];
        var frameChroma = new double[12];

        for (int start = 0; start + FftSize <= samples.Length; start += FftSize)
        {
            for (int i = 0; i < FftSize; i++)
            {
                re[i] = samples[start + i] * window[i];
                im[i] = 0;
            }

            Fft.Transform(re, im);

            double loudest = 0;
            for (int bin = firstBin - 1; bin <= lastBin + 1; bin++)
            {
                magnitude[bin] = Math.Sqrt(re[bin] * re[bin] + im[bin] * im[bin]);
                loudest = Math.Max(loudest, magnitude[bin]);
            }

            // Only spectral peaks count: the window's leakage around a peak would otherwise
            // spill a low note into its neighbouring semitones.
            Array.Clear(frameChroma);
            for (int bin = firstBin; bin <= lastBin; bin++)
            {
                double left = magnitude[bin - 1], center = magnitude[bin], right = magnitude[bin + 1];
                if (center <= left || center < right || center < loudest * MinPeakRatio)
                {
                    continue;
                }

                // Parabolic interpolation gives the peak's frequency between two bins.
                double denominator = left - 2 * center + right;
                double offset = denominator == 0 ? 0 : 0.5 * (left - right) / denominator;
                double frequency = (bin + offset) * binWidth;

                if (frequency >= MinFrequency && frequency <= MaxFrequency)
                {
                    frameChroma[PitchClass(frequency)] += center;
                }
            }

            // Normalize each frame, so loud passages do not dominate the whole track.
            double total = frameChroma.Sum();
            if (total > 1e-9)
            {
                for (int pc = 0; pc < 12; pc++)
                {
                    chroma[pc] += frameChroma[pc] / total;
                }
            }
        }

        return chroma.Sum() > 0 ? chroma : null;
    }

    private static int PitchClass(double frequency)
    {
        // A4 = 440 Hz is pitch class 9 (C = 0).
        int semitonesFromA = (int)Math.Round(12 * Math.Log2(frequency / 440));
        return ((semitonesFromA + 9) % 12 + 12) % 12;
    }

    private static double[] HannWindow()
    {
        var window = new double[FftSize];
        for (int i = 0; i < FftSize; i++)
        {
            window[i] = 0.5 * (1 - Math.Cos(2 * Math.PI * i / (FftSize - 1)));
        }

        return window;
    }

    /// <summary>Pearson correlation of the chroma with the profile rotated to <paramref name="tonic"/>.</summary>
    private static double Correlation(double[] chroma, double[] profile, int tonic)
    {
        double chromaMean = chroma.Average();
        double profileMean = profile.Average();
        double covariance = 0, chromaVariance = 0, profileVariance = 0;

        for (int pc = 0; pc < 12; pc++)
        {
            double c = chroma[pc] - chromaMean;
            double p = profile[(pc - tonic + 12) % 12] - profileMean;
            covariance += c * p;
            chromaVariance += c * c;
            profileVariance += p * p;
        }

        return chromaVariance > 0 ? covariance / Math.Sqrt(chromaVariance * profileVariance) : 0;
    }
}
