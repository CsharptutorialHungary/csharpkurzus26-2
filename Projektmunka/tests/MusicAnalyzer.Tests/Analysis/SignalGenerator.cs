// AI-generated: this file was generated with Claude Code (Anthropic).

namespace MusicAnalyzer.Tests.Analysis;

/// <summary>Builds simple synthetic audio for the analysis tests.</summary>
public static class SignalGenerator
{
    public const int SampleRate = 44100;

    public static float[] Silence(double seconds) => new float[(int)(seconds * SampleRate)];

    /// <summary>A kick drum (decaying 60 Hz sine) on every beat.</summary>
    public static float[] Kicks(double bpm, double seconds, double amplitude = 0.8)
    {
        float[] samples = Silence(seconds);
        double beatSeconds = 60 / bpm;
        int kickLength = (int)(0.12 * SampleRate);

        for (double t = 0; t < seconds; t += beatSeconds)
        {
            int start = (int)(t * SampleRate);
            for (int i = 0; i < kickLength && start + i < samples.Length; i++)
            {
                double time = (double)i / SampleRate;
                samples[start + i] += (float)(amplitude * Math.Exp(-time * 30) * Math.Sin(2 * Math.PI * 60 * time));
            }
        }

        return samples;
    }

    /// <summary>A sustained chord of pure sine tones.</summary>
    public static float[] Chord(double seconds, params double[] frequencies)
    {
        float[] samples = Silence(seconds);
        double amplitude = 0.5 / frequencies.Length;

        for (int i = 0; i < samples.Length; i++)
        {
            double time = (double)i / SampleRate;
            foreach (double frequency in frequencies)
            {
                samples[i] += (float)(amplitude * Math.Sin(2 * Math.PI * frequency * time));
            }
        }

        return samples;
    }

    public static float[] Mix(float[] a, float[] b) => a.Zip(b, (x, y) => x + y).ToArray();

    /// <summary>Frequency of a note given in semitones from A4 (440 Hz).</summary>
    public static double Note(int semitonesFromA4) => 440 * Math.Pow(2, semitonesFromA4 / 12.0);
}
