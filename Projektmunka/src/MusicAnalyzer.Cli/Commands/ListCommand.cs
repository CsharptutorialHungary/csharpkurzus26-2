using System.Globalization;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Enums;
using MusicAnalyzer.Core.Exceptions;
using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services;

namespace MusicAnalyzer.Cli.Commands;

public class ListCommand(AudioLibrary library, IOutput output) : ICommand
{
    public string Name => "list";
    public string Usage => "list [--ext mp3] [--min-size N[KB|MB]] [--sort name|size|date]";
    public string Description => "List the audio files of the opened folder.";

    public Task<CommandResult> ExecuteAsync(IReadOnlyList<string> args, CancellationToken cancellationToken)
    {
        ListOptions options = ParseOptions(args);

        if (!library.IsOpen)
        {
            output.WriteLine("No folder opened. Use 'open <folder>' first.");
            return Task.FromResult(CommandResult.Continue);
        }

        IReadOnlyList<AudioFile> files = library.Query(options);
        Dictionary<string, AnalysisResult> results =
            JsonAnalysisResultStore.Load(JsonAnalysisResultStore.PathFor(library.Folder!));

        foreach (AudioFile file in files)
        {
            double megabytes = file.SizeBytes / 1024.0 / 1024.0;
            string analysis = results.TryGetValue(file.Name, out AnalysisResult? result)
                ? string.Create(CultureInfo.InvariantCulture, $"{result.Bpm,6:F1} BPM  {result.Key ?? "-",-3}")
                : "";
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"  {file.Name,-50} {megabytes,8:F2} MB  {file.Modified:yyyy-MM-dd HH:mm}  {analysis}"));
        }

        output.WriteLine($"{files.Count} file(s).");
        return Task.FromResult(CommandResult.Continue);
    }

    public static ListOptions ParseOptions(IReadOnlyList<string> args)
    {
        var options = new ListOptions();

        for (int i = 0; i < args.Count; i++)
        {
            string option = args[i].ToLowerInvariant();
            if (option is not ("--ext" or "--min-size" or "--sort"))
            {
                throw new CommandException($"Unknown option '{args[i]}'. Usage: list [--ext mp3] [--min-size N] [--sort name|size|date]");
            }

            if (i + 1 >= args.Count)
            {
                throw new CommandException($"Missing value after '{args[i]}'.");
            }

            string value = args[++i];

            options = option switch
            {
                "--ext" => options with
                {
                    Extension = value.StartsWith('.')
                        ? value.ToLowerInvariant()
                        : "." + value.ToLowerInvariant()
                },

                "--min-size" => options with
                {
                    MinSizeBytes = ParseSize(value)
                },

                _ => options with
                {
                    Sort = ParseSort(value)
                },
            };
        }

        return options;
    }

    public static long ParseSize(string text)
    {
        string upper = text.Trim().ToUpperInvariant();
        long multiplier = 1;

        if (upper.EndsWith("MB"))
        {
            multiplier = 1024 * 1024;
            upper = upper[..^2];
        }
        else if (upper.EndsWith("KB"))
        {
            multiplier = 1024;
            upper = upper[..^2];
        }

        if (!decimal.TryParse(upper, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal number)
            || number > long.MaxValue / multiplier)
        {
            throw new CommandException($"Invalid size '{text}'. Examples: 1500, 500KB, 5MB.");
        }

        return (long)(number * multiplier);
    }

    private static SortField ParseSort(string text) => text.ToLowerInvariant() switch
    {
        "name" => SortField.Name,
        "size" => SortField.Size,
        "date" => SortField.Date,
        _ => throw new CommandException($"Invalid sort key '{text}'. Use name, size or date."),
    };
}
