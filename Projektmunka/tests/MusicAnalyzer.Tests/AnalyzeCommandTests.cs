using Microsoft.Extensions.Logging.Abstractions;
using MusicAnalyzer.Cli.Commands;
using MusicAnalyzer.Cli.IO;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Enums;
using MusicAnalyzer.Core.Exceptions;
using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services;
using MusicAnalyzer.Tests.Fakes;

namespace MusicAnalyzer.Tests;

[TestFixture]
public class AnalyzeCommandTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private static readonly AudioFile[] Files =
    [
        new("a.mp3", ".mp3", 1000, new DateTime(2024, 1, 1), @"C:\Music\a.mp3"),
        new("b.wav", ".wav", 2000, new DateTime(2024, 1, 2), @"C:\Music\b.wav"),
    ];

    private StringWriter _writer = null!;
    private AudioLibrary _library = null!;
    private FakeAnalysisResultStore _store = null!;

    [SetUp]
    public void SetUp()
    {
        _writer = new StringWriter();
        _library = new AudioLibrary();
        _library.Replace(@"C:\Music", Files);
        _store = new FakeAnalysisResultStore();
    }

    [TearDown]
    public void TearDown() => _writer.Dispose();

    private AnalyzeCommand CreateCommand(IAudioAnalyzer analyzer, AudioLibrary? library = null) =>
        new(library ?? _library, analyzer, _store, new TextOutput(_writer), NullLogger<AnalyzeCommand>.Instance);

    [Test]
    public async Task AnalyzesAndSavesEveryFileInTheBackground()
    {
        var analyzer = new FakeAudioAnalyzer();
        AnalyzeCommand command = CreateCommand(analyzer);

        await command.ExecuteAsync([], CancellationToken.None);
        await command.Completion.WaitAsync(Timeout);

        Assert.That(analyzer.Analyzed, Is.EqualTo(new[] { "a.mp3", "b.wav" }));
        Assert.That(_writer.ToString(), Does.Contain("Analysis started in the background (2 files)."));
        Assert.That(_store.Saved.Keys, Is.EquivalentTo(new[] { @"C:\Music|a.mp3", @"C:\Music|b.wav" }));
        Assert.That(_store.Saved[@"C:\Music|a.mp3"], Is.EqualTo(new AnalysisResult(128, "8A")));
        Assert.That(_writer.ToString(), Does.Contain(@"Results are saved to C:\Music\analysis.json"));
    }

    [Test]
    public async Task CancelStopsTheAnalysisAndKeepsFinishedResults()
    {
        var analyzer = new FakeAudioAnalyzer { HangOn = "b.wav" };
        AnalyzeCommand command = CreateCommand(analyzer);

        await command.ExecuteAsync([], CancellationToken.None);
        await analyzer.Hanging.WaitAsync(Timeout);
        await command.ExecuteAsync(["--cancel"], CancellationToken.None);
        await command.Completion.WaitAsync(Timeout);

        Assert.That(_writer.ToString(), Does.Contain("Cancelling analysis..."));
        Assert.That(_store.Saved.Keys, Is.EqualTo(new[] { @"C:\Music|a.mp3" }));
    }

    [Test]
    public async Task ResultsGoToTheFolderOpenedWhenTheAnalysisStarted()
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        AnalyzeCommand command = CreateCommand(new FakeAudioAnalyzer { Gate = gate.Task });

        await command.ExecuteAsync([], CancellationToken.None);
        _library.Replace(@"D:\Other", []);
        gate.SetResult();
        await command.Completion.WaitAsync(Timeout);

        Assert.That(_store.Saved.Keys, Is.All.StartsWith(@"C:\Music|"));
    }

    [Test]
    public async Task WithoutOpenFolderPrintsHint()
    {
        AnalyzeCommand command = CreateCommand(new FakeAudioAnalyzer(), new AudioLibrary());

        await command.ExecuteAsync([], CancellationToken.None);

        Assert.That(_writer.ToString(), Does.Contain("No folder opened"));
    }

    [TestCase("b.wav")]
    [TestCase("B.WAV")]
    public async Task FileOptionAnalyzesOnlyThatFile(string name)
    {
        var analyzer = new FakeAudioAnalyzer();
        AnalyzeCommand command = CreateCommand(analyzer);

        await command.ExecuteAsync(["--file", name], CancellationToken.None);
        await command.Completion.WaitAsync(Timeout);

        Assert.That(analyzer.Analyzed, Is.EqualTo(new[] { "b.wav" }));
        Assert.That(_writer.ToString(), Does.Contain("(1 files)"));
    }

    [Test]
    public async Task FileOptionWithUnknownFileThrowsAndStartsNothing()
    {
        var analyzer = new FakeAudioAnalyzer();
        AnalyzeCommand command = CreateCommand(analyzer);

        var ex = await Assert.ThrowsAsync<CommandException>(
            () => command.ExecuteAsync(["--file", "missing.mp3"], CancellationToken.None));

        Assert.That(ex.Message, Does.Contain("missing.mp3"));
        Assert.That(analyzer.Analyzed, Is.Empty);
    }

    [Test]
    public async Task ReturnsImmediatelyWhileAnalysisRuns()
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        AnalyzeCommand command = CreateCommand(new FakeAudioAnalyzer { Gate = gate.Task });

        Task<CommandResult> result = command.ExecuteAsync([], CancellationToken.None);

        Assert.That(result.IsCompleted, Is.True);
        Assert.That(await result, Is.EqualTo(CommandResult.Continue));
        Assert.That(command.Completion.IsCompleted, Is.False);

        gate.SetResult();
        await command.Completion.WaitAsync(Timeout);
    }

    [Test]
    public async Task SecondStartIsRejectedWhileRunning()
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        AnalyzeCommand command = CreateCommand(new FakeAudioAnalyzer { Gate = gate.Task });

        await command.ExecuteAsync([], CancellationToken.None);
        await command.ExecuteAsync([], CancellationToken.None);

        Assert.That(_writer.ToString(), Does.Contain("An analysis is already running."));

        gate.SetResult();
        await command.Completion.WaitAsync(Timeout);
    }

    [Test]
    public async Task CancelWithoutRunningAnalysisPrintsHint()
    {
        AnalyzeCommand command = CreateCommand(new FakeAudioAnalyzer());

        await command.ExecuteAsync(["--cancel"], CancellationToken.None);

        Assert.That(_writer.ToString(), Does.Contain("No analysis is running."));
    }

    [Test]
    public async Task FailingFileIsSkippedAndAnalysisCanRestart()
    {
        var analyzer = new FakeAudioAnalyzer { FailFirstWith = new IOException("broken file") };
        AnalyzeCommand command = CreateCommand(analyzer);

        await command.ExecuteAsync([], CancellationToken.None);
        await command.Completion.WaitAsync(Timeout);
        await command.ExecuteAsync([], CancellationToken.None);
        await command.Completion.WaitAsync(Timeout);

        Assert.That(command.Completion.IsCompletedSuccessfully, Is.True);
        Assert.That(_writer.ToString(), Does.Not.Contain("already running"));
        Assert.That(analyzer.Analyzed, Is.EqualTo(new[] { "a.mp3", "b.wav", "a.mp3", "b.wav" }));
    }

    [TestCase("--file")]
    [TestCase("--foo")]
    [TestCase("--file", "a.mp3", "extra")]
    public async Task InvalidArgumentsThrow(params string[] args)
    {
        AnalyzeCommand command = CreateCommand(new FakeAudioAnalyzer());

        await Assert.ThrowsAsync<CommandException>(() => command.ExecuteAsync(args, CancellationToken.None));
    }
}
