namespace MusicAnalyzer.Core.Models;

public enum SortField
{
    Name,
    Size,
    Date
}

public record ListOptions(string? Extension = null, long? MinSizeBytes = null, SortField Sort = SortField.Name);
