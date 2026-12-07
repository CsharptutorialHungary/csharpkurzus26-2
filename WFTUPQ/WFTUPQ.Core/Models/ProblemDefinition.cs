namespace WFTUPQ.Core.Models;

public sealed record ProblemDefinition(
    string Title,
    int TimeLimitMs,
    IReadOnlyList<TestCase> TestCases);
