using MusicAnalyzer.Core.Abstractions;

namespace MusicAnalyzer.Cli.Commands;

public class ExitCommand(IOutput output) : ICommand
{
    public string Name => "exit";
    public string Usage => "exit";
    public string Description => "Quit the program.";

    public CommandResult Execute(IReadOnlyList<string> args)
    {
        output.WriteLine("Bye!");
        return CommandResult.Exit;
    }
}
