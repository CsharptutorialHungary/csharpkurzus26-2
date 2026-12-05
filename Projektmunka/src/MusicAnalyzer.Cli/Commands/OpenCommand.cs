using Microsoft.Extensions.Logging;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Enums;
using MusicAnalyzer.Core.Exceptions;
using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services;

namespace MusicAnalyzer.Cli.Commands;

public class OpenCommand(IFileScanner scanner, AudioLibrary library, IOutput output, ILogger<OpenCommand> logger) : ICommand
{
    public string Name => "open";
    public string Usage => "open <folder>";
    public string Description => "Open a folder and list its audio files into memory.";

    public Task<CommandResult> ExecuteAsync(IReadOnlyList<string> args, CancellationToken cancellationToken)
    {
        if (args.Count != 1 || string.IsNullOrWhiteSpace(args[0]))
        {
            throw new CommandException(
                $"Usage: {Usage}   (use quotes if the path has spaces)"
                );
        }

        string folder = args[0];
        IReadOnlyList<AudioFile> files = scanner.Scan(folder);
        library.Replace(folder, files);

        logger.LogInformation("Opened {Folder}: {Count} audio files", folder, files.Count);
        output.WriteLine($"Opened {folder}: {files.Count} audio files.");
        return Task.FromResult(CommandResult.Continue);
    }
}
