using WFTUPQ.Core.Models;

namespace WFTUPQ.Cli;

internal sealed class ConsoleReportPrinter
{
    public void Print(SubmissionReport report) => Print(null, report);

    public void Print(string? submissionName, SubmissionReport report)
    {
        if (!string.IsNullOrWhiteSpace(submissionName))
        {
            Console.WriteLine($"Submission: {submissionName}");
        }

        Console.WriteLine($"Problem: {report.ProblemTitle}");
        Console.WriteLine(new string('-', 76));
        Console.WriteLine($"{"Test",6}  {"Verdict",-20}  {"Time (ms)",10}  {"Points",10}");
        Console.WriteLine(new string('-', 76));

        foreach (var result in report.Results)
        {
            var color = result.Verdict switch
            {
                Verdict.Accepted => ConsoleColor.Green,
                Verdict.WrongAnswer => ConsoleColor.Yellow,
                _ => ConsoleColor.Red
            };

            WriteColored(
                $"{result.TestCaseId,6}  {result.Verdict,-20}  {result.ElapsedMs,10}  {result.EarnedPoints,4}/{result.MaxPoints,-5}",
                color);

            if (!string.IsNullOrWhiteSpace(result.Details))
            {
                Console.WriteLine($"       {result.Details}");
            }
        }

        Console.WriteLine(new string('-', 76));
        Console.WriteLine($"Score: {report.TotalPoints}/{report.MaxPoints} ({report.Percentage:F2}%)");
        Console.WriteLine($"Evaluated: {report.EvaluatedAtUtc:O}");
        if (report.BuildError is not null)
        {
            WriteColored($"Build failed:{Environment.NewLine}{report.BuildError}", ConsoleColor.Red);
        }

        Console.WriteLine();
    }

    private static void WriteColored(string value, ConsoleColor color)
    {
        if (Console.IsOutputRedirected)
        {
            Console.WriteLine(value);
            return;
        }

        var originalColor = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.WriteLine(value);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
    }
}
