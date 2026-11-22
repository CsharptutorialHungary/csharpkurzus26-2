using MusicAnalyzer.Core.Abstractions;

namespace MusicAnalyzer.Cli.Commands;

public class HelpCommand(CommandRegistry registry, IOutput output) : ICommand
{
    public string Name => "help";
    public string Usage => "help";
    public string Description => "Show the available commands.";

    public CommandResult Execute(IReadOnlyList<string> args)
    {
        List<ICommand> commands = registry.Commands.ToList();
        int width = commands.Max(c => c.Usage.Length);

        output.WriteLine("Commands:");
        foreach (ICommand command in commands)
        {
            output.WriteLine($"  {command.Usage.PadRight(width)}  {command.Description}");
        }

        return CommandResult.Continue;
    }
}
