using CICTrophyEvaluation.Client.Workflows;

namespace CICTrophyEvaluation.Client;

internal sealed class ClientApp(
    IEvaluationWorkflow evaluationWorkflow,
    ITrophyListWorkflow listWorkflow)
{
    public void Run()
    {
        Console.WriteLine("=== CIC Hunting Trophy Evaluator ===");

        while (true)
        {
            Console.WriteLine("\nCommands: [1] evaluate [species] | [2] list | [3] exit");
            string input = ConsoleOutput.Prompt("menu > ");

            if (string.IsNullOrWhiteSpace(input))
                continue;

            string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLowerInvariant();
            string? argument = parts.Length > 1 ? parts[1] : null;

            switch (command)
            {
                case "1" or "evaluate":
                    evaluationWorkflow.Run(argument);
                    break;

                case "2" or "list":
                    listWorkflow.Run();
                    break;

                case "3" or "exit":
                    return;

                default:
                    ConsoleOutput.WriteError($"Unknown command '{command}'. Try 'evaluate', 'list', or 'exit'.");
                    break;
            }
        }
    }
}