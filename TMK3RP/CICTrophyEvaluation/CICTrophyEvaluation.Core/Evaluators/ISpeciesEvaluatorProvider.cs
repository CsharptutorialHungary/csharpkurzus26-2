using System.Diagnostics.CodeAnalysis;

using CICTrophyEvaluation.Core.Common;

namespace CICTrophyEvaluation.Core.Evaluators;

public interface ISpeciesEvaluatorProvider
{
    IReadOnlyCollection<ITrophyEvaluator> AvailableEvaluators { get; }
    bool TryGetEvaluator(string speciesInput, [NotNullWhen(true)] out ITrophyEvaluator? evaluator);
}