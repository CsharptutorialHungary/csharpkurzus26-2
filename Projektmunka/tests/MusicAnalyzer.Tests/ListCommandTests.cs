using MusicAnalyzer.Cli.Commands;
using MusicAnalyzer.Cli.IO;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Exceptions;
using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services;

namespace MusicAnalyzer.Tests;

[TestFixture]
public class ListCommandTests
{
    [Test]
    public void NoArgumentsGiveDefaults()
    {
        Assert.That(ListCommand.ParseOptions([]), Is.EqualTo(new ListOptions()));
    }

    [Test]
    public void ParsesAllOptions()
    {
        ListOptions options = ListCommand.ParseOptions(["--ext", "mp3", "--min-size", "2048", "--sort", "size"]);

        Assert.That(options, Is.EqualTo(new ListOptions(".mp3", 2048, SortField.Size)));
    }

    [Test]
    public void ExtensionMayHaveDotAndAnyCase()
    {
        Assert.That(ListCommand.ParseOptions(["--EXT", ".FLAC"]).Extension, Is.EqualTo(".flac"));
    }

    [TestCase("1500", 1500)]
    [TestCase("500KB", 500 * 1024)]
    [TestCase("5MB", 5 * 1024 * 1024)]
    [TestCase("1.5mb", 1536 * 1024)]
    public void ParsesSizes(string text, long expected)
    {
        Assert.That(ListCommand.ParseSize(text), Is.EqualTo(expected));
    }

    [TestCase("--min-size", "abc")]
    [TestCase("--min-size", "-5")]
    [TestCase("--min-size", "MB")]
    [TestCase("--sort", "foo")]
    [TestCase("--color", "red")]
    public void InvalidOptionsThrow(string option, string value)
    {
        Assert.Throws<CommandException>(() => ListCommand.ParseOptions([option, value]));
    }

    [Test]
    public void MissingValueThrows()
    {
        var ex = Assert.Throws<CommandException>(() => ListCommand.ParseOptions(["--ext"]));
        Assert.That(ex.Message, Does.Contain("Missing value"));
    }

    [Test]
    public async Task ListWithoutOpenFolderPrintsHint()
    {
        var writer = new StringWriter();
        var command = new ListCommand(new AudioLibrary(), new TextOutput(writer));

        await command.ExecuteAsync([], CancellationToken.None);

        Assert.That(writer.ToString(), Does.Contain("No folder opened"));
    }
}
