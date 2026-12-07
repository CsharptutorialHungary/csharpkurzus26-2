using System.Text.Json;
using WFTUPQ.Core.Abstractions;
using WFTUPQ.Core.Models;

namespace WFTUPQ.Core.Services;

public sealed class JsonProblemLoader : IProblemLoader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ProblemDefinition> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        await using var stream = File.OpenRead(path);
        var problem = await JsonSerializer.DeserializeAsync<ProblemDefinition>(
            stream,
            SerializerOptions,
            cancellationToken);

        if (problem is null)
        {
            throw new InvalidDataException($"Problem file '{path}' contains an empty JSON document.");
        }

        Validate(problem, path);
        return problem;
    }

    private static void Validate(ProblemDefinition problem, string path)
    {
        if (string.IsNullOrWhiteSpace(problem.Title))
        {
            throw new InvalidDataException($"Problem file '{path}' must contain a non-empty title.");
        }

        if (problem.TimeLimitMs <= 0)
        {
            throw new InvalidDataException($"Problem file '{path}' must specify a positive timeLimitMs.");
        }

        if (problem.TestCases is null || problem.TestCases.Count == 0)
        {
            throw new InvalidDataException($"Problem file '{path}' must contain at least one test case.");
        }

        if (problem.TestCases.Any(testCase => testCase is null))
        {
            throw new InvalidDataException($"Problem file '{path}' contains a null test case.");
        }

        if (problem.TestCases.Any(testCase =>
            testCase.Input is null || testCase.ExpectedOutput is null))
        {
            throw new InvalidDataException($"Problem file '{path}' contains a test case without input or expectedOutput.");
        }

        if (problem.TestCases.Any(testCase => testCase.Id < 0 || testCase.Points < 0))
        {
            throw new InvalidDataException($"Problem file '{path}' contains a negative test case ID or point value.");
        }

        if (problem.TestCases.Select(testCase => testCase.Id).Distinct().Count() != problem.TestCases.Count)
        {
            throw new InvalidDataException($"Problem file '{path}' contains duplicate test case IDs.");
        }

        try
        {
            _ = problem.TestCases.Aggregate(0, (total, testCase) => checked(total + testCase.Points));
        }
        catch (OverflowException exception)
        {
            throw new InvalidDataException($"Problem file '{path}' has a total point value that is too large.", exception);
        }
    }
}
