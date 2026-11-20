using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Core.Services;

public class AudioLibrary
{
    private readonly List<AudioFile> _files = [];

    public string? Folder { get; private set; }

    public IReadOnlyList<AudioFile> Files => _files;

    public bool IsOpen => Folder is not null;

    public void Replace(string folder, IEnumerable<AudioFile> files)
    {
        Folder = folder;
        _files.Clear();
        _files.AddRange(files);
    }

    public IReadOnlyList<AudioFile> Query(ListOptions options)
    {
        IEnumerable<AudioFile> query = _files;

        if (options.Extension is not null)
        {
            query = query.Where(f => string.Equals(f.Extension, options.Extension, StringComparison.OrdinalIgnoreCase));
        }

        if (options.MinSizeBytes is long minSize)
        {
            query = query.Where(f => f.SizeBytes >= minSize);
        }

        query = options.Sort switch
        {
            SortField.Size => query.OrderByDescending(f => f.SizeBytes),
            SortField.Date => query.OrderByDescending(f => f.Modified),
            _ => query.OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase),
        };

        return query.ToList();
    }
}
