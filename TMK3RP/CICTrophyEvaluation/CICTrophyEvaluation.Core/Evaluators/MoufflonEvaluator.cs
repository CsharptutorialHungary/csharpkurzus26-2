using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;
using static CICTrophyEvaluation.Core.Evaluators.TrophyEvaluationHelper;

namespace CICTrophyEvaluation.Core.Evaluators;

[SpeciesName("moufflon")]
public sealed class MoufflonEvaluator : ITrophyEvaluator
{
    public string SpeciesName => "Moufflon";

    private MedalThresholds Thresholds { get; } = new(Bronze: 185.0, Silver: 195.0, Gold: 205.0);

    public IReadOnlyList<MetricDefinition> Metrics { get; } =
    [
        new("Left horn length", "cm", 0, 130),
        new("Right horn length", "cm", 0, 130),
        new("Left horn circumference I", "cm", 0, 40),
        new("Right horn circumference I", "cm", 0, 40),
        new("Left horn circumference II", "cm", 0, 40),
        new("Right horn circumference II", "cm", 0, 40),
        new("Left horn circumference III", "cm", 0, 40),
        new("Right horn circumference III", "cm", 0, 40),
        new("Horn spread", "cm", 0, 100),
        new("Color", "pts", 0, 3),
        new("Ridging", "pts", 0, 3),
        new("Rotation", "pts", 0, 5),
        new("Deductions", "pts", 0, 5)
    ];

    public Either<TrophyRecord, Exception> Evaluate(IReadOnlyList<double> values) =>
        BuildRecord(SpeciesName, Metrics, values, Thresholds, CalculateScore);

    private static double CalculateScore(IReadOnlyList<double> v)
    {
        double hornLengthPts = Average(v[0], v[1]) * 1.0;
        double circ1Pts = Average(v[2], v[3]) * 1.0;
        double circ2Pts = Average(v[4], v[5]) * 1.0;
        double circ3Pts = Average(v[6], v[7]) * 1.0;
        double spreadPts = v[8] * 1.0;

        double subjectivePts = v[9] + v[10] + v[11];
        double deductions = v[12];

        return hornLengthPts
               + circ1Pts
               + circ2Pts
               + circ3Pts
               + spreadPts
               + subjectivePts
               - deductions;
    }
}