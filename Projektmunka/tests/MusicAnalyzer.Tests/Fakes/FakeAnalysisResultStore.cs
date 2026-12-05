// AI-generated: this file was generated with Claude Code (Anthropic).

using System.Collections.Concurrent;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Tests.Fakes;

public class FakeAnalysisResultStore : IAnalysisResultStore
{
    /// <summary>Saved results, keyed by "folder|file name".</summary>
    public ConcurrentDictionary<string, AnalysisResult> Saved { get; } = new();

    public string Save(string folder, string fileName, AnalysisResult result)
    {
        Saved[$"{folder}|{fileName}"] = result;
        return Path.Combine(folder, "fake.json");
    }
}
