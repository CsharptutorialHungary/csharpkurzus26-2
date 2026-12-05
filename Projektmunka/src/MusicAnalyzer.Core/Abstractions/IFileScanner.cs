using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Core.Abstractions;

public interface IFileScanner
{
    IReadOnlyList<AudioFile> Scan(string folder);
}
