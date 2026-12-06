using WFTUPQ.Core.Abstractions;
using WFTUPQ.Core.Models;
using WFTUPQ.Core.Services;
using Xunit;

namespace WFTUPQ.Tests;

public sealed class JudgeCoreTests
{
    [Theory]
    [InlineData("answer\r\n\r\n", "answer\n", true)]
    [InlineData(" answer\n", "answer\n", false)]
    [InlineData("one\ntwo", "one\nthree", false)]
    public void OutputComparer_normalizes_line_endings_and_trailing_whitespace(
        string expected,
        string actual,
        bool areEqual)
    {
        var comparer = new NormalizedOutputComparer();

        Assert.Equal(areEqual, comparer.AreEqual(expected, actual));
    }

    [Fact]
    public async Task ProblemLoader_reads_case_insensitive_json_and_rejects_invalid_limits()
    {
        var path = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(path, """
                {
                  "TITLE": "Example",
                  "TIMELIMITMS": 500,
                  "TESTCASES": [
                    { "ID": 1, "INPUT": "in", "EXPECTEDOUTPUT": "out", "POINTS": 3 }
                  ]
                }
                """);

            var problem = await new JsonProblemLoader().LoadAsync(path);

            Assert.Equal("Example", problem.Title);
            Assert.Equal(500, problem.TimeLimitMs);
            Assert.Equal(3, problem.TestCases[0].Points);

            await File.WriteAllTextAsync(path, """
                { "title": "Invalid", "timeLimitMs": 0, "testCases": [{ "id": 1, "input": "", "expectedOutput": "" }] }
                """);
            await Assert.ThrowsAsync<InvalidDataException>(() => new JsonProblemLoader().LoadAsync(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task Judge_returns_timeout_verdict_and_awards_points_only_for_accepted_cases()
    {
        var problem = new ProblemDefinition(
            "Example",
            100,
            [
                new TestCase(1, "input", "expected", 4),
                new TestCase(2, "input", "expected", 2)
            ]);
        var processRunner = new StubProcessRunner(
            new ProcessExecutionResult(0, "expected\n", "", 5, false),
            new ProcessExecutionResult(-1, "", "", 100, true));
        var judge = new JudgeService(
            new StubProblemLoader(problem),
            new StubProjectBuilder(),
            processRunner,
            new NormalizedOutputComparer());

        var report = await judge.EvaluateAsync("problem.json", "solution.exe");

        Assert.Equal(4, report.TotalPoints);
        Assert.Equal(6, report.MaxPoints);
        Assert.Equal(Verdict.Accepted, report.Results[0].Verdict);
        Assert.Equal(Verdict.TimeLimitExceeded, report.Results[1].Verdict);
        Assert.False(report.IsFullyAccepted);
    }

    private sealed class StubProblemLoader(ProblemDefinition problem) : IProblemLoader
    {
        public Task<ProblemDefinition> LoadAsync(string path, CancellationToken cancellationToken = default) =>
            Task.FromResult(problem);
    }

    private sealed class StubProjectBuilder : IProjectBuilder
    {
        public Task<ProjectBuildResult> BuildAsync(string projectPath, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private sealed class StubProcessRunner(params ProcessExecutionResult[] results) : IProcessRunner
    {
        private readonly Queue<ProcessExecutionResult> _results = new(results);

        public Task<ProcessExecutionResult> RunAsync(
            string executablePath,
            IReadOnlyList<string> arguments,
            string input,
            int timeoutMs,
            string workingDirectory,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_results.Dequeue());
    }
}
