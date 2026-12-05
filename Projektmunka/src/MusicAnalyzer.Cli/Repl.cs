using Microsoft.Extensions.Logging;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Enums;
using MusicAnalyzer.Core.Exceptions;

namespace MusicAnalyzer.Cli;

public class Repl(IInput input, IOutput output, CommandRegistry registry, ILogger<Repl> logger)
{
    private const string Prompt = "> ";

    private readonly Lock _gate = new();
    private CancellationTokenSource? _commandCts;

    public async Task RunAsync()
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

            if (await ExecuteLineAsync(line) == CommandResult.Exit)
            {
                return;
            }
        }
    }
    
    public bool CancelCurrentCommand()
    {
        lock (_gate)
        {
            if (_commandCts is null)
            {
                return false;
            }

            _commandCts.Cancel();
            return true;
        }
    }

    private async Task<CommandResult> ExecuteLineAsync(string line)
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
            return await RunCommandAsync(command, args);
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Command cancelled: {Line}", line);
            output.WriteError("Command cancelled.");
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

    private async Task<CommandResult> RunCommandAsync(ICommand command, IReadOnlyList<string> args)
    {
        var cts = new CancellationTokenSource();
        lock (_gate)
        {
            _commandCts = cts;
        }

        try
        {
            return await command.ExecuteAsync(args, cts.Token);
        }
        finally
        {
            lock (_gate)
            {
                _commandCts = null;
            }

            cts.Dispose();
        }
    }
}
