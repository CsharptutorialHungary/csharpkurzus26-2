using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Core.Evaluators;

public interface ITrophyEvaluator
{
    string SpeciesName { get; }
    IReadOnlyList<MetricDefinition> Metrics { get; }
    Either<TrophyRecord, Exception> Evaluate(IReadOnlyList<double> values);
}