using Microsoft.Extensions.Logging.Abstractions;
using MusicAnalyzer.Cli;
using MusicAnalyzer.Cli.Commands;
using MusicAnalyzer.Cli.IO;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Enums;

namespace MusicAnalyzer.Tests;

[TestFixture]
public class ReplCancellationTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Test]
    public async Task CancelStopsRunningCommandAndLoopContinues()
    {
        var blocking = new BlockingCommand();
        var writer = new StringWriter();
        Repl repl = CreateRepl(writer, blocking, "block", "exit");

        Task run = repl.RunAsync();
        await blocking.Started.WaitAsync(Timeout);

        Assert.That(repl.CancelCurrentCommand(), Is.True);
        await run.WaitAsync(Timeout);

        string output = writer.ToString();
        Assert.That(output, Does.Contain("Command cancelled."));
        Assert.That(output, Does.Contain("Bye!"));
    }

    [Test]
    public void CancelWithoutRunningCommandReturnsFalse()
    {
        Repl repl = CreateRepl(new StringWriter(), new BlockingCommand());

        Assert.That(repl.CancelCurrentCommand(), Is.False);
    }

    [Test]
    public async Task AsyncCommandResultIsAwaited()
    {
        var writer = new StringWriter();
        Repl repl = CreateRepl(writer, new DelayedExitCommand(), "later", "help");

        await repl.RunAsync().WaitAsync(Timeout);

        Assert.That(writer.ToString(), Does.Not.Contain("Commands:"));
    }

    private static Repl CreateRepl(StringWriter writer, ICommand command, params string[] lines)
    {
        var output = new TextOutput(writer);
        var registry = new CommandRegistry([command, new ExitCommand(output)]);
        registry.Register(new HelpCommand(registry, output));
        var input = new TextInput(new StringReader(string.Join(Environment.NewLine, lines)));
        return new Repl(input, output, registry, NullLogger<Repl>.Instance);
    }

    private sealed class BlockingCommand : ICommand
    {
        private readonly TaskCompletionSource _started = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Started => _started.Task;
        public string Name => "block";
        public string Usage => "block";
        public string Description => "Waits until cancelled.";

        public async Task<CommandResult> ExecuteAsync(IReadOnlyList<string> args, CancellationToken cancellationToken)
        {
            _started.SetResult();
            await Task.Delay(System.Threading.Timeout.Infinite, cancellationToken);
            return CommandResult.Continue;
        }
    }

    private sealed class DelayedExitCommand : ICommand
    {
        public string Name => "later";
        public string Usage => "later";
        public string Description => "Exits after a short delay.";

        public async Task<CommandResult> ExecuteAsync(IReadOnlyList<string> args, CancellationToken cancellationToken)
        {
            await Task.Delay(10, cancellationToken);
            return CommandResult.Exit;
        }
    }
}
