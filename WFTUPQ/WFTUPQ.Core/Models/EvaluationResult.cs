namespace WFTUPQ.Core.Models;

public sealed record EvaluationResult(
    int TestCaseId,
    Verdict Verdict,
    long ElapsedMs,
    int EarnedPoints,
    int MaxPoints,
    string? Details = null);
