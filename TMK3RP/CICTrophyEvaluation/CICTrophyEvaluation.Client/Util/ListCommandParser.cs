using System.Globalization;

using CICTrophyEvaluation.Core.Models;
using CICTrophyEvaluation.Core.Queries;

namespace CICTrophyEvaluation.Client.Util;

internal abstract record ListCommand
{
    public sealed record FilterSpecies(string? Species) : ListCommand;
    public sealed record FilterMedal(MedalTier? Medal) : ListCommand;
    public sealed record FilterMinScore(double? MinScore) : ListCommand;
    public sealed record ClearFilters : ListCommand;
    public sealed record Sort(TrophySortBy SortBy) : ListCommand;
    public sealed record Evaluate(string? Species) : ListCommand;
    public sealed record ShowStats : ListCommand;
    public sealed record Back : ListCommand;
    public sealed record Invalid(string Message) : ListCommand;
}

internal static class ListCommandParser
{
    public static ListCommand Parse(string input)
    {
        string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0)
            return new ListCommand.Invalid("Enter a command.");

        string verb = tokens[0].ToLowerInvariant();

        return verb switch
        {
            "back" or "exit" or "menu" => new ListCommand.Back(),
            "stats" => new ListCommand.ShowStats(),
            "evaluate" or "eval" => new ListCommand.Evaluate(tokens.Length > 1 ? string.Join(' ', tokens[1..]) : null),
            "filter" => ParseFilter(tokens[1..]),
            "sort" => ParseSort(tokens[1..]),
            _ => new ListCommand.Invalid($"Unknown command '{verb}'.")
        };
    }

    private static ListCommand ParseFilter(string[] args)
    {
        if (args.Length == 0)
            return new ListCommand.Invalid("Usage: filter <species|medal|min|clear> [value]");

        string field = args[0].ToLowerInvariant();

        if (field == "clear")
            return new ListCommand.ClearFilters();

        if (args.Length < 2)
            return new ListCommand.Invalid($"Missing value for 'filter {field}'.");

        string value = string.Join(' ', args[1..]);

        return field switch
        {
            "species" => new ListCommand.FilterSpecies(value),
            "medal" => Enum.TryParse<MedalTier>(value, ignoreCase: true, out MedalTier tier)
                ? new ListCommand.FilterMedal(tier)
                : new ListCommand.Invalid($"Unknown medal '{value}'. Use None, Bronze, Silver, or Gold."),
            "min" or "score" => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double min)
                ? new ListCommand.FilterMinScore(min)
                : new ListCommand.Invalid($"Invalid score '{value}'."),
            _ => new ListCommand.Invalid($"Unknown filter field '{field}'. Use species, medal, min, or clear.")
        };
    }

    private static ListCommand ParseSort(string[] args)
    {
        if (args.Length == 0)
            return new ListCommand.Invalid("Usage: sort <score|date|species> [asc|desc]");

        string field = args[0].ToLowerInvariant();
        bool asc = args.Length > 1 && args[1].Equals("asc", StringComparison.OrdinalIgnoreCase);

        return field switch
        {
            "score" => new ListCommand.Sort(asc ? TrophySortBy.ScoreAsc : TrophySortBy.ScoreDesc),
            "date" => new ListCommand.Sort(asc ? TrophySortBy.DateAsc : TrophySortBy.DateDesc),
            "species" => new ListCommand.Sort(TrophySortBy.SpeciesAsc),
            _ => new ListCommand.Invalid($"Unknown sort field '{field}'. Use score, date, or species.")
        };
    }
}