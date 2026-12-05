using Microsoft.Extensions.Logging;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Enums;
using MusicAnalyzer.Core.Exceptions;
using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services;

namespace MusicAnalyzer.Cli.Commands;

public class AnalyzeCommand(
    AudioLibrary library,
    IAudioAnalyzer analyzer,
    IAnalysisResultStore store,
    IOutput output,
    ILogger<AnalyzeCommand> logger) : ICommand
{
    private Task _running = Task.CompletedTask;
    private CancellationTokenSource? _cts;

    public string Name => "analyze";
    public string Usage => "analyze [--file name] [--cancel]";
    public string Description => "Analyze the bpm and key of the audio files in the background.";
    public Task Completion => _running;

    public Task<CommandResult> ExecuteAsync(IReadOnlyList<string> args, CancellationToken cancellationToken)
    {
        string? fileName = null;

        if (args is ["--cancel"])
        {
            if (_running.IsCompleted)
            {
                output.WriteLine("No analysis is running.");
            }
            else
            {
                _cts?.Cancel();
                output.WriteLine("Cancelling analysis...");
            }

            return Task.FromResult(CommandResult.Continue);
        }

        if (args.Count == 2 && args[0].Equals("--file", StringComparison.OrdinalIgnoreCase))
        {
            fileName = args[1];
        }
        else if (args.Count > 0)
        {
            throw new CommandException($"Usage: {Usage}");
        }

        if (!library.IsOpen)
        {
            output.WriteLine("No folder opened. Use 'open <folder>' first.");
        }
        else if (!_running.IsCompleted)
        {
            output.WriteLine("An analysis is already running. Use 'analyze --cancel' to stop it.");
        }
        else
        {
            List<AudioFile> files = SelectFiles(fileName);
            string folder = library.Folder!;

            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;

            _running = Task.Run(() => AnalyzeAllAsync(folder, files, token));
            output.WriteLine($"Analysis started in the background ({files.Count} files). Results are saved to {JsonAnalysisResultStore.PathFor(folder)}");
        }
        
        return Task.FromResult(CommandResult.Continue);
    }

    private List<AudioFile> SelectFiles(string? fileName)
    {
        if (fileName is null)
        {
            return library.Files.ToList();
        }

        List<AudioFile> matches = library.Files
            .Where(f => f.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return matches.Count > 0
            ? matches
            : throw new CommandException($"No audio file named '{fileName}' in the opened folder.");
    }

    private async Task AnalyzeAllAsync(string folder, List<AudioFile> files, CancellationToken cancellationToken)
    {
        int saved = 0;

        try
        {
            int failed = 0;

            foreach (AudioFile file in files)
            {
                cancellationToken.ThrowIfCancellationRequested();

                AnalysisResult result;
                try
                {
                    result = await analyzer.AnalyzeAsync(file, cancellationToken);
                    logger.LogInformation("Analyzed {File}: bpm {Bpm}, key {Key}", file.Name, result.Bpm, result.Key);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    failed++;
                    logger.LogWarning(ex, "Cannot analyze {File}, skipped", file.Name);
                    continue;
                }
                
                try
                {
                    store.Save(folder, file.Name, result);
                    saved++;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    failed++;
                    logger.LogError(ex, "Cannot save the result of {File}", file.Name);
                }
            }

            logger.LogInformation("Analysis finished: {Count} files, {Saved} saved, {Failed} failed", files.Count, saved, failed);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogInformation("Analysis cancelled, {Saved} results saved.", saved);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Analysis failed.");
        }
    }
}
