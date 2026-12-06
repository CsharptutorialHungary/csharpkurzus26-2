using System.Diagnostics.CodeAnalysis;

using CICTrophyEvaluation.Core.Common;
using System.Reflection;

namespace CICTrophyEvaluation.Core.Evaluators;

public sealed class SpeciesEvaluatorProvider : ISpeciesEvaluatorProvider
{
    private readonly Dictionary<string, ITrophyEvaluator> _evaluatorsByName;

    public IReadOnlyCollection<ITrophyEvaluator> AvailableEvaluators { get; }

    public SpeciesEvaluatorProvider()
    {
        Type[] evaluatorTypes = typeof(ITrophyEvaluator).Assembly
            .GetTypes()
            .Where(type => !type.IsInterface
                           && !type.IsAbstract
                           && type.IsAssignableTo(typeof(ITrophyEvaluator)))
            .ToArray();

        var lookup = new Dictionary<string, ITrophyEvaluator>(StringComparer.OrdinalIgnoreCase);
        var distinct = new List<ITrophyEvaluator>();

        foreach (Type type in evaluatorTypes)
        {
            var attributes = type.GetCustomAttributes<SpeciesNameAttribute>().ToArray();
            if (attributes.Length == 0) continue;

            if (Activator.CreateInstance(type) is ITrophyEvaluator evaluator)
            {
                distinct.Add(evaluator);

                foreach (SpeciesNameAttribute attr in attributes)
                {
                    lookup[attr.Name.Trim()] = evaluator;
                }
            }
        }

        _evaluatorsByName = lookup;
        AvailableEvaluators = distinct.AsReadOnly();
    }

    public bool TryGetEvaluator(string speciesInput, [NotNullWhen(true)] out ITrophyEvaluator? evaluator)
    {
        if (string.IsNullOrWhiteSpace(speciesInput))
        {
            evaluator = null;
            return false;
        }

        return _evaluatorsByName.TryGetValue(speciesInput.Trim(), out evaluator);
    }
}