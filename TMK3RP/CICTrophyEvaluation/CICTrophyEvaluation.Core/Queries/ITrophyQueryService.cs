using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Core.Queries;

public interface ITrophyQueryService
{
    IReadOnlyList<TrophyRecord> Query(IEnumerable<TrophyRecord> records, TrophyQueryOptions? options = null);
    IReadOnlyDictionary<string, int> CountBySpecies(IEnumerable<TrophyRecord> records);
    TrophyRecord? GetHighestScoring(IEnumerable<TrophyRecord> records, string? species = null);
}