namespace CICTrophyEvaluation.Core.Models;

public sealed record class TrophyRecord(
    string Species,
    double Score,
    MedalTier Medal,
    DateTime EvaluatedAt,
    IReadOnlyDictionary<string, double> Measurements) : IComparable<TrophyRecord>
{
    public int CompareTo(TrophyRecord? other)
    {
        if (other is null) return 1;
        return Score.CompareTo(other.Score);
    }
}