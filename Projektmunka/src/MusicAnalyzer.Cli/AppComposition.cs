using Microsoft.Extensions.Logging;
using MusicAnalyzer.Cli.Commands;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Services;

namespace MusicAnalyzer.Cli;

public static class AppComposition
{
    public static Repl BuildRepl(IInput input, IOutput output, IFileScanner scanner, ILoggerFactory loggerFactory)
    {
        var library = new AudioLibrary();

        var registry = new CommandRegistry(
        [
            new OpenCommand(scanner, library, output, loggerFactory.CreateLogger<OpenCommand>()),
            new ListCommand(library, output),
            new AnalyzeCommand(library, new AudioAnalyzer(), new JsonAnalysisResultStore(), output, loggerFactory.CreateLogger<AnalyzeCommand>()),
            new ExitCommand(output),
        ]);
        registry.Register(new HelpCommand(registry, output));

        return new Repl(input, output, registry, loggerFactory.CreateLogger<Repl>());
    }
}
