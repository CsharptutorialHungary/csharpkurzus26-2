using MusicAnalyzer.Core.Enums;

namespace MusicAnalyzer.Core.Abstractions;

public interface ICommand
{
    string Name { get; }

    string Usage { get; }

    string Description { get; }
    
    Task<CommandResult> ExecuteAsync(IReadOnlyList<string> args, CancellationToken cancellationToken);
}
