using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Tests.Fakes;

namespace MusicAnalyzer.Tests;

[TestFixture]
public class ReplTests
{
    private static readonly FakeFileScanner Scanner = new FakeFileScanner().WithFolder(@"C:\Music",
        new AudioFile("intro.mp3", ".mp3", 4 * 1024 * 1024, new DateTime(2024, 5, 1), @"C:\Music\intro.mp3"),
        new AudioFile("outro.wav", ".wav", 40 * 1024 * 1024, new DateTime(2024, 6, 1), @"C:\Music\outro.wav"));

    [Test]
    public async Task UnknownCommandPrintsErrorAndLoopContinues()
    {
        string output = await TestSession.RunAsync(Scanner, "dance", "open C:\\Music", "list --min-size 10MB", "exit");

        Assert.That(output, Does.Contain("Unknown command 'dance'"));
        Assert.That(output, Does.Contain("Opened C:\\Music: 2 audio files."));
        Assert.That(output, Does.Contain("outro.wav"));
        Assert.That(output, Does.Contain("40.00 MB"));
        Assert.That(output, Does.Not.Contain("intro.mp3"));
        Assert.That(output, Does.Contain("1 file(s)."));
        Assert.That(output, Does.Contain("Bye!"));
    }

    [Test]
    public async Task InvalidParameterPrintsError()
    {
        string output = await TestSession.RunAsync(Scanner, "open", "list --sort foo", "exit");

        Assert.That(output, Does.Contain("Error: Usage: open <folder>"));
        Assert.That(output, Does.Contain("Error: Invalid sort key 'foo'"));
    }

    [Test]
    public async Task ExitStopsTheLoop()
    {
        string output = await TestSession.RunAsync(Scanner, "exit", "help");

        Assert.That(output, Does.Contain("Bye!"));
        Assert.That(output, Does.Not.Contain("Commands:"));
    }

    [Test]
    public async Task EndOfInputStopsTheLoop()
    {
        string output = await TestSession.RunAsync(Scanner, "help");

        Assert.That(output, Does.Contain("Commands:"));
    }

    [Test]
    public async Task CommandNamesAreCaseInsensitiveAndEmptyLinesAreIgnored()
    {
        string output = await TestSession.RunAsync(Scanner, "", "   ", "HELP", "exit");

        Assert.That(output, Does.Contain("Commands:"));
        Assert.That(output, Does.Not.Contain("Unknown command"));
    }

    [Test]
    public async Task HelpListsAllCommands()
    {
        string output = await TestSession.RunAsync(Scanner, "help");

        foreach (string name in new[] { "help", "exit", "open <folder>", "list [--ext", "analyze [--file name] [--cancel]" })
        {
            Assert.That(output, Does.Contain(name));
        }
    }
}
