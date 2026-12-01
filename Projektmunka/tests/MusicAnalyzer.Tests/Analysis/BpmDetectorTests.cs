// AI-generated: this file was generated with Claude Code (Anthropic).

using MusicAnalyzer.Core.Services.Analysis;
using static MusicAnalyzer.Tests.Analysis.SignalGenerator;

namespace MusicAnalyzer.Tests.Analysis;

[TestFixture]
public class BpmDetectorTests
{
    [TestCase(90)]
    [TestCase(124)]
    [TestCase(140)]
    [TestCase(174)]
    public void DetectsTheTempoOfAKickPattern(double bpm)
    {
        double? detected = BpmDetector.Detect(Kicks(bpm, seconds: 30), SampleRate);

        Assert.That(detected, Is.EqualTo(bpm).Within(1.0));
    }

    // Low chords: the beating between their tones (e.g. 261.6 - 220 = 41.6 Hz) used to fake a tempo.
    [TestCase(126, 0)]      // A4 minor chord
    [TestCase(110, -12)]    // A3 minor chord
    public void TonalBackgroundDoesNotChangeTheTempo(double bpm, int root)
    {
        float[] music = Mix(Kicks(bpm, 30), Chord(30, Note(root), Note(root + 3), Note(root + 7)));

        Assert.That(BpmDetector.Detect(music, SampleRate), Is.EqualTo(bpm).Within(1.0));
    }

    [Test]
    public void SilenceHasNoTempo()
    {
        Assert.That(BpmDetector.Detect(Silence(30), SampleRate), Is.Null);
    }

    [Test]
    public void SustainedToneHasNoTempo()
    {
        Assert.That(BpmDetector.Detect(Chord(30, Note(0)), SampleRate), Is.Null);
    }

    [Test]
    public void TooShortAudioHasNoTempo()
    {
        Assert.That(BpmDetector.Detect(Kicks(120, seconds: 2), SampleRate), Is.Null);
    }
}
