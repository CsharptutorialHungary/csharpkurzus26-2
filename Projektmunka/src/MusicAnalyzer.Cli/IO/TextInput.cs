using MusicAnalyzer.Core.Abstractions;

namespace MusicAnalyzer.Cli.IO;

public class TextInput(TextReader reader) : IInput
{
    public string? ReadLine() => reader.ReadLine();
}
