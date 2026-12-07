using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Core.Queries;

public sealed class TrophyQueryService : ITrophyQueryService
{
    public IReadOnlyList<TrophyRecord> Query(IEnumerable<TrophyRecord> records, TrophyQueryOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(records);
        options ??= new TrophyQueryOptions();

        IEnumerable<TrophyRecord> query = records;

        if (!string.IsNullOrWhiteSpace(options.Species))
        {
            string term = options.Species.Trim();
            query = query.Where(r => r.Species.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (options.Medal.HasValue)
        {
            query = query.Where(r => r.Medal == options.Medal.Value);
        }

        if (options.MinScore.HasValue)
        {
            query = query.Where(r => r.Score >= options.MinScore.Value);
        }

        query = options.SortBy switch
        {
            TrophySortBy.ScoreDesc => query.OrderByDescending(r => r),
            TrophySortBy.ScoreAsc => query.OrderBy(r => r),
            TrophySortBy.DateDesc => query.OrderByDescending(r => r.EvaluatedAt),
            TrophySortBy.DateAsc => query.OrderBy(r => r.EvaluatedAt),
            TrophySortBy.SpeciesAsc => query.OrderBy(r => r.Species).ThenByDescending(r => r),
            _ => query.OrderByDescending(r => r)
        };

        return query.ToList().AsReadOnly();
    }

    public IReadOnlyDictionary<string, int> CountBySpecies(IEnumerable<TrophyRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);

        return records
            .GroupBy(r => r.Species, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
    }

    public TrophyRecord? GetHighestScoring(IEnumerable<TrophyRecord> records, string? species = null)
    {
        ArgumentNullException.ThrowIfNull(records);

        IEnumerable<TrophyRecord> query = records;

        if (!string.IsNullOrWhiteSpace(species))
        {
            string term = species.Trim();
            query = query.Where(r => r.Species.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query.MaxBy(r => r.Score);
    }
}