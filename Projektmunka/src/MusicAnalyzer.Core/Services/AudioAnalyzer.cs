// AI-generated: this file was generated with Claude Code (Anthropic).

using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services.Analysis;
using NAudio.Wave;

namespace MusicAnalyzer.Core.Services;

/// <summary>
/// Decodes the beginning of the file to mono samples and runs the bpm and key detection on them.
/// Decoding uses NAudio: WAV and AIFF work everywhere, mp3 / flac / m4a / aac need Windows (Media Foundation).
/// </summary>
public class AudioAnalyzer : IAudioAnalyzer
{
    /// <summary>Only this much audio is analyzed from the start of the track.</summary>
    public static readonly TimeSpan MaxDuration = TimeSpan.FromMinutes(2);

    public Task<AnalysisResult> AnalyzeAsync(AudioFile file, CancellationToken cancellationToken)
    {
        // NAudio decodes synchronously; the caller (AnalyzeCommand) already runs this on a background task.
        cancellationToken.ThrowIfCancellationRequested();
        (float[] samples, int sampleRate) = ReadMono(file.Path, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();
        double? bpm = BpmDetector.Detect(samples, sampleRate);

        cancellationToken.ThrowIfCancellationRequested();
        string? key = KeyDetector.Detect(samples, sampleRate);

        return Task.FromResult(new AnalysisResult(bpm, key));
    }

    private static (float[] Samples, int SampleRate) ReadMono(string path, CancellationToken cancellationToken)
    {
        using var reader = new AudioFileReader(path);
        int channels = reader.WaveFormat.Channels;
        int sampleRate = reader.WaveFormat.SampleRate;
        int maxSamples = (int)(sampleRate * MaxDuration.TotalSeconds);

        var mono = new float[maxSamples];
        var buffer = new float[4096 * channels];
        int count = 0;
        int read;

        while (count < maxSamples && (read = reader.Read(buffer.AsSpan())) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            for (int i = 0; i + channels <= read && count < maxSamples; i += channels)
            {
                float sum = 0;
                for (int c = 0; c < channels; c++)
                {
                    sum += buffer[i + c];
                }
                mono[count++] = sum / channels;
            }
        }

        Array.Resize(ref mono, count);
        return (mono, sampleRate);
    }
}
