using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services;

namespace MusicAnalyzer.Tests;

[TestFixture]
public class AudioLibraryTests
{
    private static readonly AudioFile Alpha = new("alpha.mp3", ".mp3", 3_000_000, new DateTime(2024, 1, 1), @"C:\m\alpha.mp3");
    private static readonly AudioFile Bravo = new("Bravo.wav", ".wav", 50_000_000, new DateTime(2023, 6, 1), @"C:\m\Bravo.wav");
    private static readonly AudioFile Charlie = new("charlie.MP3", ".mp3", 9_000_000, new DateTime(2025, 3, 1), @"C:\m\charlie.MP3");
    private static readonly AudioFile Delta = new("delta.flac", ".flac", 30_000_000, new DateTime(2022, 1, 1), @"C:\m\delta.flac");

    private static AudioLibrary CreateLibrary()
    {
        var library = new AudioLibrary();
        library.Replace(@"C:\m", [Delta, Charlie, Bravo, Alpha]);
        return library;
    }

    [Test]
    public void ReplaceOpensTheLibraryWithFolderAndFiles()
    {
        Assert.That(new AudioLibrary().IsOpen, Is.False);

        AudioLibrary library = CreateLibrary();

        Assert.That(library.IsOpen, Is.True);
        Assert.That(library.Folder, Is.EqualTo(@"C:\m"));
        Assert.That(library.Files, Has.Count.EqualTo(4));
    }

    [Test]
    public void DefaultQuerySortsByNameIgnoringCase()
    {
        Assert.That(CreateLibrary().Query(new ListOptions()), Is.EqualTo(new[] { Alpha, Bravo, Charlie, Delta }));
    }

    [Test]
    public void FiltersByExtensionIgnoringCase()
    {
        Assert.That(CreateLibrary().Query(new ListOptions(Extension: ".MP3")), Is.EqualTo(new[] { Alpha, Charlie }));
    }

    [Test]
    public void FiltersByMinimumSizeInclusive()
    {
        Assert.That(CreateLibrary().Query(new ListOptions(MinSizeBytes: 30_000_000)), Is.EqualTo(new[] { Bravo, Delta }));
    }

    [Test]
    public void CombinesFilters()
    {
        Assert.That(CreateLibrary().Query(new ListOptions(".mp3", 5_000_000)), Is.EqualTo(new[] { Charlie }));
    }

    [Test]
    public void SortsBySizeDescending()
    {
        Assert.That(CreateLibrary().Query(new ListOptions(Sort: SortField.Size)), Is.EqualTo(new[] { Bravo, Delta, Charlie, Alpha }));
    }

    [Test]
    public void SortsByDateNewestFirst()
    {
        Assert.That(CreateLibrary().Query(new ListOptions(Sort: SortField.Date)), Is.EqualTo(new[] { Charlie, Alpha, Bravo, Delta }));
    }
}
