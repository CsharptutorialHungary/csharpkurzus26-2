using System.Text;
using Microsoft.Extensions.Logging;
using MusicAnalyzer.Cli;
using MusicAnalyzer.Cli.Infrastructure;
using MusicAnalyzer.Cli.IO;
using MusicAnalyzer.Cli.Logging;
using MusicAnalyzer.Core.Abstractions;

Console.OutputEncoding = Encoding.UTF8;

string environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";
bool isDevelopment = environment.Equals("Development", StringComparison.OrdinalIgnoreCase);
string logPath = Path.Combine(AppContext.BaseDirectory, "logs", $"musicanalyzer-{DateTime.Now:yyyyMMdd}.log");

using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
{
    builder.SetMinimumLevel(isDevelopment ? LogLevel.Debug : LogLevel.Information);

    try
    {
        builder.AddProvider(new FileLoggerProvider(logPath));
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        Console.Error.WriteLine($"Warning: cannot open log file '{logPath}': {ex.Message}");
    }

    if (isDevelopment)
    {
        builder.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace)
               .AddSimpleConsole(options =>
               {
                   options.SingleLine = true;
                   options.TimestampFormat = "HH:mm:ss ";
               });
    }
});

IInput input = new TextInput(Console.In);
IOutput output = new TextOutput(Console.Out, colorErrors: true);
IFileScanner scanner = new FileSystemScanner(loggerFactory.CreateLogger<FileSystemScanner>());
Repl repl = AppComposition.BuildRepl(input, output, scanner, loggerFactory);

var logger = loggerFactory.CreateLogger("MusicAnalyzer");
logger.LogInformation("Session started ({Environment}), log file: {LogPath}", environment, logPath);

Console.CancelKeyPress += (_, e) => e.Cancel = repl.CancelCurrentCommand();

output.WriteLine("MusicAnalyzer - DJ music library tool. Type 'help' for the commands.");
await repl.RunAsync();

logger.LogInformation("Session ended");
