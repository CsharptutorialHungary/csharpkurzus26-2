using WFTUPQ.Core.Models;

namespace WFTUPQ.Core.Abstractions;

public interface IProcessRunner
{
    Task<ProcessExecutionResult> RunAsync(
        string executablePath,
        IReadOnlyList<string> arguments,
        string input,
        int timeoutMs,
        string workingDirectory,
        CancellationToken cancellationToken = default);
}
