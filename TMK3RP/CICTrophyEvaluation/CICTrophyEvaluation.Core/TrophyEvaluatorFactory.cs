using CICTrophyEvaluation.Core.Evaluators;
using CICTrophyEvaluation.Core.Persistence;
using CICTrophyEvaluation.Core.Queries;

namespace CICTrophyEvaluation.Core;

public sealed record class TrophyServices(
    ISpeciesEvaluatorProvider Evaluators,
    ITrophyRepository Repository,
    ITrophyQueryService Queries);

public static class TrophyEvaluatorFactory
{
    public static TrophyServices Create(string storagePath = "trophies.json")
    {
        ISpeciesEvaluatorProvider evaluators = new SpeciesEvaluatorProvider();
        ITrophyRepository repository = new JsonTrophyRepository(storagePath);
        ITrophyQueryService queries = new TrophyQueryService();

        return new TrophyServices(evaluators, repository, queries);
    }
}