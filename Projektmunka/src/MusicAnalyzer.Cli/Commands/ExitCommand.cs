using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Enums;

namespace MusicAnalyzer.Cli.Commands;

public class ExitCommand(IOutput output) : ICommand
{
    public string Name => "exit";
    public string Usage => "exit";
    public string Description => "Quit the program.";

    public Task<CommandResult> ExecuteAsync(IReadOnlyList<string> args, CancellationToken cancellationToken)
    {
        output.WriteLine("Bye!");
        return Task.FromResult(CommandResult.Exit);
    }
}
