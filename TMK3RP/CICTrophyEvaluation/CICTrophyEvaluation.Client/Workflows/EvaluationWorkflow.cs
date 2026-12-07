using System.Globalization;

using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Evaluators;
using CICTrophyEvaluation.Core.Models;
using CICTrophyEvaluation.Core.Persistence;

namespace CICTrophyEvaluation.Client.Workflows;

internal sealed class EvaluationWorkflow(
    ISpeciesEvaluatorProvider evaluators,
    ITrophyRepository repository) : IEvaluationWorkflow
{
    public void Run(string? speciesName = null)
    {
        ITrophyEvaluator? evaluator = ResolveEvaluator(speciesName);
        if (evaluator is null)
            return;

        ConsoleOutput.WriteInfo($"\n--- Evaluating: {evaluator.SpeciesName} ---");
        Console.WriteLine("Enter numeric values. Type 'back' to undo the previous step, or 'cancel' to abort.\n");

        var answers = new Stack<double>();
        IReadOnlyList<MetricDefinition> metrics = evaluator.Metrics;

        while (answers.Count < metrics.Count)
        {
            MetricDefinition current = metrics[answers.Count];
            string prompt = $"[{answers.Count + 1}/{metrics.Count}] {current.Name} ({current.Unit}, {current.Min}–{current.Max}): ";
            string input = ConsoleOutput.Prompt(prompt);

            if (input.Equals("cancel", StringComparison.OrdinalIgnoreCase))
            {
                ConsoleOutput.WriteInfo("Evaluation cancelled.");
                return;
            }

            if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                if (answers.Count > 0)
                {
                    answers.Pop();
                }
                else
                {
                    ConsoleOutput.WriteError("Already at the first measurement.");
                }
                continue;
            }

            if (!TryParseDouble(input, out double value))
            {
                ConsoleOutput.WriteError("Please enter a valid number.");
                continue;
            }

            if (value < current.Min || value > current.Max)
            {
                ConsoleOutput.WriteError($"{current.Name} must be between {current.Min} and {current.Max} {current.Unit}.");
                continue;
            }

            answers.Push(value);
        }

        // Stack enumerates LIFO, so reverse to restore 0..N-1 metric order
        List<double> orderedValues = answers.Reverse().ToList();

        Either<TrophyRecord, Exception> evalResult = evaluator.Evaluate(orderedValues);
        if (evalResult.TryGetError(out Exception? evalError))
        {
            ConsoleOutput.WriteError(evalError.Message);
            return;
        }

        evalResult.TryGetSuccess(out TrophyRecord? record);
        ConsoleOutput.WriteSuccess($"\nResult: {record!.Species} — {record.Score:F2} pts ({record.Medal} Medal)");

        Either<TrophyRecord, Exception> saveResult = repository.Add(record);
        if (saveResult.TryGetError(out Exception? saveError))
        {
            ConsoleOutput.WriteError($"Evaluated, but failed to save: {saveError.Message}");
            return;
        }

        ConsoleOutput.WriteSuccess("Saved to trophy log.");
    }

    private ITrophyEvaluator? ResolveEvaluator(string? speciesName)
    {
        if (string.IsNullOrWhiteSpace(speciesName))
        {
            IEnumerable<string> speciesNames = evaluators.AvailableEvaluators.Select(e => e.SpeciesName);
            Console.WriteLine($"Available species: {string.Join(", ", speciesNames)}");
            speciesName = ConsoleOutput.Prompt("Species > ");
        }

        if (string.IsNullOrWhiteSpace(speciesName))
            return null;

        if (evaluators.TryGetEvaluator(speciesName, out ITrophyEvaluator? evaluator))
            return evaluator;

        ConsoleOutput.WriteError($"Unknown species '{speciesName}'.");
        return null;
    }

    private static bool TryParseDouble(string input, out double value) =>
        double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
        double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
}