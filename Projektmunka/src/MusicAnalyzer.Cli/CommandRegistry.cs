using MusicAnalyzer.Core.Abstractions;

namespace MusicAnalyzer.Cli;

public class CommandRegistry
{
    private readonly Dictionary<string, ICommand> _commands = new(StringComparer.OrdinalIgnoreCase);

    public CommandRegistry(IEnumerable<ICommand> commands)
    {
        foreach (ICommand command in commands)
        {
            Register(command);
        }
    }

    public IEnumerable<ICommand> Commands => _commands.Values.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase);

    public void Register(ICommand command)
    {
        if (!_commands.TryAdd(command.Name, command))
        {
            throw new InvalidOperationException($"Duplicate command name: '{command.Name}'.");
        }
    }

    public bool TryGet(string name, out ICommand command) => _commands.TryGetValue(name, out command!);
}
