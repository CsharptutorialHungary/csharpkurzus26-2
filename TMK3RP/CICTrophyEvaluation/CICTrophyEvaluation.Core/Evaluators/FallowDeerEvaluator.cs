using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;
using static CICTrophyEvaluation.Core.Evaluators.TrophyEvaluationHelper;

namespace CICTrophyEvaluation.Core.Evaluators;

[SpeciesName("fallow_deer")]
[SpeciesName("fallow deer")]
[SpeciesName("fallow")]
public sealed class FallowDeerEvaluator : ITrophyEvaluator
{
    public string SpeciesName => "European Fallow Deer";

    // Placeholder CIC thresholds — update when finalizing medal cutoffs
    private MedalThresholds Thresholds { get; } = new(Bronze: 160.0, Silver: 170.0, Gold: 180.0);

    public IReadOnlyList<MetricDefinition> Metrics { get; } =
    [
        new("Left beam length", "cm", 0, 150),
        new("Right beam length", "cm", 0, 150),
        new("Left brow tine length", "cm", 0, 80),
        new("Right brow tine length", "cm", 0, 80),
        new("Left palm length", "cm", 0, 100),
        new("Right palm length", "cm", 0, 100),
        new("Left palm width", "cm", 0, 60),
        new("Right palm width", "cm", 0, 60),
        new("Left burr circumference", "cm", 0, 50),
        new("Right burr circumference", "cm", 0, 50),
        new("Left lower beam circumference", "cm", 0, 40),
        new("Right lower beam circumference", "cm", 0, 40),
        new("Left upper beam circumference", "cm", 0, 40),
        new("Right upper beam circumference", "cm", 0, 40),
        new("Dry antler weight", "kg", 0, 15),
        new("Inside spread", "cm", 0, 150),
        new("Color", "pts", 0, 2),
        new("Palm spellers", "pts", 0, 6),
        new("Shape and overall structure", "pts", 0, 2),
        new("Left irregular palm deduction", "pts", 0, 5),
        new("Right irregular palm deduction", "pts", 0, 5),
        new("Bad palm edges deduction", "pts", 0, 2),
        new("Miscellaneous irregularities deduction", "pts", 0, 6)
    ];

    public Either<TrophyRecord, Exception> Evaluate(IReadOnlyList<double> values) =>
        TrophyEvaluationHelper.BuildRecord(SpeciesName, Metrics, values, Thresholds, CalculateScore);

    private static double CalculateScore(IReadOnlyList<double> v)
    {
        double avgBeamLength = Average(v[0], v[1]);
        double beamPts = avgBeamLength * 0.5;
        double browTinePts = Average(v[2], v[3]) * 0.25;
        double palmLengthPts = Average(v[4], v[5]) * 1.0;
        double palmWidthPts = Average(v[6], v[7]) * 1.5;
        double burrPts = Average(v[8], v[9]) * 1.0;

        double lowerCircPts = (v[10] + v[11]) * 1.0;
        double cappedLeftUpper = Math.Min(v[12], v[10] * 1.3);
        double cappedRightUpper = Math.Min(v[13], v[11] * 1.3);
        double upperCircPts = (cappedLeftUpper + cappedRightUpper) * 1.0;

        double weightPts = (v[14] * 2.0) + CalculateWeightBonusPoints(v[14]);
        double subjectivePts = v[16] + v[17] + v[18];

        double spreadDeduction = CalculateSpreadDeduction(v[15], avgBeamLength);
        double totalDeductions = spreadDeduction + v[19] + v[20] + v[21] + v[22];

        return beamPts
             + browTinePts
             + palmLengthPts
             + palmWidthPts
             + burrPts
             + lowerCircPts
             + upperCircPts
             + weightPts
             + subjectivePts
             - totalDeductions;
    }
    

    private static double CalculateWeightBonusPoints(double weightKg) => weightKg switch
    {
        > 3.25 => 3.0,
        >= 3.01 => 2.0,
        >= 2.75 => 1.0,
        _ => 0.0
    };

    private static double CalculateSpreadDeduction(double spreadCm, double avgBeamLengthCm)
    {
        if (avgBeamLengthCm <= 0) return 0.0;

        double ratioPercent = (spreadCm * 100.0) / avgBeamLengthCm;

        return ratioPercent switch
        {
            >= 85.0 => 0.0,
            >= 80.0 => 1.0,
            >= 75.0 => 2.0,
            >= 70.0 => 3.0,
            >= 65.0 => 4.0,
            >= 60.0 => 5.0,
            _ => 6.0
        };
    }
}