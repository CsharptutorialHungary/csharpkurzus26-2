// AI-generated: this file was generated with Claude Code (Anthropic).

namespace MusicAnalyzer.Core.Services.Analysis;

/// <summary>
/// Estimates the tempo from the energy of the signal:
/// 1. the loudness of short frames is computed,
/// 2. where it suddenly rises there is probably a beat (onset envelope),
/// 3. the tempo whose beat period repeats that envelope best (autocorrelation) wins.
/// </summary>
public static class BpmDetector
{
    public const double MinBpm = 70;
    public const double MaxBpm = 180;

    private const int HopSize = 256;          // ~5.8 ms per frame at 44.1 kHz
    private const int WindowSize = 2048;      // ~46 ms Hann window: smooths out the ripple of sustained tones
    private const double MinOnsetStrength = 0.05;
    private const int BeatMultiples = 4;      // compare 1, 2, 3 and 4 beats later
    private const double MinSeconds = 5;

    // How strongly the onsets must repeat at the found tempo (1 = perfectly periodic, 0 = noise).
    private const double MinPeriodicity = 0.1;

    // Tempo prior: half / double tempo give equally good autocorrelation, so slightly prefer
    // tempos near 125 BPM (log-normal weight, one octave wide).
    private const double PreferredBpm = 125;
    private const double PriorWidthOctaves = 1.0;

    /// <returns>The tempo rounded to 0.1 BPM, or <c>null</c> if the audio is too short or has no beat.</returns>
    public static double? Detect(ReadOnlySpan<float> samples, int sampleRate)
    {
        if (sampleRate <= 0 || samples.Length < sampleRate * MinSeconds)
        {
            return null;
        }

        double[] onset = OnsetEnvelope(samples);
        double framesPerSecond = (double)sampleRate / HopSize;

        if (onset.Max() < MinOnsetStrength)
        {
            return null;    // nothing ever gets suddenly louder: silence or sustained sound
        }

        double variance = RemoveMean(onset);
        if (variance < 1e-12)
        {
            return null;    // silence or perfectly constant signal
        }

        double best = FindBest(onset, framesPerSecond, MinBpm, MaxBpm, step: 0.5);
        best = FindBest(onset, framesPerSecond, Math.Max(MinBpm, best - 0.5), Math.Min(MaxBpm, best + 0.5), step: 0.02);

        if (Periodicity(onset, framesPerSecond, best) / variance < MinPeriodicity)
        {
            return null;    // no steady beat
        }

        return Math.Round(best, 1);
    }

    private static double[] OnsetEnvelope(ReadOnlySpan<float> samples)
    {
        int frames = (samples.Length - WindowSize) / HopSize + 1;
        var onset = new double[frames];
        double previous = 0;

        var window = new double[WindowSize];
        double windowSum = 0;
        for (int i = 0; i < WindowSize; i++)
        {
            window[i] = 0.5 * (1 - Math.Cos(2 * Math.PI * i / (WindowSize - 1)));
            windowSum += window[i];
        }

        for (int f = 0; f < frames; f++)
        {
            double sum = 0;
            ReadOnlySpan<float> frame = samples.Slice(f * HopSize, WindowSize);
            for (int i = 0; i < WindowSize; i++)
            {
                sum += window[i] * frame[i] * frame[i];
            }

            // Log compression, so a quiet hi-hat counts as well as a loud kick.
            double loudness = Math.Log(1 + 1000 * sum / windowSum);
            onset[f] = f == 0 ? 0 : Math.Max(0, loudness - previous);
            previous = loudness;
        }

        return onset;
    }

    /// <returns>The variance of the values.</returns>
    private static double RemoveMean(double[] values)
    {
        double mean = values.Average();
        double sumOfSquares = 0;

        for (int i = 0; i < values.Length; i++)
        {
            values[i] -= mean;
            sumOfSquares += values[i] * values[i];
        }

        return sumOfSquares / values.Length;
    }

    private static double FindBest(double[] onset, double framesPerSecond, double from, double to, double step)
    {
        double best = from;
        double bestScore = double.NegativeInfinity;

        for (double bpm = from; bpm <= to + 1e-9; bpm += step)
        {
            double score = Score(onset, framesPerSecond, bpm);
            if (score > bestScore)
            {
                bestScore = score;
                best = bpm;
            }
        }

        return best;
    }

    private static double Score(double[] onset, double framesPerSecond, double bpm)
    {
        double periodicity = Periodicity(onset, framesPerSecond, bpm);
        double octaves = Math.Log2(bpm / PreferredBpm) / PriorWidthOctaves;
        double prior = Math.Exp(-0.5 * octaves * octaves);
        return periodicity > 0 ? periodicity * prior : periodicity / prior;
    }

    /// <summary>Average autocorrelation 1..<see cref="BeatMultiples"/> beats later.</summary>
    private static double Periodicity(double[] onset, double framesPerSecond, double bpm)
    {
        double beatFrames = 60 * framesPerSecond / bpm;
        double sum = 0;

        for (int k = 1; k <= BeatMultiples; k++)
        {
            sum += Autocorrelation(onset, k * beatFrames);
        }

        return sum / BeatMultiples;
    }

    /// <summary>Mean of x[i] * x[i - lag], with linear interpolation for a fractional lag.</summary>
    private static double Autocorrelation(double[] x, double lag)
    {
        int first = (int)Math.Ceiling(lag) + 1;
        if (first >= x.Length)
        {
            return 0;
        }

        double sum = 0;
        for (int i = first; i < x.Length; i++)
        {
            double position = i - lag;
            int j = (int)position;
            double fraction = position - j;
            double delayed = x[j] * (1 - fraction) + x[j + 1] * fraction;
            sum += x[i] * delayed;
        }

        return sum / (x.Length - first);
    }
}
