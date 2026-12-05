namespace WFTUPQ.Core.Models;

public sealed record TestCase(
    int Id,
    string Input,
    string ExpectedOutput,
    int Points = 1);
