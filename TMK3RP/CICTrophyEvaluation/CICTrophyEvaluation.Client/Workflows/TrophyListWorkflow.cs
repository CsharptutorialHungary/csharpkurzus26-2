using CICTrophyEvaluation.Client.Util;
using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;
using CICTrophyEvaluation.Core.Persistence;
using CICTrophyEvaluation.Core.Queries;

namespace CICTrophyEvaluation.Client.Workflows;

internal sealed class TrophyListWorkflow(
    ITrophyRepository repository,
    ITrophyQueryService queries,
    IEvaluationWorkflow evaluationWorkflow) : ITrophyListWorkflow
{
    public void Run()
    {
        var options = new TrophyQueryOptions();

        while (true)
        {
            Either<List<TrophyRecord>, Exception> loadResult = repository.LoadAll();
            if (loadResult.TryGetError(out Exception? error))
            {
                ConsoleOutput.WriteError($"Could not load trophies: {error.Message}");
                return;
            }

            loadResult.TryGetSuccess(out List<TrophyRecord>? allRecords);
            IReadOnlyList<TrophyRecord> displayed = queries.Query(allRecords!, options);

            Console.WriteLine();
            if (displayed.Count == 0)
            {
                ConsoleOutput.WriteInfo("No trophies match the current filter.");
            }
            else
            {
                Console.WriteLine(displayed.ToAsciiTable());
            }

            Console.WriteLine($"Active: Species={options.Species ?? "All"}, Medal={options.Medal?.ToString() ?? "All"}, MinScore={options.MinScore?.ToString("F1") ?? "None"}, Sort={options.SortBy}");
            Console.WriteLine("Commands: filter <species|medal|min|clear> [val] | sort <score|date|species> [asc|desc] | stats | evaluate [species] | back");

            string input = ConsoleOutput.Prompt("list > ");
            if (string.IsNullOrWhiteSpace(input))
                continue;

            switch (ListCommandParser.Parse(input))
            {
                case ListCommand.FilterSpecies cmd:
                    options = options with { Species = cmd.Species };
                    break;

                case ListCommand.FilterMedal cmd:
                    options = options with { Medal = cmd.Medal };
                    break;

                case ListCommand.FilterMinScore cmd:
                    options = options with { MinScore = cmd.MinScore };
                    break;

                case ListCommand.ClearFilters:
                    options = new TrophyQueryOptions(SortBy: options.SortBy);
                    break;

                case ListCommand.Sort cmd:
                    options = options with { SortBy = cmd.SortBy };
                    break;

                case ListCommand.ShowStats:
                    PrintStats(allRecords!);
                    break;

                case ListCommand.Evaluate cmd:
                    evaluationWorkflow.Run(cmd.Species);
                    break;

                case ListCommand.Back:
                    return;

                case ListCommand.Invalid cmd:
                    ConsoleOutput.WriteError(cmd.Message);
                    break;
            }
        }
    }

    private void PrintStats(IReadOnlyList<TrophyRecord> records)
    {
        if (records.Count == 0)
        {
            ConsoleOutput.WriteInfo("No records available for statistics.");
            return;
        }

        ConsoleOutput.WriteInfo("\n--- Trophy Statistics ---");
        foreach (var (species, count) in queries.CountBySpecies(records))
        {
            TrophyRecord? best = queries.GetHighestScoring(records, species);
            Console.WriteLine($"  {species}: {count} record(s) | Best: {best?.Score:F2} pts ({best?.Medal})");
        }
    }
}