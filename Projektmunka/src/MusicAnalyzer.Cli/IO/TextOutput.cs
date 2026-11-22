using MusicAnalyzer.Core.Abstractions;

namespace MusicAnalyzer.Cli.IO;

public class TextOutput(TextWriter writer, bool colorErrors = false) : IOutput
{
    public void Write(string text) => writer.Write(text);

    public void WriteLine(string text = "") => writer.WriteLine(text);

    public void WriteError(string message)
    {
        if (!colorErrors)
        {
            writer.WriteLine(message);
            return;
        }

        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        writer.WriteLine(message);
        Console.ForegroundColor = previous;
    }
}
