namespace WFTUPQ.Core.Models;

public sealed record ProcessExecutionResult(
    int ExitCode,
    string StandardOutput,
    string StandardError,
    long ElapsedMs,
    bool TimedOut);
