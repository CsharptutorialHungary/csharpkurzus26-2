// AI-generated: this file was generated with Claude Code (Anthropic).

using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Core.Abstractions;

public interface IAudioAnalyzer
{
    Task<AnalysisResult> AnalyzeAsync(AudioFile file, CancellationToken cancellationToken);
}
