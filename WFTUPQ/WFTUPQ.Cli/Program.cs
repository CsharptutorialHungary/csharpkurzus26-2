using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using WFTUPQ.Cli;
using WFTUPQ.Core;
using WFTUPQ.Core.Abstractions;
using WFTUPQ.Core.Models;

try
{
    var options = CommandLineOptions.Parse(args);
    if (options.ShowHelp)
    {
        Console.WriteLine(CommandLineOptions.Usage);
        return 0;
    }

    var services = new ServiceCollection();
    services.AddJudgeCore();
    using var provider = services.BuildServiceProvider();
    using var scope = provider.CreateScope();
    var judge = scope.ServiceProvider.GetRequiredService<IJudgeService>();
    var printer = new ConsoleReportPrinter();

    if (options.BatchPath is not null)
    {
        var submissions = Directory.GetDirectories(options.BatchPath)
            .OrderBy(directory => Path.GetFileName(directory), StringComparer.OrdinalIgnoreCase)
            .Select(directory =>
            {
                var projects = Directory.GetFiles(directory, "*.csproj", SearchOption.TopDirectoryOnly);
                if (projects.Length != 1)
                {
                    throw new InvalidDataException(
                        $"Submission directory '{directory}' must contain exactly one .csproj file.");
                }

                return (Name: Path.GetFileName(directory), Project: projects[0]);
            })
            .ToArray();

        if (submissions.Length == 0)
        {
            throw new InvalidDataException($"Batch directory '{options.BatchPath}' contains no submission directories.");
        }

        var reports = new List<BatchSubmissionResult>(submissions.Length);
        foreach (var submission in submissions)
        {
            var report = await judge.EvaluateAsync(options.ProblemPath!, submission.Project);
            reports.Add(new BatchSubmissionResult(submission.Name, report));
            printer.Print(submission.Name, report);
        }

        if (options.OutputPath is not null)
        {
            await WriteJsonAsync(options.OutputPath, reports);
        }

        return reports.All(submission => submission.Report.IsFullyAccepted) ? 0 : 1;
    }

    var singleReport = await judge.EvaluateAsync(options.ProblemPath!, options.TargetPath!);
    printer.Print(singleReport);
    if (options.OutputPath is not null)
    {
        await WriteJsonAsync(options.OutputPath, singleReport);
    }

    return singleReport.IsFullyAccepted ? 0 : 1;
}
catch (Exception exception) when (exception is ArgumentException
    or IOException
    or UnauthorizedAccessException
    or JsonException
    or InvalidOperationException
    or System.ComponentModel.Win32Exception)
{
    Console.Error.WriteLine($"Error: {exception.Message}");
    return 2;
}

static async Task WriteJsonAsync<T>(string outputPath, T value)
{
    var fullPath = Path.GetFullPath(outputPath);
    var directory = Path.GetDirectoryName(fullPath)
        ?? throw new InvalidOperationException($"Could not determine output directory for '{fullPath}'.");
    Directory.CreateDirectory(directory);

    var json = JsonSerializer.Serialize(value, new JsonSerializerOptions
    {
        WriteIndented = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    });
    await File.WriteAllTextAsync(fullPath, json);
}

internal sealed record BatchSubmissionResult(string SubmissionName, SubmissionReport Report);
