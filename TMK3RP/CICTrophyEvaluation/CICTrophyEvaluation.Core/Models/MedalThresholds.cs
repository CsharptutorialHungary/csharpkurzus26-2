namespace CICTrophyEvaluation.Core.Models;

public sealed record class MedalThresholds(
    double Bronze,
    double Silver,
    double Gold)
{
    public MedalTier DetermineTier(double score) => score switch
    {
        _ when score >= Gold => MedalTier.Gold,
        _ when score >= Silver => MedalTier.Silver,
        _ when score >= Bronze => MedalTier.Bronze,
        _ => MedalTier.None
    };
}