using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Core.Queries;

public enum TrophySortBy
{
    ScoreDesc,
    ScoreAsc,
    DateDesc,
    DateAsc,
    SpeciesAsc
}

public sealed record class TrophyQueryOptions(
    string? Species = null,
    MedalTier? Medal = null,
    double? MinScore = null,
    TrophySortBy SortBy = TrophySortBy.ScoreDesc);