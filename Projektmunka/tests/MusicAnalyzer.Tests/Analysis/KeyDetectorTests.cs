// AI-generated: this file was generated with Claude Code (Anthropic).

using MusicAnalyzer.Core.Services.Analysis;
using static MusicAnalyzer.Tests.Analysis.SignalGenerator;

namespace MusicAnalyzer.Tests.Analysis;

[TestFixture]
public class KeyDetectorTests
{
    // Tonic as semitones from C4 (C = 0 ... B = 11).
    [TestCase(0, "8B")]   // C
    [TestCase(1, "3B")]   // C# / Db
    [TestCase(2, "10B")]  // D
    [TestCase(3, "5B")]   // D# / Eb
    [TestCase(4, "12B")]  // E
    [TestCase(5, "7B")]   // F
    [TestCase(6, "2B")]   // F#
    [TestCase(7, "9B")]   // G
    [TestCase(8, "4B")]   // G# / Ab
    [TestCase(9, "11B")]  // A
    [TestCase(10, "6B")]  // A# / Bb
    [TestCase(11, "1B")]  // B
    public void DetectsMajorKeysInCamelotNotation(int tonic, string expected)
    {
        float[] chord = Chord(10, NoteFromC4(tonic), NoteFromC4(tonic + 4), NoteFromC4(tonic + 7));

        Assert.That(KeyDetector.Detect(chord, SampleRate), Is.EqualTo(expected));
    }

    [TestCase(0, "5A")]   // Cm
    [TestCase(1, "12A")]  // C#m
    [TestCase(2, "7A")]   // Dm
    [TestCase(3, "2A")]   // D#m / Ebm
    [TestCase(4, "9A")]   // Em
    [TestCase(5, "4A")]   // Fm
    [TestCase(6, "11A")]  // F#m
    [TestCase(7, "6A")]   // Gm
    [TestCase(8, "1A")]   // G#m
    [TestCase(9, "8A")]   // Am
    [TestCase(10, "3A")]  // A#m / Bbm
    [TestCase(11, "10A")] // Bm
    public void DetectsMinorKeysInCamelotNotation(int tonic, string expected)
    {
        float[] chord = Chord(10, NoteFromC4(tonic), NoteFromC4(tonic + 3), NoteFromC4(tonic + 7));

        Assert.That(KeyDetector.Detect(chord, SampleRate), Is.EqualTo(expected));
    }

    private static double NoteFromC4(int semitones) => Note(semitones - 9);

    [Test]
    public void KicksBelowTheAnalyzedRangeDoNotChangeTheKey()
    {
        float[] music = Mix(Kicks(128, 10), Chord(10, Note(-12), Note(-9), Note(-5)));

        Assert.That(KeyDetector.Detect(music, SampleRate), Is.EqualTo("8A"));
    }

    [Test]
    public void SilenceHasNoKey()
    {
        Assert.That(KeyDetector.Detect(Silence(5), SampleRate), Is.Null);
    }
}
