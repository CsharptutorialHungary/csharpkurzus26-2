using Microsoft.Extensions.Logging;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Cli.Infrastructure;

public class FileSystemScanner(ILogger<FileSystemScanner> logger) : IFileScanner
{
    public static readonly HashSet<string> AudioExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp3", ".wav", ".flac", ".m4a", ".aac", ".ogg", ".aiff",
    };

    public IReadOnlyList<AudioFile> Scan(string folder)
    {
        if (!Directory.Exists(folder))
        {
            throw new DirectoryNotFoundException($"Folder not found: {folder}");
        }

        var result = new List<AudioFile>();

        foreach (string path in Directory.EnumerateFiles(folder))
        {
            string extension = Path.GetExtension(path);
            if (!AudioExtensions.Contains(extension))
            {
                logger.LogDebug("Skipping non-audio file {Path}", path);
                continue;
            }

            try
            {
                var info = new FileInfo(path);
                result.Add(new AudioFile(info.Name, extension.ToLowerInvariant(), info.Length, info.LastWriteTime, info.FullName));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                logger.LogWarning(ex, "Cannot read file {Path}, skipped", path);
            }
        }

        return result;
    }
}
