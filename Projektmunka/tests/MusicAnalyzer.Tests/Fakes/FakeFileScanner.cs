// AI-generated: this file was generated with Claude Code (Anthropic).

using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Tests.Fakes;

public class FakeFileScanner : IFileScanner
{
    private readonly Dictionary<string, List<AudioFile>> _folders = new(StringComparer.OrdinalIgnoreCase);

    public FakeFileScanner WithFolder(string folder, params AudioFile[] files)
    {
        _folders[folder] = [.. files];
        return this;
    }

    public IReadOnlyList<AudioFile> Scan(string folder) =>
        _folders.TryGetValue(folder, out List<AudioFile>? files)
            ? files
            : throw new DirectoryNotFoundException($"Folder not found: {folder}");
}
