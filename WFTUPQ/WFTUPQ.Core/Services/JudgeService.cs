using WFTUPQ.Core.Abstractions;
using WFTUPQ.Core.Models;

namespace WFTUPQ.Core.Services;

public sealed class JudgeService(
    IProblemLoader problemLoader,
    IProjectBuilder projectBuilder,
    IProcessRunner processRunner,
    IOutputComparer outputComparer) : IJudgeService
{
    public async Task<SubmissionReport> EvaluateAsync(
        string problemPath,
        string targetPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(targetPath);
        var problem = await problemLoader.LoadAsync(problemPath, cancellationToken);
        var fullTargetPath = Path.GetFullPath(targetPath);
        string? buildError = null;

        if (Path.GetExtension(fullTargetPath).Equals(".csproj", StringComparison.OrdinalIgnoreCase))
        {
            var build = await projectBuilder.BuildAsync(fullTargetPath, cancellationToken);
            if (!build.Succeeded)
            {
                buildError = string.Join(
                    Environment.NewLine,
                    new[] { build.StandardOutput, build.StandardError }.Where(output => !string.IsNullOrWhiteSpace(output)));

                if (string.IsNullOrWhiteSpace(buildError))
                {
                    buildError = "Project compilation failed.";
                }

                var maxPoints = SumPoints(problem);
                var failedResults = problem.TestCases
                    .Select(testCase => new EvaluationResult(
                        testCase.Id,
                        Verdict.CompilationError,
                        0,
                        0,
                        testCase.Points,
                        buildError))
                    .ToArray();

                return new SubmissionReport(
                    problem.Title,
                    DateTimeOffset.UtcNow,
                    0,
                    maxPoints,
                    failedResults,
                    buildError);
            }

            fullTargetPath = build.TargetPath
                ?? throw new InvalidOperationException("The project builder succeeded without returning an output path.");
        }

        if (!File.Exists(fullTargetPath))
        {
            throw new FileNotFoundException($"Target file '{fullTargetPath}' was not found.", fullTargetPath);
        }

        var extension = Path.GetExtension(fullTargetPath);
        var executablePath = extension.Equals(".dll", StringComparison.OrdinalIgnoreCase) ? "dotnet" : fullTargetPath;
        var arguments = extension.Equals(".dll", StringComparison.OrdinalIgnoreCase)
            ? new[] { "exec", fullTargetPath }
            : Array.Empty<string>();
        var workingDirectory = Path.GetDirectoryName(fullTargetPath)
            ?? throw new InvalidOperationException($"Could not determine the directory for '{fullTargetPath}'.");

        var results = new List<EvaluationResult>(problem.TestCases.Count);
        foreach (var testCase in problem.TestCases)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var execution = await processRunner.RunAsync(
                executablePath,
                arguments,
                testCase.Input,
                problem.TimeLimitMs,
                workingDirectory,
                cancellationToken);

            var verdict = execution.TimedOut
                ? Verdict.TimeLimitExceeded
                : execution.ExitCode != 0
                    ? Verdict.RuntimeError
                    : outputComparer.AreEqual(testCase.ExpectedOutput, execution.StandardOutput)
                        ? Verdict.Accepted
                        : Verdict.WrongAnswer;
            var details = verdict switch
            {
                Verdict.RuntimeError => execution.StandardError,
                Verdict.WrongAnswer => $"Expected: {testCase.ExpectedOutput}{Environment.NewLine}Actual: {execution.StandardOutput}",
                _ => null
            };

            results.Add(new EvaluationResult(
                testCase.Id,
                verdict,
                execution.ElapsedMs,
                verdict == Verdict.Accepted ? testCase.Points : 0,
                testCase.Points,
                string.IsNullOrWhiteSpace(details) ? null : details));
        }

        return new SubmissionReport(
            problem.Title,
            DateTimeOffset.UtcNow,
            results.Sum(result => result.EarnedPoints),
            SumPoints(problem),
            results);
    }

    private static int SumPoints(ProblemDefinition problem) =>
        problem.TestCases.Aggregate(0, (total, testCase) => checked(total + testCase.Points));
}
