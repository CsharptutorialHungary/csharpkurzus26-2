using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;
using static CICTrophyEvaluation.Core.Evaluators.TrophyEvaluationHelper;

namespace CICTrophyEvaluation.Core.Evaluators;

[SpeciesName("wild_boar")]
[SpeciesName("wild boar")]
[SpeciesName("boar")]
public sealed class WildBoarEvaluator : ITrophyEvaluator
{
    public string SpeciesName => "Wild Boar";

    private MedalThresholds Thresholds { get; } = new(Bronze: 110.0, Silver: 115.0, Gold: 120.0);

    public IReadOnlyList<MetricDefinition> Metrics { get; } =
    [
        new("Left large tusk length", "cm", 0, 40),
        new("Right large tusk length", "cm", 0, 40),
        new("Left large tusk width", "mm", 0, 50),
        new("Right large tusk width", "mm", 0, 50),
        new("Left small tusk circumference", "cm", 0, 20),
        new("Right small tusk circumference", "cm", 0, 20),
        new("Large tusks quality", "pts", 0, 2),
        new("Small tusks quality", "pts", 0, 3),
        new("Deductions", "pts", 0, 10)
    ];

    public Either<TrophyRecord, Exception> Evaluate(IReadOnlyList<double> values) =>
        BuildRecord(SpeciesName, Metrics, values, Thresholds, CalculateScore);

    private static double CalculateScore(IReadOnlyList<double> v)
    {
        double largeTuskLengthPts = Average(v[0], v[1]) * 1.0;
        double largeTuskWidthPts = Average(v[2], v[3]) * 3.0;
        double smallTuskCircPts = (v[4] + v[5]) * 1.0;

        double subjectivePts = v[6] + v[7];
        double deductions = v[8];

        return largeTuskLengthPts
               + largeTuskWidthPts
               + smallTuskCircPts
               + subjectivePts
               - deductions;
    }
}