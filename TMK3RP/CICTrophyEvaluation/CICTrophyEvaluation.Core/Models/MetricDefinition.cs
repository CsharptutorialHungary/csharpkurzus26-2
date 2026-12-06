namespace CICTrophyEvaluation.Core.Models;

public sealed record class MetricDefinition(
    string Name,
    string Unit,
    double Min = 0,
    double Max = 1000);