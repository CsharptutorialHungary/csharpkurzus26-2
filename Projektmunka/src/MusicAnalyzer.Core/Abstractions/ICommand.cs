namespace MusicAnalyzer.Core.Abstractions;

public interface ICommand
{
    string Name { get; }

    string Usage { get; }

    string Description { get; }

    CommandResult Execute(IReadOnlyList<string> args);
}
