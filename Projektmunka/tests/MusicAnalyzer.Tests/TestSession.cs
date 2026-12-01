using Microsoft.Extensions.Logging.Abstractions;
using MusicAnalyzer.Cli;
using MusicAnalyzer.Cli.IO;
using MusicAnalyzer.Core.Abstractions;

namespace MusicAnalyzer.Tests;

public static class TestSession
{
    public static async Task<string> RunAsync(IFileScanner scanner, params string[] lines)
    {
        var input = new TextInput(new StringReader(string.Join(Environment.NewLine, lines)));
        var writer = new StringWriter();

        await AppComposition.BuildRepl(input, new TextOutput(writer), scanner, NullLoggerFactory.Instance).RunAsync();

        return writer.ToString();
    }
}
