using CityDispatcher.Core;
using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Client;

internal class CommandHandler
{
    private TransportNetwork? _network;
    public void Run()
    {
        Console.WriteLine("Type 'help' to see available commands.");

        while (true)
        {
            Console.Write("> ");

            string? command = Console.ReadLine();

            if (command == null)
                return;

            switch (command.Trim().ToLowerInvariant())
            {
                case "help":
                    ShowHelp();
                    break;

                case "exit":
                    Console.WriteLine("Exiting.");
                    return;

                default:
                    Console.WriteLine("Unknown command.");
                    break;
            }
        }
    }

    private void ShowHelp()
    {
        Console.WriteLine("Available commands:");
        Console.WriteLine("exit - Exit the application");
    }
}