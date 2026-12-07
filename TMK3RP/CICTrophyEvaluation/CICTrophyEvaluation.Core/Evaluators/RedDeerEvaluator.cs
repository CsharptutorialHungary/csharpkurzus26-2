using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;
using static CICTrophyEvaluation.Core.Evaluators.TrophyEvaluationHelper;

namespace CICTrophyEvaluation.Core.Evaluators;

[SpeciesName("red_deer")]
[SpeciesName("red deer")]
[SpeciesName("red")]
public sealed class RedDeerEvaluator : ITrophyEvaluator
{
    public string SpeciesName => "Red Deer";

    // Placeholder CIC thresholds — update when finalizing medal cutoffs
    private MedalThresholds Thresholds { get; } = new(Bronze: 170.0, Silver: 190.0, Gold: 210.0);

    public IReadOnlyList<MetricDefinition> Metrics { get; } =
    [
        new("Left beam length", "cm", 0, 200),
        new("Right beam length", "cm", 0, 200),
        new("Left brow tine length", "cm", 0, 100),
        new("Right brow tine length", "cm", 0, 100),
        new("Left bay tine length", "cm", 0, 100),
        new("Right bay tine length", "cm", 0, 100),
        new("Left middle tine length", "cm", 0, 100),
        new("Right middle tine length", "cm", 0, 100),
        new("Left burr circumference", "cm", 0, 60),
        new("Right burr circumference", "cm", 0, 60),
        new("Left lower beam circumference", "cm", 0, 50),
        new("Right lower beam circumference", "cm", 0, 50),
        new("Left upper beam circumference", "cm", 0, 50),
        new("Right upper beam circumference", "cm", 0, 50),
        new("Left number of tines", "pcs", 0, 30),
        new("Right number of tines", "pcs", 0, 30),
        new("Net dry antler weight", "kg", 0, 25),
        new("Inside spread", "cm", 0, 200),
        new("Color", "pts", 0, 2),
        new("Pearling", "pts", 0, 2),
        new("Tips of tines", "pts", 0, 2),
        new("Crown", "pts", 0, 10),
        new("Asymmetry / irregularity deductions", "pts", 0, 3)
    ];
    
    public Either<TrophyRecord, Exception> Evaluate(IReadOnlyList<double> values) =>
        TrophyEvaluationHelper.BuildRecord(SpeciesName, Metrics, values, Thresholds, CalculateScore);

    private double CalculateScore(IReadOnlyList<double> v)
    {
        double avgBeamLength = Average(v[0], v[1]);
        double beamPts = avgBeamLength * 0.5;

        double browTinePts = CalculateBrowTinePoints(v[2]) + CalculateBrowTinePoints(v[3]);
        double bayTinePts = Average(v[4], v[5]) * 0.25;
        double middleTinePts = Average(v[6], v[7]) * 0.25;
        double burrPts = Average(v[8], v[9]) * 1.0;

        double lowerCircPts = (v[10] + v[11]) * 1.0;
        double upperCircPts = (v[12] + v[13]) * 1.0;
        double tineCountPts = (v[14] + v[15]) * 1.0;

        double weightPts = v[16] * 2.0;
        double spreadPts = CalculateSpreadPoints(v[17], avgBeamLength);

        double beautyPts = v[18] + v[19] + v[20] + v[21];
        double deductions = v[22];

        return beamPts
             + browTinePts
             + bayTinePts
             + middleTinePts
             + burrPts
             + lowerCircPts
             + upperCircPts
             + tineCountPts
             + weightPts
             + spreadPts
             + beautyPts
             - deductions;
    }
    

    private static double CalculateBrowTinePoints(double lengthCm) => lengthCm switch
    {
        > 15.0 => 2.0,
        >= 10.1 => 0.5,
        _ => 0.0
    };

    private static double CalculateSpreadPoints(double spreadCm, double avgBeamLengthCm)
    {
        if (avgBeamLengthCm <= 0) return 0.0;

        double ratioPercent = (spreadCm * 100.0) / avgBeamLengthCm;

        return ratioPercent switch
        {
            > 79.9 => 3.0,
            >= 70.0 => 2.0,
            >= 60.0 => 1.0,
            _ => 0.0
        };
    }
}