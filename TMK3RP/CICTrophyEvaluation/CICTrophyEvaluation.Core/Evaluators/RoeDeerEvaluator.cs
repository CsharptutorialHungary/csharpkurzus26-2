using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;
using static CICTrophyEvaluation.Core.Evaluators.TrophyEvaluationHelper;
namespace CICTrophyEvaluation.Core.Evaluators;

[SpeciesName("roe_deer")]
[SpeciesName("roe deer")]
[SpeciesName("roe")]
public sealed class RoeDeerEvaluator : ITrophyEvaluator
{
    public string SpeciesName => "Roe Deer";

    private MedalThresholds Thresholds { get; } = new(Bronze: 105.0, Silver: 115.0, Gold: 130.0);

    public IReadOnlyList<MetricDefinition> Metrics { get; } =
    [
        new("Left beam length", "cm", 0, 60),
        new("Right beam length", "cm", 0, 60),
        new("Inside spread", "cm", 0, 50),
        new("Dry antler weight", "g", 0, 1500),
        new("Antler volume", "cm³", 0, 500),
        new("Color", "pts", 0, 4),
        new("Pearling", "pts", 0, 4),
        new("Burrs", "pts", 0, 4),
        new("Tine tips", "pts", 0, 2),
        new("Shape and form", "pts", 0, 3),
        new("Tines", "pts", 0, 2),
        new("Deductions", "pts", 0, 5)
    ];

    public Either<TrophyRecord, Exception> Evaluate(IReadOnlyList<double> values) =>
        BuildRecord(SpeciesName, Metrics, values, Thresholds, CalculateScore);

    private static double CalculateScore(IReadOnlyList<double> v)
    {
        double avgBeamLength = Average(v[0], v[1]);
        double beamPts = avgBeamLength * 0.5;
        double spreadPts = CalculateSpreadPoints(v[2], avgBeamLength);
        double weightPts = v[3] * 0.1;
        double volumePts = v[4] * 0.3;

        double subjectivePts = v[5] + v[6] + v[7] + v[8] + v[9] + v[10];
        double deductions = v[11];

        return beamPts
             + spreadPts
             + weightPts
             + volumePts
             + subjectivePts
             - deductions;
    }

    private static double CalculateSpreadPoints(double spreadCm, double avgBeamLengthCm)
    {
        if (avgBeamLengthCm <= 0) return 0.0;

        double ratioPercent = (spreadCm * 100.0) / avgBeamLengthCm;

        return ratioPercent switch
        {
            > 75.0 => 0.0,
            >= 45.0 => 4.0,
            >= 40.0 => 3.0,
            >= 35.0 => 2.0,
            >= 30.0 => 1.0,
            _ => 0.0
        };
    }
}