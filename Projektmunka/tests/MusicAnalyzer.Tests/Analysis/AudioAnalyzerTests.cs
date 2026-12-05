// AI-generated: this file was generated with Claude Code (Anthropic).

using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services;
using NAudio.Wave;
using static MusicAnalyzer.Tests.Analysis.SignalGenerator;

namespace MusicAnalyzer.Tests.Analysis;

[TestFixture]
public class AudioAnalyzerTests
{
    private readonly AudioAnalyzer _analyzer = new();
    private string _folder = null!;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Path.Combine(Path.GetTempPath(), "MusicAnalyzerTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_folder);
    }

    [TearDown]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    [Test]
    public async Task AnalyzesAStereoWavFile()
    {
        float[] mono = Mix(Kicks(122, 20), Chord(20, Note(-12), Note(-9), Note(-5)));   // A minor = 8A
        AudioFile file = WriteWav("track.wav", mono, channels: 2);

        AnalysisResult result = await _analyzer.AnalyzeAsync(file, CancellationToken.None);

        Assert.That(result.Bpm, Is.EqualTo(122).Within(1.0));
        Assert.That(result.Key, Is.EqualTo("8A"));
    }

    [Test]
    public async Task SilentFileHasNoBpmOrKey()
    {
        AudioFile file = WriteWav("silence.wav", Silence(10), channels: 1);

        AnalysisResult result = await _analyzer.AnalyzeAsync(file, CancellationToken.None);

        Assert.That(result, Is.EqualTo(new AnalysisResult(null, null)));
    }

    [Test]
    public void CorruptFileThrows()
    {
        string path = Path.Combine(_folder, "broken.wav");
        File.WriteAllText(path, "this is not audio");

        Assert.That(
            () => _analyzer.AnalyzeAsync(ToAudioFile(path), CancellationToken.None),
            Throws.InstanceOf<Exception>().And.Not.InstanceOf<OperationCanceledException>());
    }

    [Test]
    public void CancelledTokenStopsTheAnalysis()
    {
        AudioFile file = WriteWav("track.wav", Kicks(120, 10), channels: 1);

        Assert.That(
            () => _analyzer.AnalyzeAsync(file, new CancellationToken(canceled: true)),
            Throws.InstanceOf<OperationCanceledException>());
    }

    private AudioFile WriteWav(string name, float[] mono, int channels)
    {
        string path = Path.Combine(_folder, name);
        using (var writer = new WaveFileWriter(path, WaveFormat.CreateIeeeFloatWaveFormat(SampleRate, channels)))
        {
            float[] interleaved = mono.SelectMany(s => Enumerable.Repeat(s, channels)).ToArray();
            writer.WriteSamples(interleaved, 0, interleaved.Length);
        }

        return ToAudioFile(path);
    }

    private static AudioFile ToAudioFile(string path)
    {
        var info = new FileInfo(path);
        return new AudioFile(info.Name, info.Extension, info.Length, info.LastWriteTime, info.FullName);
    }
}
