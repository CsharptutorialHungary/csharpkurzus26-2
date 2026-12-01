using Microsoft.Extensions.Logging.Abstractions;
using MusicAnalyzer.Cli.Infrastructure;

namespace MusicAnalyzer.Tests;

[TestFixture]
public class SessionIntegrationTests
{
    private readonly FileSystemScanner _scanner = new(NullLogger<FileSystemScanner>.Instance);
    private string _folder = null!;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Path.Combine(Path.GetTempPath(), "MusicAnalyzerTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_folder);
        File.WriteAllBytes(Path.Combine(_folder, "big track.mp3"), new byte[3000]);
        File.WriteAllBytes(Path.Combine(_folder, "small.wav"), new byte[1000]);
        File.WriteAllBytes(Path.Combine(_folder, "LOUD.FLAC"), new byte[2000]);
        File.WriteAllText(Path.Combine(_folder, "notes.txt"), "not audio");
    }

    [TearDown]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    [Test]
    public async Task OpenFindsOnlyAudioFiles()
    {
        string output = await TestSession.RunAsync(_scanner, $"open \"{_folder}\"", "list", "exit");

        Assert.That(output, Does.Contain("3 audio files."));
        Assert.That(output, Does.Contain("big track.mp3"));
        Assert.That(output, Does.Contain("LOUD.FLAC"));
        Assert.That(output, Does.Not.Contain("notes.txt"));
    }

    [Test]
    public async Task MissingFolderIsReportedAndSessionGoesOn()
    {
        string missing = Path.Combine(_folder, "does-not-exist");

        string output = await TestSession.RunAsync(_scanner, $"open \"{missing}\"", $"open \"{_folder}\"", "exit");

        Assert.That(output, Does.Contain($"Error: Folder not found: {missing}"));
        Assert.That(output, Does.Contain("3 audio files."));
        Assert.That(output, Does.Contain("Bye!"));
    }
}
