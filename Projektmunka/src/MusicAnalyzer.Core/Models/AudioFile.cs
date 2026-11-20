namespace MusicAnalyzer.Core.Models;

public record AudioFile(string Name, string Extension, long SizeBytes, DateTime Modified, string Path);
