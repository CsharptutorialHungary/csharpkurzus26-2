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

        var report = await judge.EvaluateAsync("problem.json", typeof(JudgeCoreTests).Assembly.Location);

        Assert.Equal(4, report.TotalPoints);
        Assert.Equal(6, report.MaxPoints);
        Assert.Equal(Verdict.Accepted, report.Results[0].Verdict);
        Assert.Equal(Verdict.TimeLimitExceeded, report.Results[1].Verdict);
        Assert.False(report.IsFullyAccepted);
    }

    [Fact]
    public async Task Judge_throws_when_target_file_does_not_exist()
    {
        var problem = new ProblemDefinition(
            "Example",
            100,
            [new TestCase(1, "input", "expected", 1)]);
        var judge = new JudgeService(
            new StubProblemLoader(problem),
            new StubProjectBuilder(),
            new StubProcessRunner(),
            new NormalizedOutputComparer());

        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            judge.EvaluateAsync("problem.json", Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dll")));
    }

    [Fact]
    public async Task Judge_returns_compilation_error_report_when_csproj_build_fails()
    {
        var problem = new ProblemDefinition(
            "Example",
            100,
            [
                new TestCase(1, "in1", "out1", 4),
                new TestCase(2, "in2", "out2", 2)
            ]);
        var judge = new JudgeService(
            new StubProblemLoader(problem),
            new StubProjectBuilder(new ProjectBuildResult(false, null, "", "CS1002: ; expected")),
            new StubProcessRunner(),
            new NormalizedOutputComparer());

        var report = await judge.EvaluateAsync("problem.json", "BrokenProject.csproj");

        Assert.Equal(0, report.TotalPoints);
        Assert.Equal(6, report.MaxPoints);
        Assert.False(report.IsFullyAccepted);
        Assert.Contains("CS1002", report.BuildError);
        Assert.All(report.Results, result =>
        {
            Assert.Equal(Verdict.CompilationError, result.Verdict);
            Assert.Equal(0, result.EarnedPoints);
        });
    }

    [Fact]
    public async Task Judge_returns_runtime_error_and_wrong_answer_with_partial_points()
    {
        var problem = new ProblemDefinition(
            "Example",
            100,
            [
                new TestCase(1, "in1", "expected", 2),
                new TestCase(2, "in2", "expected", 2),
                new TestCase(3, "in3", "expected", 4)
            ]);
        var processRunner = new StubProcessRunner(
            new ProcessExecutionResult(1, "", "Unhandled exception", 10, false),
            new ProcessExecutionResult(0, "wrong\n", "", 8, false),
            new ProcessExecutionResult(0, "expected\n", "", 5, false));
        var judge = new JudgeService(
            new StubProblemLoader(problem),
            new StubProjectBuilder(),
            processRunner,
            new NormalizedOutputComparer());

        var report = await judge.EvaluateAsync("problem.json", typeof(JudgeCoreTests).Assembly.Location);

        Assert.Equal(4, report.TotalPoints);
        Assert.Equal(8, report.MaxPoints);
        Assert.Equal(50, report.Percentage);
        Assert.False(report.IsFullyAccepted);
        Assert.Equal(Verdict.RuntimeError, report.Results[0].Verdict);
        Assert.Contains("Unhandled exception", report.Results[0].Details);
        Assert.Equal(Verdict.WrongAnswer, report.Results[1].Verdict);
        Assert.Contains("Expected:", report.Results[1].Details);
        Assert.Equal(Verdict.Accepted, report.Results[2].Verdict);
    }

    [Fact]
    public async Task SystemProcessRunner_runs_process_and_kills_on_timeout()
    {
        var runner = new SystemProcessRunner();

        var ok = await runner.RunAsync(
            "dotnet",
            ["--version"],
            string.Empty,
            5000,
            Path.GetTempPath());

        Assert.False(ok.TimedOut);
        Assert.Equal(0, ok.ExitCode);
        Assert.False(string.IsNullOrWhiteSpace(ok.StandardOutput));

        if (OperatingSystem.IsWindows())
        {
            var timedOut = await runner.RunAsync(
                "cmd",
                ["/c", "ping -n 10 127.0.0.1 > nul"],
                string.Empty,
                150,
                Path.GetTempPath());

            Assert.True(timedOut.TimedOut);
            Assert.True(timedOut.ElapsedMs < 4000);
        }
    }

    private sealed class StubProblemLoader(ProblemDefinition problem) : IProblemLoader
    {
        public Task<ProblemDefinition> LoadAsync(string path, CancellationToken cancellationToken = default) =>
            Task.FromResult(problem);
    }

    private sealed class StubProjectBuilder(ProjectBuildResult? result = null) : IProjectBuilder
    {
        public Task<ProjectBuildResult> BuildAsync(string projectPath, CancellationToken cancellationToken = default) =>
            result is not null ? Task.FromResult(result) : throw new NotSupportedException();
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
