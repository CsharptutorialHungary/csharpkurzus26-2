namespace MusicAnalyzer.Core.Abstractions;

public interface IOutput
{
    void Write(string text);

    void WriteLine(string text = "");

    void WriteError(string message);
}
