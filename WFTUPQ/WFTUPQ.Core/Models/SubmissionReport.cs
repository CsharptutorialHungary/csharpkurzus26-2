namespace WFTUPQ.Core.Models;

public sealed record SubmissionReport(
    string ProblemTitle,
    DateTimeOffset EvaluatedAtUtc,
    int TotalPoints,
    int MaxPoints,
    IReadOnlyList<EvaluationResult> Results,
    string? BuildError = null)
{
    public double Percentage => MaxPoints == 0 ? 0 : Math.Round((double)TotalPoints / MaxPoints * 100, 2);

    public bool IsFullyAccepted => BuildError is null && Results.All(result => result.Verdict == Verdict.Accepted);
}
