using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Enums;

namespace MusicAnalyzer.Cli.Commands;

public class HelpCommand(CommandRegistry registry, IOutput output) : ICommand
{
    public string Name => "help";
    public string Usage => "help";
    public string Description => "Show the available commands.";

    public Task<CommandResult> ExecuteAsync(IReadOnlyList<string> args, CancellationToken cancellationToken)
    {
        List<ICommand> commands = registry.Commands.ToList();
        int width = commands.Max(c => c.Usage.Length);

        output.WriteLine("Commands:");
        foreach (ICommand command in commands)
        {
            output.WriteLine($"  {command.Usage.PadRight(width)}  {command.Description}");
        }
        
        return Task.FromResult(CommandResult.Continue);
    }
}
