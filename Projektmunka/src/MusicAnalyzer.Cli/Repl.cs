using Microsoft.Extensions.Logging;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Abstractions;

namespace MusicAnalyzer.Cli;

public class Repl(IInput input, IOutput output, CommandRegistry registry, ILogger<Repl> logger)
{
    private const string Prompt = "> ";

    public void Run()
    {
        while (true)
        {
            output.Write(Prompt);
            string? line = input.ReadLine();

            if (line is null)
            {
                logger.LogInformation("End of input, stopping.");
                return;
            }

            if (ExecuteLine(line) == CommandResult.Exit)
            {
                return;
            }
        }
    }

    private CommandResult ExecuteLine(string line)
    {
        try
        {
            List<string> tokens = Tokenizer.Tokenize(line);
            if (tokens.Count == 0)
            {
                return CommandResult.Continue;
            }

            string name = tokens[0];
            if (!registry.TryGet(name, out ICommand command))
            {
                logger.LogWarning("Unknown command: {Command}", name);
                output.WriteError($"Unknown command '{name}'. Type 'help' to see the commands.");
                return CommandResult.Continue;
            }

            List<string> args = tokens.Skip(1).ToList();
            logger.LogDebug("Executing {Command} with args [{Args}]", command.Name, string.Join(", ", args));
            return command.Execute(args);
        }
        catch (CommandException ex)
        {
            logger.LogWarning("Invalid command: {Message} (input: {Line})", ex.Message, line);
            output.WriteError($"Error: {ex.Message}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            logger.LogWarning(ex, "Command failed: {Line}", line);
            output.WriteError($"Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while running: {Line}", line);
            output.WriteError($"Unexpected error: {ex.Message}");
        }

        return CommandResult.Continue;
    }
}
