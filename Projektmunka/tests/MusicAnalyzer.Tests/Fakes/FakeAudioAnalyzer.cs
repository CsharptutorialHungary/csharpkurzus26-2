// AI-generated: this file was generated with Claude Code (Anthropic).

using System.Collections.Concurrent;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Tests.Fakes;

public class FakeAudioAnalyzer : IAudioAnalyzer
{
    private int _calls;

    /// <summary>Names of the files passed to the analyzer, in call order.</summary>
    public ConcurrentQueue<string> Analyzed { get; } = new();

    /// <summary>When set, every call waits for this task (or for cancellation) before returning.</summary>
    public Task? Gate { get; init; }

    /// <summary>When set, the first call throws this exception.</summary>
    public Exception? FailFirstWith { get; init; }

    /// <summary>When set, the analysis of this file never finishes (only cancellation stops it).</summary>
    public string? HangOn { get; init; }

    private readonly TaskCompletionSource _hanging = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Completes when the analyzer starts hanging on <see cref="HangOn"/>.</summary>
    public Task Hanging => _hanging.Task;

    public async Task<AnalysisResult> AnalyzeAsync(AudioFile file, CancellationToken cancellationToken)
    {
        Analyzed.Enqueue(file.Name);

        if (file.Name == HangOn)
        {
            _hanging.TrySetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }

        if (Interlocked.Increment(ref _calls) == 1 && FailFirstWith is not null)
        {
            throw FailFirstWith;
        }

        if (Gate is not null)
        {
            await Gate.WaitAsync(cancellationToken);
        }

        return new AnalysisResult(Bpm: 128, Key: "8A");
    }
}
